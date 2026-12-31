# Rule packs

Cleaners from the community. In FluentCleaner click **Database** down in the cleaner, then **Rule packs**, and install what you like. A pack lands in `Custom\` like any cleaner you write yourself. Nothing gets cleaned until you tick its entries.

## Send me yours

1. Write your rules in the usual [Winapp2 format](https://github.com/builtbybel/FluentCleaner/blob/main/Winapp2-Format_EN.md). One `.ini` per pack, lowercase name with dashes, like `game-launchers.ini`
2. Add your pack to `index.json`:

```json
{
  "name": "Game Launchers",
  "file": "game-launchers.ini",
  "author": "your-github-name",
  "description": "Caches and logs of Steam, Epic and GOG Galaxy. One or two sentences, that's it.",
  "category": "games",
  "icon": "E7FC",
  "color": "#22C55E"
}
```

`category` is one of `windows`, `apps`, `browsers`, `development` or `games`. Pick the one that fits best, the gallery sorts by it.

`icon` is a [Segoe Fluent Icons](https://learn.microsoft.com/windows/apps/design/style/segoe-fluent-icons-font) code, `color` the tile behind it.

3. Open a pull request. I read every rule before it goes in, these things delete files after all

## What gets in

- Caches, logs, temp files, crash dumps. Stuff an app builds again by itself
- `DetectFile` or `Detect` on every entry, so it only shows up when the app is there
- `Warning=` when cleaning has a side effect (signed out, slower first start…)
- `Default=False`, you decide what gets ticked

## What doesn't

- Anything in Documents, Pictures, Desktop, Downloads or a whole user folder or drive
- Saves, settings, passwords, browser profiles as a whole
- Rules that are already in [Winapp2](https://github.com/MoscaDotTo/Winapp2). Those belong there, everyone gets them

Testing your pack before the PR: put `"RulePacksUrl": "C:\\path\\to\\your\\rules"` in FluentCleaner's `settings.json`, the gallery then reads that folder instead of GitHub.
