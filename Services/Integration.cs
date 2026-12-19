using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
using MediaBrowser.Controller;
using MediaBrowser.Controller.Plugins;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MediaBrowser.Model.Tasks;
using Microsoft.Extensions.Logging;
namespace StudioCollections;
public sealed class ServiceRegistrator : IPluginServiceRegistrator
{
    public void RegisterServices(IServiceCollection services, IServerApplicationHost applicationHost)
    {
        services.AddHostedService<IntegrationService>();
        services.AddHostedService<HomeScreenSectionsIntegration>();
        services.AddSingleton<IScheduledTask, DailyStudioRotationTask>();
    }
}
public sealed class IntegrationService(ILogger<IntegrationService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        for (int attempt = 0; attempt < 30 && !stoppingToken.IsCancellationRequested; attempt++)
        {
            try
            {
                var type = AssemblyLoadContext.All.SelectMany(c => c.Assemblies)
                    .Select(a => a.GetType("Jellyfin.Plugin.JavaScriptInjector.PluginInterface"))
                    .FirstOrDefault(t => t != null);
                var method = type?.GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .FirstOrDefault(m => m.Name == "RegisterScript" && m.GetParameters().Length == 1 && m.GetParameters()[0].ParameterType.FullName == "Newtonsoft.Json.Linq.JObject");
                if (method != null)
                {
                    using var stream = typeof(Plugin).Assembly.GetManifestResourceStream("StudioCollections.injector.js")!;
                    using var reader = new StreamReader(stream);
                    var payload = JsonSerializer.Serialize(new { id = "studio-collections-loader", name = "Studio Collections", script = await reader.ReadToEndAsync(stoppingToken), enabled = true, module = false, requiresAuthentication = false, pluginId = "73e497d0-5362-4c43-9505-c63f1c1eaa02", pluginName = "Studio Collections", pluginVersion = "1.1.1.0" });
                    var parse = method.GetParameters()[0].ParameterType.GetMethod("Parse", new[] { typeof(string) })!;
                    if (method.Invoke(null, new[] { parse.Invoke(null, new object[] { payload }) }) is true)
                    {
                        logger.LogInformation("Studio Collections: JavaScript registered");
                        return;
                    }
                }
            }
            catch (Exception ex) { logger.LogDebug(ex, "Studio Collections: registration not ready"); }
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
        logger.LogWarning("Studio Collections: JavaScript Injector registration failed");
    }
}
