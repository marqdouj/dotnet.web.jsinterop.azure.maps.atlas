using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Configuration;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Controls;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Events;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;
using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.JSInterop;
using Sandbox.Services;

namespace Sandbox.Components.Pages.Atlas
{
    public class MapPageBase<T>() : ComponentBase, IAsyncDisposable where T : class
    {
        private protected string mapId = $"map{typeof(T).Name}";
        private protected DotNetObjectReference<T>? dotNetRef;
        private protected MapConfiguration config = default!;
        private protected IAtlasInterop atlasInterop = default!;
        private protected MapInterop? mapInterop;
        private protected MapOptions? mapOptions = AtlasExtensions.GetDefaultMapOptions();
        private protected readonly List<MapControl> mapControls = AtlasExtensions.GetDefaultControls();
        private protected bool MapNotReady => mapInterop == null;

        //override in derived classes to change which IAtlasInterop to use.
        private protected bool UseGlobal { get; set; }

        //override in derived classes to change the log level for specific pages.
        private protected LogLevel? PageLogLevel { get; set; }

        [Inject] protected IJSRuntime JSRuntime { get; set; } = default!;
        [Inject] protected ILogger<T> Logger { get; set; } = default!;
        [Inject] protected IOptions<MapConfiguration> Configuration { get; set; } = default!;
        [Inject] protected IMapDataService DataService { get; set; } = default!;
        [Inject] protected INotificationService ToastService { get; set; } = default!;

        protected override void OnInitialized()
        {
            config = Configuration.GetValue();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                if (dotNetRef == null)
                {
                    dotNetRef = DotNetObjectReference.Create((T)(object)this);
                    atlasInterop = UseGlobal ? 
                        new AtlasGlobalInterop(JSRuntime) : 
                        new AtlasInterop(JSRuntime);
                }
                await AddMap();
            }
        }

        public virtual async ValueTask DisposeAsync()
        {
            try
            {
                if (mapInterop != null)
                    await mapInterop.DisposeAsync();

                if (atlasInterop != null)
                    await atlasInterop.DisposeAsync();

            }
            catch (JSDisconnectedException)
            {
            }
            catch (Exception ex)
            {
                Logger.LogMapError(ex);
            }

            dotNetRef?.Dispose();
            GC.SuppressFinalize(this);
        }

        protected async Task AddMap()
        {
            try
            {
                if (mapInterop != null)
                    return;

                var mapConfig =(MapConfiguration)config.Clone();

                //overrride the global map options if local map options are provided
                if (mapOptions != null)
                    mapConfig.MapOptions = mapOptions;

                //override the global log level if a local log level is provided
                if (PageLogLevel != null)
                    mapConfig.JsLogLevel = PageLogLevel;

                var map = await atlasInterop.Factory.CreateMap(dotNetRef!, mapId, mapConfig, mapControls);
                mapInterop = new MapInterop(atlasInterop, map);
            }
            catch (Exception ex)
            {
                Logger.LogMapError(ex);
                await ToastService.ShowError(ex.Message);
            }
            finally
            {
                StateHasChanged();
            }
        }

        protected async Task RemoveMap()
        {
            try
            {
                if (mapInterop == null)
                    return;

                await atlasInterop.Factory.RemoveMap(mapInterop);
                mapInterop = null;
            }
            catch (Exception ex)
            {
                Logger.LogMapError(ex);
                await ToastService.ShowError(ex.Message);
            }
        }

        [JSInvokable]
        public virtual async Task NotifyMapEvent(MapEventArgs e)
        {
            await e.ErrorEventProcessed(Logger, ToastService);
        }

        private protected virtual async Task ResetMap()
        {
            try
            {
                if (mapInterop == null)
                    return;

                var options = mapOptions ??= config!.MapOptions;
                if (options != null)
                    await mapInterop.SetCamera(options.Camera);
                else
                    await ToastService.ShowWarning("No map options provided to reset the map.");
            }
            catch (Exception ex)
            {
                Logger.LogMapError(ex);
                await ToastService.ShowError(ex.Message);
            }
        }
    }
}
