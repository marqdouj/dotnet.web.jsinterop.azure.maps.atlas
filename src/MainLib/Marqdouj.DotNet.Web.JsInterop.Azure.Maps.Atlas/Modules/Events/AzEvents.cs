using Microsoft.JSInterop;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Events
{
    /// <summary>
    /// Interface for events.
    /// </summary>
    public interface IAtlasEvents
    {
        /// <summary>
        /// <inheritdoc cref="IAtlasAnimationEvents"/>
        /// </summary>
        IAtlasAnimationEvents Animations { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasLayerEvents"/>
        /// </summary>
        IAtlasLayerEvents Layers { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasMarkerEvents"/>
        /// </summary>
        IAtlasMarkerEvents Markers { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasMapEvents"/>
        /// </summary>
        IAtlasMapEvents Map { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasStyleControlEvents"/>
        /// </summary>
        IAtlasStyleControlEvents StyleControl { get; }
    }

    internal class AzEvents : IAtlasEvents
    {
        public AzEvents(Lazy<Task<IJSObjectReference>> moduleTask)
        {
            Animations = new AzAnimationEvents(moduleTask);
            Layers = new AzLayerEvents(moduleTask);
            Markers = new AzMarkerEvents(moduleTask);
            Map = new AzMapEvents(moduleTask);
            StyleControl = new AzStyleControlEvents(moduleTask);
        }

        public AzEvents(IJSRuntime jsRuntime)
        {
            Animations = new AzAnimationEvents(jsRuntime);
            Layers = new AzLayerEvents(jsRuntime);
            Markers = new AzMarkerEvents(jsRuntime);
            Map = new AzMapEvents(jsRuntime);
            StyleControl = new AzStyleControlEvents(jsRuntime);
        }

        public IAtlasAnimationEvents Animations { get; }
        public IAtlasLayerEvents Layers { get; }
        public IAtlasMarkerEvents Markers { get; }
        public IAtlasMapEvents Map { get; }
        public IAtlasStyleControlEvents StyleControl { get; }
    }
}
