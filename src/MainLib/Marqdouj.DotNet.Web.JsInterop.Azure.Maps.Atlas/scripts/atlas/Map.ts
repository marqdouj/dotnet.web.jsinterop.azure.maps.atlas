import * as atlas from "azure-maps-control"
import { JsHelpers } from "./common/JsHelpers";
import { EditAction } from "./common";

export class Map {
    public static isDisposed(map: atlas.Map) : boolean {
        return map.isDisposed;
    }

    // #region Camera
    public static getCamera(map: atlas.Map) {
        return map.getCamera();
    }

    public static setCamera(map: atlas.Map, cameraOptions?: any, cameraBoundsOptions?: any, animationOptions?: any) {
        let options: (atlas.CameraOptions | (atlas.CameraBoundsOptions & { pitch?: number, bearing?: number })) & atlas.AnimationOptions = {};

        cameraOptions = JsHelpers.removeNullish(cameraOptions) ?? {};
        cameraBoundsOptions = JsHelpers.removeNullish(cameraBoundsOptions) ?? {};
        animationOptions = JsHelpers.removeNullish(animationOptions) ?? {};

        //cameraOptions and cameraBoundsOptions are mutually exclusive.
        if (JsHelpers.isObjectNotEmptyOrNull(cameraOptions)) {
            options = { ...options, ...cameraOptions };
        }
        else if (JsHelpers.isObjectNotEmptyOrNull(cameraBoundsOptions)) {
            options = { ...options, ...cameraBoundsOptions };
        }

        if (JsHelpers.isObjectNotEmptyOrNull(animationOptions)) {
            options = { ...options, ...animationOptions };
        }

        options = JsHelpers.removeNullish(options);

        if (JsHelpers.isObjectNotEmptyOrNull(options)) {
            map.setCamera(options);
        }
    }
    // #endregion

    // #region Elevation

    public static enableElevation(map: atlas.Map, elevationSource: string | atlas.source.ElevationTileSource, exaggeration?: number): void {
        map.enableElevation(elevationSource, exaggeration);
    }

    public static disableElevation(map: atlas.Map) {
        map.disableElevation();
    }

    // #endregion

    // #region Language

    public static getLanguage() {
        return atlas.getLanguage();
    }

    public static setLanguage(language: string) {
        atlas.setLanguage(language);
    }

    // #endregion

    // #region Service
    public static getServiceOptions(map: atlas.Map): any {
        const options = map.getServiceOptions();
        return options;
    }

    public static setServiceOptions(map: atlas.Map, options: atlas.ServiceOptions | undefined, action: EditAction): void {
        if (!options) return;

        let updatedOptions = options;

        switch (action) {
            case EditAction.Replace:
                break;
            case EditAction.Update:
                updatedOptions = JsHelpers.removeNullish(updatedOptions);
                break;
        }

        map.setServiceOptions(updatedOptions);
    }
    // #endregion

    // #region Style
    public static getStyle(map: atlas.Map): any {
        const options = map.getStyle();

        return options;
    }

    public static setStyle(map: atlas.Map, options: atlas.StyleOptions | undefined, action: EditAction): void {
        if (!options) return;

        let updatedOptions = options;

        switch (action) {
            case EditAction.Replace:
                break;
            case EditAction.Update:
                updatedOptions = JsHelpers.removeNullish(updatedOptions);
                break;
        }

        const diff = action === EditAction.Update;
        map.setStyle(updatedOptions, diff);
    }
    // #endregion

    // #region Traffic
    public static getTraffic(map: atlas.Map): atlas.TrafficOptions | undefined {
        const options = map.getTraffic();
        return options;
    }

    public static setTraffic(map: atlas.Map, options: atlas.TrafficOptions | undefined, action: EditAction): void {
        if (!options) return;

        let updatedOptions = options;

        switch (action) {
            case EditAction.Replace:
                break;
            case EditAction.Update:
                updatedOptions = JsHelpers.removeNullish(updatedOptions);
                break;
        }

        map.setTraffic(updatedOptions);
    }
    // #endregion

    // #region UserInteraction
    public static getUserInteraction(map: atlas.Map): any {
        const options = map.getUserInteraction();
        return options;
    }

    public static setUserInteraction(map: atlas.Map, options: atlas.UserInteractionOptions | undefined, action: EditAction): void {
        if (!options) return;

        let updatedOptions = options;

        switch (action) {
            case EditAction.Replace:
                break;
            case EditAction.Update:
                updatedOptions = JsHelpers.removeNullish(updatedOptions);
                break;
        }

        map.setUserInteraction(updatedOptions);
    }
    // #endregion

    // #region View

    public static getView() {
        return atlas.getView();
    }

    public static setView(view: string) {
        atlas.setView(view);
    }

    // #endregion

    public static areTilesLoaded(map: atlas.Map): boolean {
        return map.areTilesLoaded();
    }

    public static clear(map: atlas.Map): void {
        map.clear();
    }

    public static getVersion(): string {
        return atlas.getVersion();
    }

    public static pixelsToPositions(map: atlas.Map, pixels: atlas.Pixel[]): atlas.data.Position[] {
        return map.pixelsToPositions(pixels);
    }

    public static positionsToPixels(map: atlas.Map, positions: atlas.data.Position[]): atlas.Pixel[] {
        return map.positionsToPixels(positions);
    }

    public static stop(map: atlas.Map): void {
        map.stop();
    }

    public static triggerRepaint(map: atlas.Map): void {
        map.triggerRepaint();
    }
}