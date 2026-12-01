[<a href="README.md">English</a>]| [<a href="README_ID.md">Indonesia</a>]| [<a href="README_PL.md">Polski</a>]

> [!TIP]
> **still on CCleaner?** 👉 [builtbybel.github.io/FluentCleaner/switch](https://builtbybel.github.io/FluentCleaner/switch)
> why people come over, side by side, no marketing math.

> [!WARNING]
> **fake download sites exist.** the only official places are this repo ([Releases](https://github.com/builtbybel/FluentCleaner/releases)), the [Microsoft Store](https://apps.microsoft.com/detail/9N7FRSWZ400T), [builtbybel.github.io/FluentCleaner](https://builtbybel.github.io/FluentCleaner) and winget. anything else, no matter how polished (looking at you, old fluentcleaner.org), isn't me. 🛡️
---

# FluentCleaner
### modern, transparent, no spyware, no scareware, no dark patterns, no upsell garbage, no fake registry magic

<a href="https://apps.microsoft.com/detail/9N7FRSWZ400T?mode=direct"><img src="https://get.microsoft.com/images/en-us%20dark.svg" width="200" alt="Get it from Microsoft" /></a>
&nbsp;
<a href="https://github.com/builtbybel/FluentCleaner/releases/latest"><img src="https://img.shields.io/badge/or_grab_the_ZIP-GitHub-1b1a1f?style=for-the-badge&logo=github" height="56" alt="Download ZIP from GitHub" /></a>


<img width="1536" height="1024" alt="FluentCleaner" src="FluentCleaner/Assets/Banner.png" />


_i built my own take on a cleaner, inspired by the old CCleaner from back in the 2006 days, just adapted to how things should work today. modern (built with WinUI 3), minimal and focused on actually cleaning what matters (without all the usual nonsense)_
 
i built this because at some point you start noticing a pattern

things that were genuinely good… slowly become worse.
small devs ship something great, a company buys it, optimizes it into oblivion, and suddenly you're left wondering how a simple tool turned into a "what happened here?" story. Ccleaner is basically a case study at this point, everyone knows, nobody needs another paragraph about it

funny enough, CrapCleaner only ever really survived because of the community around it, especially things like the [winapp2.ini](https://github.com/moscadotto/winapp2) signatures. that ecosystem did more for the tool than most official decisions ever did.

i was too lazy to rebuild all cleaners natively, so i just wrote a parser for that format instead. turns out its fast. like… surprisingly fast. faster than what i remember from the old piriform implementation (no idea why that was so slow, proprietary formats, overengineering, or just history doing its thing. doesnt matter anymore anyway)

the UI is built in WinUI3 you know, Microsofts "beautiful but slow" framework, except somehow it still manages to outperform the original. go figure

companies today dont really compete on making things better. they compete on who can add more noise without breaking everything completely. and somewhere along the way, "good tools" just turned into "things people remember fondly"

CCleaner used to be great. now it’s mostly a warning.

anyway, im not trying to fix the indutry. just wanted something that doesnt suck. i'll probably get bored, or it'll evolve into something else, and we end up back at square one like always.

for now i just called it **FluentCleaner**.

it wasnt even meant to be public, but a lot of genuinely nice people asked me to release it, so i probably will
here's a first preview so you can get a feel for the direction. i might end up funding it through donations, we'll see.

if you like it, cool. if not, also fair

---

## About This Fork & Submitted Upstream PRs

This repository (`varunagarwal-pro/FluentCleaner`) is a fork of [**builtbybel/FluentCleaner**](https://github.com/builtbybel/FluentCleaner).

Every change listed below lives on its own branch and has been submitted as a separate Pull Request to the upstream repository. Incorporating them upstream is entirely up to the original maintainer. Everything from the original README—including the download links, FAQ, and philosophy—is kept intact below.

### What Changed (By Branch / PR)

| Branch / PR | What It Does | Measured / Structural Impact |
|---|---|---|
| `feat/file-locksmith` | Replaces Restart Manager binary-split scanning with PowerToys-style `NtQuerySystemInformation` (`SystemExtendedHandleInformation`), `ObjectTypeIndex` pre-filtering, `QueryDosDeviceW` path mapping, 40 ms stall-safe `NtQueryObject` queries, parallel per-PID handle/module workers, and in-memory pruning on **Close & Delete** / **Exclude**. | Cuts lock analysis on ~560 files from **>60 s** of Restart Manager IPC round-trips down to a single kernel snapshot + parallel workers, skips 95%+ of non-file handles before `DuplicateHandle`, and stops re-scanning all categories after unlocking one process. |
| `perf/parallel-file-scanning` | Replaces per-pattern `Directory.EnumerateFiles` + extra `FileInfo.Length` / `File.Exists` calls with single-pass `FileSystemEnumerable`, `Marshal.GetLastWin32Error()` deletability checks, `Parallel.ForEach` over top-level subdirectories, and parallel file deletion / CLI execution. | Eliminates redundant kernel stat syscalls per file and saturates multi-core NVMe I/O during both **Analyze** and **Clean**. |
| `feat/ui-enhancements` | Adds `ScanProgressEstimator` (rate-based `%` and ETA with warm-up guard), 150 ms `SearchText` debounce, 20 s `HttpClient` timeout for AI explanations, descending size sort, and NativeAOT `SettingsNav` fixes. | Prevents UI thread churn while typing in search and avoids indefinite network hangs. |
| `feat/fluent-enterprise-ui` | Adds the live `% · rules · ETA` progress strip, pinnable/auto-collapsible nav rail, projected SSD space preview, lifetime sparkline flyout, cached `PackageManager` + throttled icon extraction, Win11 System32 icon fallback, and deterministic `AppWindow.Closing` cleanup. | Removes repeated `PackageManager` queries on UI render and guarantees clean process exit. |
| `feat/cookie-manager-scale-intelligent-scan` | Moves cookie whitelist matching to an indexed SQLite temp table (`PopulateTempDomainTable`), adds 1-click intelligent domain scanning, and gives cookie lists fixed-height internal scrollbars. | Benchmarked at **13.4 ms** across 1,000+ keep-list domains with zero SQLite expression-depth errors. |
| `feat/sqlite-vacuum-compactor` | Adds a 64-bit multi-core native `winsqlite3.dll` `VACUUM` pass (**Optimize & Compact Databases**) for Chrome, Edge, Brave, Firefox, and VS Code. | Compacts fragmented browser/editor SQLite databases in parallel without external CLI tools. |
| `feat/shell-notification-refresh` | Fires `SHChangeNotify` after cleanup. | Refreshes Explorer views and icon caches immediately without restarting `explorer.exe`. |
| `feat/process-detection-badges` | Adds 64-bit async running-process detection with TTL caching, auto-refresh on window focus, and `Unloaded` event cleanup. | Surfaces **In Use** badges accurately without blocking the UI thread or leaking window activation handlers. |
| `feat/log-file-truncation` | Adds `FileKeyFlag.Truncate` using shared read/write `FileStream.SetLength(0)` with `IOException` lock-recovery fallback. | Reclaims active, locked log files down to 0 bytes when deletion is blocked. |
| `feat/regex-path-filtering` | Adds compiled `wholeregex` / `nwholeregex` directory pruning with a 250 ms ReDoS timeout (`SafeIsMatch`). | Skips excluded directory trees before recursion and prevents catastrophic regex backtracking. |
| `custom` | Disposes `Process.Start` handles across 9 call sites, adds 18 xUnit tests (`ScanProgressEstimatorTests` + audit seam tests), and tracks work in `Tasks.md`. | Eliminates native process handle leaks and locks down core regressions with automated tests. |

---

## 🚀 Download Latest Stable
FluentCleaner comes in two flavors. Same cleaning engine and winapp2.ini parser underneath, different UI and runtime story.

|  | **FluentCleaner** (WinUI 3) | **FluentCleaner Classic** |
|---|---|---|
| Framework | .NET 10 + Windows App SDK | .NET Framework 4.8 (WinForms) |
| Deployment | self-contained (runtime bundled) | framework-dependent (uses the runtime already on your system) |
| Unpacked size | ~140 MB | ~3.57 MB |
| Files | 243 | 20 |
| Platform | x64 / ARM64, Windows 10 build 17763+ | practically any Windows |
| Shared engine | `FluentCleaner.Core` (netstandard2.0) — scan/clean logic, Winapp2.ini parser | same |
| Requirements | Windows 10 2004 (Build 19041) or later + [Windows App SDK 2.0.1 runtime](https://aka.ms/windowsappsdk/2.0/2.0.1/windowsappruntimeinstall-x64.exe) (installed once, separately) | none — uses whatever .NET Framework is already on your system |
| Download | [⬇ Latest](https://github.com/builtbybel/FluentCleaner/releases/latest/download/FluentCleaner-win-x64.zip) | [⬇ Latest](https://github.com/builtbybel/FluentCleaner/releases/latest/download/FluentCleaner-Classic-net48.zip) · [more info](https://github.com/builtbybel/FluentCleaner/releases/tag/classic-1.0.0) |

**Not sure which one to grab?** If you want the modern look and don't mind installing the Windows App SDK once, go with the main version. If you want something tiny, portable, and framework-dependent (or you're on an older/locked-down machine), grab Classic.

### Get it from the Microsoft Store

The modern edition is in the [Microsoft Store](https://apps.microsoft.com/detail/9N7FRSWZ400T) too. one click, Windows keeps it updated, no runtime to install by hand.

two things are different from the ZIP, both because of how Store apps work:
- it never asks for admin rights by itself. for Windows.old and the other system stuff, right-click it > **Run as administrator**
- Windows Update Cleanup isn't there. Windows won't let Store apps talk to the component store, it just spins for 2 minutes and finds nothing. ZIP only

### Install with WinGet

The modern **WinUI 3 edition** is also available through Windows Package Manager:

```powershell
winget install --id Builtbybel.FluentCleaner --exact
```

Already installed? Update to the latest release with:
```powershell
winget upgrade --id Builtbybel.FluentCleaner --exact
```
_WinGet currently installs the modern edition. FluentCleaner Classic remains available as a portable download._

> 💬 **Classic or Modern?** [Vote here](https://github.com/builtbybel/FluentCleaner/discussions/100) — curious which one people actually end up using day to day.

## ❤️ Support

no company behind this, no investors, no marketing department. just one person building a tool because the alternative got worse every year. every bit of support helps keep it going

| PayPal | Ko-fi |
|---|---|
| [Donate via PayPal](https://www.paypal.com/donate/?hosted_button_id=99X8UQJQP96WN) | [Support on Ko-fi](https://ko-fi.com/builtbybel) |

small start, same as CCleaner once was

## FAQ

<details>
<summary>will this make my PC faster?</summary>

honestly? it depends and that's not a cop-out

on a modern system with plenty of free space, you probably won't notice a dramatic speed boost.
but Microsoft themselves say that running low on storage can slow things down and even block 
Windows updates ([source](https://support.microsoft.com/en-us/windows/free-up-drive-space-in-windows-85529ccb-c365-490d-b548-831022bc9b32)) so if your drive is getting full, cleaning matters more than you'd think.

beyond speed, there are solid reasons to clean regularly:
- reclaim disk space that's been quietly eaten up over months
- troubleshoot app issues caused by corrupted cache
- shrink backup size
- privacy, browser data, recently opened file lists, leftover traces from apps you uninstalled
- keep Windows updates running smoothly
- or just because a tidy system feels better. also valid.

Microsoft recommends doing this monthly. Storage Sense does it automatically.
FluentCleaner just gives you more control over what exactly gets cleaned

</details>

<details>
<summary>FluentCleaner (Modern/WinUI version) shows "Unknown Hard Error" or won't launch</summary>

the modern version requires the exact [Windows App SDK 2.0.1 x64 runtime](https://aka.ms/windowsappsdk/2.0/2.0.1/windowsappruntimeinstall-x64.exe).
an older or newer Windows App SDK runtime will not work.

after installing it, restart Windows so the runtime can register properly.
if the problem continues, add the exact error and your Windows version to [issue #85](https://github.com/builtbybel/FluentCleaner/issues/85).

</details>

<details>
<summary>what even is winapp2.ini?</summary>

a community-maintained database of cleaning rules for Windows apps,
thousands of entries built up over 15+ years. it tells FluentCleaner exactly
what to clean for each app: which temp folders, which cache paths, which registry keys.
no guessing, no sweeping wildcards across your whole drive.
every entry is specific, inspectable, and auditable. that's the whole point.

</details>

<details>

<summary>what are flavors?</summary>

winapp2.ini comes in different variants depending on which tool you're using.
FluentCleaner uses the original CCleaner flavor, the same one that powered
the tool back when it was still worth using

</details>

<details>
<summary>is it safe?</summary>

it's as safe as what you enable. nothing runs without you selecting it first.
winapp2.ini entries only target what they're explicitly told to target,
no broad "delete everything in temp" nonsense.
that said: it deletes files. take a backup if something feels important

</details>

<details>
<summary>why WinUI 3?</summary>

because it's 2026 and windows tools shouldn't look like they were built in 2009.
also fluent design is literally in the name. felt right

</details>

<details>
<summary>CCleaner 7 dropped winapp2.ini support, what does that mean for FluentCleaner?</summary>

nothing. FluentCleaner has its own parser, completely independent of CCleaner
CCleaner dropping support was honestly part of the motivation to build this

</details>

<details>

<summary>can i translate FluentCleaner into my language?</summary>

yes please 🙌 it's built for it. here's the whole process:

1. copy `FluentCleaner/Strings/en-US/Resources.resw`
2. create `FluentCleaner/Strings/{your-locale}/Resources.resw` (e.g. `fr-FR`, `pt-BR`, `zh-CN`)
3. translate every `<value>` — **leave the key names (`name="..."`) untouched**
4. set `LblTranslatorCredit` to your name (add your site if you want the credit)
5. open a pull request 🎉

two things that trip people up:
- **don't touch the XML structure** — no editing `<data>`, `<resheader>`, the version header or the `<?xml ...>` line. only the text inside `<value>` gets translated.
- **this is only for the app UI.** the cleaning databases (winapp2.ini etc.) come from the upstream Winapp2 project and aren't translated here.

save the file as UTF-8 and you're good. don't see your language yet? that just means nobody's done it — could be you 😉

</details>

<details>
<summary>can i translate FluentCleaner Classic into my language?</summary>

absolutely 🙌 Classic loads its translations from loose JSON files at runtime, so no recompilation is needed.

1. copy `FluentCleaner.Classic/Localization/en.json`
2. rename it to your locale (e.g. `fr-FR.json`, `pt-BR.json`, `ja-JP.json`)
3. translate the string values — **keep every key and placeholder such as `{0}` unchanged**
4. fill in `_Meta_LanguageDisplayName`, `_Meta_TranslatorName` and optionally `_Meta_TranslatorWebsite`
5. test it from **Options > Settings > Open localization folder**
6. submit the JSON file through a pull request or GitHub issue 🎉

see the full [Classic translation guide](FluentCleaner.Classic/TRANSLATING_CLASSIC.md) for details.

</details>

<details>
<summary>can i use a custom winapp2 database?</summary>

yes. FluentCleaner isn't locked to one source.

tools like BBleachBit (primarily a Linux cleaner, discovered it through this project actually,
but the UI was bad enough that it came right back off), and others have their own flavors of winapp2.ini,
slightly modified versions tuned for their specific needs. you can grab any of them
(or build your own) and plug it straight into FluentCleaner.

just drop the file somewhere on your system, then head to:
**Settings > Database > Custom** and point it at your file. that's it.

the official database from the winapp2 project lives here:
https://github.com/MoscaDotTo/Winapp2, it's community-maintained, 
updated regularly, and covers thousands of apps. a solid starting point
if you want more coverage than the default.

</details>

<details>
<summary>where can i follow development?</summary>

i post insider stuff, early builds and the occasional rant about winui on **[x/twitter](https://x.com/builtbybel)**. if you want to know what's coming before it lands in a release, that's the place.

issues and feature requests go here on github as usual.

</details>

<a id="task-scheduler"></a>
<details>
<summary>Can I run FluentCleaner without a UI / from Task Scheduler?</summary>
yes.

```powershell
FluentCleaner.exe /AUTO
```

Runs a silent cleanup using your currently saved selection and exits immediately.  
No window, prompts or interaction.

```powershell
FluentCleaner.exe /AUTO /SHUTDOWN
```

Same behavior, but shuts Windows down after cleanup finishes.  
`/SHUTDOWN` alone does nothing.

### Logging

Each automatic run appends a detailed log to:

```txt
%AppData%\FluentCleaner\auto.log
```

The log contains:
- timestamp
- every deleted path grouped by entry
- total cleaned size

### Scheduling

To automate cleanup:

1. Open **Windows Task Scheduler**
2. Create a new task
3. Add `FluentCleaner.exe`
4. Use `/AUTO` as argument

No built-in scheduler UI needed.

</details>

<details>
<summary>which Windows versions are supported?</summary>

FluentCleaner officially supports:

- Windows 10 2004 (Build 19041) and later
- Windows 11

No Windows 11 requirement.
Despite using WinUI 3, the app is intentionally built to remain compatible with modern Windows 10 systems as well

</details>

<details>
<summary>can i support development?</summary>

yes,if you'd like to 😄

FluentCleaner is a one-person project, not a multi-million dollar company with investors and a marketing department.

If you want to support development financially, you can do so here:
[PayPal](https://www.paypal.com/donate/?hosted_button_id=99X8UQJQP96WN)


</details>

 ## Optimizer Myths
 
<details>
<summary>why doesn't FluentCleaner have X?</summary>

<details>
<summary>secure file deletion (dod 7-pass, gutmann 35-pass…)</summary>

short answer: it would look impressive and do nothing useful.

secure overwrite made sense in the 90s when hdds were standard and forensic recovery was a real concern. today:

- **ssds** use wear leveling and trim. the controller decides where bits physically land,not your software. you can overwrite a file 35 times and the controller writes to different nand blocks anyway. gutmann himself noted this in an addendum to his own paper.
- **the files Fluentcleaner deletes** are browser cache, temp files and log entries. if someone is forensically recovering your discord cache you have bigger problems than your cleaner's deletion method.

normal file deletion is correct here. anything else is security theater.

</details>

<details>
<summary>registry cleaner</summary>

deliberate omission, worth explaining.

the premise sounds reasonable ; orphaned keys accumulate, windows slows down, cleaning helps. in practice:

- windows loads registry keys on demand. ten thousand orphaned uninstaller entries have zero measurable impact on boot time or performance. this has been benchmarked to death.
- the risk/reward is completely inverted. a registry cleaner that removes the wrong key can break applications or in edge cases the os itself. the upside is placebo. the downside is a broken install.

ccleaner has one because it's a selling point that *sounds* technical. FluentCleaner doesn't have one because shipping a feature that exists to look good rather than do good would be dishonest.

if you actually need to clean up after a broken uninstaller;[autoruns](https://learn.microsoft.com/en-us/sysinternals/downloads/autoruns) or a targeted manual edit is the right tool, not a bulk cleaner.

</details>


<details>
<summary>general philosophy</summary>

FluentCleaner targets things that are unambiguously junk;cache files, temp data, leftover logs. it deliberately avoids the feature creep that turned ccleaner from a focused utility into bloatware with a vpn upsell on every launch.



fewer features. honest features.

</details>

</details>

