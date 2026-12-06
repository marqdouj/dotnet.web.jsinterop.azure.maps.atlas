import * as atlas from "azure-maps-control"
import { JsHelpers } from "./common/JsHelpers";
import { Logger, LogLevel } from "./common/Logger";
import { EditAction, MapObjectReference, MapObjectReferenceCategory } from "./common";
import { BoundingBox } from "./data/BoundingBox";
import { MapHelpers } from "./common/MapHelpers";

export class DataSource {
    public static clear(map: atlas.Map, sources: any[]) {
        const eventName = "DataSource.clear";
        const mapId = MapHelpers.getMapId(map);

        if (JsHelpers.hasNoElements(sources))
            return;

        sources.forEach((source) => {
            const ds = this.getDataSourceFromSource(map, mapId, source, eventName, true);
            ds?.clear();
        });
    }

    public static getShapeById(map: atlas.Map, source: any, shapeId: string, getReference: boolean = true) {
        const eventName = "DataSource.getShapeById";
        const mapId = MapHelpers.getMapId(map);
        const ds = this.getDataSourceFromSource(map, mapId, source, eventName, true);
        const shape = ds?.getShapeById(shapeId);
        return getReference ? MapHelpers.createMapObjectReference(mapId, MapObjectReferenceCategory.MapSource, "Shape", shape, shapeId) : shape;
    }

    public static getShapeInfo(map: atlas.Map, source: any, shapeIds?: string[]) {
        const eventName = "DataSource.getShapeInfo";
        const mapId = MapHelpers.getMapId(map);
        const ds = this.getDataSourceFromSource(map, mapId, source, eventName, true);

        if (!ds) 
            return;

        let results: ShapeInfo[] = [];
        let shapes = ds.getShapes();

        if (shapes.length === 0)
            return results;

        if (shapeIds) {
            shapes = shapes.filter((s) => shapeIds.includes(s.getId().toString()));
        }

        results = shapes.map((p): ShapeInfo => ({
            id: p.getId().toString(),
            type: p.getType(),
            center: BoundingBox.getCenter(p.getBounds()),
            bounds: p.getBounds(),
            properties: p.getProperties()
        }));

        return results;
    }
    
    public static getShapes(map: atlas.Map, source: any, getReference: boolean = true) {
        const eventName = "DataSource.getShapes";
        const mapId = MapHelpers.getMapId(map);
        const ds = this.getDataSourceFromSource(map, mapId, source, eventName, true);
        const shapes = ds?.getShapes();

        return getReference ? MapHelpers.createMapObjectReference(mapId, MapObjectReferenceCategory.MapSource, "Shapes", shapes, ds?.getId()) : shapes;
    }

    public static getShapesById(map: atlas.Map, source: any, shapeIds: string[]): MapObjectReference[] {
        const eventName = "DataSource.getShapesById";
        const mapId = MapHelpers.getMapId(map);
        const ds = this.getDataSourceFromSource(map, mapId, source, eventName, true);

        if (!ds || !shapeIds) {
            return [];
        }

        const shapes = ds.getShapes().filter((s) => shapeIds.includes(s.getId().toString()));
        const results = shapes.map(shape => {
            return MapHelpers.createMapObjectReference(mapId, MapObjectReferenceCategory.Shape, MapObjectReferenceCategory.Shape, shape);
        });

        return results;
    }

    public static async importDataFromUrl(map: atlas.Map, source: any, url: string, zoomToBBox: boolean = false, padding?: any) : Promise<string> {
        const eventName = "DataSource.importDataFromUrl";
        const mapId = MapHelpers.getMapId(map);
        const ds = this.getDataSourceFromSource(map, mapId, source, eventName, true);

        if (ds) {
            await ds.importDataFromUrl(url);
            const shapes = ds.getShapes();

            if (zoomToBBox) {
                const bbox = BoundingBox.fromData(shapes);
                if (bbox) {
                    map.setCamera({
                        bounds: bbox,
                        padding: padding ?? 50
                    });
                }
            }

            return shapes.findLast((s) => s instanceof atlas.Shape)!.getId().toString();
        }

        return "";
    }

    public static getDataSourceFromSource(map: atlas.Map, mapId: string, source: any, eventName: string, logNotFound: boolean) {
        let ds: atlas.source.DataSource | undefined;

        if (source instanceof atlas.source.DataSource) {
            ds = source;
        }
        else {
            const id = MapHelpers.getSourceId(source);
            if (JsHelpers.isNotEmptyOrNull(id)) {
                const src = map.sources.getById(id!);
                if (src instanceof atlas.source.DataSource) {
                    ds = src;
                }
            }
        }

        if (!ds && logNotFound) {
            Logger.logMapMessage(mapId, LogLevel.Warn, `${eventName}: DataSource not found.`, source);
        }

        return ds;
    }

    // #region Options

    public static getOptions(map: atlas.Map, source: any) {
        const eventName = "DataSource.getOptions";
        const mapId = MapHelpers.getMapId(map);
        const ds = this.getDataSourceFromSource(map, mapId, source, eventName, true);

        return ds?.getOptions();
    }

    public static setOptions(map: atlas.Map, source: any, options: any, action: EditAction) {
        const eventName = "DataSource.getOptions";
        const mapId = MapHelpers.getMapId(map);
        const ds = this.getDataSourceFromSource(map, mapId, source, eventName, true);

        let updatedOptions = options;

        switch (action) {
            case EditAction.Replace:
                break;
            case EditAction.Update:
                updatedOptions = JsHelpers.removeNullish(updatedOptions);
                break;
        }

        ds?.setOptions(updatedOptions);
    }

    // #endregion

    public static toJson(map: atlas.Map, source: any, filename: string) {
        const eventName = "DataSource.toJson";
        const mapId = MapHelpers.getMapId(map);
        const ds = this.getDataSourceFromSource(map, mapId, source, eventName, true);
        let link: any;

        if (ds) {
            try {
                const content = JSON.stringify(ds.toJson());
                const blob = new Blob([content], { type: 'text/plain;charset=utf-8' });
                link = document.createElement('a');
                link.href = URL.createObjectURL(blob);
                link.download = filename;
                document.body.appendChild(link);
                link.click();
                document.body.removeChild(link);
                link = undefined;
            } catch (e: any) {
                if (link) {
                    document.body.removeChild(link);
                }
            }
        }
    }

    public static toJsonString(map: atlas.Map, source: any) {
        const eventName = "DataSource.ToJsonString";
        const mapId = MapHelpers.getMapId(map);
        const ds = this.getDataSourceFromSource(map, mapId, source, eventName, true);

        if (ds)
            return JSON.stringify(ds.toJson());
    }

    public static zoomToBBox(map: atlas.Map, source: any, padding?: any, shapeIDs?:string[]) {
        const eventName = "DataSource.ZoomToBBox";
        const mapId = MapHelpers.getMapId(map);
        const ds = this.getDataSourceFromSource(map, mapId, source, eventName, true);

        if (ds) {
            let shapes: atlas.Shape[] = [];

            if (JsHelpers.hasElements(shapeIDs)) {
                shapeIDs!.forEach((id) => {
                    const shape = ds.getShapeById(id);
                    if (shape)
                        shapes.push(shape);
                    else 
                        Logger.logMapMessage(mapId, LogLevel.Warn, `${eventName}: Shape with id ${id} not found in DataSource.`, source);
                });
            }

            if (shapes.length === 0) {
                shapes = ds.getShapes()
            }

            const bbox = BoundingBox.fromData(shapes);
            if (bbox) {
                map.setCamera({
                    bounds: bbox,
                    padding: padding ?? 50
                });
            }
        }
    }
}

type ShapeInfo = {
    id: string;
    type: string;
    center: atlas.data.Position | null;
    bounds: atlas.data.BoundingBox | null;
    properties: any;
}