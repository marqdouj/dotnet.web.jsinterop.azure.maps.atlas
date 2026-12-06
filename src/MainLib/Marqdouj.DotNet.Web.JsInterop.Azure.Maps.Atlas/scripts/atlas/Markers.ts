import atlas from "azure-maps-control";
import { MarkerEvents } from "../atlas";
import { JsHelpers } from "./common/JsHelpers";
import { MapObjectReference, MapObjectReferenceCategory } from "./common";
import { MapHelpers } from "./common/MapHelpers";

export class Markers {
    public static add(map: atlas.Map, markers?: HtmlMarker[]): void {
        if (JsHelpers.hasNoElements(markers))
            return;

        markers!.forEach(markerDef => {
            let options = { ...(markerDef as any).options };
            if (options.popup) {
                options.popup = new atlas.Popup(options.popup.options)
            }
            let marker = new atlas.HtmlMarker(options);
            (marker as any).id = markerDef.id;

            map.markers.add(marker);

            if (markerDef.togglePopupOnClick) {
                map.events.add('click', marker, () => {
                    marker.togglePopup();
                });
            }
        });
    }

    public static remove(map: atlas.Map, markers: HtmlMarker[]): void {
        if (JsHelpers.hasNoElements(markers))
            return;

        const sourceIds = markers.map(e => e.id);
        MarkerEvents.removeBySource(map, sourceIds)

        markers.forEach(markerDef => {
            let marker = Markers.#doGetMarker(map, markerDef.id);
            if (marker) {
                map.markers.remove(marker);
            }
        });
    }

    public static clear(map: atlas.Map) {
        map.markers.clear();
    }

    public static getMarkers(map: atlas.Map, ids: string[] | undefined): MapObjectReference[] {
        const mapId = MapHelpers.getMapId(map);
        const markers = map.markers.getMarkers();
        const results = markers.map(marker => {
            return MapHelpers.createMapObjectReference(mapId, MapObjectReferenceCategory.HtmlMarker, MapObjectReferenceCategory.HtmlMarker, marker);
        });
        
        if (ids) {
            return results.filter(result => result.id != null && ids.includes(result.id));
        }

        return results;
    }

    public static getMarker(map: atlas.Map, id: string | undefined): atlas.HtmlMarker | undefined {
        return this.#doGetMarker(map, id);
    }

    static #doGetMarker(map: atlas.Map, id: string | undefined): atlas.HtmlMarker | undefined {
        if (!id)
            return;

        const markers = map.markers.getMarkers();
        const marker = markers.findLast(value => JsHelpers.hasId(value, id));

        return marker;
    }
}

interface HtmlMarker {
    options: atlas.HtmlMarkerOptions;
    togglePopupOnClick: boolean;
    id: string;
}
