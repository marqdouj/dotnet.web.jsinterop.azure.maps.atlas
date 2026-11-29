namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models
{
    /// <summary>
    /// Wraps the <see cref="Atlas.AtlasInterop"/> and <see cref="Map"/> classes to provide a simpler API, which mimics (as closely as possible) the actual Azure Maps SDK API.
    /// </summary>
    public sealed class MapInterop(AtlasInterop atlasInterop, Map mapInstance) : IAsyncDisposable
    {
        /// <summary>
        /// <see cref="Atlas.AtlasInterop"/>
        /// </summary>
        public AtlasInterop AtlasInterop { get; } = atlasInterop;

        /// <summary>
        /// <see cref="Models.Map"/>
        /// </summary>
        public Map MapInstance { get; } = mapInstance;

        /// <summary>
        /// Disposes the <see cref="MapInstance"/>. <see cref="Map.DisposeAsync"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask DisposeAsync() => await MapInstance.DisposeAsync();
    }
}
