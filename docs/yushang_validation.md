# Validation record

## v1.1.0 — December 10, 2026

### Configuration, parsing and build

- Reproduced a migration failure using legacy XML with a 17-minute interval; the regression passed after the fix.
- `yushang_verify.ps1` runs **86,484 assertions** covering defaults, normalization, legacy XML migration, seconds-field precedence, XML element order and round trips, input formats, invalid values, overflow and a non-default locale.
- Includes formatting/parsing round trips for **every integer interval from 1 to 86,400 seconds**. This does not represent 86,400 actual ArcMap saves.
- Full compilation passed against local ArcGIS 10.8 / GAC `10.8.0.0` assemblies. Manifest and assembly versions, automatic loading, editable interval input and class bindings passed verification.
- The package contains exactly 7 entries: the manifest, the project's DLL and 5 PNG images. Each SHA-256 matches its build input; no Esri SDK DLLs are bundled.
- Configuration tests use in-memory XML without writing user settings. Release builds do not install the add-in or restart ArcMap.

### Runtime evidence reviewed for v1.1.0

Local logs and the backup directory confirmed untitled-map backups from the previously running instance at 23:07:08, 23:08:13, 23:09:18, 23:10:23 and 23:11:28 on December 10, 2026 (Asia/Shanghai). All 5 corresponding MXD files existed, each 296,448 bytes. This adds evidence of disk writes that was not yet available in the original-release snapshot below.

These files were not reopened during this validation, so restored content was not verified. The old process also does not prove that v1.1.0's second-level UI has been runtime-tested. Chat history was used only to recover upgrade requirements and is not published.

### Pending v1.1.0 manual regression

| Scenario | Acceptance event | Status |
| --- | --- | --- |
| New package | Close working documents, install, restart and confirm version | Not performed in this release pass |
| Toolbar input | Enter 5s, 1m30s and 01:30; confirm configuration and countdown | Parser tests passed; ArcMap UI unverified |
| Uninterrupted input | Save notifications do not overwrite unfinished input | Source fix applied; ArcMap UI unverified |
| Hours/minutes/seconds dialog | Check quick-fill, save, cancel, zero and values over 24 hours | Compiled; interaction unverified |
| Legacy migration | Preserve the original interval and apply seconds after restart | In-memory XML tests passed; ArcMap startup unverified |
| Timed save and recovery | Save on a 10-second test interval, reopen the MXD and compare content | Unverified in the new version |
| Editing, read-only files and multiple instances | Verify feature edits, copies and retention quotas | Unverified |

v1.1.0 therefore remains a **prerelease**. The historical record below is not presented as testing of the new version.

---

## v1.0.0 original-release snapshot

Release date: December 10, 2026. The first build was published as a **prerelease**; successful startup was not treated as evidence of successful data saving.

### Runtime evidence available at that time

Local ArcMap 10.8 logs recorded automatic startup, an interval change from 5 to 1 minute, pause and resume. No successful save entry was present in the logs reviewed at that point. Historical chats supplied development context, not proof of completed tests, and were not uploaded.

### Release checks

- Recompiled against local ArcGIS 10.8 / GAC `10.8.0.0` assemblies.
- Ran 12 assertions for configuration defaults, normalization boundaries and in-memory XML round trips without writing user settings.
- Checked the manifest target, automatic-loading flag and source class bindings.
- Confirmed that the package contained only the manifest, project DLL and 5 PNGs; compared each entry's SHA-256 with its local build input.
- Published reviewed source and documentation only; excluded SDK DLLs, local logs, configuration instances, maps and private chats.
- GitHub Actions repeats configuration and manifest checks on Windows. Hosted runners without ArcGIS do not perform full add-in compilation or UI testing.

Commands:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\yushang_build.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File .\yushang_verify.ps1 -YushangPackage
```

### Manual regression status at the original release

| Scenario | Acceptance event | Status |
| --- | --- | --- |
| Named test MXD | Change content, wait for a cycle, confirm the success log and reopened content | Unverified |
| Untitled map with layers | Create an openable MXD copy without renaming the current document | Unverified |
| Blank untitled document | Timer does not create a copy | Source inspection only |
| Read-only test MXD | Create a copy without overwriting the original | Unverified |
| Rolling copies | Exceed the configured count and retain the newest copies by prefix | Unverified |
| Dialogs, mouse input and sketches | Defer during interaction and resume afterward | Unverified |
| Edit-session saving | Confirm feature writes and undo behavior with disposable data | Unverified |
| Newly built package | Complete installation, restart and uninstall cycle | Not reinstalled in that release pass |
| Other ArcGIS versions | Separate installation and save tests | Unverified |

### Known limitations

Successful copies in the read-only branch do not update the UI save counter or last-save timestamp; use actual files and logs as evidence. Same-named files share a backup quota, and untitled maps share the `Untitled_AutoSave` prefix. Timestamps have second-level resolution. Layers outside the active data frame and layout-only changes may not trigger untitled-map backups. Edit-saving errors are logged separately; a successful MXD save does not imply successful feature-edit saving. These behaviors were retained and documented in the README.

## English documentation update

Only documentation and GitHub display text were translated. No additional ArcMap runtime validation is implied; plugin source, version tags and released binaries remain unchanged.
