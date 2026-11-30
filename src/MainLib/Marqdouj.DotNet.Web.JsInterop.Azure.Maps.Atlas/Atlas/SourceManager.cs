using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Atlas
{
    /// <summary>
    /// A manager for the map's sources.
    /// </summary>
    public sealed class SourceManager
    {
        private readonly AtlasInterop interop;
        private readonly Map instance;

        internal SourceManager(AtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
        }
    }
}