using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Sources;
using Marqdouj.DotNet.Web.JsInterop.Extensions;
using Microsoft.JSInterop;
using System.Runtime.CompilerServices;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Services
{
    /// <summary>
    /// Interface for Search API.
    /// </summary>
    public interface IAtlasSearch
    {
        /// <summary>
        /// Searches for points of interest near a geographic location.
        /// </summary>
        /// <param name="map">The map associated with the search.</param>
        /// <param name="source">The data source to use for the search.</param>
        /// <param name="query">The text or category used to identify points of interest.</param>
        /// <param name="radius">The search radius, in meters.</param>
        /// <param name="lat">The latitude of the search location.</param>
        /// <param name="lon">The longitude of the search location.</param>
        /// <returns></returns>
        ValueTask PointOfInterest(Map map, DataSource source, string query, double radius, double lat, double lon);
    }

    internal class AzSearch : IAtlasSearch
    {
        private readonly Lazy<Task<IJSObjectReference>>? moduleTask;
        private readonly IJSRuntime? jsRuntime;
        private bool UseGlobal => jsRuntime is not null;

        public AzSearch(Lazy<Task<IJSObjectReference>> moduleTask)
        {
            this.moduleTask = moduleTask;
        }

        public AzSearch(IJSRuntime jsRuntime)
        {
            this.jsRuntime = jsRuntime;
        }

        public async ValueTask PointOfInterest(Map map, DataSource source, string query, double radius, double lat, double lon)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, source, query, radius, lat, lon);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, source, query, radius, lat, lon);
        }

        private string GetJsInteropMethod([CallerMemberName] string name = "")
            => JsModule.Search.GetJsModuleMethod(UseGlobal, name);
    }
}
