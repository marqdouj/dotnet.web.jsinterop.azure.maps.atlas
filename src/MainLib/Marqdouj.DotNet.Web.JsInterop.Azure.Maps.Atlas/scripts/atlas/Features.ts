import * as atlas from "azure-maps-control"
import { JsHelpers } from "./common/JsHelpers";
import { MapObjectReference, MapObjectReferenceCategory } from "./common";
import { DataSource } from "./DataSource";
import { Logger, LogLevel } from "./common/Logger";
import { MapHelpers } from "./common/MapHelpers";

export class Features {
    public static add(map: atlas.Map, source: any, features: any[], replace: boolean = false, getReferences: boolean = false): MapObjectReference[] {
        const eventName = "Features.add";
        const mapId = MapHelpers.getMapId(map);
        const results: MapObjectReference[] = [];
        const ds = DataSource.getDataSourceFromSource(map, mapId, source, eventName, true);

        if (ds) {
            features.forEach((mf) => {
                const id = MapHelpers.getSourceId(mf);
                let item: any;

                if (JsHelpers.isNotEmptyOrNull(id)) {
                    item = ds.getShapeById(id!);
                    if (replace) {
                        ds.removeById(id as any);
                    }
                }

                if (!item) {
                    let shape = new atlas.Shape(mf);
                    ds.add(shape);
                    if (getReferences)
                        results.push(MapHelpers.createMapObjectReference(mapId, MapObjectReferenceCategory.MapSource, "Shape", shape, shape.getId().toString()));
                }
                else {
                    Logger.logMapMessage(mapId, LogLevel.Warn, `${eventName}: Feature already exists where id = '${id}'.`);
                }
            });
        }

        return results;
    }

    public static setProperties(map: atlas.Map, source: any, shapeId: string, properties: any) {
        const eventName = "Features.setProperties";
        const mapId = MapHelpers.getMapId(map);
        const shape = DataSource.getShapeById(map, source, shapeId, false);

        if (shape instanceof atlas.Shape) {
            shape.setProperties(properties);
        }
        else {
            Logger.logMapMessage(mapId, LogLevel.Error, `${eventName}: shape not found where id = '${shapeId}'`, source);
            return;
        }
    }
}
