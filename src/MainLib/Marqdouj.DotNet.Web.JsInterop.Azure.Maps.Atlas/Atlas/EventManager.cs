using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Atlas
{
    /// <summary>
    /// A manager for the map's events.
    /// </summary>
    public sealed class EventManager
    {
        private readonly AtlasInterop interop;
        private readonly Map instance;

        internal EventManager(AtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
        }
    }
}
