using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Common;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Sources;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Sources;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.AtlasMap
{
    /// <summary>
    /// A manager for the map's sources.
    /// </summary>
    public sealed class SourceManager
    {
        private readonly IAtlasInterop interop;
        private readonly Map instance;

        internal SourceManager(IAtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
            DataSources = new DataSourceManager(interop, instance);
        }

        /// <summary>
        /// <inheritdoc cref="DataSourceManager"/>
        /// </summary>
        public DataSourceManager DataSources { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasSources.Add(Map, IEnumerable{MapSource}, bool)"/>
        /// </summary>
        /// <param name="sources"></param>
        /// <returns></returns>
        public async ValueTask Add(IEnumerable<MapSource> sources)
        {
            await interop.Sources.Add(instance, sources);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasSources.Add(Map, MapSource, bool)"/>
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public async ValueTask Add(MapSource source)
        {
            await interop.Sources.Add(instance, source);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasSources.Clear(Map)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask Clear()
        {
            await interop.Sources.Clear(instance);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasSources.GetReference(Map, MapSource)"/>
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public async ValueTask<IMapObjectReference?> GetSource(MapSource source)
        {
            return await interop.Sources.GetReference(instance, source);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasSources.GetReference(Map, string)"/>
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async ValueTask<IMapObjectReference?> GetSource(string id)
        {
            return await interop.Sources.GetReference(instance, id);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasSources.GetReferences(Map, IEnumerable{MapSource})"/>
        /// </summary>
        /// <param name="sources"></param>
        /// <returns></returns>
        public async ValueTask<List<IMapObjectReference>> GetSources(IEnumerable<MapSource> sources)
        {
            return await interop.Sources.GetReferences(instance, sources);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasSources.GetReferences(Map, IEnumerable{string})"/>
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async ValueTask<List<IMapObjectReference>> GetSources(IEnumerable<string> ids)
        {
            return await interop.Sources.GetReferences(instance, ids);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasSources.IsSourceLoaded(Map, MapSource)"/>
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public async ValueTask<bool> IsSourceLoaded(MapSource source)
        {
            return await interop.Sources.IsSourceLoaded(instance, source);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasSources.IsSourceLoaded(Map, string)"/>
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async ValueTask<bool> IsSourceLoaded(string id)
        {
            return await interop.Sources.IsSourceLoaded(instance, id);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasSources.Remove(Map, IEnumerable{IMapObjectReference})"/>
        /// </summary>
        /// <param name="sources"></param>
        /// <returns></returns>
        public async ValueTask Remove(IEnumerable<IMapObjectReference> sources)
        {
            await interop.Sources.Remove(instance, sources);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasSources.Remove(Map, IMapObjectReference)"/>
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public async ValueTask Remove(IMapObjectReference source)
        {
            await interop.Sources.Remove(instance, source);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasSources.Remove(Map, IEnumerable{MapSource})"/>
        /// </summary>
        /// <param name="sources"></param>
        /// <returns></returns>
        public async ValueTask Remove(IEnumerable<MapSource> sources)
        {
            await interop.Sources.Remove(instance, sources);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasSources.Remove(Map, MapSource)"/>
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public async ValueTask Remove(MapSource source)
        {
            await interop.Sources.Remove(instance, source);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasSources.Remove(Map, IEnumerable{string})"/>
        /// </summary>
        /// <param name="sourceIds"></param>
        /// <returns></returns>
        public async ValueTask Remove(IEnumerable<string> sourceIds)
        {
            await interop.Sources.Remove(instance, sourceIds);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasSources.Remove(Map, string)"/>
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        public async ValueTask Remove(string sourceId)
        {
            await interop.Sources.Remove(instance, sourceId);
        }
    }
}