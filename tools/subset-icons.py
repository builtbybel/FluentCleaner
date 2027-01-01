# cuts the few icons the cleaner uses out of Fluent UI System Icons, into FluentCleaner/Assets/FluentIcons.otf
# only needed when an icon is added. needs: pip install fonttools
# font: SeagullFluentIcons.otf from the FluentIcons.WinUI 2.2.339.1 NuGet package (contentTransitive/FluentIcons.WinUI/Assets)
# usage: python tools/subset-icons.py path/to/SeagullFluentIcons.otf
import sys
from pathlib import Path
from fontTools import subset
from fontTools.ttLib import TTFont

# the names from the font, one per category in CleanerCategoryViewModel. each has a line (+0) and a colour (+2) glyph
ICONS = ["laptop", "data_pie", "globe", "cloud", "apps", "video", "wrench", "code", "paint_brush",
         "trophy", "shield", "building_shop", "headphones", "chat", "document_folder"]

font = TTFont(sys.argv[1], recalcTimestamp=False)   # same input, same file
cmap = font.getBestCmap()
names = {glyph: cp for cp, glyph in cmap.items() if cp < 0x100000}
keep = []
for icon in ICONS:
    cp = names[icon + ".regular"]
    if cp + 2 not in cmap: sys.exit(f"{icon} has no colour version")
    print(f"{icon:16} 0x{cp:X}")   # the value for the Icons table
    keep += [cp, cp + 2]

options = subset.Options()
options.layout_features = ["*"]
options.name_IDs = ["*"]
options.notdef_outline = options.recalc_bounds = True
options.drop_tables = []
subsetter = subset.Subsetter(options)
subsetter.populate(unicodes=keep)
subsetter.subset(font)
out = Path(__file__).resolve().parents[1] / "FluentCleaner" / "Assets" / "FluentIcons.otf"
font.save(out)
print(f"{out.name}: {out.stat().st_size // 1024} KB")
