using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Common;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Configuration;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Sources;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Sources;
using Marqdouj.DotNet.Web.JsInterop.GeoJson;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.AtlasMap
{
    /// <summary>
    /// A manager for the map's data sources.
    /// </summary>
    public sealed class DataSourceManager
    {
        private readonly AtlasInterop interop;
        private readonly Map instance;

        internal DataSourceManager(AtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
        }

        /// <summary>
        /// Adds features to a data source.
        /// </summary>
        /// <param name="source">The data source that receives the features.</param>
        /// <param name="features">The features to add.</param>
        /// <param name="replace">Whether to replace the existing features.</param>
        /// <returns></returns>
        public async ValueTask Add(DataSource source, IEnumerable<object> features, bool replace = false)
        {
            await interop.Features.Add(instance, source, features, replace, false);
        }

        /// <summary>
        /// Sets the properties associated with a feature in a data source.
        /// </summary>
        /// <param name="source">The data source containing the feature.</param>
        /// <param name="shapeId">The identifier of the feature whose properties are set.</param>
        /// <param name="properties">The properties to assign to the feature.</param>
        /// <returns></returns>
        public async ValueTask SetProperties(DataSource source, string shapeId, GeoJsonProperties properties)
        {
            await interop.Features.SetProperties(instance, source, shapeId, properties);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.Clear(Map, IEnumerable{MapSource})"/>
        /// </summary>
        /// <param name="sources"></param>
        /// <returns></returns>
        public async ValueTask Clear(IEnumerable<DataSource> sources)
        {
            await interop.Sources.DataSource.Clear(instance, sources);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.Clear(Map, IEnumerable{string})"/>
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async ValueTask Clear(IEnumerable<string> ids)
        {
            await interop.Sources.DataSource.Clear(instance, ids);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.Clear(Map, string)"/>
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async ValueTask Clear(string id)
        {
            await interop.Sources.DataSource.Clear(instance, [id]);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.Clear(Map, string)"/>
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public async ValueTask Clear(DataSource source)
        {
            await interop.Sources.DataSource.Clear(instance, source.Id);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.GetOptions(Map, DataSource)"/>
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public async ValueTask<DataSourceOptions?> GetOptions(DataSource source)
        {
            return await interop.Sources.DataSource.GetOptions(instance, source);
        }
        
        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.GetShapesById(Map, DataSource, IEnumerable{string})"/>
        /// </summary>
        /// <param name="source"></param>
        /// <param name="shapeIds"></param>
        /// <returns></returns>
        public async ValueTask<List<ShapeInfo>?> GetShapeInfo(DataSource source, IEnumerable<string>? shapeIds = null)
        {
            return await interop.Sources.DataSource.GetShapeInfo(instance, source, shapeIds);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.GetShapes(Map, object)"/>
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public async ValueTask<IMapObjectReference> GetShapes(DataSource source)
        {
            return await interop.Sources.DataSource.GetShapes(instance, source);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.GetShapesById(Map, DataSource, IEnumerable{string})"/>
        /// </summary>
        /// <param name="source"></param>
        /// <param name="shapeIds"></param>
        /// <returns></returns>
        public async ValueTask<List<IMapObjectReference>> GetShapes(DataSource source, IEnumerable<string> shapeIds)
        {
            return await interop.Sources.DataSource.GetShapesById(instance, source, shapeIds);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.ImportDataFromUrl(Map, IMapObjectReference, string, bool, object?)"/>
        /// </summary>
        /// <param name="source"></param>
        /// <param name="url"></param>
        /// <param name="zoomToBBox"></param>
        /// <param name="padding"></param>
        /// <returns></returns>
        public async ValueTask<string> ImportDataFromUrl(IMapObjectReference source, string url, bool zoomToBBox = false, object? padding = null)
        {
            return await interop.Sources.DataSource.ImportDataFromUrl(instance, source, url, zoomToBBox, padding);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.ImportDataFromUrl(Map, string, string, bool, object?)"/>
        /// </summary>
        /// <param name="source"></param>
        /// <param name="url"></param>
        /// <param name="zoomToBBox"></param>
        /// <param name="padding"></param>
        /// <returns></returns>
        public async ValueTask<string> ImportDataFromUrl(string source, string url, bool zoomToBBox = false, object? padding = null)
        {
            return await interop.Sources.DataSource.ImportDataFromUrl(instance, source, url, zoomToBBox, padding);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.SetOptions(Map, DataSource, DataSourceOptions, SetOptionsAction)"/>
        /// </summary>
        /// <param name="source"></param>
        /// <param name="options"></param>
        /// <param name="action"></param>
        /// <returns></returns>
        public async ValueTask SetOptions(DataSource source, DataSourceOptions options, SetOptionsAction action = SetOptionsAction.Update)
        {
            await interop.Sources.DataSource.SetOptions(instance, source, options, action);
        }
        
        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.SetOptions(Map, string, DataSourceOptions, SetOptionsAction)"/>
        /// </summary>
        /// <param name="id"></param>
        /// <param name="options"></param>
        /// <param name="action"></param>
        /// <returns></returns>
        public async ValueTask SetOptions(string id, DataSourceOptions options, SetOptionsAction action = SetOptionsAction.Update)
        {
            await interop.Sources.DataSource.SetOptions(instance, id, options, action);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.ToJson(Map, DataSource, string)"/>
        /// </summary>
        /// <param name="source"></param>
        /// <param name="filename"></param>
        /// <returns></returns>
        public async ValueTask ToJson(DataSource source, string filename)
        {
            await interop.Sources.DataSource.ToJson(instance, source, filename);
        }
        
        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.ToJson(Map, string, string)"/>
        /// </summary>
        /// <param name="id"></param>
        /// <param name="filename"></param>
        /// <returns></returns>
        public async ValueTask ToJson(string id, string filename)
        {
            await interop.Sources.DataSource.ToJson(instance, id, filename);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.ToJsonString(Map, DataSource)"/>
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public async ValueTask<string?> ToJsonString(DataSource source)
        {
            return await interop.Sources.DataSource.ToJsonString(instance, source);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.ToJsonString(Map, string)"/>
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async ValueTask<string?> ToJsonString(string id)
        {
            return await interop.Sources.DataSource.ToJsonString(instance, id);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.ZoomToBBox(Map, string, object?)"/>
        /// </summary>
        /// <param name="source"></param>
        /// <param name="padding"></param>
        /// <returns></returns>
        public async ValueTask ZoomToBBox(string source, object? padding = null)
        {
            await interop.Sources.DataSource.ZoomToBBox(instance, source, padding);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.ZoomToBBox(Map, DataSource, object?)"/>
        /// </summary>
        /// <param name="source"></param>
        /// <param name="padding"></param>
        /// <returns></returns>
        public async ValueTask ZoomToBBox(DataSource source, object? padding = null)
        {
            await interop.Sources.DataSource.ZoomToBBox(instance, source, padding);
        }
        
        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource.ZoomToBBox(Map, DataSource, IEnumerable{string}, object?)"/>
        /// </summary>
        /// <param name="source"></param>
        /// <param name="shapeIds"></param>
        /// <param name="padding"></param>
        /// <returns></returns>
        public async ValueTask ZoomToBBox(DataSource source, IEnumerable<string> shapeIds, object? padding = null)
        {
            await interop.Sources.DataSource.ZoomToBBox(instance, source, shapeIds, padding);
        }
    }
}
