# Upstream Divergence Map (builtbybel/FluentCleaner -> FluentCleaner)

Purpose: tell any agent how an upstream concept looks in this repo, so a port is a translation and not a guess.

Confidence tags: **[VERIFIED]** = confirmed against both repos (cite a path). **[UNVERIFIED]** = inferred; the first agent to touch that area confirms or corrects it and removes the tag in the same commit.
Path convention: local paths are relative to the project root; the checker matches by path ending.

## 1. Ground rules
1. An upstream commit is a lesson plus a patch. If the patch does not fit, apply the lesson.
2. This repo's architecture wins every conflict.
3. Local-only features (section 4) are never deleted or weakened by a merge.

## 2. Translation table
| Upstream concept (upstream path) | Local equivalent (local path) | Notes and pitfalls | Tag |
|---|---|---|---|
| Core VolumeCache engine (`FluentCleaner.Core/Services/WinSysCleaner.cs`) | `FluentCleaner.Core/Services/WinSysCleaner.cs` (linked in `FluentCleaner/FluentCleaner.csproj`) | `FluentCleaner.csproj` links Core files via `<Compile Include>` instead of `ProjectReference` | [VERIFIED] |
| Store & portable paths (`FluentCleaner/Services/AppPaths.cs`) | `FluentCleaner/Services/AppPaths.cs` | ZIP builds keep `AppContext.BaseDirectory`; MSIX uses `%LocalAppData%\FluentCleaner` | [VERIFIED] |
| Settings sub-pages (`FluentCleaner/Views/Settings/*.xaml`) | `FluentCleaner/Views/Settings/*.xaml` + `SettingsPage.xaml.cs` | Must preserve `PortableJson`, `SqliteVacuumCompactor`, `ShellNotificationRefresh`, and §16 `async void try/catch` guards | [VERIFIED] |
| Cleaner page & VM (`FluentCleaner/ViewModels/CleanerPageViewModel.cs`) | `FluentCleaner/ViewModels/CleanerPageViewModel.cs` | Fork keeps `DonutChart`, `CatalogueCount`, `CleanHistory`, `_suppressSave`, `PruneUnselectedScanResults()`, `FileLocksmith` | [VERIFIED] |
| Program uninstaller (`FluentCleaner/Plugins/Apps/ProgramService.cs`) | `FluentCleaner/Plugins/Apps/ProgramService.cs` + `FluentCleaner.Core/Services/UninstallCommandParser.cs` | Never regress to `cmd.exe /c` shell invocation | [VERIFIED] |

## 3. Hard "never" list
- Never remove `IsProtectedBrowserSessionFile` guards in `CleaningService.cs` (sequential or parallel `Parallel.ForEach`).
- Never remove `/AUTO` first-run `Dangerous *` category exclusion in `SilentRunner.cs`.
- Never replace `UninstallCommandParser.TryParseCommand` with `cmd.exe /c` in `ProgramService.cs`.
- Never duplicate `<Content Include="Assets\AppIcons\*.svg">` in `FluentCleaner.csproj` (`<Content Include="Assets\**">` already covers it).
- Never drop `DonutChart`, `CatalogueCount`, `FileLocksmith`, `CookieManager`, `PortableJson`, `SqliteVacuumCompactor`, `ShellNotificationRefresh`, `ProcessDetectionBadges`, `LogFileTruncation`, `RegexPathFiltering`, or 33 bundled SVGs.
- Never commit CRLF line endings or tracked `FluentCleaner/temp/` files.

## 4. Local-only features (no upstream equivalent; protect during merges)
- `FluentCleaner/Services/AppIconResolverService.cs` + 33 bundled SVGs in `FluentCleaner/Assets/AppIcons/*.svg`
- `FluentCleaner.Core/Services/UninstallCommandParser.cs`
- `FluentCleaner/Views/FileLocksmithDialog.xaml(.cs)` & `FluentCleaner/Services/FileLocksmithService.cs` (PR #261)
- `FluentCleaner.Core/Services/SqliteCompactorService.cs` & `SqliteCompactorTargets.cs`
- `FluentCleaner.Core/Services/LockedFileFilter.cs`
- `FluentCleaner/WindowsSystemRules.ini`
- `FluentCleaner/ViewModels/CleanerPageViewModel.cs` (`DonutChart` byte buckets, `CatalogueCount`, `CleanHistory`, `_suppressSave`)
- `FluentCleaner.Tests/AuditRemediationTests.cs` & `FluentCleaner.Tests/UpstreamWinsysTests.cs`

## 5. Open items to verify
- Verify `WinSysCleaner.cs` `#if NET` `StrategyBasedComWrappers` compiles cleanly under `.NET 10` NativeAOT (`PublishAot=true`).
