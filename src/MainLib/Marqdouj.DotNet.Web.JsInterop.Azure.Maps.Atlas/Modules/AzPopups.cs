using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Common;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Layers;
using Marqdouj.DotNet.Web.JsInterop.Extensions;
using Microsoft.JSInterop;
using System.Runtime.CompilerServices;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules
{
    /// <summary>
    /// Interface for popups.
    /// </summary>
    public interface IAtlasPopups
    {
        /// <summary>
        /// Add a popup.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="items"></param>
        /// <param name="getReferences">
        /// If true, then return the <see cref="IMapObjectReference"/> for the popups. Default is false.
        /// IMPORTANT! Ensure the <see cref="IMapObjectReference"/> is disposed when you are done with it.
        /// </param>
        /// <returns></returns>
        ValueTask<List<IMapObjectReference>> Add(Map map, IEnumerable<Popup> items, bool getReferences = false);

        /// <summary>
        /// Add popups.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="item"></param>
        /// <param name="getReferences">
        /// If true, then return the <see cref="IMapObjectReference"/> for the popups. Default is false.
        /// IMPORTANT! Ensure the <see cref="IMapObjectReference"/> items are disposed when you are done with them.
        /// </param>
        /// <returns></returns>
        ValueTask<List<IMapObjectReference>> Add(Map map, Popup item, bool getReferences = false);

        /// <summary>
        /// Adds a hover popup to the map.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="layer"></param>
        /// <param name="item"></param>
        /// <param name="placeholders">Shape/Feature property names used to update the template.</param>
        /// <param name="getReference">
        /// If true, then return the <see cref="IMapObjectReference"/> for the popup. Default is false.
        /// IMPORTANT! Ensure the <see cref="IMapObjectReference"/> is disposed when you are done with it.
        /// </param>
        /// <returns></returns>
        ValueTask<IMapObjectReference?> AddHoverPopup(Map map, ILayer layer, Popup item, IEnumerable<string> placeholders, bool getReference = false);

        /// <summary>
        /// Indicates if the popup is open.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="popup"></param>
        /// <returns></returns>
        ValueTask<bool> IsOpen(Map map, Popup popup);

        /// <summary>
        /// Gets the <see cref="IMapObjectReference"/> for the popup.
        /// IMPORTANT! Ensure the <see cref="IMapObjectReference"/> is disposed when you are done with it.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        ValueTask<IMapObjectReference> GetReference(Map map, Popup item);

        /// <summary>
        /// Gets the <see cref="IMapObjectReference"/> for the popups.
        /// IMPORTANT! Ensure the <see cref="IMapObjectReference"/> items are disposed when you are done with them.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        ValueTask<List<IMapObjectReference>> GetReferences(Map map, IEnumerable<Popup> items);

        /// <summary>
        /// Remove popups.
        /// IMPORTANT! All <see cref="IMapObjectReference"/> items in the list will also be disposed.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="items">List of <see cref="IMapObjectReference"/> to a Popup</param>
        /// <returns></returns>
        ValueTask Remove(Map map, IEnumerable<IMapObjectReference> items);

        /// <summary>
        /// Remove popups.
        /// IMPORTANT! If you have an <see cref="IMapObjectReference"/> to any of the popups they must also be disposed.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        ValueTask Remove(Map map, IEnumerable<Popup> items);

        /// <summary>
        /// Remove a popup.
        /// IMPORTANT! The <see cref="IMapObjectReference"/> will also be disposed.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="item"><see cref="IMapObjectReference"/> to a Popup</param>
        /// <returns></returns>
        ValueTask Remove(Map map, IMapObjectReference item);

        /// <summary>
        /// Remove a popup.
        /// IMPORTANT! If you have an <see cref="IMapObjectReference"/> to the popup it must also be disposed.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        ValueTask Remove(Map map, Popup item);

        /// <summary>
        /// Show/Hide the popup.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="item"></param>
        /// <param name="show">if true, open the popup; otherwise close it.</param>
        /// <returns></returns>
        ValueTask Show(Map map, Popup item, bool show);

        /// <summary>
        /// Show/Hide the popups.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="items"></param>
        /// <param name="show">if true, open the popup; otherwise close it.</param>
        /// <returns></returns>
        ValueTask Show(Map map, IEnumerable<Popup> items, bool show);

        #region Options

        /// <summary>
        /// Returns the options for the popup.
        /// </summary>
        /// <param name="map"></param>
        /// <returns></returns>
        ValueTask<PopupOptions?> GetOptions(Map map);

        /// <summary>
        /// Sets the options for the popup.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        ValueTask SetOptions(Map map, PopupOptions options);

        #endregion
    }

    internal class AzPopups : IAtlasPopups
    {
        private readonly Lazy<Task<IJSObjectReference>>? moduleTask;
        private readonly IJSRuntime? jsRuntime;
        private bool UseGlobal => jsRuntime is not null;

        public AzPopups(Lazy<Task<IJSObjectReference>> moduleTask)
        {
            this.moduleTask = moduleTask;
        }

        public AzPopups(IJSRuntime jsRuntime)
        {
            this.jsRuntime = jsRuntime;
        }

        public async ValueTask<List<IMapObjectReference>> Add(Map map, Popup item, bool getReferences = false)
        {
            return await Add(map, [item], getReferences);
        }

        public async ValueTask<List<IMapObjectReference>> Add(Map map, IEnumerable<Popup> items, bool getReferences = false)
        {
            var results = UseGlobal ? 
                await jsRuntime!.InvokeAsyncTC<List<MapObjectReference>>(GetJsInteropMethod(), map.MapReference, items?.Cast<object>().ToList(), getReferences) : 
                await moduleTask!.InvokeAsyncTC<List<MapObjectReference>>(GetJsInteropMethod(), map.MapReference, items?.Cast<object>().ToList(), getReferences);
            return [.. results.Cast<IMapObjectReference>()];
        }

        public async ValueTask<IMapObjectReference?> AddHoverPopup(Map map, ILayer layer, Popup item, IEnumerable<string> placeholders, bool getReference = false)
        {
            return UseGlobal ? 
                await jsRuntime!.InvokeAsyncTC<MapObjectReference?>(GetJsInteropMethod(), map.MapReference, layer.Id, item, placeholders, getReference) : 
                await moduleTask!.InvokeAsyncTC<MapObjectReference?>(GetJsInteropMethod(), map.MapReference, layer.Id, item, placeholders, getReference);
        }

        public async ValueTask<bool> IsOpen(Map map, Popup popup)
        {
            return UseGlobal ? 
                await jsRuntime!.InvokeAsyncTC<bool>(GetJsInteropMethod(), map.MapReference, popup) : 
                await moduleTask!.InvokeAsyncTC<bool>(GetJsInteropMethod(), map.MapReference, popup);
        }

        public async ValueTask<IMapObjectReference> GetReference(Map map, Popup item)
        {
            var results = await GetReferences(map, [item]);
            return results.First();
        }

        public async ValueTask<List<IMapObjectReference>> GetReferences(Map map, IEnumerable<Popup> items)
        {
            var results = UseGlobal ? 
                await jsRuntime!.InvokeAsyncTC<List<MapObjectReference>>(GetJsInteropMethod(), map.MapReference, items) : 
                await moduleTask!.InvokeAsyncTC<List<MapObjectReference>>(GetJsInteropMethod(), map.MapReference, items);
            return [.. results.Cast<IMapObjectReference>()];
        }

        #region Options

        public async ValueTask<PopupOptions?> GetOptions(Map map)
        {
            return UseGlobal ? 
                await jsRuntime!.InvokeAsyncTC<PopupOptions?>(GetJsInteropMethod(), map.MapReference) : 
                await moduleTask!.InvokeAsyncTC<PopupOptions?>(GetJsInteropMethod(), map.MapReference);
        }

        public async ValueTask SetOptions(Map map, PopupOptions options)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, options);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, options);
        }

        #endregion

        #region Remove

        public async ValueTask Remove(Map map, Popup item)
        {
            await Remove(map, [item]);
        }

        public async ValueTask Remove(Map map, IEnumerable<Popup> items)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, items);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, items);
        }

        public async ValueTask Remove(Map map, IMapObjectReference item)
        {
            await Remove(map, [item]);
        }

        public async ValueTask Remove(Map map, IEnumerable<IMapObjectReference> items)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, items.Select(e => e.JsReference).ToList());
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, items.Select(e => e.JsReference).ToList());
            await items.DisposeItems();
        }

        #endregion

        #region Show

        public async ValueTask Show(Map map, Popup item, bool show)
        {
            await Show(map, [item], show);
        }

        public async ValueTask Show(Map map, IEnumerable<Popup> items, bool show)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map, items, show);
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map, items, show);
        }

        #endregion

        private string GetJsInteropMethod([CallerMemberName] string name = "")
            => JsModule.Popups.GetJsModuleMethod(UseGlobal, name);
    }
}
