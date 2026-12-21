# dotnet.web.jsinterop.azure.maps.atlas
[![.NET](https://img.shields.io/badge/.NET-blueviolet.svg)](https://github.com/dotnet/aspnetcore)
[![MIT License](https://img.shields.io/github/license/marqdouj/dotnet.web.jsinterop.azure.maps.atlas?color=%230b0&style=flat-square)](https://github.com/marqdouj/dotnet.web.jsinterop.azure.maps.atlas/blob/master/LICENSE.txt)
[![NuGet](https://img.shields.io/badge/nuget-repo-blue?logo=nuget)](https://www.nuget.org/packages/Marqdouj.DotNet.Web.JsInterop.Azure.Maps.Atlas/)

# Overview
A .NET library for working with the [Azure Maps SDK](https://learn.microsoft.com/en-us/azure/azure-maps/how-to-use-map-control)
using [JS Interop](https://learn.microsoft.com/en-us/aspnet/core/blazor/javascript-interoperability/).

# Features
- `Scripts`. This library contains two types of scripts:
  - `Module (Default)`. This is the script used by the `AtlasInterop` class.
	- Requires no extra configuration by the user.
  - `Global`. This is the script used by the `AtlasGlobalInterop` class.
	- Requires adding the script in App.razor.
- `IAtlasInterop`. Map interop interactions using this interface.
  - `AtlasInterop`. The implementation of the `IAtlasInterop` interface that uses the module script.
  - `AtlasGlobalInterop`. The implementation of the `IAtlasInterop` interface that uses the global script.
  - [IJSObjectReference](https://learn.microsoft.com/en-us/dotnet/api/microsoft.jsinterop.ijsobjectreference).  Some methods may return a reference to a map object. 
  - `IMapObjectReference`. Some interop interactions return an `IMapObjectReference` wrapper class for the `IJSObjectReference`.
  - IMPORTANT! Any `IJSObjectReference` or `IMapObjectReference` must be disposed when you are done using it so the browser memory used for the reference is freed.
- `Map`. Class that implments `IMapObjectReference` for the `IJSObjectReference` to the atlas map.
- `MapInterop`. Class that wraps `IAtlasInterop` and a `Map` to provide a simpler API; which mimics (as closely as possible) the actual Azure Maps SDK API.
- `Custom JSInterop`. If required, you can create your own custom *.js scripts to work with the `IJSObjectReference` for the azure map instance.

## Demo
See the `Sandbox` project for a working example of the library in action.

## Components
- `MapContainer`. Helper component to display the map. Use is not required, but recommended for simple control of the map display.

## [Configuration](Documents/Configuration.md)

## [Build Solution](Documents/BuildSolution.md)

## [Release Notes (All)](Documents/ReleaseNotes.md)

## Release Notes (Current)
- ### `11.3.1` 
  - `Map Events`.
	- `load`. The `load` event is now automatically subscribed to when creating the map, as a 'once' event.
	- Whether to react to the `ready` or `load` event, depends on your use case.
	  - See [Best Practices](https://learn.microsoft.com/en-us/azure/azure-maps/web-sdk-best-practices#watch-the-maps-ready-event) 
	    for more information.
  - `IAtlasInterop`.
	- `IAtlasServices`. New interface for map services.
	  - `IAtlasSearch`. New interface for the Search API.
  - `MapInterop`.
	- `Services`. New API for map services.
  - `Popup`.
	- `HoverEvent`. New property. The mouse event to use to show the popup when adding it as a `hover` popup. Default is `mouseenter`.
  - `IAtlasPopups`.
	- `AddHoverPopup`.
	  - Default hover event was changed from `mousemove` to `mouseenter`. You can override this using the `Popup.HoverEvent` property.
	  - Nested properties and longitude/latitude are now supported for the popup. See the `Sandbox/SDK Tutorials/Search` page for an example.
