using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Atlas
{
    /// <summary>
    /// A manager for the map's image sprite.
    /// </summary>
    public sealed class ImageSpriteManager
    {
        private readonly AtlasInterop interop;
        private readonly Map instance;

        internal ImageSpriteManager(AtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
        }
    }
}
