using Microsoft.JSInterop;
using System.Text.Json.Serialization;

namespace Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas.Models.Common
{
    /// <summary>
    /// <see cref="IJSObjectReference"/> Wrapper to an atlas map object.
    /// Ensure this object is disposed when done using the reference.
    /// </summary>
    public interface IMapObjectReference : IAsyncDisposable
    {
        /// <summary>
        /// <see cref="JsInteropIdBase.Id"/>
        /// </summary>
        string Id { get; }

        /// <summary>
        /// <see cref="IJSObjectReference"/> to the atlas map object.
        /// If null, then the map object was not found.
        /// </summary>
        IJSObjectReference? JsReference { get; }

        /// <summary>
        /// <see cref="Map.MapId"/>
        /// </summary>
        string MapId { get; }

        /// <summary>
        /// The type of map object.
        /// </summary>
        string? Type { get; }

        /// <summary>
        /// The category of an Azure Maps object reference.
        /// </summary>
        string? Category { get; }

        /// <summary>
        /// The typed category of an Azure Maps object reference.
        /// </summary>
        MapObjectReferenceCategory CategoryT { get; }
    }

    internal class MapObjectReference : IAsyncDisposable, IMapObjectReference
    {
        public string MapId { get; set; } = default!;

        public string Id { get; set; } = default!;

        public string? Category { get; set; }

        [JsonIgnore]
        public MapObjectReferenceCategory CategoryT => Enum.TryParse<MapObjectReferenceCategory>(Category, true, out var result) ? result : MapObjectReferenceCategory.Undefined;

        public string? Type { get; set; }

        public IJSObjectReference? JsReference { get; set; } 

        public async ValueTask DisposeAsync()
        {
            if (JsReference != null)
            {
                await JsReference.DisposeAsync();
                JsReference = null;
            }
        }
    }

    /// <summary>
    /// The category of an Azure Maps object reference.
    /// </summary>
    public enum MapObjectReferenceCategory
    {
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
        Undefined,
        Animation,
        HtmlMarker,
        MapSource,
        MapLayer,
        MapControl,
        Popups,
        Shape,
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    }

    /// <summary>
    /// 
    /// </summary>
    public static class MapObjectReferenceExtensions
    {
        /// <summary>
        /// Disposes all items.
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public static async Task DisposeItems(this IEnumerable<IMapObjectReference>? items)
        {
            if (items == null) return;

            foreach (var item in items)
                await item.DisposeAsync();
        }
    }
}
