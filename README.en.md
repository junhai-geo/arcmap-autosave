# AutoSave108 — Automatic saving for ArcMap 10.8

[中文说明](README.md) · [Download v1.0.0](https://github.com/junhai-geo/arcmap-autosave/releases/tag/v1.0.0) · [Report an issue](https://github.com/junhai-geo/arcmap-autosave/issues) · [MIT](LICENSE)

A native C# / ArcObjects add-in for **Windows and ArcGIS Desktop (ArcMap) 10.8**. It starts automatically, saves on a configurable schedule, and can write copies of untitled maps without a Save As dialog. The toolbar and settings UI are in Chinese. This is not an ArcGIS Pro add-in.

**v1.0.0 is a prerelease.** Local compilation, configuration tests and package checks are covered. Existing local logs confirm startup, interval changes and pause/resume. End-to-end scheduled writes, recovery and edit-session behavior still require runtime validation. See [validation details](docs/yushang_validation.md).

## Features

- Automatic startup; default interval: 5 minutes, configurable from 1 to 120.
- Presets: 1, 2, 3, 5, 10, 15, 30 and 60 minutes; pause/resume and Save Now.
- Saves named MXDs in place; optionally retains post-save copies.
- Copies untitled documents when the active data frame has layers; blank untitled maps are skipped by the timer.
- Uses backup copies for files carrying the read-only attribute.
- Defers timed saves by 10 seconds during detected modal dialogs, mouse-button presses or unfinished edit sketches.
- Retention: 1–30 files per filename-prefix group, default 5.
- Optional feature-edit saving, disabled by default; local logs and status display.

The timer checks every 5 seconds on the ArcMap UI thread. Large saves can temporarily block the UI; this is not an asynchronous background-save engine.

## Install

1. Download `AutoSave108.esriAddIn` from the [release page](https://github.com/junhai-geo/arcmap-autosave/releases/tag/v1.0.0), not the source ZIP.
2. Save your work, close ArcMap and double-click the package to install through Esri's utility.
3. Restart ArcMap 10.8. Check **Customize → Add-In Manager** and enable the **自动保存工具** toolbar if needed.
4. Open a disposable test MXD, make a visible change, select a 1-minute interval and finish any sketches/close dialogs. Wait one full interval plus about 5 seconds.
5. Check the log and file timestamp, then reopen the MXD to verify the saved content. Restore your preferred interval afterward.

For untitled maps, add a test layer to the active data frame and verify the resulting copy in the backup folder. Manual Save Now can also create a blank-map copy.

If installation fails, check the ArcMap version, package file association and organizational add-in policy. See [Esri's add-in documentation](https://desktop.arcgis.com/en/arcobjects/latest/net/AdvancedConcepts.htm). Uninstall through Add-In Manager and restart ArcMap; settings and backups remain.

## Settings and recovery

- Configuration: `%APPDATA%\ArcGIS108AutoSave\config.xml`.
- Log: `%APPDATA%\ArcGIS108AutoSave\autosave.log`; approximately 512 KiB rotation to `.old`.
- Backups: `ArcGIS\AutoSaveBackups` under the Windows Documents known folder; configurable in the UI.
- Defaults: startup enabled, timer enabled, untitled copies enabled, named rolling copies disabled, feature-edit saving disabled, status messages enabled, 5 copies retained.
- If auto-start is enabled, restarting ArcMap resumes saving even if previously paused. Disable auto-start as well to retain a paused state.

An MXD stores map configuration and data references, **not the datasets** ([Esri documentation](https://desktop.arcgis.com/en/arcmap/10.7/map/working-with-arcmap/saving-a-map.htm)). Relative references may need repair when opening a backup elsewhere. Copy a selected backup outside the retention folder before opening and saving it as your working document.

## Important behavior

- Normal saves overwrite the original MXD. Rolling copies are made **after** saving, not before.
- Feature-edit saving stops and restarts the edit session and may clear undo/redo history. Enterprise/versioned editing has not been validated.
- Save Now does not use the timed-save busy checks. Untitled-map detection checks only the active data frame, not every frame or layout element.
- Same-named documents and multiple untitled maps share prefix-based retention. Second-resolution names can collide across simultaneous saves/instances.
- File permission errors other than the read-only attribute are logged; backup fallback is not guaranteed for all write failures.
- Remove personal paths and dataset names from logs before posting issues.

## Build and test

Requires Windows PowerShell 5.1, the .NET Framework C# compiler and locally installed ArcGIS 10.8 .NET assemblies. References use GAC version `10.8.0.0`; no Esri assemblies are downloaded or redistributed. Other ArcGIS versions, including 10.8.1/10.8.2, are unverified.

```powershell
git clone https://github.com/junhai-geo/arcmap-autosave.git
cd arcmap-autosave
powershell -NoProfile -ExecutionPolicy Bypass -File .\yushang_build.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File .\yushang_verify.ps1 -YushangPackage
```

Expected: `BUILD PASS`, `CONFIG PASS`, `MANIFEST PASS`, `PACKAGE PASS`. Output: `AutoSave108.esriAddIn`. Build-only is the default: no installation, app shutdown or user-configuration writes.

If registry discovery fails, pass `-YushangArcGISHome 'C:\Program Files (x86)\ArcGIS\Desktop10.8'`. Missing references require the matching ArcGIS .NET components. Add `-YushangInstall` to install explicitly. The legacy `build_and_install.ps1` regenerates icons and installs by default; use `-YushangBuildOnly` to skip installation.

Without ArcGIS, run `yushang_verify.ps1` without `-YushangPackage` for configuration and manifest checks only. This does not test ArcMap runtime behavior.

## Contributing and license

Issues and pull requests are welcome. Include the exact ArcMap version, reproduction steps, expected/actual results and sanitized logs. Prefix new project-owned identifiers with `yushang`; preserve existing ArcGIS IDs and serialized configuration fields.

Original code and generated icons are MIT-licensed. ArcGIS/ArcMap/ArcObjects belong to Esri; their proprietary binaries are not distributed here. This is an independent project, not an official Esri add-in. Initial development was assisted by Gemini/Antigravity; open-source preparation was assisted by Codex. Private chats, datasets and local logs are excluded.
