# VeraControl

## Original project

- Original repository: https://svn.code.sf.net/p/mp-plugins/code/trunk/plugins/VeraControl/
- Original author(s): Bart Eversdijk
- Licence: GNU GPL (stated in the source headers); no standalone licence file in the original repository.
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

VeraControl home automation plugin for MediaPortal 1.39 (x86 and x64).

Ported to **MediaPortal 1.39** and built for **x86 and x64**. The plugin assembly is
AnyCPU, so the same DLL runs in both clients.

## Installation

Ready-made package: `dist/VeraControl-1.1.3.0.mpe1` - install it from MediaPortal Configuration via
*Extensions -> File -> Install package*.

## Building

Requirements: Visual Studio Build Tools (MSBuild) and a MediaPortal 1.39
installation (`C:\Program Files\Team MediaPortal\MediaPortal` for the 64-bit
client, the x86 installation path for the 32-bit client).

```
msbuild VeraControl.csproj /t:Rebuild /p:Configuration=Release /p:Platform=AnyCPU ^
  /p:MediaPortalInstallPath="C:\Program Files\Team MediaPortal\MediaPortal\"
```

## Status

* builds against MediaPortal 1.39 (Release) with 0 errors
* window 1972 opens and renders the Vera Control layout, section selector, Scenes panel and status area in the MediaPortal 1.39 Titan test client (no Vera controller configured)
* package passes release preflight and portable client smoke test

Origin and licence: see `NOTICE.md`.

## Skins

The package ships only the plugin payload and no `%Skin%` files. The maintained
MediaPortal 1.39 skins carry this plugin's layouts and media.

## Changes

### 1.1.3.0 (2026-12-26)

- The connection error dialog (`NoConnection`) is now shown on the MediaPortal main thread via `GUIWindowManager.SendThreadCallbackAndWait`. The method is called from the worker thread started in `Render()`; creating the `GUIDialogText` there loaded the dialog skin on the wrong thread and threw a NullReferenceException in `SetHeading`, which ended the MediaPortal process (Avalon, Titan on x64/x86). That worker thread is now a background thread so it cannot delay process exit while waiting for the callback.

### 1.1.2.0 (2026-12-26)

- The window class overrides `GetModuleName()`, so MediaPortal no longer
  resolves the missing language string 101972 (`#currentmodule` lookup) when
  the plugin window opens.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (VeraControl, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![VeraControl - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![VeraControl - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![VeraControl - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![VeraControl - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
