using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Atlas
{
    /// <summary>
    /// A manager for the map's markers.
    /// </summary>
    public sealed class HtmlMarkerManager
    {
        private readonly AtlasInterop interop;
        private readonly Map instance;

        internal HtmlMarkerManager(AtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
        }
    }
}