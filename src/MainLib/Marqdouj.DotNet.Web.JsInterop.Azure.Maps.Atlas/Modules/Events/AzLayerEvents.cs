using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Events.Definitions;
using Marqdouj.DotNet.Web.JsInterop.Extensions;
using Microsoft.JSInterop;
using System.Runtime.CompilerServices;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Events
{
    /// <summary>
    /// Interface for layer events.
    /// </summary>
    public interface IAtlasLayerEvents
    {
        /// <summary>
        /// Add layer events.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dotNetRef"></param>
        /// <param name="map"></param>
        /// <param name="events"></param>
        /// <returns></returns>
        ValueTask Add<T>(DotNetObjectReference<T> dotNetRef, Map map, IEnumerable<LayerEvent> events) where T : class;

        /// <summary>
        /// Remove layer events.
        /// </summary>
        /// <param name="map"></param>
        /// <param name="events"></param>
        /// <returns></returns>
        ValueTask Remove(Map map, IEnumerable<LayerEvent> events);
    }

    internal class AzLayerEvents : IAtlasLayerEvents
    {
        private readonly Lazy<Task<IJSObjectReference>>? moduleTask;
        private readonly IJSRuntime? jsRuntime;
        private bool UseGlobal => jsRuntime is not null;

        public AzLayerEvents(Lazy<Task<IJSObjectReference>> moduleTask)
        {
            this.moduleTask = moduleTask;
        }

        public AzLayerEvents(IJSRuntime jsRuntime)
        {
            this.jsRuntime = jsRuntime;
        }

        public async ValueTask Add<T>(DotNetObjectReference<T> dotNetRef, Map map, IEnumerable<LayerEvent> events) where T : class
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), dotNetRef, map.MapReference, events.Cast<object>().ToList());
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), dotNetRef, map.MapReference, events.Cast<object>().ToList());
        }

        public async ValueTask Remove(Map map, IEnumerable<LayerEvent> events)
        {
            if (UseGlobal)
                await jsRuntime!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, events.Cast<object>().ToList());
            else
                await moduleTask!.InvokeVoidAsyncTC(GetJsInteropMethod(), map.MapReference, events.Cast<object>().ToList());
        }
        
        private string GetJsInteropMethod([CallerMemberName] string name = "")
            => JsModule.LayerEvents.GetJsModuleMethod(UseGlobal, name);
    }
}
