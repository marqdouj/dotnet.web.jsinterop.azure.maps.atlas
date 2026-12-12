using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Common;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Controls;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Modules;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.AtlasMap
{
    /// <summary>
    /// A manager for the map's controls.
    /// </summary>
    public sealed class ControlManager
    {
        private readonly IAtlasInterop interop;
        private readonly Map instance;

        internal ControlManager(IAtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasControls.Add(Map, IEnumerable{MapControl}, bool)"/>
        /// </summary>
        /// <param name="controls"></param>
        /// <returns></returns>
        public async ValueTask Add(IEnumerable<MapControl> controls)
        {
            await interop.Controls.Add(instance, controls, false);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasControls.Remove(Map, IEnumerable{MapControl})"/>
        /// </summary>
        /// <param name="controls"></param>
        /// <returns></returns>
        public async ValueTask Remove(IEnumerable<MapControl> controls)
        {
            await interop.Controls.Remove(instance, controls);
        }

        /// <summary>
        /// <inheritdoc cref="IAtlasControls.GetReferences(Map, IEnumerable{MapControl})"/>
        /// </summary>
        /// <param name="controls"></param>
        /// <returns></returns>
        public async ValueTask<List<IMapObjectReference>> GetControls(IEnumerable<MapControl> controls)
        {
            return await interop.Controls.GetReferences(instance, controls);
        }
    }
}
