using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Common;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Layers;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Spatial.Layers;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules;
using Microsoft.JSInterop;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.AtlasMap
{
    /// <summary>
    /// A manager for the map's layers.
    /// </summary>
    public sealed class LayerManager
    {
        private readonly IAtlasInterop interop;
        private readonly Map instance;

        internal LayerManager(IAtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
        }

        /// <summary>
        /// Adds one or more layers to the map.
        /// </summary>
        /// <param name="layers">The layers to add.</param>
        /// <returns></returns>
        public async ValueTask Add(IEnumerable<ILayer> layers)
        {
            await interop.Layers.Add(instance, layers, false);
        }

        /// <summary>
        /// Adds a layer to the map.
        /// </summary>
        /// <param name="layer">The layer to add.</param>
        /// <returns></returns>
        public async ValueTask Add(ILayer layer)
        {
            await interop.Layers.Add(instance, layer, false);
        }

        /// <summary>
        /// Clears all layers from the map.
        /// </summary>
        /// <returns></returns>
        public async ValueTask Clear()
        {
            await interop.Layers.Clear(instance);
        }

        /// <summary>
        /// Gets the options associated with a layer.
        /// </summary>
        /// <param name="layer">The layer to retrieve options for.</param>
        /// <returns></returns>
        public async ValueTask<LayerOptions?> GetOptions(ILayer layer)
        {
            return await interop.Layers.GetOptions(instance, layer.Type, layer);
        }

        /// <summary>
        /// Gets the options for a map layer.
        /// </summary>
        /// <param name="layerType">The type of the map layer.</param>
        /// <param name="id">The identifier of the map layer.</param>
        /// <returns></returns>
        public async ValueTask<LayerOptions?> GetOptions(LayerType layerType, string id)
        {
            return await interop.Layers.GetOptions(instance, layerType, id);
        }

        /// <summary>
        /// Gets map object references for the layers.
        /// </summary>
        /// <returns></returns>
        public async ValueTask<List<IMapObjectReference>> GetLayers()
        {
            return await interop.Layers.GetReferences(instance);
        }

        /// <summary>
        /// Gets map object references for the specified map layers.
        /// </summary>
        /// <param name="layers">The layers for which to retrieve references.</param>
        /// <returns></returns>
        public async ValueTask<List<IMapObjectReference>> GetLayers(IEnumerable<ILayer> layers)
        {
            return await interop.Layers.GetReferences(instance, layers);
        }

        /// <summary>
        /// Gets map object references for the specified layer identifiers.
        /// </summary>
        /// <param name="ids">The identifiers of the layers to retrieve.</param>
        /// <returns></returns>
        public async ValueTask<List<IMapObjectReference>> GetLayers(IEnumerable<string> ids)
        {
            return await interop.Layers.GetReferences(instance, ids);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasLayers.Move(Map, string, string?)"/>
        /// </summary>
        /// <param name="id">The identifier of the layer to move.</param>
        /// <param name="before">The identifier of the layer before which to place the layer, or null to move it to the end.</param>
        /// <returns></returns>
        public async ValueTask Move(string id, string? before)
        {
            await interop.Layers.Move(instance, id, before);
        }

        /// <summary>
        /// Removes the specified layers from the map.
        /// </summary>
        /// <param name="layers">The layers to remove.</param>
        /// <returns></returns>
        public async ValueTask Remove(IEnumerable<ILayer> layers)
        {
            await interop.Layers.Remove(instance, layers);
        }

        /// <summary>
        /// Removes the specified layer.
        /// </summary>
        /// <param name="layer">The layer to remove.</param>
        /// <returns></returns>
        public async ValueTask Remove(ILayer layer)
        {
            await interop.Layers.Remove(instance, layer);
        }

        /// <summary>
        /// Removes the specified layers.
        /// </summary>
        /// <param name="ids">The identifiers of the layers to remove.</param>
        /// <returns></returns>
        public async ValueTask Remove(IEnumerable<string> ids)
        {
            await interop.Layers.Remove(instance, ids);
        }

        /// <summary>
        /// Removes the layer with the specified identifier.
        /// </summary>
        /// <param name="id">The identifier of the layer to remove.</param>
        /// <returns></returns>
        public async ValueTask Remove(string id)
        {
            await interop.Layers.Remove(instance, id);
        }

        /// <summary>
        /// Sets the options for the specified layer.
        /// </summary>
        /// <typeparam name="TOptions">The layer options type.</typeparam>
        /// <param name="layer">The layer whose options to set.</param>
        /// <param name="options">The options to apply to the layer.</param>
        /// <returns></returns>
        public async ValueTask SetOptions<TOptions>(ILayer layer, TOptions options) where TOptions : LayerOptions
        {
            await interop.Layers.SetOptions(instance, layer, options);
        }

        /// <summary>
        /// Sets the options for the specified layer.
        /// </summary>
        /// <typeparam name="TOptions">The type of the layer options.</typeparam>
        /// <param name="id">The identifier of the layer.</param>
        /// <param name="options">The new options for the layer.</param>
        /// <returns></returns>
        public async ValueTask SetOptions<TOptions>(string id, TOptions options) where TOptions : LayerOptions
        {
            await interop.Layers.SetOptions(instance, id, options);
        }

        #region Spatial

        /// <summary>
        /// Adds the spatial layers to the map.
        /// </summary>
        /// <param name="layers"><see cref="SpatialLayer"/></param>
        /// <param name="getReferences">if true, returns references to the added layers</param>
        /// <returns></returns>
        public async ValueTask<List<IMapObjectReference>> Add(IEnumerable<SpatialLayer> layers, bool getReferences = false)
        {
            return await interop.Spatial.Layers.Add(instance, layers, getReferences);
        }

        /// <summary>
        /// Adds the spatial layer to the map.
        /// </summary>
        /// <param name="layer"><see cref="SpatialLayer"/></param>
        /// <param name="getReferences">if true, returns references to the added layers</param>
        /// <returns></returns>
        public async ValueTask<IMapObjectReference?> Add(SpatialLayer layer, bool getReferences = false)
        {
            return await interop.Spatial.Layers.Add(instance, layer, getReferences);
        }

        /// <summary>
        /// Gets the layer options.
        /// </summary>
        /// <param name="layerType"><see cref="SpatialLayerType"/></param>
        /// <param name="layer"><see cref="SpatialLayer"/>, SpatialLayer.Id, or <see cref="IJSObjectReference"/> to the spatial layer.</param>
        /// <returns></returns>
        public async ValueTask<object?> GetOptions(SpatialLayerType layerType, object layer)
        {
            return await interop.Spatial.Layers.GetOptions(instance, layerType, layer);
        }

        /// <summary>
        /// Sets the layer options.
        /// </summary>
        /// <param name="layer"><see cref="SpatialLayer"/>, SpatialLayer.Id, or <see cref="IJSObjectReference"/> to the layer.</param>
        /// <param name="options">The options assciated with the type of spatial layer</param>
        /// <returns></returns>
        public async ValueTask SetOptions(SpatialLayer layer, object options)
        {
            await interop.Spatial.Layers.SetOptions(instance, layer, options);
        }

        #endregion
    }
}
