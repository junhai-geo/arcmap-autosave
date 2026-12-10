# v1.1.0 — Custom second-level save intervals

For Windows and ArcMap 10.8. Prerelease. The default remains one save every 5 minutes; existing save and backup policies are unchanged.

## New features

- Configurable save intervals from **1 second to 24 hours**.
- Editable toolbar input: type `5s`, `10s`, `15`, `1.5minutes`, `1m30s`, `01:30` or `1h20m`, then press Enter.
- Dropdown presets: 10/30 seconds and 1/3/5/10/15/30 minutes, plus an entry to open custom settings.
- Separate hours, minutes and seconds fields in the settings dialog, with quick-fill buttons.
- Timer checks every second instead of every 5 seconds; detected busy operations defer saves by 2–5 seconds. Save duration and UI blocking can extend the actual interval.

## Fixes and compatibility

- Preserve minute-only legacy XML settings instead of replacing them with the default 300 seconds; migrate the original interval to seconds.
- Prevent oversized numeric input from overflowing into an unintended 1-second interval.
- Match full English unit names; reject zero, negative, non-finite and invalid colon-format input.
- Preserve unfinished toolbar input when save-state notifications arrive.
- Reject settings-dialog combinations longer than 24 hours.
- Retain the Add-In ID, configuration directory, backup locations and MIT license.

## Installation / upgrade

1. Download **AutoSave108.esriAddIn**, not the source archive.
2. Save your work, close ArcMap and double-click the package.
3. Restart ArcMap and confirm version **1.1.0** in Add-In Manager.
4. In a disposable test map, enter `10s` and press Enter. Check the log and backup, then reopen the copy to verify its content.
5. Keep your existing configuration. Bare numeric input means seconds.

The toolbar and settings UI remain in Chinese. This documentation update does not change the add-in UI or executable.

The attached **yushang_SHA256SUMS.txt** contains the package's SHA-256 checksum. To check the downloaded file:

```powershell
Get-FileHash .\AutoSave108.esriAddIn -Algorithm SHA256
```

## Validation scope

Local full compilation, **86,484 configuration/parser assertions**, manifest/assembly version checks and verification of all 7 package entries passed. The assertions include formatting/parsing round trips for every integer interval from 1 to 86,400 seconds; they are not actual ArcMap save cycles.

Untitled MXD files produced by the previous running instance were confirmed on disk. The new toolbar, second-level scheduling, reopened recovery and edit sessions have not completed end-to-end ArcMap regression testing, so this remains a **prerelease**. See the [validation record](https://github.com/junhai-geo/arcmap-autosave/blob/main/docs/yushang_validation.md).

Private chats, personal logs, map data, configuration instances and Esri SDK assemblies are not distributed. The v1.0.0 release remains available.

## Documentation language update

The repository documentation and GitHub release text are now in English. Version tags, source code and downloadable installation packages are unchanged.
