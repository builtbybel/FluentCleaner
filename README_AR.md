[<a href="README.md">English</a>]| [<a href="README_ID.md">Indonesia</a>]| [<a href="README_PL.md">Polski</a>]| [<a href="README_VI.md">Tiếng Việt</a>]| [<a href="README_AR.md">العربية</a>]

> [!NOTE]
> 💙 **free, no ads, no Pro version.** if FluentCleaner saved you a few GB, [support it here](https://builtbybel.github.io/FluentCleaner/support). PayPal, card or Ko-fi, any amount.

<div dir="rtl">

> [!TIP]
> **ما زلت تستخدم CCleaner؟** 👈 [builtbybel.github.io/FluentCleaner/switch](https://builtbybel.github.io/FluentCleaner/switch)
> لماذا ينتقل الناس إلينا، مقارنة مباشرة بلا حسابات تسويقية.

> [!WARNING]
> **توجد مواقع تحميل مزيّفة.** الأماكن الرسمية الوحيدة هي هذا المستودع ([Releases](https://github.com/builtbybel/FluentCleaner/releases))، و[Microsoft Store](https://apps.microsoft.com/detail/9N7FRSWZ400T)، و[builtbybel.github.io/FluentCleaner](https://builtbybel.github.io/FluentCleaner)، وwinget. أي مصدر آخر، مهما بدا متقنًا (أقصد موقع fluentcleaner.org القديم)، ليس مني. 🛡️

---

# FluentCleaner
*ويُعرف أيضًا باسم the Weasel (ابن عرس)* 🐾
### عصري وشفاف: بلا برامج تجسس، ولا تخويف، ولا حيل خادعة، ولا عروض ترقية مزعجة، ولا سحر مزيّف للسجل (registry)

<img width="1600" height="900" alt="FluentCleaner، النسختان Classic وModern، مع أيقونة ابن عرس الجديدة" src="FluentCleaner/Assets/Banner.png" />

<table>
<tr>
<td align="center" width="20%"><h3>4,126</h3>قاعدة تنظيف مدمجة<br><sub>أداة تنظيف القرص في Windows: 32</sub></td>
<td align="center" width="20%"><h3>1:1</h3>الحجم نفسه في الإعدادات › التخزين، حتى الكيلوبايت<br><sub>يسأل معالجات Storage Sense نفسها</sub></td>
<td align="center" width="20%"><h3>0.3 ث</h3>من النقر حتى تحميل كل القواعد<br><sub>وتظهر النافذة بعد 0.13 ث</sub></td>
<td align="center" width="20%"><h3>1 MB</h3>نسخة Classic للأجهزة القديمة<br><sub>تحتاج .NET 4.8 فقط</sub></td>
<td align="center" width="20%"><h3>0</h3>إعلانات أو تتبّع أو زر Pro<br><sub>CCleaner Free: رسائل ترقية</sub></td>
</tr>
</table>

_بنيت نسختي الخاصة من أداة التنظيف، مستوحاة من CCleaner القديم أيام 2006، لكن مكيّفة مع ما ينبغي أن تكون عليه الأمور اليوم: عصرية (مبنية بـ WinUI 3)، وبسيطة، ومركّزة على تنظيف ما يهمّ فعلًا (بلا الهراء المعتاد)_

بنيت هذا لأنك في لحظة ما تبدأ بملاحظة نمط متكرر

أشياء كانت جيدة حقًا… تتحول ببطء إلى الأسوأ.
يطلق مطوّر صغير شيئًا رائعًا، فتشتريه شركة وتحسّنه حتى لا يبقى منه ما يميّزه، وفجأة تتساءل كيف تحولت أداة بسيطة إلى حكاية "ماذا حدث هنا؟". CCleaner هو في الأساس دراسة حالة لهذا، الجميع يعرف ولا أحد يحتاج فقرة أخرى عنه

والطريف أن CrapCleaner لم ينجُ إلا بفضل المجتمع حوله، خصوصًا توقيعات مثل [winapp2.ini](https://github.com/moscadotto/winapp2). هذا النظام البيئي فعل للأداة أكثر مما فعلته معظم القرارات الرسمية.

كنت كسولًا عن إعادة بناء كل أدوات التنظيف بشكل أصلي، فكتبت بدلًا من ذلك محلّلًا (parser) لهذه الصيغة. واتضح أنه سريع. سريع بشكل مدهش. أسرع مما أتذكره من تطبيق Piriform القديم (لا أعرف لماذا كان بطيئًا: صيغ مملوكة، أم هندسة مفرطة، أم مجرد التاريخ يفعل فعله. لا يهم الآن على أي حال)

واجهة المستخدم مبنية بـ WinUI3، إطار عمل مايكروسوفت "الجميل لكن البطيء"، ومع ذلك تتفوق على الأصل. عجيب، أليس كذلك؟

الشركات اليوم لا تتنافس حقًا على تحسين الأشياء. تتنافس على من يضيف ضجيجًا أكثر دون أن ينهار كل شيء. وفي مكان ما على الطريق، تحولت "الأدوات الجيدة" إلى "أشياء يتذكرها الناس بحنين".

كان CCleaner رائعًا. أما الآن فهو في الغالب تحذير.

على كل حال، لا أحاول إصلاح الصناعة. أردت فقط شيئًا لا يكون سيئًا. وغالبًا سأمل منه، أو سيتحول إلى شيء آخر، ونعود إلى نقطة البداية كالعادة.

أسميته الآن **FluentCleaner**.

لم يكن مقصودًا أن يكون عامًا، لكن كثيرًا من الناس الطيبين طلبوا مني إصداره، فعلى الأرجح سأفعل
وهذه أول معاينة لتأخذ فكرة عن الاتجاه. قد أموّله في النهاية عبر التبرعات، سنرى.

إن أعجبك فجميل. وإن لم يعجبك فهذا عادل أيضًا

## 🚀 التحميل

محرك التنظيف نفسه في النسختين، اختر ما يناسبك.

|  | **FluentCleaner** · WinUI 3 | **FluentCleaner Classic** · WinForms |
|---|---|---|
| 🛍️ **Microsoft Store** | <a href="https://apps.microsoft.com/detail/9N7FRSWZ400T?mode=direct"><img src="https://get.microsoft.com/images/en-us%20dark.svg" width="160" alt="Get it from Microsoft" /></a><br>نقرة واحدة، ويحدّث نفسه · x64 + ARM64 | – |
| 📦 **GitHub · ملف ZIP محمول** | [⬇ تحميل](https://github.com/builtbybel/FluentCleaner/releases/latest/download/FluentCleaner-win-x64.zip) · x64 | [⬇ تحميل](https://github.com/builtbybel/FluentCleaner/releases/latest/download/FluentCleaner-Classic-net48.zip) · 1 MB |
| 💻 **winget** | `winget install --id Builtbybel.FluentCleaner -e` | – |
| **المتطلبات** | Windows 10 1809+ · بيئة Windows App SDK ¹ | لا شيء، فـ .NET 4.8 موجود في Windows أصلًا |
| **الحجم** | ~6 MB تحميل · ~17 MB بعد فك الضغط | ~1 MB تحميل · ~3.8 MB بعد فك الضغط |

¹ نسخة Store تأتي بها تلقائيًا. أما ملف ZIP فيحتاج [تثبيتها مرة واحدة](https://aka.ms/windowsappsdk/2.0/2.0.1/windowsappruntimeinstall-x64.exe).

**أيهما أختار؟**
- تريد أن يعمل ويحدّث نفسه → **Store**
- محمول، فلاش USB، وكل شيء بما فيه تنظيف تحديثات Windows → **ZIP**
- جهاز قديم أو مقيَّد → **Classic**

نسخة Store لا تطلب صلاحيات المسؤول من تلقاء نفسها (انقر بزر الفأرة الأيمن > تشغيل كمسؤول لتنظيف Windows.old وما شابهه)، وليس فيها تنظيف تحديثات Windows، لأن Windows لا يسمح لتطبيقات Store بذلك.

<details>
<summary>تحت الغطاء</summary>

|  | FluentCleaner | Classic |
|---|---|---|
| إطار العمل | .NET 10 + Windows App SDK | .NET Framework 4.8 (WinForms) |
| النشر | NativeAOT، مترجم إلى كود أصلي، بلا حاجة لبيئة .NET | يعتمد على الإطار |
| الملفات | 53 | 40 |
| المحرك المشترك | `FluentCleaner.Core` (netstandard2.0): منطق الفحص والتنظيف، ومحلّل Winapp2.ini | نفسه |

التحديث عبر winget: `winget upgrade --id Builtbybel.FluentCleaner -e`. يثبّت winget النسخة الحديثة فقط، وتبقى Classic تنزيلًا محمولًا. المزيد عن Classic: [ملاحظات الإصدار](https://github.com/builtbybel/FluentCleaner/releases/tag/classic-1.0.0)
</details>

> 💬 **Classic أم Modern؟** [صوّت هنا](https://github.com/builtbybel/FluentCleaner/discussions/100) — أتساءل أيهما ينتهي الناس إلى استخدامه فعلًا كل يوم.

## 🗂️ قواعد البيانات

FluentCleaner لا يخمّن ما يحذفه. كل قاعدة تأتي من أحد هذه الملفات، وكلها نصوص عادية، ويمكن قراءتها قبل أن يعمل أي شيء.

| الملف | محتواه | الافتراضي | يعمل في | تحميله |
|---|---|---|---|---|
| **Winapp2.ini** | أكثر من 4,100 قاعدة للتطبيقات وWindows، كلاسيكية المجتمع | ✅ يأتي مع التطبيق، حدّثه من الإعدادات | Modern · Store · Classic | [تحميل](https://raw.githubusercontent.com/builtbybel/FluentCleaner/master/Winapp2.ini) |
| **Winsys.ini** | معالجات تنظيف القرص الخاصة بـ Windows: Windows.old، وبقايا التحديثات، والمشغّلات القديمة. يظهر باسم *Storage (by Windows)* | ✅ يأتي مع التطبيق، ويظهر عند التشغيل كمسؤول | Modern 26.12.02+ · Classic 1.21.302+ · Store ¹ | [تحميل](https://raw.githubusercontent.com/builtbybel/FluentCleaner/master/Winsys.ini) |
| **Winsys2.ini** | بقية تنظيف القرص: سلة المحذوفات، والصور المصغّرة، والملفات المؤقتة، وتحسين التسليم، وملفات تفريغ الأعطال… يعمل دون صلاحيات المسؤول | ➕ اختياري، ضعه في مجلد التطبيق ² | Modern 26.12.04+ · Classic 1.22.312+ · Store 26.12.4+ | [تحميل](https://raw.githubusercontent.com/builtbybel/FluentCleaner/master/Winsys2.ini) |
| **Winapp3.ini** | الأمور العدوانية من [مشروع Winapp2](https://github.com/MoscaDotTo/Winapp2)، وُسمت "Dangerous" لسبب وجيه | ⚠️ متوقف، فعّله من الإعدادات (يُحمَّل تلقائيًا) | Modern · Store · Classic | [المصدر](https://raw.githubusercontent.com/MoscaDotTo/Winapp2/master/Winapp3/Winapp3.ini) |

¹ Store: انقر بزر الفأرة الأيمن > تشغيل كمسؤول. كل شيء ما عدا تنظيف تحديثات Windows، لأن Windows لا يسمح لتطبيقات Store بالتعامل مع مخزن المكوّنات.<br>
² ZIP وClassic: بجانب ملف exe. أما Store: `%LocalAppData%\FluentCleaner`.

انقر بزر الفأرة الأيمن > حفظ باسم على الروابط، فهي تشير مباشرة إلى الملف الخام.

## ❤️ الدعم

لا شركة وراء هذا، ولا مستثمرين، ولا قسم تسويق. شخص واحد يبني أداة لأن البديل كان يسوء كل عام. كل دعم يساعد على الاستمرار

👉 **[builtbybel.github.io/FluentCleaner/support](https://builtbybel.github.io/FluentCleaner/support)**: PayPal, card or Ko-fi, any amount

بداية صغيرة، كما كان CCleaner ذات يوم

## الأسئلة الشائعة

<details>
<summary>هل سيجعل هذا جهازي أسرع؟</summary>

بصراحة؟ يعتمد على الحالة، وهذا ليس تهرّبًا

على نظام حديث فيه مساحة حرة كافية، على الأرجح لن تلاحظ تسارعًا كبيرًا.
لكن مايكروسوفت نفسها تقول إن نقص مساحة التخزين قد يبطّئ الجهاز وقد يمنع تحديثات Windows
([المصدر](https://support.microsoft.com/en-us/windows/free-up-drive-space-in-windows-85529ccb-c365-490d-b548-831022bc9b32))، فإذا امتلأ قرصك فالتنظيف أهم مما تظن.

وإلى جانب السرعة، هناك أسباب وجيهة للتنظيف المنتظم:
- استعادة مساحة قرص استُهلكت بهدوء على مدى شهور
- إصلاح مشاكل التطبيقات الناتجة عن ذاكرة مؤقتة تالفة
- تصغير حجم النسخ الاحتياطية
- الخصوصية: بيانات المتصفح، وقوائم الملفات المفتوحة مؤخرًا، وآثار التطبيقات التي أزلتها
- إبقاء تحديثات Windows تعمل بسلاسة
- أو لأن النظام المرتّب يريح النفس. وهذا سبب وجيه أيضًا.

توصي مايكروسوفت بفعل ذلك شهريًا. أما Storage Sense فيفعله تلقائيًا.
FluentCleaner يمنحك فقط تحكمًا أكبر في ما يُنظَّف بالضبط

</details>

<details>
<summary>FluentCleaner (نسخة Modern/WinUI) يعرض "Unknown Hard Error" أو لا يعمل</summary>

تتطلب النسخة الحديثة بيئة [Windows App SDK 2.0.1 x64](https://aka.ms/windowsappsdk/2.0/2.0.1/windowsappruntimeinstall-x64.exe) بالضبط.
وأي بيئة Windows App SDK أقدم أو أحدث لن تعمل.

بعد تثبيتها، أعد تشغيل Windows لتسجَّل البيئة بشكل صحيح.
وإن استمرت المشكلة، فأضف نص الخطأ بالضبط وإصدار Windows لديك إلى [المشكلة #85](https://github.com/builtbybel/FluentCleaner/issues/85).

</details>

<details>
<summary>ما هو winapp2.ini أصلًا؟</summary>

قاعدة بيانات لقواعد تنظيف تطبيقات Windows، يصونها المجتمع،
وفيها آلاف المدخلات تراكمت على مدى أكثر من 15 عامًا. تخبر FluentCleaner بالضبط
ماذا ينظّف لكل تطبيق: أي مجلدات مؤقتة، وأي مسارات ذاكرة مؤقتة، وأي مفاتيح سجل.
لا تخمين، ولا أحرف البدل (wildcards) الشاملة تكتسح قرصك كله.
كل مدخل محدد، ويمكن فحصه ومراجعته. وهذه هي الفكرة كلها.

</details>

<details>

<summary>ما هي النكهات (flavors)؟</summary>

يأتي winapp2.ini بأشكال مختلفة بحسب الأداة المستخدمة.
يستخدم FluentCleaner نكهة CCleaner الأصلية، وهي نفسها التي كانت تشغّل
الأداة حين كانت لا تزال تستحق الاستخدام

</details>

<details>
<summary>هل هو آمن؟</summary>

هو آمن بقدر ما تفعّله. لا يعمل شيء قبل أن تحدده بنفسك.
مدخلات winapp2.ini تستهدف فقط ما يُطلب منها صراحة،
لا هراء "احذف كل شيء في temp" الواسع.
ومع ذلك: هو يحذف ملفات. خذ نسخة احتياطية إن كان شيء يبدو مهمًا

</details>

<details>
<summary>لماذا WinUI 3؟</summary>

لأننا في عام 2026، ولا ينبغي أن تبدو أدوات Windows وكأنها بُنيت عام 2009.
ثم إن تصميم Fluent موجود في الاسم نفسه. وبدا ذلك مناسبًا

</details>

<details>
<summary>أسقط CCleaner 7 دعم winapp2.ini، فماذا يعني ذلك لـ FluentCleaner؟</summary>

لا شيء. لدى FluentCleaner محلّله الخاص، المستقل تمامًا عن CCleaner
وإسقاط CCleaner للدعم كان بصراحة جزءًا من دافع بناء هذا

</details>

<details>

<summary>هل يمكنني ترجمة FluentCleaner إلى لغتي؟</summary>

نعم، من فضلك 🙌 فقد بُني لذلك. هذه العملية كاملة:

1. انسخ `FluentCleaner/Strings/en-US/Resources.resw`
2. أنشئ `FluentCleaner/Strings/{your-locale}/Resources.resw` (مثل `fr-FR` أو `pt-BR` أو `zh-CN`)
3. ترجم كل `<value>` — **واترك أسماء المفاتيح (`name="..."`) دون تغيير**
4. اضبط `LblTranslatorCredit` على اسمك (وأضف موقعك إن أردت نسب الفضل)
5. افتح طلب سحب (pull request) 🎉

أمران يقع فيهما الناس:
- **لا تلمس بنية XML** — لا تعدّل `<data>` ولا `<resheader>` ولا ترويسة الإصدار ولا سطر `<?xml ...>`. فقط النص داخل `<value>` يُترجَم.
- **هذا لواجهة التطبيق فقط.** قواعد بيانات التنظيف (winapp2.ini وغيرها) تأتي من مشروع Winapp2 الأصلي ولا تُترجَم هنا.

احفظ الملف بترميز UTF-8 وانتهى الأمر. لا ترى لغتك بعد؟ هذا يعني فقط أن لا أحد فعلها — ربما تكون أنت 😉

</details>

<details>
<summary>هل يمكنني ترجمة FluentCleaner Classic إلى لغتي؟</summary>

بالتأكيد 🙌 تحمّل Classic ترجماتها من ملفات JSON منفصلة أثناء التشغيل، فلا حاجة لإعادة تجميع التطبيق (recompile).

1. انسخ `FluentCleaner.Classic/Localization/en.json`
2. غيّر اسمه إلى لغتك (مثل `fr-FR.json` أو `pt-BR.json` أو `ja-JP.json`)
3. ترجم قيم النصوص — **واحتفظ بكل مفتاح وبكل عنصر نائب مثل `{0}` دون تغيير**
4. املأ `_Meta_LanguageDisplayName` و`_Meta_TranslatorName` واختياريًا `_Meta_TranslatorWebsite`
5. جرّبه من **Options > Settings > Open localization folder**
6. أرسل ملف JSON عبر طلب سحب أو مشكلة (issue) على GitHub 🎉

راجع [دليل ترجمة Classic](FluentCleaner.Classic/TRANSLATING_CLASSIC.md) الكامل للتفاصيل.

</details>

<details>
<summary>هل يمكنني استخدام قاعدة بيانات winapp2 مخصصة؟</summary>

نعم. FluentCleaner غير مقيَّد بمصدر واحد.

لدى أدوات مثل BBleachBit (وهي أداة تنظيف لـ Linux أساسًا، اكتشفتها عبر هذا المشروع في الحقيقة،
لكن واجهتها كانت سيئة بما يكفي لإزالتها فورًا)، وغيرها، نكهاتها الخاصة من winapp2.ini،
نسخ معدّلة قليلًا ومضبوطة لاحتياجاتها. يمكنك أخذ أي منها
(أو بناء نسختك) وتوصيلها مباشرة بـ FluentCleaner.

ضع الملف في أي مكان على جهازك، ثم اذهب إلى:
**Settings > Database > Custom** وأشِر إلى ملفك. هذا كل شيء.

قاعدة البيانات الرسمية من مشروع winapp2 موجودة هنا:
https://github.com/MoscaDotTo/Winapp2
يصونها المجتمع، وتُحدَّث بانتظام، وتغطي آلاف التطبيقات. نقطة بداية جيدة
إن أردت تغطية أوسع من الافتراضي.

</details>

<details>
<summary>أين أتابع التطوير؟</summary>

أنشر أخبارًا من الكواليس، ونسخًا مبكرة، وأحيانًا شكوى عن WinUI على **[x/twitter](https://x.com/builtbybel)**. إن أردت أن تعرف ما هو قادم قبل أن يصل إلى إصدار، فهذا هو المكان.

أما المشكلات (issues) وطلبات الميزات فهنا على GitHub كالمعتاد.

</details>

<a id="task-scheduler"></a>
<details>
<summary>هل يمكنني تشغيل FluentCleaner دون واجهة / من Task Scheduler؟</summary>
نعم.

<div dir="ltr">

```powershell
FluentCleaner.exe /AUTO
```

</div>

يشغّل تنظيفًا صامتًا بحسب اختياراتك المحفوظة حاليًا ثم يخرج فورًا.  
بلا نافذة ولا رسائل ولا تفاعل.

<div dir="ltr">

```powershell
FluentCleaner.exe /AUTO /SHUTDOWN
```

</div>

السلوك نفسه، لكنه يطفئ Windows بعد انتهاء التنظيف.  
`/SHUTDOWN` وحده لا يفعل شيئًا.

### السجل (Logging)

يضيف كل تشغيل تلقائي سجلًا مفصلًا إلى:

<div dir="ltr">

```txt
%AppData%\FluentCleaner\auto.log
```

</div>

يحتوي السجل على:
- الوقت
- كل مسار حُذف مجمّعًا بحسب المدخل
- الحجم الإجمالي الذي نُظِّف

### الجدولة

لأتمتة التنظيف:

1. افتح **Windows Task Scheduler**
2. أنشئ مهمة جديدة
3. أضف `FluentCleaner.exe`
4. استخدم `/AUTO` وسيطًا

لا حاجة لواجهة جدولة مدمجة.

</details>

<details>
<summary>ما إصدارات Windows المدعومة؟</summary>

يدعم FluentCleaner رسميًا:

- Windows 10 2004 (Build 19041) وما بعده
- Windows 11

لا يشترط Windows 11.
ورغم استخدام WinUI 3، فقد بُني التطبيق عمدًا ليبقى متوافقًا مع أنظمة Windows 10 الحديثة أيضًا

</details>

<details>
<summary>هل يمكنني دعم التطوير؟</summary>

نعم، إن أحببت 😄

FluentCleaner مشروع فرد واحد، لا شركة بملايين الدولارات ومستثمرين وقسم تسويق.

إن أردت دعم التطوير ماليًا، فيمكنك ذلك هنا:
[builtbybel.github.io/FluentCleaner/support](https://builtbybel.github.io/FluentCleaner/support)


</details>

 ## خرافات أدوات التحسين

<details>
<summary>لماذا لا يملك FluentCleaner الميزة X؟</summary>

<details>
<summary>الحذف الآمن للملفات (dod 7-pass وgutmann 35-pass…)</summary>

الجواب القصير: سيبدو مبهرًا ولن يفيد بشيء.

كانت الكتابة فوق الملفات منطقيًا في التسعينيات حين كانت الأقراص الصلبة هي المعيار وكان الاسترجاع الجنائي خطرًا حقيقيًا. أما اليوم:

- **أقراص SSD** تستخدم توزيع التآكل (wear leveling) وTRIM. المتحكّم هو من يقرر أين تُكتب البتات فعليًا، لا برنامجك. يمكنك الكتابة فوق ملف 35 مرة والمتحكّم سيكتب في كتل NAND مختلفة على أي حال. وقد أشار gutmann نفسه إلى ذلك في ملحق لورقته.
- **الملفات التي يحذفها FluentCleaner** هي ذاكرة المتصفح المؤقتة والملفات المؤقتة وإدخالات السجلات. إن كان أحدهم يسترجع ذاكرة discord المؤقتة جنائيًا فلديك مشاكل أكبر من طريقة الحذف في أداة التنظيف.

الحذف العادي للملفات هو الصحيح هنا. وأي شيء آخر مسرح أمني.

</details>

<details>
<summary>منظّف السجل (registry cleaner)</summary>

إغفال متعمّد، ويستحق الشرح.

الفكرة تبدو معقولة؛ المفاتيح اليتيمة تتراكم، وWindows يبطؤ، والتنظيف يفيد. لكن عمليًا:

- يحمّل Windows مفاتيح السجل عند الطلب. عشرة آلاف مدخل يتيم لإزالة التثبيت لا أثر قابلًا للقياس لها على وقت الإقلاع أو الأداء. وقد قيس هذا مرارًا وتكرارًا.
- المخاطرة مقابل المنفعة معكوسة تمامًا. منظّف سجل يزيل المفتاح الخطأ قد يعطّل التطبيقات، وفي حالات نادرة نظام التشغيل نفسه. والمنفعة وهمية. أما الضرر فتثبيت معطّل.

يملك CCleaner واحدًا لأنه نقطة بيع *تبدو* تقنية. ولا يملكه FluentCleaner لأن شحن ميزة موجودة لتبدو جيدة لا لتفعل خيرًا سيكون غير أمين.

إن احتجت فعلًا إلى تنظيف ما بعد مُزيل تثبيت معطّل؛ فـ[autoruns](https://learn.microsoft.com/en-us/sysinternals/downloads/autoruns) أو تعديل يدوي موجّه هو الأداة الصحيحة، لا منظّف شامل.

</details>


<details>
<summary>الفلسفة العامة</summary>

يستهدف FluentCleaner ما هو نفايات بلا لبس؛ ملفات الذاكرة المؤقتة، والبيانات المؤقتة، وسجلات البقايا. ويتجنب عمدًا تضخم الميزات الذي حوّل CCleaner من أداة مركّزة إلى برنامج منتفخ بعرض ترقية VPN في كل تشغيل.



ميزات أقل. ميزات صادقة.

</details>

</details>

---

📰 تكتب عن FluentCleaner؟ الشعارات والأيقونات ولقطات الشاشة ونص قصير في [الحزمة الصحفية](docs/press).

</div>
