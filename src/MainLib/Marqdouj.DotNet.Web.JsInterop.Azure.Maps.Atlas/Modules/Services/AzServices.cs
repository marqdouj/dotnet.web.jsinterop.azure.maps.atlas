using Microsoft.JSInterop;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Services
{
    /// <summary>
    /// Interface for map services.
    /// </summary>
    public interface IAtlasServices
    {
        /// <summary>
        /// <inheritdoc cref="IAtlasSearch"/>
        /// </summary>
        IAtlasSearch Search { get; }
    }

    internal class AzServices : IAtlasServices
    {
        public AzServices(Lazy<Task<IJSObjectReference>> moduleTask)
        {
            Search = new AzSearch(moduleTask);
        }

        public AzServices(IJSRuntime jsRuntime)
        {
            Search = new AzSearch(jsRuntime);
        }

        public IAtlasSearch Search { get; }
    }
}
