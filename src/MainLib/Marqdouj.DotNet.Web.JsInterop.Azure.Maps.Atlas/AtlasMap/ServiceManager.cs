using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Sources;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.AtlasMap
{
    /// <summary>
    /// A manager for the map's REST services.
    /// </summary>
    public sealed class ServiceManager
    {
        internal ServiceManager(IAtlasInterop interop, Map instance)
        {
            Search = new SearchManager(interop, instance);
        }

        /// <summary>
        /// <inheritdoc cref="SearchManager"/>
        /// </summary>
        public SearchManager Search { get; }
    }

    /// <summary>
    /// A manager for the map's REST/Search API.
    /// </summary>
    public sealed class SearchManager
    {
        private readonly IAtlasInterop interop;
        private readonly Map instance;

        internal SearchManager(IAtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
        }

        /// <summary>
        /// Searches for points of interest near the specified location.
        /// </summary>
        /// <param name="source">The data source to use for the search.</param>
        /// <param name="query">The text or category used to identify points of interest.</param>
        /// <param name="radius">The search radius, in meters.</param>
        /// <param name="lat">The latitude of the search center.</param>
        /// <param name="lon">The longitude of the search center.</param>
        /// <returns></returns>
        public async ValueTask PointOfInterest(DataSource source, string query, double radius, double lat, double lon)
        {
            await interop.Services.Search.PointOfInterest(instance, source, query, radius, lat, lon);
        }
    }
}
