using Microsoft.JSInterop;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Spatial
{
    /// <summary>
    /// Interface for map spatial interactions.
    /// </summary>
    public interface IAtlasSpatial
    {
        /// <summary>
        /// <inheritdoc cref="IAtlasSpatialIO"/>
        /// </summary>
        IAtlasSpatialIO IO { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasSpatialLayers"/>
        /// </summary>
        IAtlasSpatialLayers Layers { get; }
    }

    internal class AzSpatial : IAtlasSpatial
    {
        public AzSpatial(Lazy<Task<IJSObjectReference>> moduleTask)
        {
            IO = new AzSpatialIO(moduleTask);
            Layers = new AzSpatialLayers(moduleTask);
        }

        public AzSpatial(IJSRuntime jsRuntime)
        {
            IO = new AzSpatialIO(jsRuntime);
            Layers = new AzSpatialLayers(jsRuntime);
        }

        public IAtlasSpatialIO IO { get; }
        public IAtlasSpatialLayers Layers { get; }
    }
}
