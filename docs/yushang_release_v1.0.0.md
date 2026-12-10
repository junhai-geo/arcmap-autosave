# AutoSave108 v1.0.0 — Automatic saving for ArcMap 10.8 (prerelease)

The first open-source release: automatic startup, configurable timed saves, untitled-map copies and optional rolling backups.

## Download and installation

Download **AutoSave108.esriAddIn** from the release assets. Save your work, close ArcMap, double-click the package and restart ArcMap 10.8. The attached `yushang_SHA256SUMS.txt` provides the package checksum.

These notes describe v1.0.0. The current repository README describes v1.1.0 and its second-level interval input.

## Features

- Automatic startup; default interval of 5 minutes, configurable from 1 to 120 minutes.
- Pause/resume, Save Now, and a Chinese-language toolbar and settings dialog.
- Save named MXDs in place; silently create copies of untitled maps that contain layers.
- Optional rolling copies; retain 1–30 backups per filename-prefix group.
- Defer timed saves during detected dialogs, mouse operations and unfinished edit sketches.
- Optional feature-edit saving, disabled by default.

## Open-source preparation

- Documentation, MIT license, build and verification scripts, and Windows CI.
- Registry-based ArcGIS installation discovery with an explicit directory override.
- No Esri SDK DLLs, personal data, private chats or local logs included.

## Validation at the original release

Built locally with 12 configuration assertions, manifest checks and per-entry package hash verification. Existing logs confirmed automatic startup and control operations. End-to-end scheduled writes, recovery, read-only behavior and edit-session regression were incomplete at release, so the build was labeled a prerelease rather than production-ready. It targets ArcMap 10.8, not ArcGIS Pro.

MXDs do not contain the underlying datasets. Normal saves overwrite the original file. Feature-edit saving may clear undo history; same-named and untitled maps share backup quotas. Verify saving and recovery with disposable test data before relying on the add-in.

This English translation preserves the original release's feature and validation scope. The version tag and downloadable package are unchanged.
