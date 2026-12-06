using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Configuration;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Controls;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Events;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Events.Payloads;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Events.Types;
using Marqdouj.DotNet.Web.JsInterop.Extensions;
using Marqdouj.DotNet.Web.JsInterop.GeoJson;
using Microsoft.FluentUI.AspNetCore.Components;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sandbox.Components.Pages.Atlas
{
    internal static class AtlasExtensions
    {
        private static readonly JsonSerializerOptions jsonMinOptionsWriteIndented = new()
        {
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
        private static readonly JsonSerializerOptions jsonMinOptions = new()
        {
            WriteIndented = false,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };


        extension<T>(T obj)
        {
            internal string ToJsonMin(bool writeIndented = true)
            {
                var options = writeIndented ? jsonMinOptionsWriteIndented : jsonMinOptions;
                return JsonSerializer.Serialize(obj, options);
            }
        }

        /// <summary>
        /// Checks if exception is <see cref="JS2CSharpException"/> and logs accordingly.
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="ex"></param>
        public static void LogMapError(this ILogger logger, Exception ex)
        {
            if (ex is JS2CSharpException jsEx)
            {
                logger.LogError(jsEx, "JS2CSharpException: {Message}", jsEx.Message);
            }
            else
            {
                logger.LogError(ex, null);
            }
        }

        public static async Task<bool> ErrorEventProcessed(this MapEventArgs e, ILogger logger, INotificationService toastService)
        {
            if (e.IsErrorEvent)
            {
                var error = e.GetPayloadItem<ErrorPayload>(nameof(MapEventType.Error));
                string msg = $"Map Error. Id: {e.MapId}, Message: {error?.BuildMessage()}";
                logger.LogError(msg);
                await toastService.ShowInfo(msg);
                return true;
            }

            return false;
        }

        public static async Task<bool> ErrorEventNotProcessed(this MapEventArgs e, ILogger logger, INotificationService toastService)
        {
            return (await e.ErrorEventProcessed(logger, toastService)) == false;
        }

        public static List<MapControl> GetDefaultControls() =>
            [
                new FullscreenControl(),
                new ZoomControl(),
                new CompassControl(),
                new PitchControl(),
                new ScaleControl(),
                new StyleControl(),
                new TrafficControl(),
                new TrafficLegendControl(),
            ];

        public static MapOptions GetDefaultMapOptions(Position? center = null, double zoomLevel = 10.5)
        {
            // Initialize map options with a specific camera, style,and traffic options.
            return new MapOptions
            {
                Camera = new CameraOptions
                {
                    Center = center ?? new Position(-122.33, 47.6), // (Seattle, WA)
                    Zoom = zoomLevel,
                    Pitch = 0,
                    Bearing = 0,
                },
                Style = new StyleOptions { Style = MapStyle.road },
                Traffic = new TrafficOptions { Flow = TrafficFlow.none }
            };
        }
    }
}
