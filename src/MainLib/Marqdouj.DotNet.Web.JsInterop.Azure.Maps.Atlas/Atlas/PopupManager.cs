using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Atlas
{
    /// <summary>
    /// A manager for the map's popups.
    /// </summary>
    public sealed class PopupManager
    {
        private readonly AtlasInterop interop;
        private readonly Map instance;

        internal PopupManager(AtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
        }
    }
}