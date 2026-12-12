using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Common;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Layers;
using Marqdouj.DotNet.Web.JsInterop.Extensions;
using Microsoft.JSInterop;
using System.Runtime.CompilerServices;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules
{
    /// <summary>
    /// Interface for map markers.
    /// </summary>
    public interface IAtlasMarkers
    {
        /// <summary>
        /// Add marker to the map.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        ValueTask Add(Map map, HtmlMarker item);

        /// <summary>
        /// Add markers to the map.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        ValueTask Add(Map map, IEnumerable<HtmlMarker> items);

        /// <summary>
        /// Clear the markers from the map.
        /// </summary>
        /// <param name="map"></param>
        /// <returns></returns>
        ValueTask Clear(Map map);

        /// <summary>
        /// Gets the map object references for markers.
        /// </summary>
        /// <param name="map">The map whose markers are requested.</param>
        /// <param name="ids">The identifiers of the markers to retrieve. If <c>null</c>, retrieves all markers.</param>
        /// <returns></returns>
        ValueTask<List<IMapObjectReference>> GetMarkers(Map map, IEnumerable<string>? ids);

        /// <summary>
        /// Gets the map object references for markers.
        /// </summary>
        /// <param name="map">The map containing the markers.</param>
        /// <param name="ids">The HTML markers to retrieve, or <see langword="null"/> to retrieve all markers.</param>
        /// <returns></returns>
        ValueTask<List<IMapObjectReference>> GetMarkers(Map map, IEnumerable<HtmlMarker>? ids);

        /// <summary>
        /// Remove marker from the map.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        ValueTask Remove(Map map, HtmlMarker item);

        /// <summary>
        /// Remove markers from the map.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        ValueTask Remove(Map map, IEnumerable<HtmlMarker> items);
    }

    internal class AzMarkers : IAtlasMarkers
    {
        private readonly Lazy<Task<IJSObjectReference>>? moduleTask;
        private readonly IJSRuntime? jsRuntime;
        private bool UseGlobal => jsRuntime is not null;

        public AzMarkers(Lazy<Task<IJSObjectReference>> moduleTask)
        {
            this.moduleTask = moduleTask;
        }

        public AzMarkers(IJSRuntime jsRuntime)
        {
            this.jsRuntime = jsRuntime;
        }

        public async ValueTask Add(Map map, HtmlMarker item)
        {
            await Add(map, [item]);
        }

        public async ValueTask Add(Map map, IEnumerable<HtmlMarker> items)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, items?.Cast<object>().ToList());
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, items?.Cast<object>().ToList());
        }

        public async ValueTask Clear(Map map)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference);
        }

        public async ValueTask<List<IMapObjectReference>> GetMarkers(Map map, IEnumerable<HtmlMarker>? ids)
        {
            return await GetMarkers(map, ids?.Select(m => m.Id).ToList());
        }
        
        public async ValueTask<List<IMapObjectReference>> GetMarkers(Map map, IEnumerable<string>? ids)
        {
            var result = UseGlobal ?
                await jsRuntime!.InvokeAsyncTC<List<MapObjectReference>>(GetJsInteropMethod(), map.MapReference, ids?.ToList()) :
                await moduleTask!.InvokeAsyncTC<List<MapObjectReference>>(GetJsInteropMethod(), map.MapReference, ids?.ToList());

            return result?.Cast<IMapObjectReference>()?.ToList() ?? [];
        }

        public async ValueTask Remove(Map map, HtmlMarker item)
        {
            await Remove(map, [item]);
        }

        public async ValueTask Remove(Map map, IEnumerable<HtmlMarker> items)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, items?.Cast<object>().ToList());
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, items?.Cast<object>().ToList());
        }

        private string GetJsInteropMethod([CallerMemberName] string name = "")
            => JsModule.Markers.GetJsModuleMethod(UseGlobal, name);
    }
}
