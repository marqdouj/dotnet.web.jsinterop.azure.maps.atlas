using Microsoft.JSInterop;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Data
{
    /// <summary>
    /// Interface for atlas.data interactions. <see href="https://learn.microsoft.com/en-us/javascript/api/azure-maps-control/atlas.data?view=azure-maps-typescript-latest"/>
    /// </summary>
    public interface IAtlasData
    {
        /// <summary>
        /// <inheritdoc cref="IAtlasBoundingBox"/>
        /// </summary>
        IAtlasBoundingBox BoundingBox { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasMercatorPoint"/>
        /// </summary>
        IAtlasMercatorPoint MercatorPoint { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasPosition"/>
        /// </summary>
        IAtlasPosition Position { get; }
    }

    internal class AzData : IAtlasData
    {
        public AzData(Lazy<Task<IJSObjectReference>> moduleTask)
        {
            BoundingBox = new AzBoundingBox(moduleTask);
            MercatorPoint = new AzMercatorPoint(moduleTask);
            Position = new AzPosition(moduleTask);
        }

        public AzData(IJSRuntime jsRuntime)
        {
            BoundingBox = new AzBoundingBox(jsRuntime);
            MercatorPoint = new AzMercatorPoint(jsRuntime);
            Position = new AzPosition(jsRuntime);
        }

        public IAtlasBoundingBox BoundingBox { get; }
        public IAtlasMercatorPoint MercatorPoint { get; }
        public IAtlasPosition Position { get; }
    }
}
