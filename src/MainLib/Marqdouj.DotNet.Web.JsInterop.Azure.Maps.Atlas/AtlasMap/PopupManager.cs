using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Common;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Layers;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.AtlasMap
{
    /// <summary>
    /// A manager for the map's popups.
    /// </summary>
    public sealed class PopupManager
    {
        private readonly IAtlasInterop interop;
        private readonly Map instance;

        internal PopupManager(IAtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPopups.Add(Map, IEnumerable{Popup}, bool)"/>
        /// </summary>
        /// <param name="items">The popups to add.</param>
        /// <returns></returns>
        public async ValueTask Add(IEnumerable<Popup> items)
        {
            await interop.Popups.Add(instance, items, false);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPopups.Add(Map, Popup, bool)"/>
        /// </summary>
        /// <param name="item">The popup to add.</param>
        /// <returns></returns>
        public async ValueTask Add(Popup item)
        {
            await interop.Popups.Add(instance, item, false);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPopups.AddHoverPopup(Map, ILayer, Popup, IEnumerable{string}, bool)"/>
        /// </summary>
        /// <param name="layer">The layer to which the popup belongs.</param>
        /// <param name="item">The popup to add.</param>
        /// <param name="placeholders">Shape/Feature property names used to update the template.</param>
        /// <returns></returns>
        public async ValueTask AddHoverPopup(ILayer layer, Popup item, IEnumerable<string> placeholders)
        {
            await interop.Popups.AddHoverPopup(instance, layer, item, placeholders, false);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPopups.GetOptions(Map)"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask<PopupOptions?> GetOptions()
        {
            return await interop.Popups.GetOptions(instance);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPopups.GetReference(Map, Popup)"/>
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public async ValueTask<IMapObjectReference> GetPopup(Popup item)
        {
            return await interop.Popups.GetReference(instance, item);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPopups.GetReferences(Map, IEnumerable{Popup})"/>
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public async ValueTask<List<IMapObjectReference>> GetPopups(IEnumerable<Popup> items)
        {
            return await interop.Popups.GetReferences(instance, items);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPopups.IsOpen(Map, Popup)"/>
        /// </summary>
        /// <param name="popup"></param>
        /// <returns></returns>
        public async ValueTask<bool> IsOpen(Popup popup)
        {
            return await interop.Popups.IsOpen(instance, popup);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPopups.Remove(Map, IEnumerable{Popup})"/>
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public async ValueTask Remove(IEnumerable<Popup> items)
        {
            await interop.Popups.Remove(instance, items);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPopups.Remove(Map, Popup)"/>
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public async ValueTask Remove(Popup item)
        {
            await interop.Popups.Remove(instance, item);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPopups.SetOptions(Map, PopupOptions)"/>
        /// </summary>
        /// <param name="options"></param>
        /// <returns></returns>
        public async ValueTask SetOptions(PopupOptions options)
        {
            await interop.Popups.SetOptions(instance, options);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPopups.Show(Map, Popup, bool)"/>
        /// </summary>
        /// <param name="item"></param>
        /// <param name="show"></param>
        /// <returns></returns>
        public async ValueTask Show(Popup item, bool show)
        {
            await interop.Popups.Show(instance, item, show);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPopups.Show(Map, IEnumerable{Popup}, bool)"/>
        /// </summary>
        /// <param name="items"></param>
        /// <param name="show"></param>
        /// <returns></returns>
        public async ValueTask Show(IEnumerable<Popup> items, bool show)
        {
            await interop.Popups.Show(instance, items, show);
        }
    }
}