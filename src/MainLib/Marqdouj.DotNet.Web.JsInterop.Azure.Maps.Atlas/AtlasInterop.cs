using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Animations;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Data;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Events;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Services;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Sources;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Spatial;
using Marqdouj.DotNet.Web.JsInterop.Extensions;
using Microsoft.JSInterop;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas
{
    /// <summary>
    /// <inheritdoc cref="AtlasInterop"/>
    /// </summary>
    public interface IAtlasInterop : IAsyncDisposable
    {
        /// <summary>
        /// <inheritdoc cref="IAtlasAnimations"/>
        /// </summary>
        IAtlasAnimations Animations { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasControls"/>
        /// </summary>
        IAtlasControls Controls { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasData"/>
        /// </summary>
        IAtlasData Data { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasEvents"/>
        /// </summary>
        IAtlasEvents Events { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasFactory"/>
        /// </summary>
        IAtlasFactory Factory { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasFeatures"/>
        /// </summary>
        IAtlasFeatures Features { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasGeolocation"/>
        /// </summary>
        IAtlasGeolocation Geolocation { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasImageSprite"/>
        /// </summary>
        IAtlasImageSprite ImageSprite { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasLayers"/>
        /// </summary>
        IAtlasLayers Layers { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap"/>
        /// </summary>
        IAtlasMap Map { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasMarkers"/>
        /// </summary>
        IAtlasMarkers Markers { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasMath"/>
        /// </summary>
        IAtlasMath Math { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasNavigator"/>
        /// </summary>
        IAtlasNavigator Navigator { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasServices"/>
        /// </summary>
        IAtlasServices Services { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasSources"/>
        /// </summary>
        IAtlasSources Sources { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasSpatial"/>
        /// </summary>
        IAtlasSpatial Spatial { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasPopups"/>
        /// </summary>
        IAtlasPopups Popups { get; }
    }

    /// <summary>
    /// JSInterop interaction module for the Azure Maps SDK.
    /// </summary>
    public sealed class AtlasInterop : IAtlasInterop
    {
        private readonly Lazy<Task<IJSObjectReference>> moduleTask;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsRuntime"></param>
        public AtlasInterop(IJSRuntime jsRuntime)
        {
            moduleTask = jsRuntime.CreateModuleTask("./_content/Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas/atlas.js");

            Animations = new AzAnimations(moduleTask);
            Controls = new AzControls(moduleTask);
            Data = new AzData(moduleTask);
            Events = new AzEvents(moduleTask);
            Factory = new AzFactory(moduleTask);
            Features = new AzFeatures(moduleTask);
            Geolocation = new AzGeolocation(moduleTask);
            ImageSprite = new AzImageSprite(moduleTask);
            Layers = new AzLayers(moduleTask);
            Map = new AzMap(moduleTask);
            Markers = new AzMarkers(moduleTask);
            Math = new AzMath(moduleTask);
            Navigator = new AzNavigator(moduleTask);
            Services = new AzServices(moduleTask);
            Sources = new AzSources(moduleTask);
            Spatial = new AzSpatial(moduleTask);
            Popups = new AzPopups(moduleTask);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasAnimations"/>
        /// </summary>
        public IAtlasAnimations Animations { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasControls"/>
        /// </summary>
        public IAtlasControls Controls { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasData"/>
        /// </summary>
        public IAtlasData Data { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasEvents"/>
        /// </summary>
        public IAtlasEvents Events { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasFactory"/>
        /// </summary>
        public IAtlasFactory Factory { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasFeatures"/>
        /// </summary>
        public IAtlasFeatures Features { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasGeolocation"/>
        /// </summary>
        public IAtlasGeolocation Geolocation { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasImageSprite"/>
        /// </summary>
        public IAtlasImageSprite ImageSprite { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasLayers"/>
        /// </summary>
        public IAtlasLayers Layers { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap"/>
        /// </summary>
        public IAtlasMap Map { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasMath"/>
        /// </summary>
        public IAtlasMath Math { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasMarkers"/>
        /// </summary>
        public IAtlasMarkers Markers { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasNavigator"/>
        /// </summary>
        public IAtlasNavigator Navigator { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasServices"/>
        /// </summary>
        public IAtlasServices Services { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasSources"/>
        /// </summary>
        public IAtlasSources Sources { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasSpatial"/>
        /// </summary>
        public IAtlasSpatial Spatial { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasPopups"/>
        /// </summary>
        public IAtlasPopups Popups { get; }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask DisposeAsync() => await moduleTask.DisposeAsync();
    }
}