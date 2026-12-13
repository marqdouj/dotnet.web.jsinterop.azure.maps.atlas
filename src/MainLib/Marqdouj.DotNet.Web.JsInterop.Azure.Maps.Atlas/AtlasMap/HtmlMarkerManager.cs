using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Common;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Layers;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.AtlasMap
{
    /// <summary>
    /// A manager for the map's markers.
    /// </summary>
    public sealed class HtmlMarkerManager
    {
        private readonly IAtlasInterop interop;
        private readonly Map instance;

        internal HtmlMarkerManager(IAtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMarkers.Add(Map, HtmlMarker)"/>
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public async ValueTask Add(IEnumerable<HtmlMarker> items)
        {
            await interop.Markers.Add(instance, items);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMarkers.Clear(Map)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask Clear()
        {
            await interop.Markers.Clear(instance);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMarkers.GetMarkers(Map, IEnumerable{HtmlMarker})"/>
        /// </summary>
        /// <param name="map"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async ValueTask<List<IMapObjectReference>> GetMarkers(Map map, IEnumerable<HtmlMarker>? ids)
        {
            return await GetMarkers(map, ids?.Select(m => m.Id).ToList());
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMarkers.GetMarkers(Map, IEnumerable{string})"/>
        /// </summary>
        /// <param name="map"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async ValueTask<List<IMapObjectReference>> GetMarkers(Map map, IEnumerable<string>? ids)
        {
            return await interop.Markers.GetMarkers(map, ids);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMarkers.Remove(Map, HtmlMarker)"/>
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public async ValueTask Remove(HtmlMarker item)
        {
            await Remove([item]);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMarkers.Remove(Map, HtmlMarker)"/>
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public async ValueTask Remove(IEnumerable<HtmlMarker> items)
        {
            await interop.Markers.Remove(instance, items);
        }
    }
}