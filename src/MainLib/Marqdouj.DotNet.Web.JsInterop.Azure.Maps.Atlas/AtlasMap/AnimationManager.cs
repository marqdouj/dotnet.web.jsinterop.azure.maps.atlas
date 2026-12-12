using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Animations;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Common;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Events.Definitions;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Sources;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules.Animations;
using Microsoft.JSInterop;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.AtlasMap
{
    /// <summary>
    /// A manager for the map's animations.
    /// </summary>
    public sealed class AnimationManager
    {
        private readonly IAtlasInterop interop;
        private readonly Map instance;

        internal AnimationManager(IAtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
            PlayableAnimation = new PlayableAnimationManager(interop, instance);
            RoutePathAnimation = new RoutePathAnimationManager(interop, instance);
        }

        /// <summary>
        /// <see cref="PlayableAnimationManager"/>
        /// </summary>
        public PlayableAnimationManager PlayableAnimation { get; }

        /// <summary>
        /// <see cref="RoutePathAnimationManager"/>
        /// </summary>
        public RoutePathAnimationManager RoutePathAnimation { get; }

        /// <summary>
        /// <inheritdoc cref="IAtlasAnimations.ExtractRoutePoints(IJSObjectReference, string?, bool)"/>
        /// </summary>
        /// <param name="shapes">The JavaScript object containing the route shapes.</param>
        /// <param name="timestampProperty">The name of the property that contains the timestamp for each feature. If not specified, defaults to `_timestamp`.</param>
        /// <param name="getReference">If true, returns an <see cref="IJSObjectReference"/> to the data. otherwise, returns the data directly.</param>
        /// <returns>Feature{Point, any}[] or <see cref="IJSObjectReference"/> to the data.</returns>
        public async ValueTask<object> ExtractRoutePoints(IJSObjectReference shapes, string? timestampProperty, bool getReference = true)
        {
            return await interop.Animations.ExtractRoutePoints(shapes, timestampProperty, getReference);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasAnimations.GetEasingNames"/>
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async ValueTask<List<string>> GetEasingNames()
        {
            return await interop.Animations.GetEasingNames();
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasAnimations.MoveAlongRoute{T}(DotNetObjectReference{T}, Map, object, object?, RoutePathAnimationOptions?, IEnumerable{AnimationEvent}?)"/>
        /// </summary>
        /// <typeparam name="T">The type of the class that receives .NET callback notifications.</typeparam>
        /// <param name="dotNetRef">The reference to the .NET object that receives callback notifications.</param>
        /// <param name="map">The map on which the animation runs.</param>
        /// <param name="route">Feature{Point, any}[] or its <see cref="IJSObjectReference"/>.</param>
        /// <param name="shape"><see cref="IJSObjectReference"/> to a Shape or HTMLMarker.</param>
        /// <param name="options"><see cref="RoutePathAnimationOptions"/></param>
        /// <param name="events"><see cref="AnimationEvent"/></param>
        /// <returns><see cref="IJSObjectReference"/> to a RoutePathAnimation</returns>
        public async ValueTask<IJSObjectReference> MoveAlongRoute<T>(DotNetObjectReference<T> dotNetRef, Map map, object route, object? shape = null, RoutePathAnimationOptions? options = null, IEnumerable<AnimationEvent>? events = null) where T : class
        {
            return await interop.Animations.MoveAlongRoute(dotNetRef, map, route, shape, options, events);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasAnimations.SetCoordinates(Map, DataSource, string, object, PlayableAnimationOptions?, bool)"/>
        /// </summary>
        /// <param name="dataSource">The data source that contains the shape.</param>
        /// <param name="shapeId">The identifier of the shape to update.</param>
        /// <param name="newCoordinates">The new coordinates of the shape. Must be the same dimension as required by the shape or suitable subset will be picked.</param>
        /// <param name="options"><see cref="PlayableAnimationOptions"/> or <see cref="PathAnimationOptions"/> or <see cref="MapPathAnimationOptions"/></param>
        /// <param name="getReference">If true, an <see cref="IMapObjectReference"/> to the PlayableAnimation will be returned.</param>
        /// <returns><see cref="IMapObjectReference"/> to a PlayableAnimation or null.</returns>
        public async ValueTask<IMapObjectReference?> SetCoordinates(DataSource dataSource, string shapeId, object newCoordinates, PlayableAnimationOptions? options, bool getReference = false)
        {
            return await interop.Animations.SetCoordinates(instance, dataSource, shapeId, newCoordinates, options, getReference);
        }
    }

    /// <summary>
    /// A manager for the map's playable animations.
    /// </summary>
    public sealed class PlayableAnimationManager 
    {
        private readonly IAtlasInterop interop;
        private readonly Map instance;

        internal PlayableAnimationManager(IAtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPlayableAnimation.DisposeAnimation(IJSObjectReference)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public async ValueTask DisposeAnimation(IJSObjectReference animation)
        {
            await interop.Animations.PlayableAnimation.DisposeAnimation(animation);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPlayableAnimation.GetDuration(IJSObjectReference)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public async ValueTask<double> GetDuration(IJSObjectReference animation)
        {
            return await interop.Animations.PlayableAnimation.GetDuration(animation);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPlayableAnimation.GetOptions(IJSObjectReference)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public async ValueTask<PlayableAnimationOptions> GetOptions(IJSObjectReference animation)
        {
            return await interop.Animations.PlayableAnimation.GetOptions(animation);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPlayableAnimation.IsPlaying(IJSObjectReference)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public async ValueTask<bool> IsPlaying(IJSObjectReference animation)
        {
            return await interop.Animations.PlayableAnimation.IsPlaying(animation);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPlayableAnimation.Pause(IJSObjectReference)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public async ValueTask Pause(IJSObjectReference animation)
        {
            await interop.Animations.PlayableAnimation.Pause(animation);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPlayableAnimation.Play(IJSObjectReference)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public async ValueTask Play(IJSObjectReference animation)
        {
            await interop.Animations.PlayableAnimation.Play(animation);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPlayableAnimation.Reset(IJSObjectReference)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public async ValueTask Reset(IJSObjectReference animation)
        {
            await interop.Animations.PlayableAnimation.Reset(animation);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPlayableAnimation.SetOptions(IJSObjectReference, PlayableAnimationOptions)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public async ValueTask SetOptions(IJSObjectReference animation, PlayableAnimationOptions options)
        {
            await interop.Animations.PlayableAnimation.SetOptions(animation, options);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasPlayableAnimation.Stop(IJSObjectReference)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public async ValueTask Stop(IJSObjectReference animation)
        {
            await interop.Animations.PlayableAnimation.Stop(animation);
        }
    }

    /// <summary>
    /// A manager for the map's route path animations.
    /// </summary>
    public sealed class RoutePathAnimationManager
    {
        private readonly IAtlasInterop interop;
        private readonly Map instance;

        internal RoutePathAnimationManager(IAtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasRoutePathAnimation.DisposeAnimation(IJSObjectReference)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public async ValueTask DisposeAnimation(IJSObjectReference animation)
        {
            await interop.Animations.RoutePathAnimation.DisposeAnimation(animation);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasRoutePathAnimation.GetDuration(IJSObjectReference)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public async ValueTask<double> GetDuration(IJSObjectReference animation)
        {
            return await interop.Animations.RoutePathAnimation.GetDuration(animation);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasRoutePathAnimation.GetOptions(IJSObjectReference)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public async ValueTask<RoutePathAnimationOptions> GetOptions(IJSObjectReference animation)
        {
            return await interop.Animations.RoutePathAnimation.GetOptions(animation);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasRoutePathAnimation.GetPath(IJSObjectReference, bool)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <param name="getReference"></param>
        /// <returns></returns>
        public async ValueTask<object> GetPath(IJSObjectReference animation, bool getReference)
        {
            return await interop.Animations.RoutePathAnimation.GetPath(animation, getReference);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasRoutePathAnimation.GetTimeSpan(IJSObjectReference)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public async ValueTask<AnimationTimeSpan> GetTimeSpan(IJSObjectReference animation)
        {
            return await interop.Animations.RoutePathAnimation.GetTimeSpan(animation);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasRoutePathAnimation.IsPlaying(IJSObjectReference)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public async ValueTask<bool> IsPlaying(IJSObjectReference animation)
        {
            return await interop.Animations.RoutePathAnimation.IsPlaying(animation);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasRoutePathAnimation.Pause(IJSObjectReference)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public async ValueTask Pause(IJSObjectReference animation)
        {
            await interop.Animations.RoutePathAnimation.Pause(animation);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasRoutePathAnimation.Play(IJSObjectReference)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public async ValueTask Play(IJSObjectReference animation)
        {
            await interop.Animations.RoutePathAnimation.Play(animation);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasRoutePathAnimation.Reset(IJSObjectReference)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public async ValueTask Reset(IJSObjectReference animation)
        {
            await interop.Animations.RoutePathAnimation.Reset(animation);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasRoutePathAnimation.SetOptions(IJSObjectReference, RoutePathAnimationOptions)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public async ValueTask SetOptions(IJSObjectReference animation, RoutePathAnimationOptions options)
        {
            await interop.Animations.RoutePathAnimation.SetOptions(animation, options);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasRoutePathAnimation.Stop(IJSObjectReference)"/>
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public async ValueTask Stop(IJSObjectReference animation)
        {
            await interop.Animations.RoutePathAnimation.Stop(animation);
        }
    }
}
