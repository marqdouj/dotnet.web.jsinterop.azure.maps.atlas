import atlas from "azure-maps-control";
import { JsHelpers } from "./common/JsHelpers";
import { Logger, LogLevel } from "./common/Logger";
import { MapObjectReference, MapObjectReferenceCategory } from "./common";
import { MapEventTarget } from "./events";
import { MapHelpers } from "./common/MapHelpers";

export class Popups {
    public static add(map: atlas.Map, sources: PopupInfo[], getReferences: boolean = false): MapObjectReference[] {
        const eventName = "Popups.add";
        const results: MapObjectReference[] = [];
        const mapId = MapHelpers.getMapId(map);

        if (JsHelpers.hasNoElements(sources))
            return results;

        const popups = map.popups.getPopups();

        sources.forEach(info => {
            const item = this.#getInstance(map, info, popups, false);

            if (!item) {
                let popup = new atlas.Popup(info.options);
                (popup as any).id = info.id

                map.popups.add(popup);
                if (getReferences)
                    results.push(MapHelpers.createMapObjectReference(mapId, MapObjectReferenceCategory.Popups, MapEventTarget.Popup, popup, info.id));
            }
            else {
                Logger.logMapMessage(mapId, LogLevel.Warn, `${eventName}: Popup already exists.`, info);
            }
        });

        return results;
    }

    public static getReferences(map: atlas.Map, sources: PopupInfo[]): MapObjectReference[] {
        const mapId = MapHelpers.getMapId(map);
        const results: MapObjectReference[] = [];

        if (JsHelpers.hasNoElements(sources))
            return results;

        const popups = map.popups.getPopups();

        sources.forEach(info => {
            const popup = this.#getInstance(map, info.id, popups);
            const dnr = MapHelpers.createMapObjectReference(mapId, MapObjectReferenceCategory.Popups, MapEventTarget.Popup, popup, info.id);
            results.push(dnr);
        });

        return results;
    }

    public static isOpen(map: atlas.Map, source: any): boolean {
        const popup = this.#getInstance(map, source);
        return popup?.isOpen() ?? false;
    }

    public static remove(map: atlas.Map, sources: any[]): void {
        if (JsHelpers.hasNoElements(sources))
            return;

        const popups = map.popups.getPopups();

        sources.forEach(source => {
            const popup = this.#getInstance(map, source, popups);
            if (popup) {
                map.popups.remove(popup);
            }
        });
    }

    static show(map: atlas.Map, sources: any[], open: boolean) {
        if (JsHelpers.hasNoElements(sources))
            return;

        const popups = map.popups.getPopups();

        sources.forEach(source => {
            const popup = this.#getInstance(map, source, popups);
            
            if (popup) {
                if (open)
                    popup.open();
                else
                    popup.close();
            }
        });
    }

    // #region Hover Popup
    public static addHoverPopup(map: atlas.Map, layerId: string, info: PopupInfo, placeholders: string[], getReference: boolean = false) {
        const mapId = MapHelpers.getMapId(map);
        const lyr = map.layers.getLayerById(layerId);

        if (!lyr) {
            Logger.logMapMessage(mapId, LogLevel.Error, `addHoverPopup: layer does not exist where id = '${layerId}'.`);
            return;
        }

        let popup = this.#getInstance(map, info.id, undefined, false);
        if (!popup) {
            this.add(map, [info]);
            popup = this.#getInstance(map, info.id);
        }

        if (!popup) {
            Logger.logMapMessage(mapId, LogLevel.Error, `addHoverPopup: popup was not created or can't be found where popup id = '${info.id}'.`);
            return;
        }

        //Close the popup when the mouse leaves the shape.
        map.events.add('mouseleave', lyr, () => this.#closeSymbolHovered(popup));

        /*
        * Open the popup on hoverEvent or touchstart on the symbol layer.
        */
        const hoverEvent: any = info.hoverEvent ?? "mouseenter";
        map.events.add(hoverEvent, lyr, (e: atlas.MapMouseEvent) => this.#symbolHovered(e, mapId, info, popup, placeholders));
        map.events.add('touchstart', lyr, (e: atlas.MapTouchEvent) => this.#symbolHovered(e, mapId, info, popup, placeholders));

        if (getReference) {
            return MapHelpers.createMapObjectReference(mapId, MapObjectReferenceCategory.Popups, MapEventTarget.Popup, popup, info.id);
        }
    }

    static #closeSymbolHovered(popup: atlas.Popup | undefined) {
        if (popup) {
            popup.close();
        }
    }

    static #symbolHovered(e: atlas.MapMouseEvent, mapId: string, info: PopupInfo, popup: atlas.Popup | undefined, placeholders: string[]) {
        const eventName = "Popups.symbolHovered";

        if (!popup) {
            Logger.logMapMessage(mapId, LogLevel.Error, `${eventName}: popup is undefined where popup id = '${info.id}'.`);
            return;
        }

        //Make sure the event occurred on a shape feature.
        if (e.shapes && e.shapes.length > 0) {
            const shape = e.shapes[0];
            const properties = (shape as any).getProperties();
            const position = (shape as any).getCoordinates();

            let content = info.options.content as string ?? "";
            let canShow = false;

            if (JsHelpers.isEmptyOrNull(content)) {
                const tooltipText = properties.tooltip ?? properties.description;
                if (JsHelpers.isNotEmptyOrNull(tooltipText)) {
                    content = `<div style="padding:5px;border-radius:6px;background-color:black;color:white">${tooltipText}</div>`;
                    canShow = true;
                }
            }
            else {
                let updated = content;
                if (JsHelpers.hasStringIndexSignature(properties)) {
                    placeholders.forEach((key) => {
                        const name = `{${key}}`;
                        if (updated.includes(name)) {
                            let value = JsHelpers.getNestedProperty(properties, key)?.toString();

                            if (JsHelpers.isEmptyOrNull(value) && name === '{longitude}')
                                value = position[0].toFixed(8);

                            if (JsHelpers.isEmptyOrNull(value) && name === '{latitude}')
                                value = position[1].toFixed(8);

                            if (JsHelpers.isNotEmptyOrNull(value))
                                canShow = true;

                            updated = updated.replace(name, value ?? "");
                        }
                    });
                }
                content = updated;
            }

            popup.setOptions({
                content: content,
                position: position,
            });

            //Open the popup.
            if (canShow)
                popup.open();
        }
    }


    // #endregion

    // #region Options

    public static getOptions(map: atlas.Map, source: any): atlas.PopupOptions | undefined {
        const popup = this.#getInstance(map, source);
        return popup?.getOptions();
    }

    public static setOptions(map: atlas.Map, source: any, options?: atlas.PopupOptions): void {
        const popup = this.#getInstance(map, source);
        popup?.setOptions(options);
    }

    // #endregion

    static #getInstance(map: atlas.Map, source: any, popups?: atlas.Popup[], logIfNotFound: boolean = true): atlas.Popup | undefined {
        const eventName = "Popups.#getPopupFromSource";

        let popup: atlas.Popup | undefined;

        if (source instanceof atlas.Popup) {
            popup = source;
        }
        else {
            const id = MapHelpers.getSourceId(source);
            popups ??= map.popups.getPopups();
            popup = popups.findLast(item => JsHelpers.hasId(item, id));
        }

        if (!popup && logIfNotFound) {
            const mapId = MapHelpers.getMapId(map);
            Logger.logMessage(mapId, LogLevel.Warn, `${eventName}: Popup not found.`, source);
        }

        return popup;
    }
}

export interface PopupInfo {
    id: string;
    options: atlas.PopupOptions;
    hoverEvent?: string;
}
