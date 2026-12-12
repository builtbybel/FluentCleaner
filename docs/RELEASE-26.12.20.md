# FluentCleaner 26.12.20 · One Engine

The biggest release in months, for both editions.

Modern and Classic now run the exact same cleaning engine. One copy instead of two, almost a thousand lines gone, and every fix lands in both from now on. Modern gets plugins: Tweaks, Apps, Cookies, Terminal and Custom, each with its own switch. Off means gone, not hidden, it doesn't even load. And a fresh WinUI underneath. Classic picks up the best old CrapCleaner habits: every file in one list, one-click cleaning, and warnings you can turn off.

Plus a pile of fixes. Thanks to everyone who reported and kept pushing, a good part of this one is yours.

Modern **26.12.20**, Classic **1.25.400**. [Downloads at the bottom](#two-editions-one-cleaner).

> [!IMPORTANT]
> **Modern ZIP users: one click first.** This build needs the [Windows App Runtime 2.7](https://aka.ms/windowsappsdk/2.7/2.7.2/windowsappruntimeinstall-x64.exe). If FluentCleaner doesn't start after the update, that's the missing piece. Installed once, it also covers every 2.x build after this. Store users don't need to do anything

> [!NOTE]
> **Store users: you're stuck on 26.12.3 for now, sorry.** Microsoft is still chewing on one restricted capability, `unvirtualizedResources`. Cleaning files works fine without it, but Windows redirects some registry writes of Store apps into a private copy. So the Tweaks and registry cleaning may not reach your real system there. Everything in this release lands in the Store the moment they say yes. Can't wait? Grab the ZIP below.
>
> Know your way around Store certification and why Microsoft is this picky about it? [Ping me](https://github.com/builtbybel/FluentCleaner/issues), any hint helps

---

## 🧩 Plugins, your call

- **[New]** [Modern] Settings > Plugins: one switch each for Tweaks, Apps, Cookies, Terminal and Custom. Off means out of the + menu and never loaded. The cleaner always stays
- **[New]** [Modern] Restore tabs on start (Settings > General, off by default). Cookies, Tweaks, whatever you had open comes back in the same order. Switched-off plugins stay out
- **[Changed]** [Modern] The Cookie Manager moved out of Settings and into the + menu, so it's one click away whenever you want it. Switch it off and your keep list still protects those sites while cleaning
- **[Changed]** [Modern] Terminal and Custom are real plugins now, same as Tweaks and Apps. Each one lives in its own folder, delete the folder and the plugin is gone. Nothing in the core knows them except one list

---

## 🧹 Fewer clicks, fewer popups

- **[New]** [Modern, Classic] Hide warning messages, Settings > General in Modern, Settings > Advanced in Classic. Off by default. Switch it on and the "browser is still open" and "this removes your logins" prompts are gone. CCleaner had it for years, now we do too ([#305](https://github.com/builtbybel/FluentCleaner/issues/305))
- **[New]** [Classic] "View detailed results" after Analyze shows every file of every entry in one list. A dropdown up top jumps between entries without going back to the summary, like CCleaner had it ([#305](https://github.com/builtbybel/FluentCleaner/issues/305))
- **[Changed]** [Classic] Run Cleaner works without Analyze first, one click scans and cleans, like Modern. The extra "clean everything?" box is gone too ([#305](https://github.com/builtbybel/FluentCleaner/issues/305))
- **[Fixed]** [Modern] Cancel during the scan that Run Cleaner starts by itself really cancels now. Before, it went on and cleaned whatever it had found so far
- **[Fixed]** [Classic] The divider between the entry tree and the results stays where you put it, also after a restart. Maximizing the window doesn't stretch the tree to half the screen anymore ([#305](https://github.com/builtbybel/FluentCleaner/issues/305))

---

## 🧠 One engine, finally

- **[Changed]** [Modern, Classic] The cleaning engine used to exist twice, one copy per edition. Now there's exactly one in FluentCleaner.Core and both editions run the same code. ~970 lines gone, and every fix lands in both at once (Core and Modern are open source as always, Classic is still closed, [here's why](https://github.com/builtbybel/FluentCleaner/blob/main/FluentCleaner.Classic/WHY_CLASSIC_IS_CLOSED_SOURCE.md))
- **[Changed]** [Modern, Classic] Wildcards in exclusions run through a tiny matcher of their own instead of a regex per file. Checking a file against them is about 5x faster in Classic, entries with lots of exclusions scan a bit quicker
- **[Fixed]** [Classic] The Recycle Bin icon on the desktop shows empty right after cleaning, not only once you open it
- **[Fixed]** [Classic] One cookie database acting up can't stop the whole clean anymore. It gets skipped, the rest keeps going

---

## 🔧 Under the hood

- **[Changed]** [Modern] Windows App SDK 2.0.1 → 2.7.2, the latest. Same size, same speed, newer WinUI underneath. The ZIP needs the 2.7 runtime now, see the note at the top
- **[Changed]** [Modern] Less code, more WinUI. Show/hide runs on plain x:Bind now, no converter in between, and the tab slide-in is switched off in XAML instead of digging through the visual tree. Same look, fewer moving parts
- **[Changed]** [Modern] Restored tabs build their page on first click, so starting with seven tabs is as fast as starting with one
- **[Changed]** [Classic] The Cleaner view went on a diet. Everything on the results side (summary, detailed results, sorting, the exclude menu) lives in its own ResultsView now. 867 → 583 lines, the designer file cut in half. Looks and works exactly the same
- **[Changed]** [Classic] Settings > Handoff / CLI is now Settings > Advanced. Hide warning messages up top, the command line cheat sheet below
- **[Removed]** [Classic] The CrapCheckThis handoff (`/FROMCRAPCHECK` and "Analyze handoff file") is gone, almost nobody used it. One file and ~200 lines lighter. The command line itself stays: `--analyze`, `--clean`, `--category`, `/AUTO`

---

## Translations

- **[Translation]** [Modern] Arabic is new, every string translated, thanks @moamen-ui ([#300](https://github.com/builtbybel/FluentCleaner/pull/300))
- **[Translation]** [Modern] Brazilian Portuguese updated and caught up with the latest strings, thanks @igorruckert ([#301](https://github.com/builtbybel/FluentCleaner/pull/301))
- **[Translation]** [Modern, Classic] Lithuanian polished, thanks @Tichij ([#303](https://github.com/builtbybel/FluentCleaner/pull/303))

---

## Two editions, one cleaner

Same cleaning engine, two independent builds, three ways to get them. All free, no ads.

| | For whom | Needs | Latest |
|---|---|---|---|
| 🛍️ **Modern** · Microsoft Store | just want it to work and update itself | Windows 10 1809+, nothing else | **26.12.3** ¹ — [Get it](https://apps.microsoft.com/detail/9N7FRSWZ400T?mode=direct) |
| 📦 **Modern** · ZIP | portable, full admin features, tabs, tweaker, debloater | Windows 10 1809+ · [Windows App Runtime 2.7](https://aka.ms/windowsappsdk/2.7/2.7.2/windowsappruntimeinstall-x64.exe) | **26.12.20** — [Download](https://github.com/builtbybel/FluentCleaner/releases/latest/download/FluentCleaner-win-x64.zip) |
| 🧰 **Classic** · WinForms | older or slower PCs, USB sticks, locked-down machines | .NET&nbsp;4.8, already on your PC · 1 MB | **1.25.400** — [Download](https://github.com/builtbybel/FluentCleaner/releases/latest/download/FluentCleaner-Classic-net48.zip) |

¹ the Store follows when Microsoft's review is done. I don't control that one.

`winget install --id Builtbybel.FluentCleaner --exact` installs the Modern ZIP.

Not sure which one? [Modern vs. Classic](https://github.com/builtbybel/FluentCleaner/releases/tag/classic-1.0.0)

> [!TIP]
> **Free, no ads, no paid version. If FluentCleaner saved you a few GB, buy me a coffee and it keeps going.**
> ☕ **[Ko-fi](https://ko-fi.com/builtbybel)** · 💙 **[PayPal](https://www.paypal.com/donate/?hosted_button_id=99X8UQJQP96WN)**
