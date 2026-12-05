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
  - `Global`. If desired, you can skip the `AtlasInterop` interactions and create you own custom interop scripts to work with the global script directly.
	- Requires adding the script in App.razor.
	- See the `Sandbox` Custom JSInterop demo on it's use.
- `AtlasInterop`. Map interop interactions are done using an instance of this class.
  - [IJSObjectReference](https://learn.microsoft.com/en-us/dotnet/api/microsoft.jsinterop.ijsobjectreference).  Some methods may return a reference to a map object. 
  - `IMapObjectReference`. Some interop interactions return an `IMapObjectReference` wrapper class for the `IJSObjectReference`.
  - IMPORTANT! Any `IJSObjectReference` or `IMapObjectReference` must be disposed when you are done using it so the browser memory used for the reference is freed.
- `Map`. Class that implments `IMapObjectReference` for the `IJSObjectReference` to the atlas map.
- `AtlasInterop.Factory` Create/Remove instances of the azure map instance referenced by the `Map` class;
- `MapInterop`. Class that wraps the `AtlasInterop` and `Map` classes to provide a simpler API; which mimics (as closely as possible) the actual Azure Maps SDK API.
  - This is a newer class and is recommended over using the `AtlasInterop` map interactions directly.
- `Custom JSInterop`. If required, you can create your own custom *.js scripts to work with the `IJSObjectReference` for the azure map instance.

## Demo
See the `Sandbox` project for a working example of the library in action.
NOTE: Currently, most of the demos are using `AtlasInterop` map interactions directly. The plan is to eventually change all these interactions to use the new `MapInterop` class.

## Components
- `MapContainer`. Helper component to display the map. Use is not required, but recommended for simple control of the map display.

## [Configuration](Documents/Configuration.md)

## [Build Solution](Documents/BuildSolution.md)

## [Release Notes (All)](Documents/ReleaseNotes.md)

## Release Notes (Current)
- ### `11.2.0`.
  - `IMapObjectReference`.
	- `Category`. New property the indicates a category for the reference.
	- `CategoryT`. New typed property that tries to parse the category into an enum.
  - `MapInterop`. New class that wraps the `AtlasInterop` and `Map` classes to provide a simpler API. Tries to mimic the Azure Maps JavaScript SDK as much as possible.
