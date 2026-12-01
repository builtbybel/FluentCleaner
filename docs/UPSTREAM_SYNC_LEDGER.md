# Upstream Sync Ledger (FluentCleaner <- builtbybel/FluentCleaner)

Last synced upstream SHA: `8316fae`
Upstream repo path: `UNSET`
Test command: `dotnet test FluentCleaner.Tests/FluentCleaner.Tests.csproj -c Release -p:Platform=x64 --nologo`
Test count pattern: `Passed:\s+(\d+)`
Source extensions: `.cs, .xaml, .csproj, .ini, .resw, .appxmanifest`
Structural files: `FluentCleaner/FluentCleaner.csproj, FluentCleaner/App.xaml.cs, FluentCleaner/MainWindow.xaml`
Docs to update: `Tasks.md, docs/UPSTREAM_DIVERGENCE_MAP.md`
Enforce LF: `yes`

Allowed Outcome: `PORT`, `REIMPLEMENT`, `LEARNING`, `ALREADY_PRESENT`, `NOT_APPLICABLE`, `NEEDS_DECISION` (use `-` while Status is PENDING)
Allowed Status: `PENDING`, `PLANNED`, `DONE`

Row rules:
- One row per upstream commit, oldest first. Never use the pipe character inside a cell. Separate files with commas.
- Local commit: the real commit SHA in this repo whose message contains the upstream short SHA (`-` for ALREADY_PRESENT and NOT_APPLICABLE).
- Evidence is machine-checked. Separate checks with semicolons. Needles are 6+ characters, copied from the upstream diff, with no pipes or semicolons.
  - `has:<local path>::<needle>` means the file contains the needle (required for ALREADY_PRESENT).
  - `absent:<needle>` means no local code contains the needle (required for NOT_APPLICABLE).
- Docs column: a doc path that was updated, or `none: <real reason>`.
- A committed DONE row is frozen. Only the human may change it.

| # | Upstream SHA | Purpose (problem solved) | Outcome | Status | Local commit | Local files | Evidence / Notes | Docs updated |
|---|---|---|---|---|---|---|---|---|
| 1 | `40729dc` | Update docs/index.html with release notes and tweets JSON | PORT | PLANNED | - | docs/index.html, docs/tweets.json, docs/versions.json | - | none: planned |
| 2 | `dcaf614` | Two-column layout for docs/index.html | PORT | PLANNED | - | docs/index.html | - | none: planned |
| 3 | `c9e2c21` | Store MSIX prep, AppPaths, PostCleanService, ResultLines, SettingsPage split, ReadOnly delete fix | REIMPLEMENT | PLANNED | - | FluentCleaner/FluentCleaner.csproj, FluentCleaner/App.xaml.cs, FluentCleaner/AppInfo.cs, FluentCleaner/MainWindow.xaml, FluentCleaner/Services/AppPaths.cs, FluentCleaner/Services/PostCleanService.cs, FluentCleaner/ViewModels/ResultLines.cs, FluentCleaner/Services/AppSettings.cs, FluentCleaner/Services/CleaningService.cs, FluentCleaner/Services/SilentRunner.cs, FluentCleaner/Plugins/Shared/PluginPaths.cs, FluentCleaner/ViewModels/CleanerCategoryViewModel.cs, FluentCleaner/ViewModels/CleanerPageViewModel.cs, FluentCleaner/Views/CleanerPage.xaml, FluentCleaner/Views/CleanerPage.xaml.cs, FluentCleaner/Views/SettingsPage.xaml, FluentCleaner/Views/SettingsPage.xaml.cs, FluentCleaner/Views/Settings/CookiesSettingsView.xaml, FluentCleaner/Views/Settings/CookiesSettingsView.xaml.cs | - | none: planned |
| 4 | `dac458a` | Winapp2 browser safety fixes, add Winsys2.ini, remove Winappx.ini | PORT | PLANNED | - | Winapp2.ini, Winsys2.ini | - | none: planned |
| 5 | `62b90d1` | Add Winsys.ini for Windows Disk Cleanup VolumeCaches rules | PORT | PLANNED | - | Winsys.ini | - | none: planned |
| 6 | `67725c8` | Add WinSysCleaner VolumeCaches COM engine and AppChannel in Core | PORT | PLANNED | - | FluentCleaner.Core/AppChannel.cs, FluentCleaner.Core/Models/CleanerEntry.cs, FluentCleaner.Core/Services/CategoryResolver.cs, FluentCleaner.Core/Services/CustomEntryService.cs, FluentCleaner.Core/Services/WinSysCleaner.cs, FluentCleaner.Core/Services/Winapp2Parser.cs | - | none: planned |
| 7 | `97b78fe` | Add /switch CCleaner migration landing page | PORT | PLANNED | - | docs/switch.html | - | none: planned |
| 8 | `9bbffe1` | Refine /switch page copy | PORT | PLANNED | - | docs/switch.html | - | none: planned |
| 9 | `e91ab5f` | Add /switch link to README.md | PORT | PLANNED | - | README.md | - | none: planned |
| 10 | `bb2a0cc` | Update /switch page layout | PORT | PLANNED | - | docs/switch.html | - | none: planned |
| 11 | `bfceef9` | Update /switch orb layout | PORT | PLANNED | - | docs/switch.html | - | none: planned |
| 12 | `c12aafa` | Finalize /switch page | PORT | PLANNED | - | docs/switch.html | - | none: planned |
| 13 | `a4972d4` | Add Store and ZIP CTA to /switch page | PORT | PLANNED | - | docs/switch.html | - | none: planned |
| 14 | `1d3349b` | Add Microsoft Store listing link to README.md | PORT | PLANNED | - | README.md | - | none: planned |
| 15 | `f24804f` | Merge builtbybel:main into upstream-mirror | PORT | PLANNED | - | README.md | - | none: merge commit |
