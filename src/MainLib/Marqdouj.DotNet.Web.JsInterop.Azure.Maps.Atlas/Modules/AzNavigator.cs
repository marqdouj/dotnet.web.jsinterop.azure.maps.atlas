using Microsoft.JSInterop;
using System.Runtime.CompilerServices;
using Marqdouj.DotNet.Web.JsInterop.Extensions;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules
{
    /// <summary>
    /// Interface for the browser navigator.
    /// </summary>
    public interface IAtlasNavigator
    {
        /// <summary>
        /// Copies the text to the navigator clipboard.
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        ValueTask<CopyTextResult> CopyTextToClipboard(string text);
    }

    internal class AzNavigator : IAtlasNavigator
    {
        private readonly Lazy<Task<IJSObjectReference>>? moduleTask;
        private readonly IJSRuntime? jsRuntime;
        private bool UseGlobal => jsRuntime is not null;

        public AzNavigator(Lazy<Task<IJSObjectReference>> moduleTask)
        {
            this.moduleTask = moduleTask;
        }

        public AzNavigator(IJSRuntime jsRuntime)
        {
            this.jsRuntime = jsRuntime;
        }

        public async ValueTask<CopyTextResult> CopyTextToClipboard(string text)
        {
            return UseGlobal ?
                await jsRuntime!.InvokeAsyncTC<CopyTextResult>(GetJsInteropMethod(), text) :
                await moduleTask!.InvokeAsyncTC<CopyTextResult>(GetJsInteropMethod(), text);
        }

        private string GetJsInteropMethod([CallerMemberName] string name = "")
            => JsModule.Navigator.GetJsModuleMethod(UseGlobal, name);
    }

    /// <summary>
    /// Result from <see cref="IAtlasNavigator.CopyTextToClipboard(string)"/>
    /// </summary>
    public class CopyTextResult
    {
        /// <summary>
        /// Indicates the copy operation was a success.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Message returned by the operation.
        /// </summary>
        public string? Message { get; set; }
    }
}