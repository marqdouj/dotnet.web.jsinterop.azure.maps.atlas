using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Common;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Sources;
using Marqdouj.DotNet.Web.JsInterop.Extensions;
using Marqdouj.DotNet.Web.JsInterop.GeoJson;
using Microsoft.JSInterop;
using System.Runtime.CompilerServices;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules
{
    /// <summary>
    /// Interface for map feature interactions.
    /// </summary>
    public interface IAtlasFeatures
    {
        /// <summary>
        /// Adds a list of <see cref="IFeature"/> to the map.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="source">MapSource id, <see cref="DataSource"/>, or <see cref="IJSObjectReference"/> for a MapSource</param>
        /// <param name="features"></param>
        /// <param name="replace">If true, replaces the exiting feature with the new one.</param>
        /// <param name="getReferences">
        /// If true, then return the <see cref="IMapObjectReference"/> for the items.
        /// IMPORTANT! Ensure the <see cref="IMapObjectReference"/> items are disposed when you are done with them.
        /// </param>
        /// <returns></returns>
        ValueTask<List<IMapObjectReference>> Add(Map map, object source, IEnumerable<object> features, bool replace = false, bool getReferences = false);

        /// <summary>
        /// Sets the properties for a shape.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="source">MapSource id, <see cref="DataSource"/>, or <see cref="IJSObjectReference"/> for a MapSource</param>
        /// <param name="shapeId"></param>
        /// <param name="properties"><see cref="GeoJsonProperties"/></param>
        /// <returns></returns>
        ValueTask SetProperties(Map map, object source, string shapeId, GeoJsonProperties properties);
    }

    internal class AzFeatures : IAtlasFeatures
    {
        private readonly Lazy<Task<IJSObjectReference>>? moduleTask;
        private readonly IJSRuntime? jsRuntime;
        private bool UseGlobal => jsRuntime is not null;

        public AzFeatures(Lazy<Task<IJSObjectReference>> moduleTask)
        {
            this.moduleTask = moduleTask;
        }

        public AzFeatures(IJSRuntime jsRuntime)
        {
            this.jsRuntime = jsRuntime;
        }

        public async ValueTask<List<IMapObjectReference>> Add(Map map, object source, IEnumerable<object> features, bool replace = false, bool getReferences = false)
        {
            try
            {
                var items = UseGlobal ?
                    await jsRuntime!.InvokeAsyncTC<List<MapObjectReference>>(GetJsInteropMethod(), map.MapReference, source, features.ToList(), replace, getReferences) :
                    await moduleTask!.InvokeAsyncTC<List<MapObjectReference>>(GetJsInteropMethod(), map.MapReference, source, features.ToList(), replace, getReferences);
                return [.. items.Cast<IMapObjectReference>()];
            }
            catch (JSException ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async ValueTask SetProperties(Map map, object source, string shapeId, GeoJsonProperties properties)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, source, shapeId, properties);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, source, shapeId, properties);
        }

        private string GetJsInteropMethod([CallerMemberName] string name = "")
            => JsModule.Features.GetJsModuleMethod(UseGlobal, name);
    }
}
