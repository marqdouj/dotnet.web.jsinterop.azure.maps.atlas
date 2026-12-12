using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models;
using Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.ImageSprite;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.AtlasMap
{
    /// <summary>
    /// A manager for the map's image sprite.
    /// </summary>
    public sealed class ImageSpriteManager
    {
        private readonly IAtlasInterop interop;
        private readonly Map instance;

        internal ImageSpriteManager(IAtlasInterop interop, Map instance)
        {
            this.interop = interop;
            this.instance = instance;
        }

        /// <summary>
        /// Creates an image sprite from an image template.
        /// </summary>
        /// <param name="templateDef">The image template used to create the sprite.</param>
        /// <param name="removeExisting"><see langword="true"/> to remove an existing sprite before creation; otherwise, <see langword="false"/>.</param>
        /// <returns><see langword="true"/> when the sprite is created successfully; otherwise, <see langword="false"/>.</returns>
        public async ValueTask<bool> CreateFromTemplate(ImageTemplate templateDef, bool removeExisting = false)
        {
            return await interop.ImageSprite.CreateFromTemplate(instance, templateDef, removeExisting);
        }

        /// <summary>
        /// Determines whether an image for the specified template is available.
        /// </summary>
        /// <param name="templateDef">The image template to check.</param>
        /// <returns><see langword="true"/> when the image is available; otherwise, <see langword="false"/>.</returns>
        public async ValueTask<bool> HasImage(ImageTemplate templateDef)
        {
            return await interop.ImageSprite.HasImage(instance, templateDef);
        }

        /// <summary>
        /// Determines whether an image with the specified identifier exists in the image sprite.
        /// </summary>
        /// <param name="id">The identifier of the image to check.</param>
        /// <returns><see langword="true"/> if the image exists; otherwise, <see langword="false"/>.</returns>
        public async ValueTask<bool> HasImage(string id)
        {
            return await interop.ImageSprite.HasImage(instance, id);
        }

        /// <summary>
        /// Adds an image to the map image sprite.
        /// </summary>
        /// <param name="id">The unique identifier for the image.</param>
        /// <param name="icon">The image data or URL.</param>
        /// <param name="meta">The optional metadata associated with the image.</param>
        /// <param name="removeExisting">Whether to remove an existing image with the same identifier.</param>
        /// <returns></returns>
        public async ValueTask Add(string id, string icon, StyleImageMetadata? meta = null, bool removeExisting = false)
        {
            await interop.ImageSprite.Add(instance, id, icon, meta, removeExisting);
        }

        /// <summary>
        /// Clears all images from the image sprite.
        /// </summary>
        /// <returns></returns>
        public async ValueTask Clear()
        {
            await interop.ImageSprite.Clear(instance);
        }

        /// <summary>
        /// Gets the identifiers of all images in the image sprite.
        /// </summary>
        /// <returns></returns>
        public async ValueTask<List<string>> GetImageIds()
        {
            return await interop.ImageSprite.GetImageIds(instance);
        }

        /// <summary>
        /// Removes the image sprite with the specified identifier.
        /// </summary>
        /// <param name="id">The identifier of the image sprite to remove.</param>
        /// <returns></returns>
        public async ValueTask Remove(string id)
        {
            await interop.ImageSprite.Remove(instance, id);
        }
    }
}
