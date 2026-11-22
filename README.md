# NKXTool - Kontakt Archive Tool

**Fully native engine since Version 2.0.0**

NKXTool is a command-line tool for Windows that works with the archive files shipped with Native Instruments Kontakt libraries: it lists what a library contains, extracts the content to ordinary files, and rebuilds archives from a folder or a file list. It ships either as a single executable with all managed assemblies embedded, or as a small set of files - no installer, no plugin - and runs on the .NET 10 runtime.

---

## What it can open

| Extension | Content |
|---|---|
| `.nkx` | Audio samples of a library |
| `.nkr` | Resources: scripts, images, impulse responses, documentation |
| `.nicnt` | Library information and artwork |
| `.nks` | Older, small Kontakt monoliths |
| `.nki`, `.nkm`, `.nkb`, `.nkg` | Instrument, multiscript, database and group files |

Archives that are split across several volumes (`_00.nkx`, `_01.nkx`, ...) are recognised: point the tool at any volume and the whole set is read as one library.

---

## Features

- **List** - show every file contained in an archive, on screen or in a text file.
- **Extract** - unpack a whole archive, or a selection of its files, into a folder while recreating the original directory tree.
- **Pack** - build a new archive from a folder, or from a text file listing the files to include; volumes are split automatically at the Kontakt size limit.
- **Key database** - keep `nklibs.db` up to date so that protected libraries are opened without any manual step. Keys are collected from the libraries installed on the machine and can also be refreshed from Native Instruments.
- **Inspect patches** - report the Kontakt version a `.nki` instrument was saved with, and scan a patch for its readable text.
- **Reusable core** - the same engine is exposed as `NKXTool.Core` (shipped in the full package) for use from other .NET programs.

---

## Requirements

- Windows 64-bit.
- The [.NET 10 runtime](https://dotnet.microsoft.com/download) (x64).
- **Single-file package**: `NKXTool.exe` alone; `NKXTool.dll` and `NKXTool.Core.dll` are embedded.
- **Full package**: keep `NKXTool.exe`, `NKXTool.dll`, `NKXTool.Core.dll`, `NKXTool.deps.json` and `NKXTool.runtimeconfig.json` together.
- `nklibs.db` (optional but recommended): the key database used for protected libraries. Create or update it with `NKXTool update`.

---

## Usage

```
NKXTool <command> [arguments]
```

| Command | Purpose |
|---|---|
| `list` | list the contents of an archive |
| `unpack` | extract an archive |
| `pack` | create an archive |
| `update` | create or refresh the key database |
| `nki-infoscan` | print the readable text of a `.nki` patch |
| `nki-version` | print only the Kontakt version of a `.nki` patch |

### List the contents

```cmd
NKXTool list <archive> [output.txt]

NKXTool list "C:\Library\Samples_00.nkx"
NKXTool list "C:\Library\Samples_00.nkx" "C:\temp\filelist.txt"
```

### Extract

```cmd
NKXTool unpack <archive> <destination> [-y]

NKXTool unpack "C:\Library\Samples_00.nkx" "C:\Extracted\"
NKXTool unpack "C:\Library\Samples_00.nkx" "C:\Extracted\" -y
```

`-y` overwrites existing files without asking. The destination folder is created if needed.

A name holding a character Windows forbids - a `*`, as some libraries built on macOS contain - cannot be created as it is, so it is written encoded: the character becomes `%` followed by its two hexadecimal digits (`*` becomes `%2A`, `?` becomes `%3F`, a literal `%` becomes `%25`). `pack` decodes every name it finds, so the archive is rebuilt with exactly the names it contained and the instrument patches still find their samples. Names are never altered inside an archive, and nothing has to travel with the extracted folder: the encoding carries the original name by itself.

### Create an archive

```cmd
NKXTool pack <archive> <folder or @filelist.txt> [root]

NKXTool pack "C:\New\Piano.nkx" "C:\Extracted\"
NKXTool pack "C:\New\Piano.nkx" "@C:\temp\filelist.txt" "C:\Extracted\"
```

Packing the `Samples` (or `Resources`) folder of an extraction keeps that name as the root of the container, so it produces the same entry names as packing the whole extraction root. Pointing at an extraction root also works: `.nkx` takes its `Samples` folder and `.nkr` takes its `Resources` folder, so the two containers can be rebuilt from the same extracted tree.

Each container type stores its content under a fixed root:

| Archive | Root | Source |
|---|---|---|
| `.nkx` | `Samples` | the `Samples` folder, or a folder packed as samples |
| `.nkr` | `Resources` | the `Resources` folder, or a folder packed as resources |
| `.nicnt` | `Resources` + metadata | the extraction root, or the `Resources` folder |

A `.nkr` built from a folder named `Samples` is rejected instead of producing a container Kontakt cannot use. A `.nicnt` is rebuilt from the `ContentVersion.txt` and ProductHints XML found in the extraction root (a minimal XML is generated when none is present), with the `Resources` folder as payload.

A file list contains one relative path per line, which makes it easy to build an archive from a selection produced by `list`.

### Update the key database

```cmd
NKXTool update
NKXTool update --online
NKXTool update -f "C:\Path\To\NativeAccess.xml"
```

`update` merges into the existing database: keys that are found are added or refreshed, and entries that are not in the current source - keys added by hand, for instance - are kept. Once a library is installed on the machine, `update` is all that is needed before extracting it.

### Inspect a patch

```cmd
NKXTool nki-infoscan "C:\Library\Instrument.nki"
NKXTool nki-version "C:\Library\Instrument.nki"
```

`nki-version` prints nothing but the version number, so it can be used in scripts.

---

## Building from source

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```cmd
REM Single-file executable (all managed assemblies embedded)
dotnet publish NKXTool.csproj -c Release -r win-x64 -p:PublishSingleFile=true

REM Full framework-dependent package (NKXTool.Core.dll exposed)
dotnet publish NKXTool.csproj -c Release -r win-x64 -p:PublishSingleFile=false
```

The output is written to `bin\Release\net10.0\win-x64\publish\`. The single-file build only needs `NKXTool.exe`; the full build must be distributed with `NKXTool.dll`, `NKXTool.Core.dll`, `NKXTool.deps.json` and `NKXTool.runtimeconfig.json`. Both require the .NET 10 runtime.

The archive tests use real Kontakt files that are not distributed with the repository. Set `NKXTOOL_TEST_FIXTURES` to a folder holding `Percussion.nkx`, `Kontakt_files\...` and the other fixtures to run them; tests whose fixture is absent are skipped.
