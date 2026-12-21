using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.AtlasMap;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Configuration;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Services;
using Marqdouj.DotNet.Web.JsInterop.GeoJson;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas
{
    /// <summary>
    /// Provides interoperability operations for an Azure Maps <see cref="Map"/> instance.
    /// Tries to mimic the Azure Maps JavaScript SDK as much as possible, 
    /// but some methods may not be available or may have different signatures to bridge between the .NET JSInterop and JavaScript environments.
    /// </summary>
    /// <param name="interop">The Azure Maps JavaScript interop service.</param>
    /// <param name="instance">The map instance to manage.</param>
    public sealed class MapInterop(IAtlasInterop interop, Map instance) : IAsyncDisposable
    {
        /// <summary>
        /// <see cref="AtlasInterop"/>
        /// </summary>
        public IAtlasInterop Interop { get; } = interop;

        /// <summary>
        /// <see cref="Map"/>
        /// </summary>
        public Map Instance { get; } = instance;

        /// <summary>
        /// Disposes the <see cref="Instance"/>. <see cref="Map.DisposeAsync"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask DisposeAsync() => await Instance.DisposeAsync();

        #region Managers

        /// <summary>
        /// <see cref="AnimationManager"/>
        /// </summary>
        public AnimationManager Animations { get; } = new(interop, instance);

        /// <summary>
        /// <see cref="AtlasGlobal"/>
        /// </summary>
        public AtlasGlobal Atlas { get; } = new(interop, instance);

        /// <summary>
        /// <see cref="ControlManager"/>
        /// </summary>
        public ControlManager Controls { get; } = new(interop, instance);

        /// <summary>
        /// <see cref="EventManager"/>
        /// </summary>
        public EventManager Events { get; } = new(interop, instance);

        /// <summary>
        /// <see cref="ImageSpriteManager"/>
        /// </summary>
        public ImageSpriteManager ImageSprite { get; } = new(interop, instance);

        /// <summary>
        /// <see cref="LayerManager"/>
        /// </summary>
        public LayerManager Layers { get; } = new(interop, instance);

        /// <summary>
        /// <see cref="HtmlMarkerManager"/>
        /// </summary>
        public HtmlMarkerManager Markers { get; } = new(interop, instance);

        /// <summary>
        /// <see cref="ServiceManager"/>
        /// </summary>
        public ServiceManager Services { get; } = new(interop, instance);

        /// <summary>
        /// <see cref="SourceManager"/>
        /// </summary>
        public SourceManager Sources { get; } = new(interop, instance);

        /// <summary>
        /// <see cref="SpatialManager"/>
        /// </summary>
        public SpatialManager Spatial { get; } = new(interop, instance);

        /// <summary>
        /// <see cref="PopupManager"/>
        /// </summary>
        public PopupManager Popups { get; } = new(interop, instance);

        #endregion

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.IsDisposed(Map)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask<bool> IsDisposed()
        {
            return await Interop.Map.IsDisposed(Instance);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.AreTilesLoaded(Map)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask<bool> AreTilesLoaded()
        {
            return await Interop.Map.AreTilesLoaded(Instance);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.Clear(Map)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask Clear()
        {
            await Interop.Map.Clear(Instance);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.PixelsToPositions(Map, IEnumerable{Pixel})"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask<List<Position>> PixelsToPositions(IEnumerable<Pixel> pixels)
        {
            return await Interop.Map.PixelsToPositions(Instance, pixels);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.PositionsToPixels(Map, IEnumerable{Position})"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask<List<Pixel>> PositionsToPixels(IEnumerable<Position> positions)
        {
            return await Interop.Map.PositionsToPixels(Instance, positions);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.Stop(Map)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask Stop()
        {
            await Interop.Map.Stop(Instance);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.TriggerRepaint(Map)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask TriggerRepaint()
        {
            await Interop.Map.TriggerRepaint(Instance);
        }

        #region Camera

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.GetCamera(Map)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask<MapCamera> GetCamera()
        {
            return await Interop.Map.GetCamera(Instance);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.SetCamera(Map, CameraOptions?, CameraBoundsOptions?, AnimationOptions?)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask SetCamera(CameraOptions? camera, CameraBoundsOptions? cameraBounds = null, AnimationOptions? animation = null)
        {
            await Interop.Map.SetCamera(Instance, camera, cameraBounds, animation);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.ZoomTo(Map, Position, double)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask ZoomTo(Position position, double zoomLevel)
        {
            await Interop.Map.ZoomTo(Instance, position, zoomLevel);
        }

        #endregion

        #region Elevation

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.EnableElevation(Map, object, double?)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask EnableElevation(object source, double? exaggeration = null)
        {
            await Interop.Map.EnableElevation(Instance, source, exaggeration);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.DisableElevation(Map)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask DisableElevation()
        {
            await Interop.Map.DisableElevation(Instance);
        }

        #endregion

        #region Service

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.GetServiceOptions(Map)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask<ServiceOptions> GetServiceOptions()
        {
            return await Interop.Map.GetServiceOptions(Instance);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.SetServiceOptions(Map, ServiceOptions, SetOptionsAction)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask SetServiceOptions(ServiceOptions options, SetOptionsAction setAction = SetOptionsAction.Update)
        {
            await Interop.Map.SetServiceOptions(Instance, options, setAction);
        }

        #endregion

        #region Style

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.GetStyle(Map)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask<StyleOptions> GetStyle()
        {
            return await Interop.Map.GetStyle(Instance);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.SetStyle(Map, StyleOptions, SetOptionsAction)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask SetStyle(StyleOptions options, SetOptionsAction setAction = SetOptionsAction.Update)
        {
            await Interop.Map.SetStyle(Instance, options, setAction);
        }

        #endregion

        #region Traffic

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.GetTraffic(Map)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask<TrafficOptions> GetTraffic()
        {
            return await Interop.Map.GetTraffic(Instance);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.SetTraffic(Map, TrafficOptions, SetOptionsAction)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask SetTraffic(TrafficOptions options, SetOptionsAction setAction = SetOptionsAction.Update)
        {
            await Interop.Map.SetTraffic(Instance, options, setAction);
        }

        #endregion

        #region UserInteraction

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.GetUserInteraction(Map)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask<UserInteractionOptions> GetUserInteraction()
        {
            return await Interop.Map.GetUserInteraction(Instance);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMap.SetUserInteraction(Map, UserInteractionOptions, SetOptionsAction)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask SetUserInteraction(UserInteractionOptions options, SetOptionsAction setAction = SetOptionsAction.Update)
        {
            await Interop.Map.SetUserInteraction(Instance, options, setAction);
        }

        #endregion

    }
}
