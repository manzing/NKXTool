# Changelog

All notable changes to NKXTool are documented in this file.
This project follows [Semantic Versioning](https://semver.org/).

## [2.1.1] - 2026-11-21

### Fixed

- Packing a `.nkr` container no longer stores its content under `Samples`: `.nkr` always uses `Resources` as the container root, and pointing `pack` at an extraction root selects its `Resources` folder instead of nesting `Samples\Resources\...`.
- Packing a `.nkx` container from an extraction root selects its `Samples` folder, so resource files are no longer nested inside the samples root.
- `pack` now builds a real NICNT monolith for `.nicnt` destinations instead of writing an NKX container with a `.nicnt` name. The version and ProductHints XML are read from `ContentVersion.txt` and the extraction root; a minimal XML is generated when none is present.
- A `.nkr` requested from a `Samples`-only folder, or from a file list containing `Samples` entries, now fails with a clear message instead of producing an invalid container.

### Added

- Tests covering the container root selected for `.nkr` and `.nkx`, file-list validation, and the NICNT monolith layout.

## [2.1.0] - 2026-11-21

### Added

- Reversible name encoding: characters Windows cannot store in a file name (`*`, `?`, `%`, ...) are written as `%XX` during extraction and decoded by `pack`, so archives are rebuilt with their original entry names. No sidecar name map is needed.
- `pack` restores the original entry names when packing a subfolder (`Samples`, `Resources`), keeping the container root consistent.
- Key database (`nklibs.db`): keys are collected from the libraries installed on the machine, can be refreshed from Native Instruments (`update --online`) or imported from `NativeAccess.xml` (`update -f`), and existing entries are kept when merging.
- Tests covering path encoding, name decoding on pack, long container root names and registry keys.

### Fixed

- Extraction of entry names that Windows cannot store.
- Reading container root names whose header exceeds 64 bytes (for example `Additional samples`).

### Changed

- Build artifacts (`bin/`, `obj/`) are no longer tracked by git.
- Two packages are published: a single-file executable with all managed assemblies embedded, and a full framework-dependent package that exposes `NKXTool.Core.dll` for embedding in other .NET programs.
- CI builds on `main`, on `v*` tags and on pull requests targeting `main`.

## [2.0.0] - 2026-11-06

- First release of the fully native engine.
