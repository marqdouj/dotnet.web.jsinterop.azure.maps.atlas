import * as atlas from "azure-maps-control"
import { MapHelpers } from "../common/MapHelpers";
import { DataSource } from "../DataSource";

export class Search{
    public static async pointOfInterest(map: atlas.Map, source: any, query: string, radius: number, lat: number, lon: number, urlHeader?:string) {
        const eventName = "Search.pointOfInterest";
        const mapId = MapHelpers.getMapId(map);
        const ds = DataSource.getDataSourceFromSource(map, mapId, source, eventName, true);

        if (!ds)
            return;

        urlHeader ??= "https://atlas.microsoft.com/search/poi/json?api-version=1";
        const url = `${urlHeader}.0&query=${query}&lat=${lat}&lon=${lon}&radius=${radius}`;
        const ri = {
            headers: {
                "Subscription-Key": map.authentication.getToken()
            }
        };

        await fetch(url, ri as any)
            .then((response) => response.json())
            .then((response) => {
                const bounds: object[] = [];

                //Extract GeoJSON feature collection from the response and add it to the datasource
                const data = response.results.map((result: any) => {
                    const position: atlas.data.Position = [result.position.lon, result.position.lat];
                    bounds.push(position);
                    return new atlas.data.Feature(new atlas.data.Point(position), { ...result });
                });
                ds.add(data);
            });
    }
}