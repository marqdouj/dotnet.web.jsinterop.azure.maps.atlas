
export interface JsError {
    name: string;
    message?: string;
    stack?: string;
    cause?: string;
}


export interface MapObjectReference {
    mapId: string;
    id?: string;
    type: string | undefined;
    category: MapObjectReferenceCategory;
    jsReference: any;
}

export enum EditAction {
    Update = 'Update',
    Replace = 'Replace',
}

export enum MapObjectReferenceCategory{
    Animation = "Animation",
    HtmlMarker = "HtmlMarker",
    MapSource = "MapSource",
    MapLayer = "MapLayer",
    MapControl = "MapControl",
    Popups = "Popups",
    Shape = "Shape"
}