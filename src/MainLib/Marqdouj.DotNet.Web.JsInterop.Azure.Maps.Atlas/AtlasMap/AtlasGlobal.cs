using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Sources;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules;
using Microsoft.JSInterop;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.AtlasMap
{
    /// <summary>
    /// A manager for the global map interactions.
    /// </summary>
    public sealed class AtlasGlobal
    {
        private readonly IAtlasInterop interop;
        private readonly Map instance;

        internal AtlasGlobal(IAtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
            Geolocation = new GeolocationManager(interop, instance);
        }

        #region Managers

        /// <summary>
        /// <inheritdoc cref="GeolocationManager"/>
        /// </summary>
        public GeolocationManager Geolocation { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasMath"/>
        /// </summary>
        public IAtlasMath Math => interop.Math;

        #endregion

        #region Elevation

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.EnableElevation(Map, object, double?)"/>
        /// </summary>
        /// <param name="source"><see cref="ElevationTileSource"/> Id or it's <see cref="IJSObjectReference"/>.</param>
        /// <param name="exaggeration">The elevation exaggeration factor</param>
        /// <returns></returns>
        public async ValueTask EnableElevation(object source, double? exaggeration = null)
        {
            await interop.Map.EnableElevation(instance, source, exaggeration);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.DisableElevation(Map)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask DisableElevation()
        {
            await interop.Map.DisableElevation(instance);
        }

        #endregion

        #region Language

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.GetLanguage()"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask<string> GetLanguage()
        {
            return await interop.Map.GetLanguage();
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.SetLanguage(string)"/>
        /// </summary>
        /// <param name="language"></param>
        /// <returns></returns>
        public async ValueTask SetLanguage(string language)
        {
            await interop.Map.SetLanguage(language);
        }

        #endregion

        #region View

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.GetView()"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask<string> GetView()
        {
            return await interop.Map.GetView();
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.SetView(string)"/>
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        public async ValueTask SetView(string view)
        {
            await interop.Map.SetView(view);
        }

        #endregion

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.GetVersion()"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask<string> GetVersion()
        {
            return await interop.Map.GetVersion();
        }
    }
}
