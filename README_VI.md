[<a href="README.md">English</a>]| [<a href="README_ID.md">Indonesia</a>]| [<a href="README_PL.md">Polski</a>]| [<a href="README_VI.md">Tiếng Việt</a>]| [<a href="README_AR.md">العربية</a>]| [<a href="README_ZH.md">简体中文</a>]

> [!CAUTION]
> **fluentcleaner.net phát tán phần mềm độc hại**, gồm trình đào tiền ảo và phần mềm đánh cắp thông tin được bọc quanh bản Classic thật. chi tiết tại [#318](https://github.com/builtbybel/FluentCleaner/issues/318)
>
> những nơi chính thức duy nhất: repo này ([Releases](https://github.com/builtbybel/FluentCleaner/releases)), [Microsoft Store](https://apps.microsoft.com/detail/9N7FRSWZ400T), [builtbybel.github.io/FluentCleaner](https://builtbybel.github.io/FluentCleaner) và winget. bất kỳ trang nào khác, dù làm trau chuốt đến đâu (kể cả fluentcleaner.org), đều không phải của tôi 🛡️

> [!NOTE]
> 💙 **miễn phí, không quảng cáo, không bản Pro.** nếu FluentCleaner giúp bạn giải phóng vài GB, hãy [ủng hộ tại đây](https://builtbybel.github.io/FluentCleaner/support). PayPal, thẻ ngân hàng hoặc Ko-fi, tùy tâm.
---

# FluentCleaner
*hay còn gọi là the Weasel (Chồn hôi)* 🐾
### hiện đại, minh bạch, không spyware, không scareware, không bẫy giao diện, không rác mời mua bản Pro, không trò bịp sửa registry


<img width="1600" height="900" alt="FluentCleaner, Classic và Modern, cùng biểu tượng chồn ermine mới" src="FluentCleaner/Assets/Banner.png" />

<table>
<tr>
<td align="center" width="20%"><h3>4,126</h3>quy tắc dọn dẹp tích hợp sẵn<br><sub>Windows Disk Cleanup: 32</sub></td>
<td align="center" width="20%"><h3>1:1</h3>dung lượng khớp từng KB với Cài đặt › Lưu trữ<br><sub>gọi trực tiếp trình xử lý của Storage Sense</sub></td>
<td align="center" width="20%"><h3>0.3 s</h3>từ lúc nhấp đến khi tải xong toàn bộ quy tắc<br><sub>hiện cửa sổ sau 0.13 giây</sub></td>
<td align="center" width="20%"><h3>1 MB</h3>bản Classic cho máy cấu hình cũ<br><sub>chỉ cần .NET 4.8</sub></td>
<td align="center" width="20%"><h3>0</h3>quảng cáo, theo dõi từ xa hay nút Pro<br><sub>CCleaner Free: liên tục nhắc nâng cấp</sub></td>
</tr>
</table>


_tôi tự làm một trình dọn dẹp theo cách của riêng mình, lấy cảm hứng từ CCleaner thời kỳ 2006, nhưng được làm lại cho đúng với cách mọi thứ nên vận hành ngày nay. hiện đại (xây dựng bằng WinUI 3), tối giản và tập trung dọn đúng những thứ thực sự cần (không kèm mấy trò nhảm nhí thường thấy)_
 
tôi viết phần mềm này vì đến một lúc nào đó bạn sẽ nhận ra một quy luật quen thuộc

những thứ vốn thực sự tốt… rồi sẽ dần trở nên tệ đi.
các lập trình viên độc lập tạo ra một công cụ tuyệt vời, một công ty mua lại nó, "tối ưu" đến mức biến dạng, và bỗng nhiên bạn tự hỏi làm sao một tiện ích đơn giản lại biến thành câu chuyện "chuyện quái gì đã xảy ra vậy?". CCleaner giờ gần như là một ví dụ kinh điển rồi, ai cũng biết, chẳng cần viết thêm đoạn nào nữa

buồn cười ở chỗ, CrapCleaner thực chất chỉ tồn tại được là nhờ cộng đồng xung quanh nó, đặc biệt là hệ thống chữ ký [winapp2.ini](https://github.com/moscadotto/winapp2). hệ sinh thái đó đã đóng góp cho công cụ này nhiều hơn hầu hết các quyết định chính thức của hãng.

tôi lười viết lại toàn bộ bộ dọn dẹp theo kiểu thủ công, nên tôi chỉ viết một trình phân tích cú pháp (parser) cho định dạng đó thôi. hóa ra nó nhanh. kiểu… nhanh đến bất ngờ. nhanh hơn nhiều so với những gì tôi nhớ từ bản Piriform cũ (chẳng rõ sao ngày xưa nó chậm thế, chắc do định dạng độc quyền, làm quá phức tạp, hoặc đơn giản là lịch sử nó thế. giờ cũng không quan trọng nữa)

giao diện được dựng bằng WinUI 3 — cái framework nổi tiếng "đẹp nhưng chậm" của Microsoft đấy, vậy mà bằng cách nào đó nó vẫn chạy nhanh hơn bản gốc. chả hiểu kiểu gì

các công ty ngày nay chẳng còn cạnh tranh để làm sản phẩm tốt hơn nữa. họ thi xem ai nhồi được nhiều thứ gây nhiễu hơn mà chưa làm sập hẳn phần mềm. và rồi đến một lúc, "công cụ tốt" chỉ còn là "những thứ người ta hoài niệm về ngày xưa"

CCleaner từng rất tuyệt. giờ thì nó giống một lời cảnh báo hơn.

dù sao đi nữa, tôi không cố sửa cả ngành phần mềm. chỉ muốn có một công cụ dùng không bực mình thôi. có thể rồi tôi cũng sẽ chán, hoặc nó sẽ tiến hóa thành thứ khác, rồi chúng ta lại quay về vạch xuất phát như mọi khi.

hiện tại thì tôi tạm đặt tên nó là **FluentCleaner**.

ban đầu tôi còn chẳng định công khai, nhưng rất nhiều người tử tế đã hỏi xin phát hành, nên tôi đưa lên luôn
đây là bản xem trước đầu tiên để bạn cảm nhận hướng đi của dự án. biết đâu sau này tôi sẽ duy trì nó bằng tiền ủng hộ, cứ xem đã.

nếu bạn thích thì tuyệt. nếu không, cũng hoàn toàn bình thường thôi

## 🚀 Tải xuống

cả hai phiên bản dùng chung một lõi dọn dẹp, bạn cứ chọn bản hợp với mình.

|  | **FluentCleaner** · WinUI 3 | **FluentCleaner Classic** · WinForms |
|---|---|---|
| 🛍️ **Microsoft Store** | <a href="https://apps.microsoft.com/detail/9N7FRSWZ400T?mode=direct"><img src="https://get.microsoft.com/images/en-us%20dark.svg" width="160" alt="Get it from Microsoft" /></a><br>cài một nhấp, tự cập nhật · x64 + ARM64 | – |
| 📦 **GitHub · bản ZIP di động** | [⬇ Tải xuống](https://github.com/builtbybel/FluentCleaner/releases/latest/download/FluentCleaner-win-x64.zip) · x64 | [⬇ Tải xuống](https://github.com/builtbybel/FluentCleaner/releases/latest/download/FluentCleaner-Classic-net48.zip) · 1 MB |
| 💻 **winget** | `winget install --id Builtbybel.FluentCleaner -e` | – |
| **yêu cầu** | Windows 10 1809+ · Windows App SDK runtime ¹ | không cần gì thêm, .NET 4.8 đã có sẵn trên Windows |
| **dung lượng** | tải ~6 MB · giải nén ~17 MB | tải ~1 MB · giải nén ~3.8 MB |

¹ bản Store đã gói kèm sẵn runtime. bản ZIP cần [cài đặt một lần](https://aka.ms/windowsappsdk/2.0/2.0.1/windowsappruntimeinstall-x64.exe).

**nên chọn bản nào?**
- chỉ muốn cài vào là chạy và tự cập nhật → **Store**
- chạy di động, chép USB, đầy đủ tính năng gồm cả Windows Update Cleanup → **ZIP**
- máy cũ hoặc bị khóa quyền → **Classic**

bản Store không bao giờ tự động xin quyền admin (nhấp chuột phải > Run as administrator để dọn Windows.old và các mục hệ thống) và không có mục Windows Update Cleanup, vì Windows không cho phép ứng dụng Store can thiệp mục đó.

<details>
<summary>bên dưới lớp vỏ (thông tin kỹ thuật)</summary>

|  | FluentCleaner | Classic |
|---|---|---|
| nền tảng | .NET 10 + Windows App SDK | .NET Framework 4.8 (WinForms) |
| triển khai | NativeAOT, biên dịch thẳng ra mã máy, không cần .NET runtime | phụ thuộc .NET Framework có sẵn |
| số tệp | 53 | 40 |
| lõi dùng chung | `FluentCleaner.Core` (netstandard2.0): logic quét/dọn, trình phân tích Winapp2.ini | giống hệt |

cập nhật qua winget: `winget upgrade --id Builtbybel.FluentCleaner -e`. winget chỉ cài phiên bản Modern, bản Classic vẫn tải dạng ZIP di động. xem thêm về Classic: [ghi chú phát hành](https://github.com/builtbybel/FluentCleaner/releases/tag/classic-1.0.0)
</details>

> 💬 **Classic hay Modern?** [Bình chọn tại đây](https://github.com/builtbybel/FluentCleaner/discussions/100) — tò mò muốn biết mọi người thực tế dùng bản nào hàng ngày nhiều hơn.

## 🗂️ Các cơ sở dữ liệu

FluentCleaner không tự đoán xem cần xóa gì. mọi quy tắc đều đến từ một trong các tệp sau — toàn bộ là văn bản thuần, đọc kiểm tra được hết trước khi chạy.

| tệp | bên trong có gì | mặc định | dùng được trên | tải về |
|---|---|---|---|---|
| **Winapp2.ini** | hơn 4,100 quy tắc cho ứng dụng và Windows, bộ chuẩn của cộng đồng | ✅ đi kèm sẵn, cập nhật ngay trong Cài đặt | Modern · Store · Classic | [tải xuống](https://raw.githubusercontent.com/builtbybel/FluentCleaner/master/Winapp2.ini) |
| **Winsys.ini** | các trình xử lý Disk Cleanup gốc của Windows: Windows.old, tệp thừa bản cập nhật, driver cũ. hiển thị dưới tên *Storage (by Windows)* | ✅ đi kèm sẵn, hiện khi chạy với quyền admin | Modern 26.12.02+ · Classic 1.21.302+ · Store ¹ | [tải xuống](https://raw.githubusercontent.com/builtbybel/FluentCleaner/master/Winsys.ini) |
| **Winsys2.ini** | phần còn lại của Disk Cleanup: Thùng rác, Hình thu nhỏ, Temp, Delivery Optimization, tệp dump lỗi… chạy không cần admin | ➕ tùy chọn, tự chép vào ² | Modern 26.12.04+ · Classic 1.22.312+ · Store 26.12.4+ | [tải xuống](https://raw.githubusercontent.com/builtbybel/FluentCleaner/master/Winsys2.ini) |
| **Winapp3.ini** | các quy tắc mạnh tay từ [dự án Winapp2](https://github.com/MoscaDotTo/Winapp2), được gắn nhãn "Dangerous" (Nguy hiểm) có lý do cả đấy | ⚠️ tắt mặc định, bật trong Cài đặt (tự tải về) | Modern · Store · Classic | [bản gốc](https://raw.githubusercontent.com/MoscaDotTo/Winapp2/master/Winapp3/Winapp3.ini) |

¹ Bản Store: nhấp chuột phải > Run as administrator. dùng được mọi mục trừ Windows Update Cleanup, vì Windows không cho ứng dụng Store đụng vào component store.<br>
² Bản ZIP và Classic: đặt cạnh tệp exe. Bản Store: `%LocalAppData%\FluentCleaner`.

nhấp chuột phải > Lưu liên kết thành (Save link as) vào các link trên vì chúng trỏ thẳng tới tệp raw.

## ❤️ Ủng hộ

không có công ty đứng sau, không nhà đầu tư, không phòng marketing. chỉ có một người tự làm một công cụ vì các lựa chọn thay thế ngày càng tệ đi qua từng năm. mọi sự ủng hộ đều giúp dự án tiếp tục phát triển

👉 **[builtbybel.github.io/FluentCleaner/support](https://builtbybel.github.io/FluentCleaner/support)**: PayPal, thẻ ngân hàng hoặc Ko-fi, tùy tâm

khởi đầu nhỏ thôi, giống hệt cách CCleaner từng bắt đầu

## Câu hỏi thường gặp (FAQ)

<details>
<summary>phần mềm này có làm máy tính chạy nhanh hơn không?</summary>

thành thật nhé? còn tùy, và đây không phải câu trả lời né tránh đâu

trên một hệ thống hiện đại còn nhiều dung lượng trống, bạn có thể sẽ không thấy tốc độ tăng vọt rõ rệt.
nhưng chính Microsoft cũng nói rằng ổ đĩa sắp đầy có thể làm chậm máy và thậm chí chặn 
cập nhật Windows ([nguồn](https://support.microsoft.com/en-us/windows/free-up-drive-space-in-windows-85529ccb-c365-490d-b548-831022bc9b32)), nên nếu ổ đĩa của bạn đang cạn dần thì việc dọn dẹp quan trọng hơn bạn nghĩ đấy.

ngoài tốc độ, có rất nhiều lý do chính đáng để dọn dẹp định kỳ:
- lấy lại dung lượng ổ đĩa bị âm thầm chiếm dụng suốt nhiều tháng
- xử lý lỗi ứng dụng do bộ nhớ đệm (cache) bị hỏng
- giảm kích thước bản sao lưu
- quyền riêng tư: dữ liệu trình duyệt, danh sách tệp mở gần đây, dấu vết còn sót lại từ các app đã gỡ
- giúp Windows Update chạy trơn tru
- hoặc đơn giản vì một hệ thống gọn gàng mang lại cảm giác dễ chịu hơn. lý do đó cũng hoàn toàn hợp lý.

Microsoft khuyên nên làm việc này hàng tháng. Storage Sense làm tự động.
FluentCleaner chỉ cho bạn quyền kiểm soát chi tiết hơn về chính xác thứ gì sẽ bị dọn

</details>

<details>
<summary>FluentCleaner (bản Modern/WinUI) báo lỗi "Unknown Hard Error" hoặc không khởi chạy được</summary>

phiên bản Modern yêu cầu đúng bản [Windows App SDK 2.0.1 x64 runtime](https://aka.ms/windowsappsdk/2.0/2.0.1/windowsappruntimeinstall-x64.exe).
phiên bản Windows App SDK runtime cũ hơn hoặc mới hơn đều sẽ không chạy được.

sau khi cài đặt, hãy khởi động lại Windows để runtime đăng ký đúng cách.
nếu vẫn gặp sự cố, hãy gửi kèm thông báo lỗi chính xác và phiên bản Windows của bạn vào [issue #85](https://github.com/builtbybel/FluentCleaner/issues/85).

</details>

<details>
<summary>winapp2.ini thực chất là gì?</summary>

đó là một cơ sở dữ liệu quy tắc dọn dẹp cho các ứng dụng Windows do cộng đồng duy trì,
với hàng nghìn mục được tích lũy suốt hơn 15 năm. nó chỉ cho FluentCleaner biết chính xác
cần dọn gì cho từng ứng dụng: thư mục tạm nào, đường dẫn cache nào, khóa registry nào.
không đoán mò, không quét đại bằng ký tự đại diện trên cả ổ đĩa.
mọi mục đều cụ thể, đọc được và kiểm chứng được. đó là toàn bộ triết lý của nó.

</details>

<details>

<summary>các biến thể (flavors) là gì?</summary>

winapp2.ini có nhiều biến thể khác nhau tùy theo công cụ bạn dùng.
FluentCleaner sử dụng đúng biến thể CCleaner gốc — chính thứ đã vận hành
công cụ này vào thời điểm nó còn đáng để sử dụng

</details>

<details>
<summary>dùng có an toàn không?</summary>

mức độ an toàn phụ thuộc vào những mục bạn bật. không có gì tự chạy nếu bạn chưa chọn trước.
các mục winapp2.ini chỉ nhắm đúng vào những gì chúng được khai báo,
không có kiểu "xóa sạch mọi thứ trong temp" bừa bãi.
nói vậy thôi: phần mềm này xóa tệp thật. hãy sao lưu nếu thấy có dữ liệu quan trọng

</details>

<details>
<summary>tại sao lại chọn WinUI 3?</summary>

vì bây giờ là năm 2026 rồi, và công cụ Windows không nên trông như được làm từ năm 2009.
ngoài ra chữ "Fluent" (Fluent Design) nằm ngay trong tên ứng dụng luôn rồi. thấy hợp lý mà

</details>

<details>
<summary>CCleaner 7 đã bỏ hỗ trợ winapp2.ini, điều đó ảnh hưởng gì tới FluentCleaner?</summary>

không ảnh hưởng gì cả. FluentCleaner có trình phân tích riêng, hoàn toàn độc lập với CCleaner
thật lòng mà nói, việc CCleaner bỏ hỗ trợ cũng là một phần động lực để tôi làm phần mềm này

</details>

<details>

<summary>tôi có thể dịch FluentCleaner sang ngôn ngữ của mình không?</summary>

rất hoan nghênh 🙌 phần mềm sinh ra để làm điều đó mà. toàn bộ quy trình chỉ có vậy thôi:

1. sao chép tệp `FluentCleaner/Strings/en-US/Resources.resw`
2. tạo tệp `FluentCleaner/Strings/{mã-ngôn-ngữ}/Resources.resw` (ví dụ `fr-FR`, `pt-BR`, `vi-VN`)
3. dịch nội dung bên trong từng thẻ `<value>` — **giữ nguyên tên khóa (`name="..."`)**
4. điền `LblTranslatorCredit` thành tên bạn (thêm trang web nếu muốn ghi danh)
5. mở một pull request 🎉

hai điều mọi người hay vướng:
- **đừng đụng vào cấu trúc XML** — không sửa `<data>`, `<resheader>`, tiêu đề phiên bản hay dòng `<?xml ...>`. chỉ dịch phần chữ nằm bên trong `<value>`.
- **bản dịch này chỉ áp dụng cho giao diện ứng dụng.** các cơ sở dữ liệu dọn dẹp (winapp2.ini, v.v.) lấy từ dự án Winapp2 gốc nên không dịch ở đây.

lưu tệp dưới định dạng UTF-8 là xong. chưa thấy ngôn ngữ của bạn? nghĩa là chưa ai làm thôi — người đó có thể là bạn đấy 😉

</details>

<details>
<summary>tôi có thể dịch FluentCleaner Classic sang ngôn ngữ của mình không?</summary>

hoàn toàn được 🙌 Classic tải bản dịch trực tiếp từ các tệp JSON rời lúc chạy nên không cần biên dịch lại.

1. sao chép tệp `FluentCleaner.Classic/Localization/en.json`
2. đổi tên theo mã ngôn ngữ của bạn (ví dụ `fr-FR.json`, `pt-BR.json`, `vi.json`)
3. dịch các giá trị chuỗi — **giữ nguyên mọi khóa và placeholder như `{0}`**
4. điền `_Meta_LanguageDisplayName`, `_Meta_TranslatorName` và tùy chọn `_Meta_TranslatorWebsite`
5. kiểm tra thử từ **Options > Settings > Open localization folder**
6. gửi tệp JSON thông qua pull request hoặc GitHub issue 🎉

xem đầy đủ [hướng dẫn dịch Classic](FluentCleaner.Classic/TRANSLATING_CLASSIC.md) để biết chi tiết.

</details>

<details>
<summary>tôi có thể dùng cơ sở dữ liệu winapp2 tùy chỉnh không?</summary>

có. FluentCleaner không khóa cứng vào một nguồn duy nhất.

các công cụ như BBleachBit (vốn là trình dọn dẹp cho Linux, thực ra tôi biết đến nó qua chính dự án này,
nhưng giao diện tệ quá nên lại gỡ ra ngay), cùng nhiều công cụ khác đều có phiên bản winapp2.ini riêng,
được chỉnh nhẹ để phù hợp nhu cầu cụ thể. bạn có thể lấy bất kỳ bản nào trong số đó
(hoặc tự viết bản của mình) rồi gắn thẳng vào FluentCleaner.

chỉ cần lưu tệp ở đâu đó trên máy, rồi vào:
**Cài đặt > Cơ sở dữ liệu > Tùy chỉnh** và trỏ tới tệp của bạn. thế là xong.

cơ sở dữ liệu chính thức từ dự án winapp2 nằm tại đây:
https://github.com/MoscaDotTo/Winapp2 — được cộng đồng duy trì, 
cập nhật thường xuyên và hỗ trợ hàng nghìn ứng dụng. một điểm khởi đầu rất ổn
nếu bạn muốn phạm vi dọn rộng hơn bản mặc định.

</details>

<details>
<summary>tôi có thể theo dõi quá trình phát triển ở đâu?</summary>

tôi hay đăng tin nội bộ, bản dựng sớm và thỉnh thoảng than phiền về WinUI trên **[x/twitter](https://x.com/builtbybel)**. nếu bạn muốn biết thứ gì sắp ra mắt trước khi nó lên bản phát hành chính thức thì đó là nơi cần theo dõi.

báo lỗi và đề xuất tính năng thì cứ gửi trên GitHub như bình thường.

</details>

<a id="task-scheduler"></a>
<details>
<summary>Tôi có thể chạy FluentCleaner không giao diện / từ Task Scheduler không?</summary>
có.

```powershell
FluentCleaner.exe /AUTO
```

Chạy dọn dẹp âm thầm bằng lựa chọn hiện đã lưu của bạn rồi thoát ngay lập tức.  
Không cửa sổ, không hộp thoại hỏi hay tương tác nào.

```powershell
FluentCleaner.exe /AUTO /SHUTDOWN
```

Hoạt động tương tự, nhưng tắt Windows sau khi dọn xong.  
Dùng riêng `/SHUTDOWN` sẽ không làm gì cả.

### Ghi nhật ký (Logging)

Mỗi lần chạy tự động sẽ ghi nối tiếp nhật ký chi tiết vào:

```txt
%AppData%\FluentCleaner\auto.log
```

Nhật ký gồm có:
- dấu thời gian
- mọi đường dẫn đã xóa được nhóm theo từng mục
- tổng dung lượng đã dọn

### Lên lịch tự động

Để tự động hóa việc dọn dẹp:

1. Mở **Windows Task Scheduler**
2. Tạo một tác vụ mới (Create Task)
3. Thêm `FluentCleaner.exe`
4. Điền `/AUTO` làm tham số (argument)

Không cần giao diện hẹn giờ tích hợp.

</details>

<details>
<summary>những phiên bản Windows nào được hỗ trợ?</summary>

FluentCleaner hỗ trợ chính thức:

- Windows 10 2004 (Build 19041) trở lên
- Windows 11

Không bắt buộc phải dùng Windows 11.
Dù sử dụng WinUI 3, ứng dụng vẫn được xây dựng có chủ đích để tương thích tốt với các hệ thống Windows 10 hiện đại

</details>

<details>
<summary>tôi có thể ủng hộ quá trình phát triển không?</summary>

có, nếu bạn muốn 😄

FluentCleaner là dự án của một người, không phải tập đoàn triệu đô có nhà đầu tư và phòng marketing.

Nếu bạn muốn ủng hộ tài chính cho quá trình phát triển, bạn có thể thực hiện tại đây:
[builtbybel.github.io/FluentCleaner/support](https://builtbybel.github.io/FluentCleaner/support)


</details>

 ## Những lầm tưởng về tối ưu máy (Optimizer Myths)
 
<details>
<summary>tại sao FluentCleaner không có tính năng X?</summary>

<details>
<summary>xóa tệp an toàn (ghi đè 7 lần DoD, 35 lần Gutmann…)</summary>

trả lời ngắn gọn: trông thì oách nhưng chẳng có tác dụng gì hữu ích.

ghi đè dữ liệu chỉ hợp lý vào thập niên 90 khi HDD là chuẩn mực và việc khôi phục pháp y thực sự là mối lo. ngày nay:

- **SSD** sử dụng cơ chế cân bằng hao mòn (wear leveling) và TRIM. bộ điều khiển ổ đĩa quyết định bit dữ liệu nằm ở đâu về mặt vật lý, không phải phần mềm của bạn. bạn có thể ghi đè một tệp 35 lần thì bộ điều khiển vẫn cứ ghi sang các khối NAND khác. chính Gutmann cũng đã ghi chú điều này trong phần phụ lục bài báo của ông ấy.
- **những tệp FluentCleaner xóa** chỉ là cache trình duyệt, tệp tạm và tệp nhật ký. nếu có ai đó đang dùng kỹ thuật pháp y để khôi phục cache Discord của bạn thì bạn đang gặp rắc rối lớn hơn nhiều so với phương pháp xóa tệp của phần mềm dọn dẹp rồi.

xóa tệp thông thường là chuẩn xác ở đây. mọi thứ khác chỉ là màu mè an ninh giả tạo.

</details>

<details>
<summary>dọn dẹp registry (registry cleaner)</summary>

cố tình lược bỏ, và đáng để giải thích rõ.

giả thuyết nghe có vẻ hợp lý: các khóa mồ côi tích tụ lại, Windows chậm đi, dọn đi là hết. trên thực tế:

- Windows nạp các khóa registry theo nhu cầu. mười nghìn mục gỡ cài đặt mồ côi có tác động bằng không lên thời gian khởi động hay hiệu năng. điều này đã được đo kiểm chán chê rồi.
- tỷ lệ rủi ro/lợi ích hoàn toàn ngược đời. một trình dọn registry xóa nhầm khóa có thể làm hỏng ứng dụng hoặc trong trường hợp xấu là hỏng cả hệ điều hành. lợi ích chỉ là cảm giác giả tạo. hậu quả là lỗi cài đặt.

CCleaner có tính năng này vì đó là chiêu bán hàng nghe *có vẻ* kỹ thuật cao. FluentCleaner không có vì tung ra một tính năng chỉ để làm màu chứ không mang lại lợi ích thật là thiếu trung thực.

nếu bạn thực sự cần dọn dẹp sau khi một trình gỡ cài đặt bị lỗi; [Autoruns](https://learn.microsoft.com/en-us/sysinternals/downloads/autoruns) hoặc chỉnh sửa thủ công có chủ đích mới là công cụ đúng, chứ không phải trình dọn hàng loạt.

</details>


<details>
<summary>triết lý chung</summary>

FluentCleaner chỉ nhắm vào những thứ chắc chắn là rác: tệp cache, dữ liệu tạm, nhật ký thừa. nó chủ động tránh việc nhồi nhét tính năng vốn đã biến CCleaner từ một tiện ích tập trung thành phần mềm cồng kềnh kèm quảng cáo VPN mỗi lần mở lên.



ít tính năng hơn. tính năng trung thực hơn.

</details>

</details>

---

📰 bạn đang viết bài về FluentCleaner? logo, biểu tượng, ảnh chụp màn hình và mô tả ngắn nằm trong [press kit](docs/press).
