using StudioCollections;
using Microsoft.Extensions.Logging.Abstractions;
using System.Text.Json;
using Jellyfin.Plugin.HomeScreenSections;

var service = new HomeScreenSectionsIntegration(NullLogger<HomeScreenSectionsIntegration>.Instance);
await service.StartAsync(CancellationToken.None);
await Task.Delay(100);
if (!HomeScreenSectionsIntegration.Registered) throw new Exception("registration not confirmed");
var payload = PluginInterface.Registered?.RootElement ?? throw new Exception("no payload");
if (payload.GetProperty("id").GetString() != HomeScreenSectionsIntegration.SectionId) throw new Exception("wrong section id");
if (payload.GetProperty("limit").GetInt32() != 1) throw new Exception("wrong limit");
if (payload.GetProperty("resultsClass").GetString() != typeof(HomeScreenSectionsResults).FullName) throw new Exception("wrong handler");
if (payload.GetProperty("resultsAssembly").GetString() != typeof(HomeScreenSectionsResults).Assembly.FullName) throw new Exception("wrong assembly");
if (payload.GetProperty("resultsMethod").GetString() != nameof(HomeScreenSectionsResults.GetResults)) throw new Exception("wrong method");
var result = new HomeScreenSectionsResults().GetResults(new(){UserId=Guid.NewGuid()});
if (result.TotalRecordCount != 0 || result.Items.Count != 0) throw new Exception("placeholder not empty");
await service.StopAsync(CancellationToken.None);
Console.WriteLine("PASS: HSS 3.0.4.0-style void reflection registration, stable ID, payload and empty DTO result.");

if (!MediaValidation.IsSupported(".png", new byte[] {137,80,78,71,13,10,26,10})) throw new Exception("PNG rejected");
if (!MediaValidation.IsSupported(".mp4", new byte[] {0,0,0,24,102,116,121,112,105,115,111,109})) throw new Exception("MP4 rejected");
if (MediaValidation.IsSupported(".webp", "not an image"u8)) throw new Exception("Invalid WebP accepted");
Console.WriteLine("PASS: media header validation.");

namespace Newtonsoft.Json.Linq
{
    public sealed class JObject
    {
        public JsonDocument Data { get; }
        private JObject(JsonDocument data) => Data = data;
        public static JObject Parse(string s) => new(JsonDocument.Parse(s));
    }
}
namespace Jellyfin.Plugin.HomeScreenSections
{
    public static class PluginInterface
    {
        public static JsonDocument? Registered { get; private set; }
        public static void RegisterSection(Newtonsoft.Json.Linq.JObject rawPayload) => Registered = rawPayload.Data;
    }
}
