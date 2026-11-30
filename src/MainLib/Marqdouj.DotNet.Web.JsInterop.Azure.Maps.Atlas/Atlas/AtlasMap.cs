using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Atlas
{
    /// <summary>
    /// Wraps the <see cref="AtlasInterop"/> and <see cref="Map"/> classes to provide a simpler API, which mimics (as closely as possible) the actual Azure Maps SDK API.
    /// </summary>
    public sealed class AtlasMap(AtlasInterop interop, Map instance) : IAsyncDisposable
    {
        /// <summary>
        /// <see cref="AtlasInterop"/>
        /// </summary>
        public AtlasInterop Interop { get; } = interop;

        /// <summary>
        /// <see cref="Models.Map"/>
        /// </summary>
        public Map Instance { get; } = instance;

        /// <summary>
        /// Disposes the <see cref="Instance"/>. <see cref="Map.DisposeAsync"/>
        /// </summary>
        /// <returns></returns>
        public async ValueTask DisposeAsync() => await Instance.DisposeAsync();

        #region Managers

        /// <summary>
        /// <see cref="ControlManager"/>
        /// </summary>
        public ControlManager Controls { get; } = new(interop, instance);

        /// <summary>
        /// <see cref="EventManager"/>
        /// </summary>
        public EventManager Events { get; } = new(interop, instance);

        /// <summary>
        /// <see cref="ImageSpriteManager"/>
        /// </summary>
        public ImageSpriteManager ImageSprite { get; } = new(interop, instance);

        /// <summary>
        /// <see cref="HtmlMarkerManager"/>
        /// </summary>
        public HtmlMarkerManager Markers { get; } = new(interop, instance);

        /// <summary>
        /// <see cref="SourceManager"/>
        /// </summary>
        public SourceManager Sources { get; } = new(interop, instance);

        /// <summary>
        /// <see cref="PopupManager"/>
        /// </summary>
        public PopupManager Popups { get; } = new(interop, instance);

        #endregion

        #region Methods



        #endregion

        #region Properties



        #endregion
    }
}
