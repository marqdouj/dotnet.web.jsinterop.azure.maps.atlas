using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Events.Definitions;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Events;
using Microsoft.JSInterop;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.AtlasMap
{
    /// <summary>
    /// A manager for the map's events.
    /// </summary>
    public sealed class EventManager
    {
        private readonly IAtlasInterop interop;
        private readonly Map instance;

        internal EventManager(IAtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
        }

        #region Animation Events

        /// <summary>
        /// <inheritdoc cref="IAtlasAnimationEvents.Add{T}(DotNetObjectReference{T}, Map, IJSObjectReference, IEnumerable{AnimationEvent})"/>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dotNetRef">The same <see cref="DotNetObjectReference{TValue}"/> used to create the map.</param>
        /// <param name="target">The target animation to which the events will be added.</param>
        /// <param name="events">The animation events to add.</param>
        /// <returns></returns>
        public async ValueTask Add<T>(DotNetObjectReference<T> dotNetRef, IJSObjectReference target, IEnumerable<AnimationEvent> events) where T : class
        {
            await interop.Events.Animations.Add(dotNetRef, instance, target, events);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasAnimationEvents.Remove(Map, IJSObjectReference, IEnumerable{AnimationEvent})"/>
        /// </summary>
        /// <param name="target">The target animation from which the events will be removed.</param>
        /// <param name="events">The animation events to remove.</param>
        /// <returns></returns>
        public async ValueTask Remove(IJSObjectReference target, IEnumerable<AnimationEvent> events)
        {
            await interop.Events.Animations.Remove(instance, target, events);
        }

        #endregion

        #region Layer Events

        /// <summary>
        /// <inheritdoc cref="IAtlasLayerEvents.Add{T}(DotNetObjectReference{T}, Map, IEnumerable{LayerEvent})"/>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dotNetRef">The same <see cref="DotNetObjectReference{TValue}"/> used to create the map.</param>
        /// <param name="events">Events to add to the map. <see cref="LayerEvent"/></param>
        /// <returns></returns>
        public async ValueTask Add<T>(DotNetObjectReference<T> dotNetRef, IEnumerable<LayerEvent> events) where T : class
        {
            await interop.Events.Layers.Add(dotNetRef, instance, events);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasLayerEvents.Remove(Map, IEnumerable{LayerEvent})"/>
        /// </summary>
        /// <param name="events">Events to remove from the map. <see cref="LayerEvent"/></param>
        /// <returns></returns>
        public async ValueTask Remove(IEnumerable<LayerEvent> events)
        {
            await interop.Events.Layers.Remove(instance, events);
        }

        #endregion

        #region Map Events

        /// <summary>
        /// <inheritdoc cref="IAtlasMapEvents.Add{T}(DotNetObjectReference{T}, Map, IEnumerable{MapEvent})"/>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dotNetRef">The same <see cref="DotNetObjectReference{TValue}"/> used to create the map.</param>
        /// <param name="events">Events to add to the map. <see cref="MapEvent"/></param>
        /// <returns></returns>
        public async ValueTask Add<T>(DotNetObjectReference<T> dotNetRef, IEnumerable<MapEvent> events) where T : class
        {
            await interop.Events.Map.Add(dotNetRef, instance, events);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMapEvents.Remove(Map, IEnumerable{MapEvent})"/>
        /// </summary>
        /// <param name="events">Events to remove from the map. <see cref="MapEvent"/></param>
        /// <returns></returns>
        public async ValueTask Remove(IEnumerable<MapEvent> events)
        {
            await interop.Events.Map.Remove(instance, events);
        }

        #endregion

        #region Marker Events

        /// <summary>
        /// <inheritdoc cref="IAtlasMarkerEvents.Add{T}(DotNetObjectReference{T}, Map, IEnumerable{MarkerEvent})"/>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dotNetRef">The same <see cref="DotNetObjectReference{TValue}"/> used to create the map.</param>
        /// <param name="events">Events to add to the map. <see cref="MarkerEvent"/></param>
        /// <returns></returns>
        public async ValueTask Add<T>(DotNetObjectReference<T> dotNetRef, IEnumerable<MarkerEvent> events) where T : class
        {
            await interop.Events.Markers.Add(dotNetRef, instance, events);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasMarkerEvents.Remove(Map, IEnumerable{MarkerEvent})"/>
        /// </summary>
        /// <param name="events">Events to remove from the map. <see cref="MarkerEvent"/></param>
        /// <returns></returns>
        public async ValueTask Remove(IEnumerable<MarkerEvent> events)
        {
            await interop.Events.Markers.Remove(instance, events);
        }

        #endregion

        #region StyleControl Events

        /// <summary>
        /// <inheritdoc cref="IAtlasStyleControlEvents.Add{T}(DotNetObjectReference{T}, Map, IEnumerable{StyleControlEvent})"/>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dotNetRef">The same <see cref="DotNetObjectReference{TValue}"/> used to create the map.</param>
        /// <param name="events">Events to add to the map. <see cref="StyleControlEvent"/></param>
        /// <returns></returns>
        public async ValueTask Add<T>(DotNetObjectReference<T> dotNetRef, IEnumerable<StyleControlEvent> events) where T : class
        {
            await interop.Events.StyleControl.Add(dotNetRef, instance, events);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasStyleControlEvents.Remove(Map, IEnumerable{StyleControlEvent})"/>
        /// </summary>
        /// <param name="events">Events to remove from the map. <see cref="StyleControlEvent"/></param>
        /// <returns></returns>
        public async ValueTask Remove(IEnumerable<StyleControlEvent> events)
        {
            await interop.Events.StyleControl.Remove(instance, events);
        }

        #endregion
    }
}
