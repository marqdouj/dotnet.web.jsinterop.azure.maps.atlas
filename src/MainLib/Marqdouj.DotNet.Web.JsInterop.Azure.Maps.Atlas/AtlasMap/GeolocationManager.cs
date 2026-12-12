using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Events.Payloads;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Geolocation;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.AtlasMap
{
    /// <summary>
    /// A manager for geolocation functionality.
    /// </summary>
    public sealed class GeolocationManager
    {
        private readonly IAtlasInterop interop;
        private readonly Map instance;

        internal GeolocationManager(IAtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasGeolocation.GetLocation(GeolocationPositionOptions?)"/>
        /// </summary>
        /// <param name="options"></param>
        /// <returns></returns>
        public async ValueTask<GeolocationPayload> GetLocation(GeolocationPositionOptions? options)
        {
            return await interop.Geolocation.GetLocation(options);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasGeolocation.WatchPosition(object, GeolocationPositionOptions?, string?)"/>
        /// </summary>
        /// <param name="dotNetRef"></param>
        /// <param name="options"></param>
        /// <param name="eventName"></param>
        /// <returns></returns>
        public async ValueTask<int?> WatchPosition(object dotNetRef, GeolocationPositionOptions? options = null, string? eventName = null)
        {
            return await interop.Geolocation.WatchPosition(dotNetRef, options, eventName);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasGeolocation.ClearWatch(int)"/>
        /// </summary>
        /// <param name="watchId"></param>
        /// <returns></returns>
        public async ValueTask ClearWatch(int watchId)
        {
            await interop.Geolocation.ClearWatch(watchId);
        }
    }
}
