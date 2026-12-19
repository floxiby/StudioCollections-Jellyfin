using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
using MediaBrowser.Model.Dto;
using MediaBrowser.Model.Querying;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace StudioCollections;

/// <summary>Registers a single placement with Home Screen Sections 3.0.4.0.
/// HSS owns the order and user visibility; Studio Collections renders its own cards.
/// </summary>
public sealed class HomeScreenSectionsIntegration(ILogger<HomeScreenSectionsIntegration> logger) : BackgroundService
{
    // Stable across releases. Starts with a letter because HSS uses it as a CSS class.
    public const string SectionId = "c73e497d-5362-4c43-9505-c63f1c1eaa02";
    private static volatile bool _registered;
    private static volatile string _version = "";
    public static bool Registered => _registered;
    public static string DetectedVersion => _version;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        for (var attempt = 0; attempt < 30 && !stoppingToken.IsCancellationRequested; attempt++)
        {
            try
            {
                var type = AssemblyLoadContext.All.SelectMany(context => context.Assemblies)
                    .Select(assembly => assembly.GetType("Jellyfin.Plugin.HomeScreenSections.PluginInterface"))
                    .FirstOrDefault(candidate => candidate != null);

                if (type != null)
                {
                    _version = type.Assembly.GetName().Version?.ToString() ?? "unknown";
                    var register = type.GetMethods(BindingFlags.Public | BindingFlags.Static)
                        .SingleOrDefault(method => method.Name == "RegisterSection"
                            && method.GetParameters().Length == 1
                            && method.GetParameters()[0].ParameterType.FullName == "Newtonsoft.Json.Linq.JObject");

                    if (register != null)
                    {
                        var parse = register.GetParameters()[0].ParameterType
                            .GetMethod("Parse", new[] { typeof(string) })
                            ?? throw new InvalidOperationException("HSS JSON parser not found.");

                        // Use the JObject type from HSS's own load context. No hard assembly reference.
                        var payload = JsonSerializer.Serialize(new
                        {
                            id = SectionId,
                            displayText = "Studio Collections",
                            limit = 1,
                            resultsAssembly = typeof(HomeScreenSectionsResults).Assembly.FullName,
                            resultsClass = typeof(HomeScreenSectionsResults).FullName,
                            resultsMethod = nameof(HomeScreenSectionsResults.GetResults)
                        });

                        var result = register.Invoke(null, new[] { parse.Invoke(null, new object[] { payload }) });
                        // 3.0.4.0 returns void; support a boolean-returning implementation too.
                        if (result is not false)
                        {
                            _registered = true;
                            logger.LogInformation("Studio Collections: section registered with Home Screen Sections {Version} ({SectionId})",
                                _version, SectionId);
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogDebug(ex, "Studio Collections: HSS registration not ready (attempt {Attempt})", attempt + 1);
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }

        if (!stoppingToken.IsCancellationRequested)
            logger.LogWarning("Studio Collections: Home Screen Sections registration failed. No standalone section will be displayed.");
    }
}

/// <summary>HSS asks for Jellyfin items, but a studio group is not a Jellyfin item.
/// Return an empty DTO result; the web adapter mounts real group cards in HSS's registered slot.
/// </summary>
public sealed class HomeScreenSectionsResults
{
    public sealed class Request
    {
        public Guid UserId { get; set; }
        public string? AdditionalData { get; set; }
    }

    public QueryResult<BaseItemDto> GetResults(Request request)
        => new(Array.Empty<BaseItemDto>());
}
