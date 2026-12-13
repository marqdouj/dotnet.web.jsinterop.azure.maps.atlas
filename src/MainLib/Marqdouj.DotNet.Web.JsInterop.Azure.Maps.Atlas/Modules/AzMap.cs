using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Configuration;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Sources;
using Marqdouj.DotNet.Web.JsInterop.Extensions;
using Marqdouj.DotNet.Web.JsInterop.GeoJson;
using Microsoft.JSInterop;
using System.Runtime.CompilerServices;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules
{
    /// <summary>
    /// Interface for map interactions.
    /// </summary>
    public interface IAtlasMap
    {
        #region Camera

        /// <summary>
        /// Returns the map camera's current properties.
        /// </summary>
        /// <param name="map"></param>
        /// <returns></returns>
        ValueTask<MapCamera> GetCamera(Map map);

        /// <summary>
        /// Set the camera of the map control with an animated transition. 
        /// Any options not specified will default to their current values.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="camera"></param>
        /// <param name="cameraBounds"></param>
        /// <param name="animation"></param>
        /// <returns></returns>
        ValueTask SetCamera(Map map, CameraOptions? camera, CameraBoundsOptions? cameraBounds = null, AnimationOptions? animation = null);

        /// <summary>
        /// Centers the map at the requested <see cref="Position"/> and zoom level.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="position"></param>
        /// <param name="zoomLevel"></param>
        /// <returns></returns>
        ValueTask ZoomTo(Map map, Position position, double zoomLevel);

        #endregion

        #region Elevation

        /// <summary>
        /// Loads a 3D terrain mesh, based on a "raster-dem" source.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="source"><see cref="ElevationTileSource"/> Id or it's <see cref="IJSObjectReference"/>.</param>
        /// <param name="exaggeration">The elevation exaggeration factor</param>
        /// <returns></returns>
        ValueTask EnableElevation(Map map, object source, double? exaggeration = null);

        /// <summary>
        /// Disables the 3D terrain mesh.
        /// </summary>
        /// <param name="map"></param>
        /// <returns></returns>
        ValueTask DisableElevation(Map map);

        #endregion

        #region Language

        /// <summary>
        /// Gets the default language used by the map and service modules.
        /// </summary>
        /// <returns></returns>
        ValueTask<string> GetLanguage();

        /// <summary>
        /// Sets the default language used by the map and service modules.
        /// </summary>
        /// <param name="language"></param>
        /// <returns></returns>
        ValueTask SetLanguage(string language);

        #endregion

        #region Service

        /// <summary>
        /// Get the map service options.
        /// </summary>
        /// <param name="map"></param>
        /// <returns></returns>
        ValueTask<ServiceOptions> GetServiceOptions(Map map);

        /// <summary>
        /// Set the map service options.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="options"></param>
        /// <param name="setAction"><see cref="SetOptionsAction"/>. Default is <see cref="SetOptionsAction.Update"/> </param>
        /// <returns></returns>
        ValueTask SetServiceOptions(Map map, ServiceOptions options, SetOptionsAction setAction = SetOptionsAction.Update);

        #endregion

        #region Style

        /// <summary>
        /// Get the map style options.
        /// </summary>
        /// <param name="map"></param>
        /// <returns></returns>
        ValueTask<StyleOptions> GetStyle(Map map);

        /// <summary>
        /// Set the map style options.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="options"></param>
        /// <param name="setAction"><see cref="SetOptionsAction"/>. Default is <see cref="SetOptionsAction.Update"/> </param>
        /// <returns></returns>
        ValueTask SetStyle(Map map, StyleOptions options, SetOptionsAction setAction = SetOptionsAction.Update);

        #endregion

        #region Traffic

        /// <summary>
        /// Get the map traffic options.
        /// </summary>
        /// <param name="map"></param>
        /// <returns></returns>
        ValueTask<TrafficOptions> GetTraffic(Map map);

        /// <summary>
        /// Set the traffic options for the map.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="options"></param>
        /// <param name="setAction"><see cref="SetOptionsAction"/>. Default is <see cref="SetOptionsAction.Update"/></param>
        /// <returns></returns>
        ValueTask SetTraffic(Map map, TrafficOptions options, SetOptionsAction setAction = SetOptionsAction.Update);

        #endregion

        #region UserInteraction

        /// <summary>
        /// Gets the map user interaction options.
        /// </summary>
        /// <param name="map"></param>
        /// <returns></returns>
        ValueTask<UserInteractionOptions> GetUserInteraction(Map map);

        /// <summary>
        /// Sets the map user interaction options.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="options"></param>
        /// <param name="setAction"><see cref="SetOptionsAction"/>. Default is <see cref="SetOptionsAction.Update"/></param>
        /// <returns></returns>
        ValueTask SetUserInteraction(Map map, UserInteractionOptions options, SetOptionsAction setAction = SetOptionsAction.Update);

        #endregion

        #region View

        /// <summary>
        /// Gets which set of geopolitically disputed borders and labels are displayed on the map.
        /// </summary>
        /// <returns></returns>
        ValueTask<string> GetView();

        /// <summary>
        /// Specifies which set of geopolitically disputed borders and labels are displayed on the map.
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        ValueTask SetView(string view);

        #endregion

        /// <summary>
        /// Indicates if the map has been disposed.
        /// </summary>
        /// <param name="map"></param>
        /// <returns>Returns true if the map has been disposed.</returns>
        ValueTask<bool> IsDisposed(Map map);

        /// <summary>
        /// Indicates if all tiles in the current viewport for all sources have loaded or not.
        /// </summary>
        /// <param name="map"></param>
        /// <returns></returns>
        ValueTask<bool> AreTilesLoaded(Map map);

        /// <summary>
        /// Removes all sources, layers, markers, and popups from the map.
        /// User added images are preserved.
        /// </summary>
        /// <param name="map"></param>
        /// <returns></returns>
        ValueTask Clear(Map map);

        /// <summary>
        /// Gets the current API version number based on build number.
        /// </summary>
        /// <returns></returns>
        ValueTask<string> GetVersion();

        /// <summary>
        /// Converts a list of Pixel objects to a list of geographic Positions objects on the map.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="pixels"></param>
        /// <returns></returns>
        ValueTask<List<Position>> PixelsToPositions(Map map, IEnumerable<Pixel> pixels);

        /// <summary>
        /// Converts a list of Positions to a list of Pixels relative to the map container.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="positions"></param>
        /// <returns></returns>
        ValueTask<List<Pixel>> PositionsToPixels(Map map, IEnumerable<Position> positions);

        /// <summary>
        /// Stops any animated transition that is currently underway.
        /// </summary>
        /// <param name="map"></param>
        /// <returns></returns>
        ValueTask Stop(Map map);

        /// <summary>
        /// Trigger the rendering of a single frame.
        /// Use this method with WebGL layers to repaint the map when the layer's
        /// properties or properties associated with the layer's source change.
        /// Calling this multiple times before the next frame is rendered will still
        /// result in only a single frame being rendered.
        /// </summary>
        /// <param name="map"></param>
        /// <returns></returns>
        ValueTask TriggerRepaint(Map map);
    }

    internal class AzMap : IAtlasMap
    {
        private readonly Lazy<Task<IJSObjectReference>>? moduleTask;
        private readonly IJSRuntime? jsRuntime;
        private bool UseGlobal => jsRuntime is not null;

        public AzMap(Lazy<Task<IJSObjectReference>> moduleTask)
        {
            this.moduleTask = moduleTask;
        }

        public AzMap(IJSRuntime jsRuntime)
        {
            this.jsRuntime = jsRuntime;
        }

        #region Camera

        public async ValueTask<MapCamera> GetCamera(Map map)
        {
            return UseGlobal ?
                await jsRuntime!.InvokeAsyncTC<MapCamera>(GetJsInteropMethod(), map.MapReference) :
                await moduleTask!.InvokeAsyncTC<MapCamera>(GetJsInteropMethod(), map.MapReference);
        }

        public async ValueTask SetCamera(Map map, CameraOptions? camera, CameraBoundsOptions? cameraBounds = null, AnimationOptions? animation = null)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, camera, cameraBounds, animation);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, camera, cameraBounds, animation);
        }

        public async ValueTask ZoomTo(Map map, Position position, double zoomLevel)
        {
            await SetCamera(map!, new CameraOptions { Center = position, Zoom = zoomLevel });
        }

        #endregion

        #region Elevation

        public async ValueTask EnableElevation(Map map, object source, double? exaggeration = null)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, source, exaggeration);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, source, exaggeration);
        }

        public async ValueTask DisableElevation(Map map)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference);
        }

        #endregion

        #region Language

        public async ValueTask<string> GetLanguage()
        {
            return UseGlobal ?
                await jsRuntime!.InvokeAsyncTC<string>(GetJsInteropMethod()) :
                await moduleTask!.InvokeAsyncTC<string>(GetJsInteropMethod());
        }

        public async ValueTask SetLanguage(string language)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), language);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), language);
        }

        #endregion

        #region Service

        public async ValueTask<ServiceOptions> GetServiceOptions(Map map)
        {
            return UseGlobal ?
                await jsRuntime!.InvokeAsyncTC<ServiceOptions>(GetJsInteropMethod(), map.MapReference) :
                await moduleTask!.InvokeAsyncTC<ServiceOptions>(GetJsInteropMethod(), map.MapReference);
        }

        public async ValueTask SetServiceOptions(Map map, ServiceOptions options, SetOptionsAction setAction = SetOptionsAction.Update)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, options, setAction);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, options, setAction);
        }

        #endregion

        #region Style

        public async ValueTask<StyleOptions> GetStyle(Map map)
        {
            return UseGlobal ?
                await jsRuntime!.InvokeAsyncTC<StyleOptions>(GetJsInteropMethod(), map.MapReference) :
                await moduleTask!.InvokeAsyncTC<StyleOptions>(GetJsInteropMethod(), map.MapReference);
        }

        public async ValueTask SetStyle(Map map, StyleOptions options, SetOptionsAction setAction = SetOptionsAction.Update)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, options, setAction);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, options, setAction);
        }

        #endregion

        #region Traffic

        public async ValueTask<TrafficOptions> GetTraffic(Map map)
        {
            return UseGlobal ?
                await jsRuntime!.InvokeAsyncTC<TrafficOptions>(GetJsInteropMethod(), map.MapReference) :
                await moduleTask!.InvokeAsyncTC<TrafficOptions>(GetJsInteropMethod(), map.MapReference);
        }

        public async ValueTask SetTraffic(Map map, TrafficOptions options, SetOptionsAction setAction = SetOptionsAction.Update)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, options, setAction);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, options, setAction);
        }

        #endregion

        #region UserInteraction

        public async ValueTask<UserInteractionOptions> GetUserInteraction(Map map)
        {
            return UseGlobal ?
                await jsRuntime!.InvokeAsyncTC<UserInteractionOptions>(GetJsInteropMethod(), map.MapReference) :
                await moduleTask!.InvokeAsyncTC<UserInteractionOptions>(GetJsInteropMethod(), map.MapReference);
        }

        public async ValueTask SetUserInteraction(Map map, UserInteractionOptions options, SetOptionsAction setAction = SetOptionsAction.Update)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, options, setAction);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, options, setAction);
        }

        #endregion

        #region View

        public async ValueTask<string> GetView()
        {
            return UseGlobal ?
                await jsRuntime!.InvokeAsyncTC<string>(GetJsInteropMethod()) :
                await moduleTask!.InvokeAsyncTC<string>(GetJsInteropMethod());
        }

        public async ValueTask SetView(string view)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), view);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), view);
        }

        #endregion

        public async ValueTask<bool> IsDisposed(Map map)
        {
            return UseGlobal ?
                await jsRuntime!.InvokeAsyncTC<bool>(GetJsInteropMethod(), map.MapReference) :
                await moduleTask!.InvokeAsyncTC<bool>(GetJsInteropMethod(), map.MapReference);
        }

        public async ValueTask<bool> AreTilesLoaded(Map map)
        {
            return UseGlobal ?
                await jsRuntime!.InvokeAsyncTC<bool>(GetJsInteropMethod(), map.MapReference) :
                await moduleTask!.InvokeAsyncTC<bool>(GetJsInteropMethod(), map.MapReference);
        }

        public async ValueTask Clear(Map map)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference);
        }

        public async ValueTask<string> GetVersion()
        {
            return UseGlobal ?
                await jsRuntime!.InvokeAsyncTC<string>(GetJsInteropMethod()) :
                await moduleTask!.InvokeAsyncTC<string>(GetJsInteropMethod());
        }

        public async ValueTask<List<Position>> PixelsToPositions(Map map, IEnumerable<Pixel> pixels)
        {
            return UseGlobal ?
                await jsRuntime!.InvokeAsyncTC<List<Position>>(GetJsInteropMethod(), map.MapReference, pixels) :
                await moduleTask!.InvokeAsyncTC<List<Position>>(GetJsInteropMethod(), map.MapReference, pixels);
        }

        public async ValueTask<List<Pixel>> PositionsToPixels(Map map, IEnumerable<Position> positions)
        {
            return UseGlobal ?
                await jsRuntime!.InvokeAsyncTC<List<Pixel>>(GetJsInteropMethod(), map.MapReference, positions) :
                await moduleTask!.InvokeAsyncTC<List<Pixel>>(GetJsInteropMethod(), map.MapReference, positions);
        }

        public async ValueTask Stop(Map map)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference);
        }

        public async ValueTask TriggerRepaint(Map map)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference);
        }

        private string GetJsInteropMethod([CallerMemberName] string name = "")
            => JsModule.Map.GetJsModuleMethod(UseGlobal, name);
    }
}
