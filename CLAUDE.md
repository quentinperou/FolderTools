# CLAUDE.md

Guidance for Claude Code and contributors working on this repository. `README.md` (English) and
`README.fr.md` (French) describe the project for users.

## The project

**FolderTools**: a small open-source (MIT) Windows 11 app, started from the File Explorer context menu
(“FolderTools ›” on folders, folder backgrounds and drives), with two tools:

- **Folder sizes**: the folder as a tree (size, files, subfolders, share of the parent, newest file), sortable,
  with a row menu (open, copy path, show only this folder, delete to the recycle bin) and a CSV export;
- **Delete empty folders**: finds them, lists them checked, deletes the checked ones (recycle bin or for good),
  then reports what could not be deleted. Main use case: cleaning the Windows temp folder.

UI in English and French, light/dark/system theme. The name “FolderTools” is never translated. Author:
[QuentinPerou](https://github.com/quentinperou). Repository: https://github.com/quentinperou/FolderTools (to be
created). Sister projects with the same stack and conventions: CropPdf (usually the sibling folder `..\crop-pdf`) and PageCompose. Credits
wording chosen by the author (bottom of the READMEs): “Developed by QuentinPerou, with Claude Code (Anthropic)”.

## Project status (October 11, 2026)

**Version 1.0.0, not released.** Scope decided with the author on October 11, 2026 (framing questions):
sub-menu “FolderTools ›” (not two top-level entries); on folders, folder backgrounds and drives; expandable tree for
sizes; real size (sum of file lengths, not size on disk); columns subfolders + % + newest file; row menu; CSV export;
empty folders recursive, ignored files configurable (default `Thumbs.db`, `desktop.ini`, `.DS_Store`), recycle bin
by default or deletion for good (setting), preview with checkboxes then confirmation, the starting folder never
deleted; “Run as administrator” button when folders are inaccessible; a Settings toggle to hide the entry from the
new Windows 11 menu. **Folder colors** (macOS-like tags, “FolderTools › Color ›”, through `desktop.ini`
`IconResource`) are planned for **v1.1**.

Done and checked on this PC (Windows 11 build 26200):
- 87 unit tests pass (scanner, empty folders, CSV, sizes, command line, sensitive locations, updates, localization).
- Full build (`scripts\build.ps1`): app, DLL, sparse package, installer `dist\FolderTools-Setup-1.0.0.exe`.
- Windows captured with `PrintWindow`: home, size tree (F:\DEV, then the whole C:\ drive: 375 GB, 1.3 million
  files, 49.6 s, ~230 MB of memory, “607 folders could not be read” bar with the admin button), cleaning window
  (search, recycle-bin deletion of a test tree through UI Automation, report), settings, light and dark themes.

- Installed twice on this PC (UAC accepted by the author): package `Status : Ok`; `tools\InvokeMenu` (the menu
  called like File Explorer does) shows “FolderTools” with sub-entries “Taille des dossiers” / “Supprimer les
  dossiers vides” and their icons, and the started `FolderTools.exe size "<folder>"` has `explorer.exe` as parent.
- Afterwards (not installed yet: two installer runs ended with exit code 2, UAC prompt not accepted): the settings
  window rebuilt with a page menu like PageCompose (General, Empty folders, Updates, About), the filled-folder app
  icon (variant “A” chosen by the author among four), the “Select all” check box of the cleaning window, the
  `desktop6:*WriteVirtualization` lines of the manifest.

Not verified yet:
- **The new-menu toggle** (`HideInNewContextMenu`). My tests were inconclusive: the commands run by Claude Code are
  sandboxed and their registry/file writes are invisible to other processes (see “Working on the project”). Test it
  for real: installed app → Settings → General → toggle off → right-click a folder;
- in File Explorer itself: the new and classic menus, starting from the background of a folder (site fallback in the
  DLL) and from a drive (classic menu only: the manifest refuses `Drive`, see “Known pitfalls”);
- “Run as administrator” relaunch (UAC), deletion from the size tree (recycle bin with Windows dialogs), CSV opened
  in Excel, permanent deletion mode, language switch rebuilding open windows;
- English Windows, Windows 10;
- the update path (no release exists yet).

The repository is public (https://github.com/quentinperou/FolderTools), CI passes on push.

**README screenshots** (`.github/screenshots/`, English images shared by both READMEs, one per feature, as decided
by the author on October 12, 2026): `folder-sizes.png` (top of the READMEs), `largest-files.png`, `empty-folders.png`,
`photo-sort.png`, all 1100 × 640, `flatten-folder.png` (1100 × 780, on `S:\Projects`) and `delete-duplicates.png`
(1100 × 780, on `S:\Photos`, made by `.local\scripts\make-duplicates-demo.py`), light theme, on **fictitious** data (no personal folder names): `S:\Archives`
(Photos/2023-2025/Edits, Videos, Music, Projects, Old backups, Documents, Temp, two .iso files and a few big videos,
~100 GB, plus nine empty folders) made of sparse files (real sizes, no disk space; `FSCTL_SET_SPARSE` + `SetLength`),
`S:\Camera import` (tiny JPEGs holding only an EXIF date, CR3/MP4 placeholders) and `S:\Projects` (made by
`.local\scripts\make-flatten-demo.py`), mounted with `subst S:
<folder>`. Started with `FOLDERTOOLS_LANG=en`, `FOLDERTOOLS_THEME=Light`, driven through UI Automation (rows
selected with `SelectionItemPattern`, not `SetFocus`, which draws a focus rectangle; the size tree's “Photos” expanded
by posting `WM_KEYDOWN VK_RIGHT`), moved to a screen without the mouse pointer (hover color), captured with
`PrintWindow`. `folder-colors.png` is not a capture (Claude Code's sandboxed writes are invisible to File Explorer):
the real 96 px icons of `Colors\*.ico`, drawn with fictitious folder names on white.

**v1.0.0 is released** (October 11, 2026): tag `v1.0.0` on `da46744`, built and published by the CI
(`FolderTools-Setup-1.0.0.exe`, 5.9 MB, SHA-256 `fefe757d…871287`), release notes in English written by hand
(features, installation, privacy, checksum), like CropPdf's.

**v1.0.1** (October 11, 2026): **ignored folders** for the empty-folder cleanup (default `.git`, `.svn`, `.hg`,
setting under *Empty folders*), after the author's real run on `Downloads` offered `.git\objects\info` folders; the
“folder with a cross” icon for the *Delete empty folders* menu entry (variant C chosen among four); the cleaning window
opens at 1000 × 680. 91 unit tests pass. **Released** (tag `v1.0.1` on `6de049f`, “latest”,
`FolderTools-Setup-1.0.1.exe`, SHA-256 `bfe20e40…3984ab`, hand-written notes: Fixed / New / Changed / Installation).
Users of 1.0.0 are offered it by the app.

**v1.0.2** (October 11, 2026): the new-version bar (`UpdateBar`) in every window, with *What's new* and *Update*
(installs from the bar, like CropPdf), asked by the author; every start checks for updates (privacy policy updated). **Released** (tag `v1.0.2` on `10cddb5`, “latest”,
`FolderTools-Setup-1.0.2.exe`, SHA-256 `cd332216…ac3745`).

**v1.2.0 released** (October 12, 2026): the “Largest files” tab (tag `v1.2.0` on `0f60381`, “latest”, `FolderTools-Setup-1.2.0.exe`, SHA-256 `9c922a7b…b4fc60`, hand-written notes).

**v1.3.0-beta.1** (October 12, 2026, published as a **pre-release**, Beta channel only, at the author's request; tag
`v1.3.0-beta.1` on `647d73a`, `FolderTools-Setup-1.3.0-beta.1.exe`, SHA-256 `12fcd91b…297dbf`, hand-written notes):
**sort photos by date**. 113 unit tests pass; sort, undo and the “leave in place” option checked on a test folder
through UI Automation; installed and validated by the author (“ça marche”). Windows 10 (renumbered classic keys) not
tried.

**v1.3.0 released** (October 12, 2026, stable, at the author's request; tag `v1.3.0` on `3ae38db`, “latest”,
`FolderTools-Setup-1.3.0.exe`, SHA-256 `a32044cb…20b71c`, hand-written notes): the photo sort of the beta, plus two fixes of the
Largest files tab found while making the README screenshots (a file of the analyzed folder showed “.” as its
folder; the Modified columns were too narrow for English dates).

**v1.4.0 released** (October 12, 2026, stable, at the author's request; tag `v1.4.0` on `0e2c365`, “latest”,
`FolderTools-Setup-1.4.0.exe`, SHA-256 `265ac472…f7277c`, hand-written notes): **flatten folder**. 125 unit tests pass; preview,
flatten and undo checked on a test tree through UI Automation; the installed menu entry (new menu and “Show more
options”) validated by the author (“ça marche”). Not tried for real: one level, the prefix naming, Windows 10.

**v1.5.0 released** (October 12, 2026, stable, at the author's request; tag `v1.5.0` on `dd81fbf`, “latest”,
`FolderTools-Setup-1.5.0.exe`, SHA-256 `1230387f…c25822`, hand-written notes): **delete duplicates**, and the installer ends the
menu's COM Surrogate before its check for files in use (no more “close COM Surrogate” page after a right-click; the
author saw it, then validated the fix). 133 unit tests pass; search, the “never every copy” rule and the recycle bin
checked on a test folder through UI Automation; installed and validated by the author (“ça marche”). Not tried for
real: hard links and cloud files left out, on real data.

**v1.6.0** (January 1, 2027, stable, at the author's request): report a problem (Settings → About), progress of the
long operations (issue #1), a question before deleting for good where there is no recycle bin, one item in use no
longer keeps the others of its batch. 135 unit tests pass; the four windows driven through UI Automation on test
folders; installed and validated by the author (“ça marche”). Not tried: a real USB stick or network drive (tested on
a `subst` drive, which has no recycle bin).

**v1.1.0 (released October 12, 2026: tag `v1.1.0` on `053a1c6`, “latest”, `FolderTools-Setup-1.1.0.exe`, SHA-256 `d5b5b0fb…ad7e9a`, hand-written notes)**: **folder colors** (8 colors + Default
color, right in “FolderTools ›” after a separator), decided with the author on October 11, 2026: the palette of the
mock-up (red, orange, yellow, green, blue, purple, pink, gray), icons kept in the install folder (not copied into each
folder), folders only (not the background of a folder, not drives), and one switch per entry in Settings → General.
Checked: `rundll32 …,SetColor` on test folders (color, change of color, Default on an ordinary folder → no
desktop.ini nor attribute left; on a folder with its own icon → its icon and its translated name come back); the
installed menu, new and classic, validated by the author (“ça marche”) after four layouts (see “Technical choices”).
Also: the duplicate classic entries of Windows 11 are gone. Not exercised for real: the installer ending the menu's surrogate before removing the package (no surrogate was running during the last test install); the icon cache refresh was logged.

Next steps: test the new-menu toggle and the settings cleanup at uninstall for real; then v1.1
(folder colors).

## Commands

```powershell
.\scripts\build.ps1                       # everything: tests, app, DLL, MSIX package, installer -> dist\
.\scripts\build.ps1 -SkipTests -NoInstaller
dotnet test tests\FolderTools.Tests       # unit tests (fast, no UI)
dotnet build src\FolderTools              # build the app only
dotnet run --project src\FolderTools -- size "D:\Photos"
dotnet run --project src\FolderTools -- clean "%TEMP%"
dotnet run --project src\FolderTools -- photos "D:\Import"
dotnet run --project src\FolderTools -- flatten "D:\Projects"
dotnet run --project src\FolderTools -- duplicates "D:\Photos"
```

- `FOLDERTOOLS_THEME=Light|Dark` and `FOLDERTOOLS_LANG=en|fr` force the theme / UI language at startup;
  `FOLDERTOOLS_LANG` also forces the number and date formats (en-US / fr-FR), which otherwise follow the Windows
  regional settings.
- User settings: `%LOCALAPPDATA%\FolderTools\settings.json`; the new-menu toggle: `HKCU\Software\FolderTools`,
  DWORD `HideInNewContextMenu` (read by the DLL each time the menu opens).
- The context menu can only be tested installed (`dist\FolderTools-Setup-<version>.exe`, UAC prompt).
- `build.ps1` enters the Visual Studio environment itself (MSVC, CMake, Ninja, makeappx) through vswhere.
- Inno Setup writes the preprocessed script to `build\FolderTools.preprocessed.iss` (to check the registry lines
  generated by the `MenuEntry` macro).
- `.\scripts\build.ps1 -UninstallLog` builds an installer whose uninstaller always logs (`UninstallLogging=yes`,
  “Uninstall Log <date>.txt” in %TEMP%) when started from Windows Settings.
- `.\scripts\uninstall-inventory.ps1`: read-only list, `[x]` present / `[ ]` absent, of everything the app and the
  installer create, plus `PendingFileRenameOperations` and the newest uninstall log. Elevated, it also lists the
  package for every account.
- `.\tests\installer\Test-UninstallCleanup.ps1`: checks `installer\UserDataCleanup.iss` without UAC (a per-user
  test installer with its own names, installed and uninstalled in `/VERYSILENT`, uninstall log through `/LOG`).

## Uninstall

What exists after an install and use, and who removes it:

| Item | Created by | Removed by |
|------|------------|------------|
| `{app}` = `C:\Program Files\FolderTools` | installer `[Files]` | Inno; the DLL may be pending until restart (`uninsrestartdelete`) |
| Start menu shortcut (common programs) | `[Icons]` | Inno |
| `HKLM\SOFTWARE\Classes\{Directory,Directory\Background,Drive}\shell\FolderTools` | `[Registry]` | Inno (`uninsdeletekey`) |
| Uninstall entry `{19F0E0B9-…}_is1` | Inno | Inno |
| Package `FolderTools.ContextMenu` (+ `%LOCALAPPDATA%\Packages\FolderTools.ContextMenu_*`) | `[Code]` `Add-AppxPackage` | `[Code]` at `usUninstall`, **all accounts**; leftover data folder at `usPostUninstall` |
| `%LOCALAPPDATA%\FolderTools\settings.json` | app (`AppSettings`) | `[Code]` `DeleteUserData` at `usPostUninstall` |
| `HKCU\Software\FolderTools` (`HideInNewContextMenu`) | app (`AppSettings.ShowInNewContextMenu`) | same |
| `%TEMP%\FolderTools-Update` | app (`Updater`; also deleted at the next app start) | same |
| `MuiCache` values under `HKCU\…\Shell\MuiCache` pointing into `{app}` | Windows | same (only values with the `{app}\` prefix) |

Left on purpose (author's choice of icons in the install folder): the `desktop.ini` of colored folders; without
`<app>\Colors\*.ico` they look ordinary, and a new install brings their colors back. Not created: `%APPDATA%`,
startup entries, scheduled tasks, file associations. Kept on purpose: other accounts'
settings (in admin mode `{localappdata}`/HKCU are the UAC account's: documented, not forced), the .NET runtime,
the user's CSV exports. An update runs the installer, not the uninstaller: settings stay. The user-data cleanup lives
in `installer\UserDataCleanup.iss` (included in `[Code]`, with `Log()` lines prefixed `Cleanup:`), shared with the
test installer. Verified: `Test-UninstallCleanup.ps1` passes (6 checks). Real uninstall from Windows Settings
(October 11, 2026, installer built with `-UninstallLog`): log “package removed for all accounts”, install folder,
shortcut, HKLM keys, uninstall entry and package all gone, nothing pending at restart (Inno logged “Failed to delete
directory (145). Will retry later.” and the retry succeeded). The settings folder and the HKCU key did not exist at
that time (“not present” in the log), so their deletion was only exercised by the test installer; the two items the
inventory still showed were leftovers of Claude Code's own sandboxed experiments, invisible to the uninstaller.

## Working on the project

- The app may be in use on screen while work is in progress: drive it through UI Automation or posted window
  messages rather than sending input to the screen. A scratch PowerShell script with `PrintWindow`
  (`PW_RENDERFULLCONTENT`, DPI-aware process) captures a window even when it is covered.
- Docs (both READMEs, this file) are expected to be kept up to date at the end of each work session, including
  the “Project status” section above.
- Personal or machine-specific notes go in `CLAUDE.local.md` (git-ignored), not in this file; personal dev tools
  in `.local/` (git-ignored).
- Never test deletion on real folders: use a test tree in the temp folder (`TempTree` in the tests does that).
- **Claude Code's sandbox**: registry and file writes made from its shell (and by the processes it starts) are not
  seen by processes started outside it (File Explorer, the menu's `dllhost`, the installed app started by
  Explorer), even with the sandbox flag turned off. A setting written that way does not reach the menu DLL: test
  such settings through the installed app, or ask the author to check.
- `tools\InvokeMenu` (dev tool, not in the solution) calls the **installed** menu like File Explorer does:
  `dotnet run --project tools\InvokeMenu -- <folder> [size|clean]` prints the entry, its flags, the sub-entries
  (title, icon, state) and invokes the chosen one.

## Architecture

| Folder | Role |
|--------|------|
| `src/FolderTools.Core` | Pure, tested logic, no UI text: `FolderScanner` + `FolderNode` (size tree), `EmptyFolderCleaner` (find, re-check, delete), `PhotoSorter` + `DateTakenReader` (photo sort, undo), `FolderFlattener` (flatten, undo), `DuplicateFinder` (find, keep rule, recycle), `CsvExport`, `SizeFormat`, `LaunchRequest` (command line), `SensitiveLocations`, `SemanticVersion`, `UpdateFeed` (GitHub Releases), `BugReport` (address of a new issue). |
| `src/FolderTools` | WPF .NET 10. `App` (startup by command line, theme, language, `OpenSettings` + `IRebuildable`), `HomeWindow`, `SizeWindow` + `SizeRow` (flat list showing the tree), `CleanWindow` + `CleanItem`, `PhotoSortWindow` + `PhotoNode` + `PhotoOptions`, `FlattenWindow` + `FlattenRow` + `IdenticalRow`, `DuplicatesWindow` + `DuplicateRow` + `DuplicateGroupView`, `SettingsWindow` + `AppSettings`, `ReportWindow`, `BatchedProgress`, `WindowsShell` (recycle bin, Explorer, elevation, size/count formatting), `Updater`, `Localization.cs` (`Strings`, `{local:Tr}`), `Properties/Strings*.resx`. |
| `src/FolderTools.Shell` | C++ DLL (WRL): `FolderToolsCommand` (“FolderTools ›”, `ECF_HASSUBCOMMANDS`) and five `SubCommand`s (`InfoOf(Action)`: title, icon, verb, switch) that have File Explorer start `FolderTools.exe size|clean|photos|flatten|duplicates "<folder>"`, then the colors. Labels in `FolderToolsMenu.rc`, sub-entry icons `SizeMenu.ico` / `CleanMenu.ico` / `ColorMenu.ico` / `PhotosMenu.ico` / `FlattenMenu.ico` / `DuplicatesMenu.ico` (resources 201–206). |
| `package/` | `AppxManifest.xml` of the “sparse” package + logos. Packed by `makeappx` in `build.ps1`. |
| `installer/FolderTools.iss` | Inno Setup installer (English/French): copies to Program Files, registers the package, adds the classic cascading menu on `Directory`, `Directory\Background` and `Drive`. |
| `scripts/` | `build.ps1`, `make-icons.ps1` (app icon, menu icons, package logos; generated files are committed). |
| `tools/InvokeMenu` | Dev tool: runs the installed menu commands like File Explorer. Not in the solution. |
| `.github/workflows/build.yml` | CI: build + tests on every push; on a `v*` tag, publishes the installer in a Release (pre-release when the tag has a `-`). |

### Technical choices (and why)

- Same base as CropPdf (see its CLAUDE.md for the details and history): **unsigned sparse package** with the OID
  publisher, registered by the installer with `Add-AppxPackage -ExternalLocation -AllowUnsigned` (admin);
  **classic entries** as well; **WPF + Fluent** `ThemeMode`; framework-dependent app; DLL with the static CRT;
  updates from GitHub Releases (Stable/Beta channels, SHA-256 check, silent install, `/RELAUNCH=1`).
- **One process per right-click**: the DLL starts `FolderTools.exe size|clean "<folder>"` (up to 8 selected
  folders). `LaunchRequest` parses it; a drive root arrives as `C:"` (`\"` is an escaped quote on the command line)
  and is repaired. Without arguments: the home window.
- **Updates**: every start checks (since 1.0.2; before, only the home window did), and `UpdateBar` (a `UserControl`,
  like CropPdf's bar: *What's new* / *Update* / close) sits at the top of the home, size and cleaning windows.
  Closing it hides that version in every window for the run; one install at a time, whichever window started it.
- **Scanner**: `FileSystemEnumerable` (name, size, date, attributes in one pass), `AttributesToSkip = 0` (hidden
  and system files count), errors kept (`IgnoreInaccessible = false`) and counted per folder. The first 3 levels
  are scanned with `Parallel.ForEach`. A node's `Children` array is assigned once, before its subfolders are
  scanned, so the UI can list them during the scan; totals are final once `IsComplete`. Full paths are built
  on demand (memory on a whole drive). Reparse points: only **junctions and symbolic links** (`LinkTarget` not
  null) are skipped; OneDrive/cloud folders are reparse points too and must be read.
- **Size window**: a `ListView` + `GridView` showing a flattened tree (`SizeRow`, indentation by level), virtualized.
  A 300 ms timer refreshes the rows during the scan; `Reconcile` moves existing rows instead of rebuilding the list
  (selection and scroll stay); sorting or changing the top folder resets the list. The files directly in a folder
  that also has subfolders get a “[n files in this folder]” row. The analyzed folder's row shows the bytes counted
  so far. Shares are hidden until the parent's total is known.
- **Largest files** (since 1.2.0, “Largest files” tab of the size window, mock-up validated by the author first;
  the author tried the tab, not every action: deleting a file and the totals that follow, the list below a sub-folder
  and the CSV export of files were only checked by the unit tests):
  `FolderScanner.LargestFiles` keeps the 1,000 largest files met (`FileEntry`: folder node, name, size, date) in a
  min-heap; a file under the current smallest one is turned down without the lock, so the scan does not slow down.
  The tab lists the kept files inside the folder shown (`Snapshot(viewRoot)`, a note says smaller files may be missing
  below the analyzed folder), 100 at a time, refreshed on the scan timer only when `Version` or the folder changed
  and the tab is shown. Double-click / Enter: `explorer /select`; Delete: recycle bin, then `FolderNode.RemoveFile`
  and `LargestFiles.Remove` update both tabs. Export CSV exports the tab shown (`CsvExport.WriteFiles`). Tabs use a
  local `TabItem` style (accent bar under the selected one).
- **Empty folders**: the outermost empty folders are listed, with their nested count. Deletion re-checks each folder
  first. *For good*: only ignored files and empty folders are removed, with non-recursive `RemoveDirectory`, so a
  file created in the meantime stops the deletion. *Recycle bin*: `SHFileOperation` in batches of 4, silent, on an
  STA thread; success is read afterwards with `Directory.Exists`. Junctions/symlinks count as content (never
  removed). **Ignored folders** (`AppSettings.IgnoredFolders`, default `.git`/`.svn`/`.hg`, wildcards) count as
  content and are never looked into: Git no longer recognizes a repository whose empty `refs\heads`/`refs\tags`
  (all branches packed) and then `refs` were removed. Started inside one (any path segment matches),
  `Find` returns `InsideIgnoredFolder` and looks at nothing. The starting folder is never deleted. A warning bar shows for sensitive locations.
- **Photo sort** (mock-up validated by the author): `PhotoSorter.Plan` takes the files directly in the folder (not
  hidden/system), groups them by base name (a RAW, its JPEG, its `.xmp`/`.aae`… move together; a sidecar alone and
  other files stay), dates a group from the first of its files with a date taken (RAW, then photo, then video), and
  applies the undated choice (file date = oldest `LastWriteTime`, the localized “No date” folder, or stay).
  `DateTakenReader` (MetadataExtractor): EXIF `DateTimeOriginal`, then `DateTimeDigitized`, then IFD0 `DateTime`;
  videos: QuickTime `Created` (UTC → local); years ≤ 1970 ignored. Folder names use the invariant culture.
  `Execute` creates the folders (noting those it created), gives a whole group the same free “ (n)” suffix, and
  never overwrites (`File.Move(overwrite: false)`); `Undo` moves back in reverse order and removes the created folders
  left empty, innermost first. The window caches the dates read (`CachingReader`, keyed by path + date + length), so
  changing an option previews again at once; the choice made in the window is saved like in Settings → Photos. The
  undo is only possible while the window is open (it survives a language change: `Rebuild` passes the result).
- **Flatten** (mock-up validated by the author on October 12, 2026): `FolderFlattener.Plan` lists the direct subfolders
  (not ignored folders nor links) and, all levels, every file below them (ignored files stay and go with their folder;
  ignored folders, links and folders that cannot be read are not entered, and keep their parent), or, one level, the
  files and the folders right inside them (moved whole). Only the subfolders left with nothing are in
  `EmptiedFolders`. The first file of a name keeps it (a file already in the folder first); a later one of the same
  name is compared to it (size, then SHA-256) and, identical, offered for the recycle bin (`IdenticalTo`, checked by
  default in the window). `Resolve` gives the names: every name of the folder is taken (the subfolders being emptied
  too, as they are still there while the items move); a taken name gets “ (n)” or, `Prefix`, the folders it came from
  joined with “ - ” (then “ (n)” if that is taken too): only clashing files are renamed, as the author asked.
  `Execute` moves (`overwrite: false`, a name taken since the preview gets “ (n)”), recycles the identical copies,
  then deletes the emptied subfolders with `EmptyFolderCleaner.Delete` (checked again, for good: only ignored files
  and empty folders go). `Undo` creates those folders again and moves everything back; recycled copies stay in the
  recycle bin. The depth is chosen in the window (and kept), the naming in Settings → Flatten.
- **Delete duplicates** (mock-up validated by the author on October 12, 2026; named “Delete duplicates” / “Supprimer
  les doublons” by the author): `DuplicateFinder.Find` lists the files below the folder (`AttributesToSkip` hidden and
  system, so `$RECYCLE.BIN` and `System Volume Information` too; empty files, ignored files and folders, links, and
  cloud files not on the disk — `RecallOnDataAccess`/`RecallOnOpen`/`Offline`, hashing them would download them — left
  out), groups them by size, drops the extra names of hard links (`GetFileInformationByHandle`: same volume and file
  index, only when `NumberOfLinks` > 1), then compares the SHA-256 of the first 64 KB and, for files longer than that
  which still match, of the whole file. A file that cannot be read is never reported. Groups come heaviest first.
  `Keeper` picks the copy left unchecked: `Oldest` (default) / `Newest` by `LastWriteUtc`, or `ShortestPath`; ties go
  to the shortest path, then the path. `Recycle` skips a group whose kept copies are all gone or changed size (the
  last copy is never removed), then recycles in batches of 4 and checks what is really gone. The window groups the
  rows with a `ListCollectionView` (`PropertyGroupDescription` on `DuplicateRow.Group`, an `Expander` per group, the
  first 20 open, `IsVirtualizingWhenGrouping`); `DuplicateRow.IsChecked` refuses to check the last unchecked copy of a
  group. No undo: everything goes through the recycle bin.
- **Deleting from the size tree**: `SHFileOperation` with File Explorer's own progress/error dialogs, then
  `FolderNode.Detach` updates the totals of every parent without rescanning.
- **No recycle bin there** (network drives, USB sticks; January 2027, a defect of 1.0 to 1.5): `SHFileOperation` then
  deletes for good without a word, `FOF_WANTNUKEWARNING` or not (it shows nothing along with `FOF_NOCONFIRMATION`:
  tested). So `WindowsShell.HasRecycleBin` (fixed drive and `SHQueryRecycleBin` answers) is asked before any file is
  recycled: the size window adds a line to its question, duplicates and flatten ask (`AskIfNoRecycleBin`, Cancel by
  default), the empty folders are deleted directly (the shell takes 0.3 s each even there). Not covered: a file too big
  for the recycle bin of its drive.
- **Progress of the long operations** (issue #1, January 2027): “Deleting… 145 of 1,600 (9%)” in the four windows
  (`WindowsShell.FormatProgress`); the lists still scroll, only the check boxes are locked (`CanCheck`); deleted folders
  and recycled copies leave the list as they go. The reports carry each path and whether it is gone, and reach the
  window every 100 ms (`BatchedProgress`). Measured: recycling takes about 0.3 s per folder whatever the size of the
  batch, hence batches of 4 (they were 64: nothing moved for 19 s). Windows gives up on a batch at the first item in
  use: `RecycleSilently` tries each one left by itself.
- **Report a problem** (Settings → About; asked by the author, as in ScreenClip): `ReportWindow` shows the technical
  details (version, installed or not, Windows, .NET, scale, language, settings; in English, no path, no name, the lists
  of ignored files only as default or changed), then opens `issues/new?labels=bug&title=…&body=…`. Nothing is sent by
  the app. Unlike ScreenClip, no error log.
- **Run as administrator**: `runas` relaunch with the same `LaunchRequest`; the window closes if UAC was accepted.
- **New-menu toggle**: a DWORD in HKCU read by the DLL in `GetState` (`ECS_HIDDEN`): no admin rights, no
  re-registration, effective at the next right-click. The classic entry always stays. The manifest turns registry
  and file-system write virtualization off (`desktop6:RegistryWriteVirtualization` / `FileSystemWriteVirtualization`,
  allowed by `unvirtualizedResources`) so that the packaged DLL reads the same HKCU as the unpackaged app.
- **Folder colors** (`src/FolderTools.Shell/FolderColor.cpp`): a colored folder has
  `[.ShellClassInfo] IconResource=%ProgramFiles%\FolderTools\Colors\<Name>.ico,0` (unexpanded with
  `PathUnExpandEnvStrings`, so a folder colored on one PC keeps its color on another with FolderTools in the default
  folder), written by `SHGetSetFolderCustomSettings(FCSM_ICONFILE, FCS_FORCEWRITE)`, which also makes desktop.ini
  hidden + system and the folder read-only (Explorer only reads the desktop.ini of such folders). A folder's own
  icon (Downloads…) is saved in `[FolderTools] PreviousIconResource` before the first color. *Default color* does not
  use the API (it leaves `IconResource=,0`): it edits desktop.ini (`WritePrivateProfileString`, attributes made
  normal for the write), puts the previous icon back, drops our section, and when desktop.ini is left empty, deletes
  it and calls `PathUnmakeSystemFolder`. Only our icons are recognized as a color (`FolderColor::Current`): *Default*
  never removes an icon someone else set. The new menu applies colors in the DLL (no process started, up to 500
  folders); the classic menu (and Windows 10) runs `rundll32 "<app>\FolderToolsMenu.dll",SetColor <name> "%1"`
  (export `SetColorW`, names `red`…`gray`, `default`). The icons (`src/FolderTools.Shell/Colors/*.ico`, 16–256 px,
  generated by `make-icons.ps1`, same names and order as `FolderColor::Colors` and the installer) are copied to
  `<app>\Colors` by `build.ps1`. `ColorCommand::GetState` returns `ECS_CHECKED` when every selected folder has the
  color, hidden on folder backgrounds and drives; the first color has `ECF_SEPARATORBEFORE` (classic:
  `CommandFlags=0x20` on `06Red`; the classic keys are `01Size`, `02Clean`, `03Photos`, `04Flatten`,
  `05Duplicates`, `06Red`…`14Default` since 1.5, and `RemoveClassicEntries` runs before every install, Windows 10 included, so the
  keys of older versions do not stay).
- **One entry, the colors flat in it**: a single package (`FolderTools.ContextMenu`), a single verb
  (`FolderToolsCommand`, CLSID `8119219C-…`), whose sub-entries are Size, Clean, then the colors. The four layouts
  tried, and why they failed (do not try them again):
  1. “FolderTools › Folder color › Red…”: File Explorer does not show a sub-menu inside a sub-menu of an entry
     (remarks of `IExplorerCommand::EnumSubCommands`): the color sub-menu opened empty.
  2. Two verbs in the package (“FolderTools ›”, “Folder color ›”): Windows 11 gathers the verbs of an app in a flyout
     named after it, without icon (“FolderTools › FolderTools › …”); a sub-menu inside that flyout does show.
  3. Three plain verbs: an icon-less “FolderTools ›” flyout sorted by verb Id in the new menu, three separate
     entries under “Show more options” (the logo at menu sizes + a `resources.pri` did not give the flyout an icon).
  4. Two packages, one verb each (`FolderTools.ColorMenu` for the colors): still gathered in one icon-less flyout
     (same app for Windows: same publisher, name and executable). The installer still removes that package if a
     development build left it (`ColorPackageName`).
  Package version: 1.1.0.0.
- **Classic entries only where the package cannot go**: on Windows 11 the package's entries also show under “Show
  more options”, so the installer writes the classic folder / folder background / color entries on Windows 10 only
  (`Check: not IsWindows11`) and `RemoveClassicEntries` deletes those of older versions (the author saw FolderTools
  twice in “Show more options”). The classic `Drive` entry is written everywhere. CropPdf probably lists its entry
  twice the same way (classic `.pdf` verb + package): to check.
- **Per-entry switches**: `HideSizeEntry`, `HideCleanEntry`, `HidePhotosEntry`, `HideFlattenEntry`, `HideDuplicatesEntry`, `HideColorEntry` (DWORDs next to
  `HideInNewContextMenu`) read by the sub-entries' `GetState`; with all of them hidden (or the tools on a folder background),
  “FolderTools ›” is hidden. On Windows 11 they apply to both menus (same package entry); the classic drive entry is
  not affected.
- **Settings window**: a page menu on the left (`ListBox`, `MenuItem` style with an accent bar), pages stacked in one
  grid cell and hidden (not collapsed) so the window keeps the height of the tallest page. `App.OpenSettings(owner,
  SettingsPage)` opens a given page (the cleaning window's “Change” link opens *Empty folders*). Toggles use
  `Checked`/`Unchecked`, not `Click`.
- **Numbers and dates** use `CultureInfo.CurrentCulture` (regional settings, like Explorer), texts the UI language.
  The CSV uses the culture's list separator and decimal mark, UTF-8 with BOM (Excel).
- **Folder color**: `FolderBrush` (`#E9A21E`) is the only hard-coded color, the app's identity, readable in both themes.

### Localization

- App texts: `Properties/Strings.resx` (English, neutral) and `Strings.fr.resx`. XAML uses `{local:Tr Key}`, code
  uses `Strings.Get("Key")` / `Strings.Format("Key", ...)` / `Strings.Plural("Key", count, ...)` (keys `Key_One` /
  `Key_Other`; French uses the singular for 0 and 1). **Never hard-code a UI text.**
- Texts are read when a window is built: a language change rebuilds every open window (`IRebuildable`, same
  folder, so the size window scans again; a cleaning window busy deleting keeps its language) and reopens Settings.
- `LocalizationTests` checks both files have the same keys and placeholders, and that every key used in
  `src/FolderTools/*.cs|*.xaml` exists (patterns: `{local:Tr X}`, `Strings.Get("X")`, `Strings.Format("X"`,
  `"ConfirmX"`, and `Strings.Plural(... "X" ...` → `X_One` + `X_Other`). Keys mentioned in comments count too.
- Context menu labels: string tables in `FolderToolsMenu.rc` (English neutral, en-US, French neutral; **never
  `LANG_NEUTRAL`** for strings). 101 FolderTools, 102 Folder sizes, 103 Delete empty folders, 104 Folder color,
  105 Sort photos by date, 106 Flatten folder, 107 Delete duplicates, 110–118 the colors. They follow the Windows
  display language, not the app setting. The classic entries use `MUIVerb = @<app>\FolderToolsMenu.dll,-10x`.
- Installer: `[Languages]` english/french + `[CustomMessages]`, `ShowLanguageDialog=auto`.

## Conventions

- **Code, comments, docs, scripts and commit messages in English.** User-facing texts go through the resources
  (English + French). Keep both READMEs in sync.
- Commit messages **without** a “Co-Authored-By: Claude” trailer (author's choice; the README credits line is enough).
- **One commit per complete piece of work** (a feature, a fix), once it works and is validated by the author when it
  needs File Explorer or UAC; small edits made meanwhile (README, docs, roadmap) go into that commit, not alone (a
  small standalone commit only when nothing else is in progress). **Never push before the release** (tag + push),
  unless the author asks for it.
- `.ps1` and `.iss` files are **UTF-8 with BOM** and CRLF (Windows PowerShell 5.1 and Inno Setup misread BOM-less
  UTF-8). Scripts must stay compatible with Windows PowerShell 5.1.
- UI colors: Fluent theme resources through `DynamicResource`, except `FolderBrush`.
- Icon-only buttons get an `AutomationProperties.Name`.
- A single version in `Directory.Build.props` (app + installer). The **package** version (`AppxManifest.xml`) only
  changes when the manifest changes.
- The README's **Privacy policy** lists every network access of the app (today: update check at every start
  and Settings, update download, links on click): keep it in step with the code.

## Known pitfalls

- **CLSIDs `8119219C-28DF-42B9-B5B3-9B2904535DDC`** (FolderTools) and **`07A048EB-4FAE-4897-A619-4E4DA25C1376`**
  (Folder color): in `dllmain.cpp` *and* `AppxManifest.xml` (verbs and `com:Class`). The
  package name `FolderTools.ContextMenu`: in `AppxManifest.xml` *and* `FolderTools.iss`.
- `desktop5:ItemType Type` only accepts `*`, `.ext`, `Directory` and `Directory\Background` (makeappx schema error
  for `Drive`): drives only have the classic entry (`Drive\shell`).
- WPF Fluent: a `ListView` with a `GridView` needs its `ItemContainerStyle` based on
  `GridView.GridViewItemContainerStyleKey`; based on `{x:Type ListViewItem}`, the cells are not used (rows show
  `ToString()`).
- A WPF `Image` showing the `.ico` takes a small frame and blows it up (blurry icon in the home window and About):
  inside the app, use `Assets/FolderTools.png` (256 px, generated by `make-icons.ps1`) with
  `RenderOptions.BitmapScalingMode="HighQuality"`. Window title bars keep the `.ico`.
- `IsChecked` set through UI Automation (`TogglePattern`) raises no `Click`: the cleaning window listens to the
  items' `PropertyChanged` instead.
- Inno Setup `[Code]`: comments are `//` or `{ }`, never `;` (an included `.iss` starting with `;` lines fails with
  “'BEGIN' expected”). `UninstallLogging=yes` only logs when the uninstaller is started from Windows Settings
  (started directly, pass `/LOG=<file>`).
- Inno Setup: inside an inline `{#Macro("...")}`, an argument containing `{app}` ends the directive at its `}`
  (“Closing parenthesis expected”): build such strings inside the macro body (see `ColorItem`).
- Inno Setup: `{#Const}` is not expanded inside an ISPP string literal (the `MenuEntry` macro concatenates
  `MenuDll`/`AppExe` instead). A line starting with `[` is a section header, even inside `[Code]`. Paths reach
  PowerShell through environment variables, never inside the `-Command` text.
- **Starting the app from the DLL**: through File Explorer (`IShellDispatch2::ShellExecute`), not `CreateProcess`
  from `dllhost` (the app would inherit the package identity: blank taskbar tile). See CropPdf's CLAUDE.md.
- `exdisp.h` does not compile with `WIN32_LEAN_AND_MEAN`; `rc.exe` needs a trailing newline at the end of `resource.h`.
- File Explorer may keep the DLL loaded during an update: the installer then replaces it at the next restart.
- `Remove-AppxPackage` waits for the package's processes, and the `dllhost` surrogate of the menu (command line
  `/Processid:{8119219C-…}`) once kept it waiting for good (installer stuck on an empty progress bar, October 12,
  2026). `UnregisterContextMenu` now ends the surrogates whose command line holds our CLSIDs first
  (`StopMenuSurrogates`). Since 1.5 `PrepareToInstall` ends them too, before Setup's check for files in use: after a
  right-click, an update showed a “COM Surrogate” to close on the “Preparing to install” page.
- A colored folder's `desktop.ini` is hidden **and system**: File Explorer only shows it when “Hide protected
  operating system files” is unchecked (showing hidden items is not enough), like Windows' own `desktop.ini`.
- After the icons in `<app>\Colors` change (same path), File Explorer may keep showing the old ones from its icon
  cache: `ie4uinit.exe -show`, or apply the color again.
- PowerShell scratch scripts: never name a helper function `R`, `Rp`, `Ri`, `Rm`… (`r` is `Invoke-History`, `rp` is
  `Remove-ItemProperty`, `ri`/`rm` are `Remove-Item`): aliases win over functions, and the call then runs the
  built-in command with the arguments. Use the Edit tool, or `.Replace()` on a string.
- `dotnet run file.cs` in a folder without `nuget.config` may fail to restore (`NU1100`): copy the repo's
  `nuget.config` next to it and add `#:property PublishAot=false`.

## Debugging the context menu

- Is the package registered? `Get-AppxPackage FolderTools.ContextMenu` must show `Status : Ok`.
- The DLL is only updated by reinstalling. If File Explorer keeps it loaded, restart File Explorer.
- Identity of the started app: `GetPackageFullName` on `FolderTools.exe` must fail (error 15700) and its parent
  must be `explorer.exe`.
- The entry hidden on purpose? `HKCU\Software\FolderTools\HideInNewContextMenu` = 1.

## To do

- Next feature: none decided (the author's list is done; the “new dated folder” idea was dropped: “ça sert à rien”).
- **Idea to keep, not to do yet** (author, January 1, 2027): replace the on/off switch of the context menu (Settings →
  General) with a choice like PowerRename's in PowerToys, “Show PowerRename in: default and extended context menu /
  extended context menu only”, with a note saying how to open the extended menu (Shift + right-click). To know before
  starting: since 1.1 the switch off (`HideInNewContextMenu`) removes FolderTools from **both** menus on Windows 11 for
  folders and folder backgrounds (the package's entries serve both, and the classic ones are only written on Windows
  10). “Extended only” therefore needs either the DLL to tell which menu is asking, or the classic entries back on
  Windows 11 without listing FolderTools twice.
- Signing through SignPath Foundation (see CropPdf); Windows 10 style colored folders; ARM64; more languages.
