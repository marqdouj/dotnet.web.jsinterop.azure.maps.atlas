using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Common;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Sources;
using Marqdouj.DotNet.Web.JsInterop.Extensions;
using Microsoft.JSInterop;
using System.Runtime.CompilerServices;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Sources
{
    /// <summary>
    /// Interface for map source interactions.
    /// </summary>
    public interface IAtlasSources
    {
        /// <summary>
        /// <inheritdoc cref="IAtlasDataSource"/>
        /// </summary>
        IAtlasDataSource DataSource { get; }

        /// <summary>
        /// Add map sources.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="sources"></param>
        /// <param name="getReferences">
        /// If true, then return the <see cref="IMapObjectReference"/> for the sources. Default is false.
        /// IMPORTANT! Ensure the <see cref="IMapObjectReference"/> items are disposed when you are done with them.
        /// </param>
        /// <returns></returns>
        ValueTask<List<IMapObjectReference>> Add(Map map, IEnumerable<MapSource> sources, bool getReferences = false);

        /// <summary>
        /// Add map sources.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="source"></param>
        /// <param name="getReference">
        /// If true, then return the <see cref="IMapObjectReference"/> for the source. Default is false.
        /// IMPORTANT! Ensure the <see cref="IMapObjectReference"/> item is disposed when you are done with it.
        /// </param>
        /// <returns></returns>
        ValueTask<IMapObjectReference?> Add(Map map, MapSource source, bool getReference = false);

        /// <summary>
        /// Removes all sources from the map.
        /// </summary>
        /// <param name="map"></param>
        /// <returns></returns>
        ValueTask Clear(Map map);

        /// <summary>
        /// Get the <see cref="IMapObjectReference"/> for the source (if found).
        /// </summary>
        /// <param name="map"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        ValueTask<IMapObjectReference?> GetReference(Map map, MapSource source);

        /// <summary>
        /// Get the <see cref="IMapObjectReference"/> for the source (if found).
        /// </summary>
        /// <param name="map"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        ValueTask<IMapObjectReference?> GetReference(Map map, string id);

        /// <summary>
        /// Get the <see cref="IMapObjectReference"/> for the sources.
        /// IMPORTANT! Ensure the <see cref="IMapObjectReference"/> items are disposed when you are done with them.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="sources"></param>
        /// <returns></returns>
        ValueTask<List<IMapObjectReference>> GetReferences(Map map, IEnumerable<MapSource> sources);

        /// <summary>
        /// Get the <see cref="IMapObjectReference"/> for the sources.
        /// IMPORTANT! Ensure the <see cref="IMapObjectReference"/> items are disposed when you are done with them.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="sourceIds"></param>
        /// <returns></returns>
        ValueTask<List<IMapObjectReference>> GetReferences(Map map, IEnumerable<string> sourceIds);

        /// <summary>
        /// Indicates if a source is loaded or not.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        ValueTask<bool> IsSourceLoaded(Map map, MapSource source);

        /// <summary>
        /// Indicates if a source is loaded or not.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        ValueTask<bool> IsSourceLoaded(Map map, string id);

        /// <summary>
        /// Remove the sources from the map.
        /// IMPORTANT! All <see cref="IMapObjectReference"/> items in the list will also be disposed.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="sources">List of <see cref="IMapObjectReference"/> to a <see cref="MapSource"/></param>
        /// <returns></returns>
        ValueTask Remove(Map map, IEnumerable<IMapObjectReference> sources);

        /// <summary>
        /// Remove the sources from the map.
        /// IMPORTANT! The <see cref="IMapObjectReference"/> will also be disposed.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="source"><see cref="IMapObjectReference"/> to a <see cref="MapSource"/></param>
        /// <returns></returns>
        ValueTask Remove(Map map, IMapObjectReference source);

        /// <summary>
        /// Remove the sources from the map based on Id.
        /// IMPORTANT! If you have an <see cref="IMapObjectReference"/> to the item it must be disposed.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="sources"></param>
        /// <returns></returns>
        ValueTask Remove(Map map, IEnumerable<MapSource> sources);

        /// <summary>
        /// Remove the sources from the map based on Id.
        /// IMPORTANT! If you have an <see cref="IMapObjectReference"/> to the item it must be disposed.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        ValueTask Remove(Map map, MapSource source);

        /// <summary>
        /// Remove the sources from the map based on Id.
        /// IMPORTANT! If you have an <see cref="IMapObjectReference"/> to the item it must be disposed.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="sourceIds"></param>
        /// <returns></returns>
        ValueTask Remove(Map map, IEnumerable<string> sourceIds);

        /// <summary>
        /// Remove the sources from the map based on Id.
        /// IMPORTANT! If you have an <see cref="IMapObjectReference"/> to the item it must be disposed.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="sourceId">Id to the <see cref="MapSource"/></param>
        /// <returns></returns>
        ValueTask Remove(Map map, string sourceId);
    }

    internal class AzSources : IAtlasSources
    {
        private readonly Lazy<Task<IJSObjectReference>>? moduleTask;
        private readonly IJSRuntime? jsRuntime;
        private bool UseGlobal => jsRuntime is not null;

        public AzSources(Lazy<Task<IJSObjectReference>> moduleTask)
        {
            this.moduleTask = moduleTask;
            DataSource = new AzDataSource(moduleTask);
        }

        public AzSources(IJSRuntime jsRuntime)
        {
            this.jsRuntime = jsRuntime;
            DataSource = new AzDataSource(jsRuntime);
        }

        public IAtlasDataSource DataSource { get; }

        public async ValueTask<List<IMapObjectReference>> Add(Map map, IEnumerable<MapSource> sources, bool getReferences = false)
        {
            var items = UseGlobal ? 
                await jsRuntime!.InvokeAsyncTC<List<MapObjectReference>>(GetJsInteropMethod(), map.MapReference, sources.Cast<object>().ToList(), getReferences) :
                await moduleTask!.InvokeAsyncTC<List<MapObjectReference>>(GetJsInteropMethod(), map.MapReference, sources.Cast<object>().ToList(), getReferences);
            return [.. items.Cast<IMapObjectReference>()];
        }

        public async ValueTask<IMapObjectReference?> Add(Map map, MapSource source, bool getReference = false)
        {
            var items = await Add(map, [source], getReference);
            return items.FirstOrDefault();
        }

        public async ValueTask Clear(Map map)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference);
        }

        public async ValueTask<IMapObjectReference?> GetReference(Map map, MapSource source)
        {
            return await GetReference(map, source.Id);
        }

        public async ValueTask<IMapObjectReference?> GetReference(Map map, string id)
        {
            var items = await GetReferences(map, [id]);
            return items.FirstOrDefault();
        }

        public async ValueTask<List<IMapObjectReference>> GetReferences(Map map, IEnumerable<string> sourceIds)
        {
            var items = UseGlobal ? 
                await jsRuntime!.InvokeAsyncTC<List<MapObjectReference>>(GetJsInteropMethod(), map.MapReference, sourceIds) :
                await moduleTask!.InvokeAsyncTC<List<MapObjectReference>>(GetJsInteropMethod(), map.MapReference, sourceIds);
            return [.. items.Cast<IMapObjectReference>()];
        }

        public async ValueTask<List<IMapObjectReference>> GetReferences(Map map, IEnumerable<MapSource> sources)
        {
            var items = UseGlobal ? 
                await jsRuntime!.InvokeAsyncTC<List<MapObjectReference>>(GetJsInteropMethod(), map.MapReference, sources.Select(e => e.Id)) :
                await moduleTask!.InvokeAsyncTC<List<MapObjectReference>>(GetJsInteropMethod(), map.MapReference, sources.Select(e => e.Id));
            return [.. items.Cast<IMapObjectReference>()];
        }

        public async ValueTask<bool> IsSourceLoaded(Map map, MapSource source)
        {
            return await IsSourceLoaded(map, source.Id);
        }

        public async ValueTask<bool> IsSourceLoaded(Map map, string id)
        {
            return UseGlobal ? 
                await jsRuntime!.InvokeAsyncTC<bool>(GetJsInteropMethod(), map.MapReference, id) :
                await moduleTask!.InvokeAsyncTC<bool>(GetJsInteropMethod(), map.MapReference, id);
        }

        public async ValueTask Remove(Map map, IEnumerable<IMapObjectReference> sources)
        {
            sources.ValidateReferenceType<SourceType>();

            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, sources.Select(e => e.JsReference));
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, sources.Select(e => e.JsReference));

            await sources.DisposeItems();
        }

        public async ValueTask Remove(Map map, IMapObjectReference source)
        {
            await Remove(map, [source]);
        }

        public async ValueTask Remove(Map map, IEnumerable<string> sourceIds)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, sourceIds);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, sourceIds);
        }

        public async ValueTask Remove(Map map, string sourceId)
        {
            await Remove(map, [sourceId]);
        }

        public async ValueTask Remove(Map map, IEnumerable<MapSource> sources)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, sources.Select(e => e.Id));
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, sources.Select(e => e.Id));
        }

        public async ValueTask Remove(Map map, MapSource source)
        {
            await Remove(map, [source]);
        }

        private string GetJsInteropMethod([CallerMemberName] string name = "")
            => JsModule.Sources.GetJsModuleMethod(UseGlobal, name);
    }
}
