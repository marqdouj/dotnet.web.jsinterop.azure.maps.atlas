using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Animations;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Data;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Events;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Services;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Sources;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Spatial;
using Microsoft.JSInterop;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas
{
    /// <summary>
    /// JSInterop interaction for the Azure Maps SDK using the global script.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the AtlasGlobalInterop class.
    /// </remarks>
    /// <param name="jsRuntime">The JavaScript runtime used by Azure Maps interop.</param>
    public class AtlasGlobalInterop(IJSRuntime jsRuntime) : IAtlasInterop
    {
        /// <summary>
        /// <inheritdoc cref="IAtlasAnimations"/>
        /// </summary>
        public IAtlasAnimations Animations { get; } = new AzAnimations(jsRuntime);

        /// <summary>
        /// <inheritdoc cref="IAtlasControls"/>
        /// </summary>
        public IAtlasControls Controls { get; } = new AzControls(jsRuntime);

        /// <summary>
        /// <inheritdoc cref="IAtlasData"/>
        /// </summary>
        public IAtlasData Data { get; } = new AzData(jsRuntime);

        /// <summary>
        /// <inheritdoc cref="IAtlasEvents"/>
        /// </summary>
        public IAtlasEvents Events { get; } = new AzEvents(jsRuntime);

        /// <summary>
        /// <inheritdoc cref="IAtlasFactory"/>
        /// </summary>
        public IAtlasFactory Factory { get; } = new AzFactory(jsRuntime);

        /// <summary>
        /// <inheritdoc cref="IAtlasFeatures"/>
        /// </summary>
        public IAtlasFeatures Features { get; } = new AzFeatures(jsRuntime);

        /// <summary>
        /// <inheritdoc cref="IAtlasGeolocation"/>
        /// </summary>
        public IAtlasGeolocation Geolocation { get; } = new AzGeolocation(jsRuntime);

        /// <summary>
        /// <inheritdoc cref="IAtlasImageSprite"/>
        /// </summary>
        public IAtlasImageSprite ImageSprite { get; } = new AzImageSprite(jsRuntime);

        /// <summary>
        /// <inheritdoc cref="IAtlasLayers"/>
        /// </summary>
        public IAtlasLayers Layers { get; } = new AzLayers(jsRuntime);

        /// <summary>
        /// <inheritdoc cref="IAtlasMap"/>
        /// </summary>
        public IAtlasMap Map { get; } = new AzMap(jsRuntime);

        /// <summary>
        /// <inheritdoc cref="IAtlasMath"/>
        /// </summary>
        public IAtlasMath Math { get; } = new AzMath(jsRuntime);

        /// <summary>
        /// <inheritdoc cref="IAtlasMarkers"/>
        /// </summary>
        public IAtlasMarkers Markers { get; } = new AzMarkers(jsRuntime);

        /// <summary>
        /// <inheritdoc cref="IAtlasNavigator"/>
        /// </summary>
        public IAtlasNavigator Navigator { get; } = new AzNavigator(jsRuntime);

        /// <summary>
        /// <inheritdoc cref="IAtlasServices"/>
        /// </summary>
        public IAtlasServices Services { get; } = new AzServices(jsRuntime);

        /// <summary>
        /// <inheritdoc cref="IAtlasSources"/>
        /// </summary>
        public IAtlasSources Sources { get; } = new AzSources(jsRuntime);

        /// <summary>
        /// <inheritdoc cref="IAtlasSpatial"/>
        /// </summary>
        public IAtlasSpatial Spatial { get; } = new AzSpatial(jsRuntime);

        /// <summary>
        /// <inheritdoc cref="IAtlasPopups"/>
        /// </summary>
        public IAtlasPopups Popups { get; } = new AzPopups(jsRuntime);

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask DisposeAsync()
        {
            await Task.CompletedTask;
            GC.SuppressFinalize(this);
        }
    }
}