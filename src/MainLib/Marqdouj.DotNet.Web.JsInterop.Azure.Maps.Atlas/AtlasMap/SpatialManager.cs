using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Configuration;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Sources;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Spatial;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Spatial.Read;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Spatial;
using Microsoft.JSInterop;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.AtlasMap
{
    /// <summary>
    /// A manager for the map's spatial interactions.
    /// </summary>
    public sealed class SpatialManager
    {
        private readonly IAtlasInterop interop;
        private readonly Map instance;

        internal SpatialManager(IAtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
            IO = new SpatialIOManager(interop, instance);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasSpatialIO"/>
        /// </summary>
        public SpatialIOManager IO { get; }
    }

    /// <summary>
    /// A manager for the map's spatial io interactions.
    /// </summary>
    public sealed class SpatialIOManager
    {
        private readonly IAtlasInterop interop;
        private readonly Map instance;

        internal SpatialIOManager(IAtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
        }

        /// <summary>
        /// Loads a GPS trace route for animation.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dotNetRef"></param>
        /// <param name="routeParams"></param>
        /// <returns><see cref="GPSTraceRouteResult"/></returns>
        public async ValueTask<GPSTraceRouteResult> LoadGPSTraceRoute<T>(DotNetObjectReference<T> dotNetRef, GPSTraceRouteParameters routeParams) where T : class
        {
            return await interop.Spatial.IO.LoadGPSTraceRoute(dotNetRef, instance, routeParams);
        }

        /// <summary>
        /// Reads a spatial data string or a URL to a file or zipped file and parses the spatial data into GeoJSON objects.
        /// Supported spatial data formats: KML, KMZ, GPX, GeoRSS, GML, spatial delimited files (CSV), GeoJSON.
        /// </summary>
        /// <param name="dataSource">MapSource.Id or an <see cref="IJSObjectReference"/> to a <see cref="DataSource"/></param>
        /// <param name="spatialData">The spatial data string or URL to a file to read.</param>
        /// <param name="options"></param>
        /// <param name="dsReadAction"><see cref="DataSourceReadAction"/></param>
        /// <param name="zoomToBBox">If true, zooms the map to the bounding box of the loaded data (if it exists).</param>
        /// <param name="padding">The padding to use for zoomToBBox. Can be a number or a <see cref="Padding"/>.</param>
        /// <returns></returns>
        public async ValueTask Read(object dataSource, string spatialData, SpatialDataReadOptions? options = null, DataSourceReadAction dsReadAction = DataSourceReadAction.add, bool zoomToBBox = true, object? padding = null)
        {
            await interop.Spatial.IO.Read(instance, dataSource, spatialData, options, dsReadAction, zoomToBBox, padding);
        }
    }
}
