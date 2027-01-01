[<a href="README.md">English</a>]| [<a href="README_ID.md">Indonesia</a>]| [<a href="README_PL.md">Polski</a>]| [<a href="README_VI.md">Tiếng Việt</a>]| [<a href="README_AR.md">العربية</a>]| [<a href="README_ZH.md">简体中文</a>]

> [!CAUTION]
> **fluentcleaner.net 传播恶意软件**，它在真正的 Classic 版本中包裹了挖矿程序和窃密程序。详情见 [#318](https://github.com/builtbybel/FluentCleaner/issues/318)
>
> 唯一官方渠道：本仓库（[Releases](https://github.com/builtbybel/FluentCleaner/releases)）、[Microsoft Store](https://apps.microsoft.com/detail/9N7FRSWZ400T)、[builtbybel.github.io/FluentCleaner](https://builtbybel.github.io/FluentCleaner) 和 winget。其他任何地方，无论做得多精致（包括 fluentcleaner.org），都不是我 🛡️

> [!NOTE]
> 💙 **免费、无广告、没有 Pro 版。** 如果 FluentCleaner 帮你省出了几个 GB，[可以在这里支持它](https://builtbybel.github.io/FluentCleaner/support)。PayPal、银行卡或 Ko-fi，金额随意。

---

# FluentCleaner
*又名 the Weasel* 🐾
### 现代、透明，无间谍软件、无恐吓软件、无暗黑模式、无推销垃圾、无虚假的注册表魔法


<img width="1600" height="900" alt="FluentCleaner、Classic 和 Modern，以及新的白鼬图标" src="FluentCleaner/Assets/Banner.png" />

<table>
<tr>
<td align="center" width="20%"><h3>4,126</h3>内置清理规则<br><sub>Windows 磁盘清理：32 条</sub></td>
<td align="center" width="20%"><h3>1:1</h3>与“设置 › 存储”精确到 KB 的大小一致<br><sub>直接询问 Storage Sense 自己的处理程序</sub></td>
<td align="center" width="20%"><h3>0.3 s</h3>从点击到所有规则加载完成<br><sub>0.13 秒后显示窗口</sub></td>
<td align="center" width="20%"><h3>1 MB</h3>适合老电脑的 Classic 版<br><sub>只需要 .NET 4.8</sub></td>
<td align="center" width="20%"><h3>0</h3>广告、遥测或 Pro 按钮<br><sub>CCleaner Free：升级提示</sub></td>
</tr>
</table>


_我按照自己的想法做了一个清理工具，灵感来自 2006 年那会儿的老 CCleaner，只是按今天应有的方式来重新设计。现代（用 WinUI 3 构建）、极简，专注于真正重要的清理（不带那些常见的花里胡哨）_
 
我做这个，是因为到了某个时候你会发现一种规律

曾经真正好用的东西……慢慢变差了。
小开发者做出很棒的东西，一家公司把它买下，然后把它“优化”到面目全非，突然你就会纳闷：一个简单的工具怎么变成了“这里到底发生了什么”的故事。CCleaner 基本上已经成了一个典型案例，大家都知道，不需要再多写一段来说它了

有意思的是，CrapCleaner 之所以能活下来，靠的其实是它周围的社区，尤其是 [winapp2.ini](https://github.com/moscadotto/winapp2) 签名这类东西。那个生态对工具的贡献，比大多数官方决策都要大。

我太懒了，不想把所有清理器都原生重写一遍，所以干脆给它写了个解析器。结果它很快。快得……出人意料。比我记忆中老 Piriform 的实现还快（不知道当年为什么那么慢，是私有格式、过度设计，还是历史遗留问题。反正现在都无所谓了）

UI 是用 WinUI3 写的，你知道的，微软那个“漂亮但慢”的框架，可不知怎么的它还是比原版更快。真是奇了怪了

如今的公司并不是真的在比谁把东西做得更好。他们比的是谁能加更多噪音而不至于彻底崩掉。而在某个过程中，“好工具”就变成了“人们会怀念的东西”。

CCleaner 曾经很棒。现在它更多是一个警示。

总之，我并不打算拯救这个行业。只是想要一个不那么糟的东西。我很可能会玩腻，或者它会长成别的东西，然后我们又像往常一样回到原点。

目前我把它叫做 **FluentCleaner**。

它本来没打算公开，但很多真心友善的人让我发布，所以我大概会发布
这里先放一个预览，让你感受一下方向。我可能会靠捐赠来支持它，看情况吧。

如果你喜欢，那很好。如果不喜欢，也完全理解

## 🚀 下载

两者使用同一套清理引擎，按你喜欢的方式选择。

|  | **FluentCleaner** · WinUI 3 | **FluentCleaner Classic** · WinForms |
|---|---|---|
| 🛍️ **Microsoft Store** | <a href="https://apps.microsoft.com/detail/9N7FRSWZ400T?mode=direct"><img src="https://get.microsoft.com/images/en-us%20dark.svg" width="160" alt="从 Microsoft 获取" /></a><br>一键安装，自动更新 · x64 + ARM64 | – |
| 📦 **GitHub · 便携 ZIP** | [⬇ 下载](https://github.com/builtbybel/FluentCleaner/releases/latest/download/FluentCleaner-win-x64.zip) · x64 | [⬇ 下载](https://github.com/builtbybel/FluentCleaner/releases/latest/download/FluentCleaner-Classic-net48.zip) · 1 MB |
| 💻 **winget** | `winget install --id Builtbybel.FluentCleaner -e` | – |
| **需要** | Windows 10 1809+ · Windows App SDK 运行时 ¹ | 无需额外组件，Windows 已自带 .NET 4.8 |
| **大小** | 下载约 6 MB · 解压后约 17 MB | 下载约 1 MB · 解压后约 3.8 MB |

¹ Store 版本会自动带上运行时。ZIP 版本需要[安装一次](https://aka.ms/windowsappsdk/2.0/2.0.1/windowsappruntimeinstall-x64.exe)。

**该选哪个？**
- 只想装上就能用、还能自动更新 → **Store**
- 便携、放 U 盘、包含 Windows Update 清理在内的全部功能 → **ZIP**
- 老电脑或受限电脑 → **Classic**

Store 版本永远不会主动要求管理员权限（Windows.old 等需要右键 > 以管理员身份运行），也没有 Windows Update 清理，Windows 不允许 Store 应用做这件事。

<details>
<summary>底层细节</summary>

|  | FluentCleaner | Classic |
|---|---|---|
| 框架 | .NET 10 + Windows App SDK | .NET Framework 4.8（WinForms） |
| 部署方式 | NativeAOT，编译为原生代码，不需要 .NET 运行时 | 依赖框架 |
| 文件数 | 53 | 40 |
| 共享引擎 | `FluentCleaner.Core`（netstandard2.0）：扫描/清理逻辑、Winapp2.ini 解析器 | 相同 |

通过 winget 更新：`winget upgrade --id Builtbybel.FluentCleaner -e`。winget 只安装现代版，Classic 仍为便携下载。Classic 详情：[发布说明](https://github.com/builtbybel/FluentCleaner/releases/tag/classic-1.0.0)
</details>

> 💬 **Classic 还是 Modern？** [在这里投票](https://github.com/builtbybel/FluentCleaner/discussions/100)——很好奇大家日常到底在用哪一个。

## 🗂️ 数据库

FluentCleaner 不会猜测该删除什么。每条规则都来自以下某个文件，全部是纯文本，运行前都可以阅读。

| 文件 | 内容 | 默认 | 适用于 | 获取 |
|---|---|---|---|---|
| **Winapp2.ini** | 4,100+ 条应用和 Windows 规则，社区经典 | ✅ 随应用附带，可在“设置”中更新 | Modern · Store · Classic | [下载](https://raw.githubusercontent.com/builtbybel/FluentCleaner/master/Winapp2.ini) |
| **Winsys.ini** | Windows 自带的磁盘清理处理程序：Windows.old、更新残留、旧驱动。显示为 *Storage (by Windows)* | ✅ 附带，以管理员身份运行时出现 | Modern 26.12.02+ · Classic 1.21.302+ · Store ¹ | [下载](https://raw.githubusercontent.com/builtbybel/FluentCleaner/master/Winsys.ini) |
| **Winsys2.ini** | 磁盘清理的其余部分：回收站、缩略图、临时文件、传递优化、崩溃转储……无需管理员权限 | ➕ 可选，放到指定位置即可 ² | Modern 26.12.04+ · Classic 1.22.312+ · Store 26.12.4+ | [下载](https://raw.githubusercontent.com/builtbybel/FluentCleaner/master/Winsys2.ini) |
| **Winapp3.ini** | 来自 [Winapp2 项目](https://github.com/MoscaDotTo/Winapp2) 的激进规则，标为“Dangerous”是有原因的 | ⚠️ 默认关闭，可在“设置”中开启（会自动下载） | Modern · Store · Classic | [上游](https://raw.githubusercontent.com/MoscaDotTo/Winapp2/master/Winapp3/Winapp3.ini) |

¹ Store：右键 > 以管理员身份运行。除了 Windows Update 清理以外的全部功能都可用，Windows 不允许 Store 应用访问组件存储。<br>
² ZIP 和 Classic：放在 exe 旁边。Store：`%LocalAppData%\FluentCleaner`。

在链接上右键 > 另存为，它们直接指向原始文件。

## 🧩 规则包

来自社区的清理规则，一键即用。在应用中：清理器下方的 **Database** › **规则包**。安装前你可以看到某个规则包会删除什么，而且默认不会勾选任何内容。由你决定。

| 规则包 | 清理内容 | 作者 |
|---|---|---|
| **Deep Clean** | 预读取、错误报告、内存转储、传递优化、安装日志、缩略图缓存 | builtbybel |
| **Claude Code** | `.claude` 中的缓存、日志、备份和旧会话。你的记忆文件会保留 | builtbybel |

有 winapp2 未覆盖的应用规则？[把你的规则包发给我](rules/README.md)。每一条规则我都会在收录前阅读，毕竟这些东西真的会删除文件。

<sub>Modern 27.01.02+。规则包就是一个 winapp2 .ini，安装后会放在 `Custom\` 中，与你的其他清理器放在一起。Classic：把 .ini 放进它的 `Custom` 文件夹。</sub>

## ❤️ 支持

背后没有公司、没有投资人、没有市场部门。只有一个人在做工具，因为替代品一年比一年差。每一份支持都能帮助它继续做下去

👉 **[builtbybel.github.io/FluentCleaner/support](https://builtbybel.github.io/FluentCleaner/support)**：PayPal、银行卡或 Ko-fi，金额随意

小小的开始，就像当年的 CCleaner 一样

## 常见问题

<details>
<summary>这会让我的电脑变快吗？</summary>

说实话吗？取决于情况，这不是在打太极

在空间充足的现代系统上，你大概不会感觉到明显的速度提升。
但微软自己也说，存储空间不足会拖慢系统，甚至阻止
Windows 更新（[来源](https://support.microsoft.com/en-us/windows/free-up-drive-space-in-windows-85529ccb-c365-490d-b548-831022bc9b32)），所以如果你的磁盘快满了，清理比你想象的更重要。

除了速度之外，定期清理还有很实在的理由：
- 回收几个月来悄悄被占用的磁盘空间
- 排查由损坏的缓存引起的应用问题
- 缩小备份体积
- 隐私：浏览器数据、最近打开的文件列表、已卸载应用留下的痕迹
- 让 Windows 更新保持顺畅
- 或者只是因为整洁的系统让人感觉更好。这也完全成立。

微软建议每月做一次。Storage Sense 会自动执行。
FluentCleaner 只是让你能更精确地控制到底清理什么

</details>

<details>
<summary>FluentCleaner（Modern/WinUI 版）显示 "Unknown Hard Error" 或无法启动</summary>

现代版需要精确匹配的 [Windows App SDK 2.0.1 x64 运行时](https://aka.ms/windowsappsdk/2.0/2.0.1/windowsappruntimeinstall-x64.exe)。
更旧或更新的 Windows App SDK 运行时都无法工作。

安装后请重启 Windows，让运行时正确注册。
如果问题仍然存在，请把具体错误和你的 Windows 版本补充到 [issue #85](https://github.com/builtbybel/FluentCleaner/issues/85)。

</details>

<details>
<summary>winapp2.ini 到底是什么？</summary>

一个由社区维护的 Windows 应用清理规则数据库，
经过 15 年以上的积累，已有数千条条目。它明确告诉 FluentCleaner
每个应用该清理什么：哪些临时文件夹、哪些缓存路径、哪些注册表项。
不靠猜测，也不会在整个磁盘上用宽泛的通配符乱扫。
每一条都具体、可检查、可审计。这就是它的意义所在。

</details>

<details>

<summary>什么是 flavors？</summary>

winapp2.ini 会根据你使用的工具不同而有不同变体。
FluentCleaner 使用的是原始 CCleaner flavor，也就是当年那个工具还值得用时
所使用的那一套

</details>

<details>
<summary>它安全吗？</summary>

它和你启用的内容一样安全。没有你先选中，什么都不会运行。
winapp2.ini 条目只会针对明确指定的目标，
不会出现“把 temp 里所有东西都删掉”这种粗暴操作。
话虽如此：它确实会删除文件。如果有什么东西感觉重要，请先备份

</details>

<details>
<summary>为什么选 WinUI 3？</summary>

因为现在是 2026 年，Windows 工具不该看起来像 2009 年做的。
而且 fluent design 字面上就在名字里。感觉正合适

</details>

<details>
<summary>CCleaner 7 去掉了 winapp2.ini 支持，这对 FluentCleaner 意味着什么？</summary>

没什么。FluentCleaner 有自己的解析器，完全独立于 CCleaner
CCleaner 放弃支持，说实话也是做这个项目的一部分动机

</details>

<details>

<summary>我可以把 FluentCleaner 翻译成我的语言吗？</summary>

当然可以 🙌 它本来就是为此设计的。完整流程如下：

1. 复制 `FluentCleaner/Strings/en-US/Resources.resw`
2. 创建 `FluentCleaner/Strings/{your-locale}/Resources.resw`（例如 `fr-FR`、`pt-BR`、`zh-CN`）
3. 翻译每个 `<value>`——**不要改动键名（`name="..."`）**
4. 把 `LblTranslatorCredit` 设置成你的名字（想的话也可以加上你的网站）
5. 提交 pull request 🎉

有两个容易踩坑的地方：
- **不要改动 XML 结构**——不要修改 `<data>`、`<resheader>`、版本头或 `<?xml ...>` 行。只翻译 `<value>` 里的文本。
- **这只针对应用 UI。** 清理数据库（winapp2.ini 等）来自上游 Winapp2 项目，不在这里翻译。

把文件保存为 UTF-8 即可。没看到你的语言？那只是说明还没人做过——也许就是你 😉

</details>

<details>
<summary>我可以把 FluentCleaner Classic 翻译成我的语言吗？</summary>

当然可以 🙌 Classic 在运行时从独立的 JSON 文件加载翻译，因此无需重新编译。

1. 复制 `FluentCleaner.Classic/Localization/en.json`
2. 按你的语言重命名（例如 `fr-FR.json`、`pt-BR.json`、`ja-JP.json`）
3. 翻译字符串值——**保持每个键和 `{0}` 之类的占位符不变**
4. 填写 `_Meta_LanguageDisplayName`、`_Meta_TranslatorName`，可选填写 `_Meta_TranslatorWebsite`
5. 通过 **Options > Settings > Open localization folder** 测试
6. 通过 pull request 或 GitHub issue 提交 JSON 文件 🎉

详情请参阅完整的 [Classic 翻译指南](FluentCleaner.Classic/TRANSLATING_CLASSIC.md)。

</details>

<details>
<summary>我可以使用自定义 winapp2 数据库吗？</summary>

可以。FluentCleaner 并不锁定单一来源。

像 BBleachBit（主要是一个 Linux 清理工具，我其实是通过这个项目才知道它的，
但它的 UI 实在太难用，所以马上就卸载了）以及其他工具，都有自己的 winapp2.ini flavor，
是针对各自需求稍作调整的版本。你可以拿任意一个（或者自己做一个），
直接接入 FluentCleaner。

只需把文件放到系统上的某个位置，然后前往：
**Settings > Database > Custom**，指向你的文件即可。就这么简单。

winapp2 项目的官方数据库在这里：
[https://github.com/MoscaDotTo/Winapp2](https://github.com/MoscaDotTo/Winapp2)，它由社区维护，
定期更新，覆盖数千个应用。如果你想要比默认更广的覆盖范围，
它是一个可靠的起点。

</details>

<details>
<summary>我在哪里可以关注开发进展？</summary>

我会在 **[x/twitter](https://x.com/builtbybel)** 发布内部消息、早期构建以及偶尔对 winui 的吐槽。如果你想知道在正式发布之前会有什么，那里就是地方。

issue 和功能请求照常在 GitHub 上提。

</details>

<a id="task-scheduler"></a>
<details>
<summary>我可以在没有 UI 的情况下 / 通过任务计划程序运行 FluentCleaner 吗？</summary>
可以。

```powershell
FluentCleaner.exe /AUTO
```

使用你当前保存的选项执行静默清理，然后立即退出。  
没有窗口、提示或交互。

```powershell
FluentCleaner.exe /AUTO /SHUTDOWN
```

行为相同，但清理完成后会关闭 Windows。  
单独使用 `/SHUTDOWN` 不会做任何事。

### 日志记录

每次自动运行都会把详细日志追加到：

```txt
%AppData%\FluentCleaner\auto.log
```

日志包含：
- 时间戳
- 按条目分组的每个已删除路径
- 清理的总大小

### 计划任务

要自动执行清理：

1. 打开 **Windows 任务计划程序**
2. 创建一个新任务
3. 添加 `FluentCleaner.exe`
4. 使用 `/AUTO` 作为参数

不需要内置的计划任务 UI。

</details>

<details>
<summary>支持哪些 Windows 版本？</summary>

FluentCleaner 官方支持：

- Windows 10 2004（Build 19041）及更高版本
- Windows 11

不强制要求 Windows 11。
尽管使用了 WinUI 3，应用仍有意保持对现代 Windows 10 系统的兼容

</details>

<details>
<summary>我可以支持开发吗？</summary>

可以，如果你愿意的话 😄

FluentCleaner 是一个人的项目，不是有投资人和市场部门的百万美元公司。

如果你想在经济上支持开发，可以在这里：
[builtbybel.github.io/FluentCleaner/support](https://builtbybel.github.io/FluentCleaner/support)


</details>

 ## 优化器迷思
 
<details>
<summary>为什么 FluentCleaner 没有 X？</summary>

<details>
<summary>安全删除文件（DoD 7 次覆写、Gutmann 35 次覆写……）</summary>

简短回答：看起来很厉害，但没什么实际作用。

安全覆写在 90 年代还有意义，那时 HDD 是主流，取证恢复是真实存在的担忧。今天：

- **SSD** 使用磨损均衡和 TRIM。控制器决定数据位实际落在哪里，而不是你的软件。你可以把一个文件覆写 35 次，控制器仍然会写到不同的 NAND 块。Gutmann 本人在自己论文的附录中也指出了这一点。
- **FluentCleaner 删除的文件**是浏览器缓存、临时文件和日志条目。如果有人正在对你的 Discord 缓存做取证恢复，那你面临的问题可比清理工具的删除方式大多了。

普通的文件删除在这里就是正确的做法。其他做法都是安全表演。

</details>

<details>
<summary>注册表清理器</summary>

这是有意省略的功能，值得解释一下。

这个前提听起来挺合理：孤立的键会不断累积，Windows 变慢，清理就有帮助。实际上：

- Windows 按需加载注册表键。一万条孤立的卸载程序条目对启动时间或性能的影响为零，可以测量。这一点已经被反复基准测试过了。
- 风险与收益完全倒挂。注册表清理器删错一个键，可能会破坏应用，极端情况下甚至破坏操作系统本身。好处是安慰剂，坏处是装好的系统被弄坏。

CCleaner 有这功能，是因为它是一个*听起来*很技术的卖点。FluentCleaner 没有，是因为推出一个只是为了好看而不是好用的功能是不诚实的。

如果你确实需要清理损坏的卸载程序留下的东西，[autoruns](https://learn.microsoft.com/en-us/sysinternals/downloads/autoruns) 或有针对性的手动编辑才是正确的工具，而不是批量清理器。

</details>


<details>
<summary>总体理念</summary>

FluentCleaner 只针对那些毫无疑问是垃圾的东西：缓存文件、临时数据、残留日志。它有意避免功能膨胀——正是这种膨胀让 CCleaner 从一个专注的工具变成了每次启动都推销 VPN 的臃肿软件。



更少的功能。诚实的功能。

</details>

</details>

---

📰 要写关于 FluentCleaner 的文章？标志、图标、截图和一段简短介绍都在[媒体资料包](docs/press)中。
