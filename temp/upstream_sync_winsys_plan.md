# FluentCleaner Upstream Sync & Multi-Branch Merge Plan (`8316fae..f24804f`)

> **Target Repo:** `D:\SentinelLabs\FluentCleaner` (Tier C fork of `builtbybel/FluentCleaner`)  
> **Upstream Range:** `8316fae` (`upstream-mirror` local) ➔ `f24804f` / `1d3349b` (`origin/upstream-mirror`, 14 non-merge commits)  
> **Local Branches (14 total):** `main`, `custom`, `fix/upstream-browser-safety-and-selection`, `feat/cookie-manager-scale-intelligent-scan`, `feat/file-locksmith`, `feat/fluent-enterprise-ui`, `feat/log-file-truncation`, `feat/process-detection-badges`, `feat/regex-path-filtering`, `feat/settings-portable-json`, `feat/shell-notification-refresh`, `feat/sqlite-vacuum-compactor`, `feat/ui-enhancements`, `upstream-mirror`  
> **Skills Applied:** `/upstream-sync`, `/tdd`, `/doubt-driven-development`, `/planning-and-task-breakdown`

---

## 1. What This Upstream Update Brings & Its Impact

Upstream (`builtbybel/FluentCleaner`) shipped a major architectural & distribution release (`26.12.03`) across 14 commits:

1. **Windows Disk Cleanup (`VolumeCaches`) COM Engine (`Winsys.ini` + `Winsys2.ini` + `WinSysCleaner.cs`):**
   - Adds `WinSysCleaner.cs` in `FluentCleaner.Core` (`StrategyBasedComWrappers` + `[LibraryImport("ole32.dll")]` under `#if NET`, NativeAOT-safe) to invoke `HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\VolumeCaches\*` COM handlers (`IEmptyVolumeCache` / `IEmptyVolumeCache2`) directly **in-process** on an STA thread — it does **not** spawn `cleanmgr.exe` or an external Disk Cleanup window.
   - Adds `CleanerEntry.VolumeCache` property, `Winapp2Parser` `VolumeCache=` key support, `CategoryResolver` priority `2` (`"Storage (by Windows)"` placed right after `Windows`), and `CleaningService.Analyze` / `Clean` dispatch to `WinSysCleaner`.
   - `Winsys.ini` only loads when `WinSysCleaner.IsElevated == true` (system handlers report 0 bytes non-elevated); `Winsys2.ini` loads for optional non-admin extras. Removes legacy `Winappx.ini`.
2. **Microsoft Store (MSIX) Packaging & `AppPaths` Abstraction:**
   - Adds `AppPaths.cs` (`IsPackaged` via `GetCurrentPackageFullName != 15700`, `Writable()`, `Resolve()`, `Dirs()`) so ZIP builds continue using `AppContext.BaseDirectory`, while MSIX Store builds redirect writable configs/databases/`Custom/`/`Plugins/` to `%LocalAppData%\FluentCleaner`.
   - Adds `Package.appxmanifest`, 35 Store tile PNGs (`Assets/Store/*.png`), and `StoreBuild=true` MSBuild properties in `FluentCleaner.csproj` (default ZIP/NativeAOT build unchanged).
   - Bumps `AssemblyVersion` / `FileVersion` to `26.12.03` and introduces `AppChannel.IsInsider` in `FluentCleaner.Core`.
3. **SettingsPage Modularization (`Views/Settings/*SettingsPage.xaml(.cs)`):**
   - Splits monolithic `SettingsPage.xaml(.cs)` (~817 lines) into 7 focused sub-pages: `GeneralSettingsPage`, `AiSettingsPage`, `SchedulerSettingsPage`, `ExclusionsSettingsPage`, `HistorySettingsPage`, `TasksSettingsPage`, `AboutSettingsPage` + `CookiesSettingsView` (`UserControl` ➔ `Page` using `Microsoft.Windows.Storage.Pickers` instead of UWP `Windows.Storage.Pickers` + `WinRT.Interop`).
4. **ViewModel & Cleaner Behavior Changes ("Lighter ViewModel") + `PostCleanService`:**
   - Extracts `ResultLines.cs` (`ScanResultLine`, `DetailLine`) and `PostCleanService.cs` (shared by `SilentRunner` and UI).
   - `CleaningService.Clean` clears `ReadOnly` file attributes before `File.Delete(file)` (fixes Go module cache / `.git` object deletion failures).
   - `Winapp2.ini` browser safety updates (removes `cert9.db` from Firefox cleanup, sets `Default=False` + warnings on Edge Storage Quota / Sync Data and Firefox Privacy Sandbox / Website Permissions).
   - **High-Risk Behavioral Divergences vs. Our Fork:**
     - Upstream's `CleanerPageViewModel.Clean` clears `ResultLines` after clean (`IsCleanDone = true`) and **drops `CleanHistory` logging**, whereas our fork preserves cleaned rows showing actual freed bytes and logs `CleanHistory`.
     - Upstream's `CleanerPage` removes `DonutChart`, `FileLocksmith` (`UnlockLockedFiles_Click`), `CatalogueCount` footer, `ShareSelection_Click`, `UpdateStatusBar()` guards, and `Unloaded` event unsubscription.
     - Upstream's `SettingsPage` split would **erase** our `PortableJson`, `ShellNotificationRefresh`, `SqliteVacuumCompactor`, and §16 `async void try/catch` guards if merged naively.
5. **Web Docs & Store Listing (`docs/*`, `README.md`):**
   - Adds `/switch` CCleaner migration landing page (`docs/switch.html`), live update page (`docs/index.html`, `docs/tweets.json`, `docs/versions.json`), and Microsoft Store link (`9N7FRSWZ400T`) in `README.md`.

### Why It Failed to Merge Automatically
`git merge-tree --write-tree main origin/upstream-mirror` reports **17 content conflicts** because both our fork (§15/`feat/*`/§16) and upstream (`c9e2c21` + `67725c8`) heavily modified the same 17 files (`CleanerEntry.cs`, `CategoryResolver.cs`, `Winapp2Parser.cs`, `App.xaml.cs`, `FluentCleaner.csproj`, `MainWindow.xaml`, `PluginPaths.cs`, `AppSettings.cs`, `CleaningService.cs`, `CleanerCategoryViewModel.cs`, `CleanerPageViewModel.cs`, `CleanerPage.xaml`, `CleanerPage.xaml.cs`, `CookiesSettingsView.xaml`, `CookiesSettingsView.xaml.cs`, `SettingsPage.xaml`, `SettingsPage.xaml.cs`).

### 1B. Closed Upstream PRs (`#243`, `#250`, `#261`, `#262`, `#268`) & Branch Impact

| PR # | Upstream Head Branch | Status | Local Branch in Repo | In `main`? | In `custom`? | Impact & Plan Action |
|---|---|---|---|---|---|---|
| **#243** | `feat/dev-ai-cleaners` | `CLOSED` | None (merged previously) | Yes (`DevAiBytes` / `Winapp2.ini`) | Yes | Keep Developer & AI cleaners in `custom` & `main` |
| **#250** | `chore/upstream-sync-version-bump` | `CLOSED` | None | Superseded (`26.12.03`) | Superseded | Adopt upstream `26.12.03` version bump |
| **#261** | `feat/file-locksmith` | `CLOSED` | **`feat/file-locksmith`** (`229198b`) | Yes | **NO** | **Merge into `custom`** (keeps `FileLocksmithDialog` + `DeleteShare` fallback; upstream only added `ReadOnly` clearing in `c9e2c21`) |
| **#262** | `perf/parallel-file-scanning` | `CLOSED` | None (merged previously) | Yes (`Parallel.ForEach`) | Yes | Keep parallel scanning/deletion in `CleaningService.cs` |
| **#268** | `fix/upstream-browser-safety-and-selection` | `CLOSED` | **`fix/upstream-browser-safety-and-selection`** (`ecd8578`) | Yes | Yes | Keep `IsProtectedBrowserSessionFile` + search-filter selection guard alongside upstream's `Winapp2.ini` `Default=False` updates |

> **Finding:** `feat/file-locksmith` (closed PR #261) is in `main` but not yet in `custom`; `fix/upstream-browser-safety-and-selection` (closed PR #268) is in both. Per branch governance:
> - **`custom`** holds **only** customizations and branches whose PRs were rejected/closed by upstream. **No branch is ever merged into `custom` unless explicitly directed by the user** (never merge `main` or open `feat/*` branches into `custom`).
> - For this cycle, **explicitly merge ONLY `feat/file-locksmith` and `fix/upstream-browser-safety-and-selection` into `custom`**, then **delete both branches** (`feat/file-locksmith` and `fix/upstream-browser-safety-and-selection`).
> - **All branches (including `custom` and all remaining `feat/*` branches) merge one-way into `main`.**

---

## 2. Proposed TDD Seams (Confirm Before Writing Tests)

Per `/tdd`, tests will only be written at these pre-agreed public seams:

| Seam | What It Catches | What It Misses |
|---|---|---|
| `Winapp2Parser.ParseFileAsync` (with `Winsys.ini` / `Winsys2.ini` / synthetic INI) | `VolumeCache=` parsing, `IsValid()` acceptance when `FileKeys`/`RegKeys` are empty, `Winapp2.ini` browser `Default=False` rules | Runtime COM execution |
| `CategoryResolver.TryMapLangSecRef` | `VolumeCache != null` mapping to priority `2` (`"Storage (by Windows)"`) vs `1000` | XAML category rendering |
| `CleaningService` + `CleanerEntry.VolumeCache` source/dispatch seam | `VolumeCache` dispatch to `WinSysCleaner` + `ReadOnly` attribute clearing + preservation of `IsProtectedBrowserSessionFile` in both sequential & parallel paths | Live TrustedInstaller COM purge |
| `AppPaths` (`Writable`, `Resolve`, `Dirs`) | Unpackaged (`BaseDirectory`) vs packaged path resolution contract | Store MSIX runtime manifest activation |
| Existing `AuditRemediationTests` (32 tests) | Regression in §16 guards (`IsProtectedBrowserSessionFile`, `/AUTO` `Dangerous *`, `UninstallCommandParser`, 33 bundled SVGs) | WinUI XAML visual layout |

---

## 3. Upstream-Sync Triage Ledger (`8316fae..f24804f`)

| # | Upstream SHA | Intent Summary | Proposed Outcome | Target Local Files |
|---|---|---|---|---|
| 1 | `40729dc` | Update docs/index.html + tweets/versions JSON | `PORT` | `docs/index.html`, `docs/tweets.json`, `docs/versions.json` |
| 2 | `dcaf614` | Two-column docs/index.html layout | `PORT` | `docs/index.html` |
| 3 | `c9e2c21` | Store prep (`AppPaths`, MSIX), `PostCleanService`, `ResultLines`, `SettingsPage` split, lighter `CleanerPageViewModel`, `ReadOnly` delete fix | `REIMPLEMENT` / `MERGE` | `FluentCleaner.csproj`, `App.xaml.cs`, `AppInfo.cs`, `MainWindow.xaml`, `AppPaths.cs`, `PostCleanService.cs`, `ResultLines.cs`, `PluginPaths.cs`, `AppSettings.cs`, `CleaningService.cs`, `SilentRunner.cs`, `CleanerCategoryViewModel.cs`, `CleanerPageViewModel.cs`, `CleanerPage.xaml(.cs)`, `Views/Settings/*`, `Package.appxmanifest`, `Assets/Store/*` |
| 4 | `dac458a` | Winapp2 browser fixes + `Winsys2.ini` - `Winappx.ini` | `PORT` | `Winapp2.ini`, `Winsys2.ini`, remove `Winappx.ini` |
| 5 | `62b90d1` | Add `Winsys.ini` (Windows VolumeCache rules) | `PORT` | `Winsys.ini` |
| 6 | `67725c8` | Add `WinSysCleaner.cs`, `AppChannel.cs`, `VolumeCache` in Core | `PORT` + `MERGE` | `FluentCleaner.Core/AppChannel.cs`, `CleanerEntry.cs`, `CategoryResolver.cs`, `CustomEntryService.cs`, `WinSysCleaner.cs`, `Winapp2Parser.cs` |
| 7 | `97b78fe` | Add `docs/switch.html` | `PORT` | `docs/switch.html` |
| 8 | `9bbffe1` | Refine `docs/switch.html` copy | `PORT` | `docs/switch.html` |
| 9 | `e91ab5f` | Update `README.md` with `/switch` link | `MERGE` | `README.md` |
| 10 | `bb2a0cc` | Update `docs/switch.html` | `PORT` | `docs/switch.html` |
| 11 | `bfceef9` | Update `docs/switch.html` orb layout | `PORT` | `docs/switch.html` |
| 12 | `c12aafa` | Update `docs/switch.html` | `PORT` | `docs/switch.html` |
| 13 | `a4972d4` | Update `docs/switch.html` Store/ZIP CTA | `PORT` | `docs/switch.html` |
| 14 | `1d3349b` | Add Microsoft Store badge/link to `README.md` | `MERGE` | `README.md` |

---

## 4. Ordered Implementation Tasks & Checkpoints

### Phase 0: Upstream-Sync Onboarding & Baseline
- **Task 17.1 (XS):** Create `FluentCleaner/docs/UPSTREAM_DIVERGENCE_MAP.md` and `FluentCleaner/docs/UPSTREAM_SYNC_LEDGER.md` documenting all 14 commits and our fork invariants (browser guard, `/AUTO` safety, `CatalogueCount`, `DonutChart`, 33 SVGs, `FileLocksmith`, `CookieManager`, `PortableJson`, `SqliteVacuumCompactor`, `ShellNotificationRefresh`, `UninstallCommandParser`, `async void` guards). Verify `python D:\SentinelLabs\tools\check_upstream_sync.py --mode plan --upstream-ref origin/upstream-mirror`.

### Phase 1: Core Engine & Database (`Winsys`, `WinSysCleaner`, `AppPaths` — TDD Red ➔ Green)
- **Task 17.2 (M):** Write failing TDD tests in `FluentCleaner.Tests/UpstreamWinsysTests.cs` at the pre-agreed seams (`VolumeCache=` parsing, `CategoryResolver` priority `2`, `ReadOnly` delete behavior, `AppPaths` resolution, `IsProtectedBrowserSessionFile` intact).
- **Task 17.3 (M):** Merge/port `67725c8`, `dac458a`, `62b90d1`, and Core/Service parts of `c9e2c21` (`AppChannel.cs`, `CleanerEntry.cs`, `CategoryResolver.cs`, `CustomEntryService.cs`, `WinSysCleaner.cs`, `Winapp2Parser.cs`, `AppPaths.cs`, `PostCleanService.cs`, `PluginPaths.cs`, `AppSettings.cs`, `CleaningService.cs`, `SilentRunner.cs`, `Winapp2.ini`, `Winsys.ini`, `Winsys2.ini`, remove `Winappx.ini`). Preserve `IsProtectedBrowserSessionFile`, `/AUTO` `Dangerous *` exclusion, `PortableJson`, `SqliteVacuumCompactor`, `ShellNotificationRefresh`. Verify `dotnet test` passes (Green).

### Checkpoint 1: Core & Tests Green
- [ ] `dotnet test FluentCleaner.Tests/FluentCleaner.Tests.csproj -c Release -p:Platform=x64` passes 100%

### Phase 2: UI, ViewModels, Settings Split & Store Prep
- **Task 17.4 (M):** Port `c9e2c21` Store assets/manifest (`Assets/Store/*.png`, `Package.appxmanifest`, `App.xaml.cs`, `AppInfo.cs`, `MainWindow.xaml`) and update `FluentCleaner.csproj` (`26.12.03`, `StoreBuild` props, linked `AppChannel.cs`, `WinSysCleaner.cs`, `UninstallCommandParser.cs`, NO duplicate `Assets\AppIcons\*.svg` glob).
- **Task 17.5 (L — split into ViewModel + CleanerPage + Settings):**
  - **17.5a:** Merge `CleanerCategoryViewModel.cs`, `ResultLines.cs`, and `CleanerPageViewModel.cs` — adopt `IsCleanDone`, `IsIndeterminate`, `SelectedWarning`, `OfferElevation`, while **preserving** `CatalogueCount`, `DonutChart` byte buckets, `CleanHistory` logging, `_suppressSave` + `PruneUnselectedScanResults()`, `RefreshStats()`, `FileLocksmith` / `ProcessDetection` / `LogTruncation` / `RegexFiltering`.
  - **17.5b:** Merge `CleanerPage.xaml(.cs)` — adopt `ExcludeRegKey_Click` and `Sort(byName)` while **preserving** `DonutChart`, `UnlockLockedFiles_Click`, `ShareSelection_Click`, scoped `OnViewModelPropertyChanged`, `UpdateStatusBar()`, `Unloaded` cleanup, and all §16 `try/catch` guards.
  - **17.5c:** Port `Views/Settings/*SettingsPage.xaml(.cs)` + `CookiesSettingsView.xaml(.cs)` (`Microsoft.Windows.Storage.Pickers` instead of UWP pickers) and re-wire our custom features (`PortableJson` export/import, `SqliteVacuumCompactor`, `ShellNotificationRefresh`, `CleanHistory` settings, and §16 `async void try/catch` guards) into the new modular sub-pages.
- **Task 17.6 (S):** Port docs commits (`40729dc`, `dcaf614`, `97b78fe`..`1d3349b`: `docs/*`, `README.md`) while keeping SentinelLabs custom badges/notes intact.

### Checkpoint 2: Full Release NativeAOT Build & Test Gate
- [ ] `dotnet test` passes all existing (32) + new TDD tests
- [ ] `dotnet publish FluentCleaner\FluentCleaner.csproj -c Release -p:Platform=x64 -r win-x64` succeeds (`exit=0`)

### Phase 3: Multi-Branch Propagation, Deploy & Verification
- **Task 17.7 (S):** Record `upstream-mirror` merge (`f24804f`) cleanly on `main`, run `python D:\SentinelLabs\tools\check_upstream_sync.py --mode done --upstream-ref origin/upstream-mirror`, `evidence_gate.py scan --git-changed`, and `cli.py close-cycle --repo FluentCleaner`.
- **Task 17.8 (M):** Enforce branch governance & propagate upstream updates cleanly:
  1. On **`custom`**: merge ONLY **`feat/file-locksmith`** (closed PR #261), **`fix/upstream-browser-safety-and-selection`** (closed PR #268), and the upstream-mirror updates (`origin/upstream-mirror`) — **never** merge `main` or other `feat/*` branches into `custom`.
  2. **Delete** `feat/file-locksmith` and `fix/upstream-browser-safety-and-selection` (locally and on `origin`, with explicit git-mutation approval).
  3. On remaining **`feat/*`** branches (9 branches): merge `origin/upstream-mirror` (or rebase/port upstream updates onto each) and then **merge all branches (including `custom` and all `feat/*` branches) into `main`**.
  4. Fast-forward local **`upstream-mirror`** to `origin/upstream-mirror` (`f24804f`).
- **Task 17.9 (S):** Deploy published `Release win-x64` binary to `D:\Program\FluentCleaner` (preserving `settings.json`), update `Tasks.md` with `evidence_gate.py` receipts, and `git push origin --all` (with explicit approval).

---

## 5. Risks & Mitigations

| Risk | Impact | Mitigation |
|---|---|---|
| `WinSysCleaner.cs` `#if NET` COM source-gen fails under `.NET 10` NativeAOT (`PublishAot=true`) | High | Verify `dotnet publish -c Release -p:Platform=x64 -r win-x64` early in Checkpoint 2; fix any CsWinRT/ComWrappers warnings before branch propagation. |
| `SettingsPage` split drops `PortableJson`, `SqliteVacuum`, or §16 `async void` guards | High | Explicitly audit every handler moved from `SettingsPage.xaml.cs` into `Views/Settings/*SettingsPage.xaml.cs` in Task 17.5c. |
| `AppPaths.IsPackaged` or `UninstallCommandParser.cs` link missing after csproj merge | Medium | Verify `UninstallCommandParser.cs`, `AppChannel.cs`, `WinSysCleaner.cs` are all linked in `FluentCleaner.csproj`, and no duplicate `Assets\AppIcons\*.svg` glob is added. |
| `upstream-mirror` vs `main` future conflict | Low | Merge `origin/upstream-mirror` (`f24804f`) into `main` using real merge commit (`git merge --no-commit origin/upstream-mirror` + surgical resolution) so Git records `f24804f` as an ancestor of `main`! |
