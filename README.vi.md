# NewLife.Core - Thư viện lõi

![GitHub License](https://img.shields.io/github/license/NewLifeX/X?logo=github)
![Nuget Downloads](https://img.shields.io/nuget/dt/newlife.core?logo=nuget)
![Nuget](https://img.shields.io/nuget/v/newlife.core?logo=nuget)
![Nuget (with prereleases)](https://img.shields.io/nuget/vpre/newlife.core?label=dev%20nuget&logo=nuget)
[![NativeAOT](https://github.com/NewLifeX/X/actions/workflows/aot.yml/badge.svg?branch=dev)](https://github.com/NewLifeX/X/actions/workflows/aot.yml)
[![test](https://github.com/NewLifeX/X/actions/workflows/test.yml/badge.svg?branch=dev)](https://github.com/NewLifeX/X/actions/workflows/test.yml)
<!-- metrics:start -->
[![AOT smoke](https://img.shields.io/badge/AOT%20smoke-31%2F31-brightgreen?logo=dotnet)](Doc/AOT兼容性分析.md)
[![TFM](https://img.shields.io/badge/TFM-13%20%28net45%20%E2%86%92%20net11.0%29-512BD4?logo=dotnet)](https://www.nuget.org/packages/NewLife.Core)
[![locales](https://img.shields.io/badge/locales-31-2ea44f?logo=dotnet)](Doc/多语言本地化.md)
<!-- metrics:end -->
![platform](https://img.shields.io/badge/platform-Windows%20%7C%20Linux%20%7C%20macOS%20%7C%20Android%20%7C%20iOS-blue)
![arch](https://img.shields.io/badge/arch-x64%20%7C%20x86%20%7C%20arm64%20%7C%20arm%20%7C%20loongarch64%20%7C%20riscv64%20%7C%20s390x-orange)
[![contributors](https://img.shields.io/github/contributors/NewLifeX/X?logo=github)](https://github.com/NewLifeX/X/graphs/contributors)

<!-- lang:start -->
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

**NewLife.Core** là nền tảng của hệ sinh thái NewLife: một gói duy nhất cho ghi log, cấu hình, cache, mạng, tuần tự hóa, lập lịch, container đối tượng và tracing APM. Thư viện sẵn sàng cho NativeAOT, cung cấp thông điệp lúc chạy bằng <!--locale-count:start-->31<!--locale-count:end--> ngôn ngữ, nhắm tới 13 framework từ net45 đến net11.0 và là nền tảng cho XCode, Cube, Redis, Stardust cùng hơn 30 dự án đồng hành.

Hướng dẫn thư viện lõi: [https://newlifex.com/core](https://newlifex.com/core)  

> ⚠️ Bản dịch này có thể chậm cập nhật hơn bản gốc; bản có thẩm quyền là [README tiếng Anh](README.md).

**Mục lục**: [Bắt đầu nhanh](#bắt-đầu-nhanh) · [Vì sao chọn NewLife.Core](#vì-sao-chọn-newlifecore) · [Tính năng chính](#tính-năng-chính) · [Bản đồ hệ sinh thái](#bản-đồ-hệ-sinh-thái) · [Tài liệu](#tài-liệu) · [Đóng góp](#đóng-góp) · [Nhóm](#nhóm) · [Giấy phép](#giấy-phép)

## Bắt đầu nhanh

### Cài đặt

```bash
dotnet add package NewLife.Core
```

### Ví dụ tối giản

```csharp
using NewLife.Caching;
using NewLife.Log;

XTrace.UseConsole();                    // console log (also writes to file)
XTrace.WriteLine("Hello NewLife");

var cache = new MemoryCache();          // in-memory cache
cache.Set("key", "value", 60);          // expires in 60 seconds
var value = cache.Get<String>("key");   // read back
```

### Tạo khung từ template

Chạy các lệnh sau trong cửa sổ dòng lệnh để nhanh chóng trải nghiệm các thành phần của NewLife:

```
dotnet new install NewLife.Templates
dotnet new nconsole --name test
cd test
dotnet run
```

### Hỗ trợ nền tảng

| Hạng mục | Phạm vi |
| --- | --- |
| Framework mục tiêu | 13 framework trong một gói: net45, net461, net462, netstandard2.0, netstandard2.1, net6.0, net6.0-windows, net8.0, net8.0-windows, net10.0, net10.0-windows, net11.0, net11.0-windows |
| Hệ điều hành và kiến trúc | Windows, Linux, macOS, Android, iOS; x64, x86, arm64, arm, loongarch64, riscv64, s390x |
| NativeAOT | <!--aot-scenarios:start-->31<!--aot-scenarios:end--> kịch bản cốt lõi đã được đo; ma trận smoke CI đa RID (win-x64, linux-x64, linux-arm64 và linux-loongarch64 là các cổng chặn bắt buộc). Plugin và scripting không tương thích AOT theo thiết kế — xem [Phân tích tương thích AOT](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md) |
| Bản địa hóa lúc chạy | <!--locale-count:start-->31<!--locale-count:end--> ngôn ngữ tích hợp; thông điệp log và ngoại lệ được bản địa hóa lúc chạy mà không cần sửa chỗ gọi (xem [Bản địa hóa](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md)) |
| Framework cũ | net40: `dotnet add package NewLife.Core --version 10.10.2024.801-net40` (net40/net45/net461); net20: `--version 10.10.2024.701-net20` (chỉ net20). Bản build đóng băng 2024-08, không theo các cập nhật của nhánh chính. |

## Vì sao chọn NewLife.Core

- **Một gói cho hạ tầng thường dùng**: ghi log, cấu hình, cache, mạng, tuần tự hóa, lập lịch, container đối tượng và DI — chỉ cần một tham chiếu là đủ.
- **Phạm vi rộng, thời gian chạy hiện đại**: 13 framework mục tiêu trong một gói (net45 → net11.0, gồm các biến thể Windows), sẵn sàng NativeAOT ở phần cốt lõi, và thông điệp lúc chạy được bản địa hóa thành <!--locale-count:start-->31<!--locale-count:end--> ngôn ngữ — cùng một API cho hệ thống cũ và dự án mới.
- **Được chứng minh ở quy mô hệ sinh thái**: cùng một nền tảng vận hành XCode (bảng đơn 10 tỷ dòng), Net (1,77 triệu pps / 14,5 Gbps, TCP 1KB), Redis và Stardust (hàng chục tỷ bản ghi).
- **Phụ thuộc tiết chế, giấy phép thoáng**: chỉ dùng BCL và các gói tương thích của Microsoft; MIT, nên bạn có thể sửa đổi và đổi thương hiệu (xem [Giấy phép](#giấy-phép)).

## Tính năng chính

<details>
<summary><b>Tiện ích mở rộng cơ bản</b> (10)</summary>

| Tính năng | Đặc điểm chính |
| --- | --- |
| [Chuyển đổi kiểu Utility](https://newlifex.com/core/utility) | Cung cấp chuyển đổi kiểu hiệu quả, hỗ trợ nhiều định dạng và xử lý ngoại lệ. |
| [Tiện ích chuỗi StringHelper](https://newlifex.com/core/string_helper) | Bao gồm nhiều thao tác chuỗi như cắt ngắn, mã hóa và định dạng. |
| [Tiện ích đường dẫn PathHelper](https://newlifex.com/core/path_helper) | Xử lý thông minh nhiều định dạng đường dẫn, giúp mã nguồn tương thích đa nền tảng. |
| [Tiện ích dữ liệu IOHelper](https://newlifex.com/core/io_helper) | Tối ưu thao tác IO, cung cấp chuyển đổi hiệu quả giữa luồng dữ liệu và mảng byte. |
| [Tiện ích tiến trình ProcessHelper](https://newlifex.com/core/process_helper) | Đơn giản hóa thao tác tiến trình bằng các phương thức tiện lợi để lấy và quản lý thông tin tiến trình. |
| [Thông tin lúc chạy Runtime](https://newlifex.com/core/runtime) | Cung cấp phương thức đơn giản để lấy thông tin lúc chạy của ứng dụng, thuận tiện cho gỡ lỗi và chẩn đoán. |
| [Giải phóng tài nguyên DisposeBase](https://newlifex.com/core/disposebase) | Cung cấp mẫu giải phóng tài nguyên chuẩn, ngăn ngừa hiệu quả rò rỉ bộ nhớ và tài nguyên. |
| [Tiện ích phản chiếu Reflect](https://newlifex.com/core/reflect) | Công cụ phản chiếu hiệu năng cao giúp đọc và ghi nhanh các thành viên đối tượng. |
| [Tiện ích bảo mật SecurityHelper](https://newlifex.com/core/security_helper) | Tích hợp các thuật toán mã hóa và giải mã như RSA/AES/DES/MD5, đơn giản hóa thao tác bảo mật. |
| [Băm vĩ độ/kinh độ GeoHash](https://newlifex.com/core/geo_hash) | Mã hóa vĩ độ và kinh độ thành chuỗi để tìm kiếm các vị trí lân cận. |

</details>

<details>
<summary><b>Ghi log và theo vết</b> (2)</summary>

| Tính năng | Đặc điểm chính |
| --- | --- |
| [Ghi log ILog](https://newlifex.com/core/log) | Hỗ trợ nhiều cách xuất log và cung cấp khả năng ghi bất đồng bộ mạnh mẽ. |
| [Theo vết ITracer](https://newlifex.com/core/tracer) | Tracing hiệu năng APM mạnh mẽ, hỗ trợ tích hợp với nền tảng Stardust. |

</details>

<details>
<summary><b>Lập lịch</b> (3)</summary>

| Tính năng | Đặc điểm chính |
| --- | --- |
| [Bộ hẹn giờ nâng cao TimerX](https://newlifex.com/core/timerx) | Bộ hẹn giờ độ chính xác cao, hỗ trợ lập lịch Cron và thực thi định kỳ bất đồng bộ. |
| [Biểu thức Cron](https://newlifex.com/core/cron) | Cung cấp tác vụ định kỳ kiểu Linux Cron với khớp ở mức giây. |
| [Nhà cung cấp thời gian TimeProvider](https://newlifex.com/core/timerx_timeprovider) | Trừu tượng thời gian thống nhất và tính toán thời gian trôi qua độ chính xác cao, thuận tiện cho tương thích liên phiên bản. |

</details>

<details>
<summary><b>Hệ thống cấu hình</b> (4)</summary>

| Tính năng | Đặc điểm chính |
| --- | --- |
| [Hệ thống cấu hình Config](https://newlifex.com/core/config) | Khung cấu hình thống nhất, hỗ trợ nhiều định dạng, nhiều nguồn và nạp lại nóng. |
| [Nhà cung cấp cấu hình IConfigProvider](https://github.com/NewLifeX/X/blob/master/Doc/配置提供者IConfigProvider.md) | Giao diện cấu hình thống nhất, hỗ trợ callback và mô hình nút cấu hình. |
| [Cấu hình lõi Setting](https://newlifex.com/core/setting) | Quản lý cấu hình các thành phần lõi, điều khiển các hành vi cơ bản như ghi log và mạng. |
| [Cấu hình hệ thống SysConfig](https://newlifex.com/core/sysconfig) | Quản lý cấu hình hệ thống của ứng dụng, hỗ trợ cấu hình cục bộ, phân tán và mã hóa. |

</details>

<details>
<summary><b>Tuần tự hóa</b> (7)</summary>

| Tính năng | Đặc điểm chính |
| --- | --- |
| [Tuần tự hóa Json](https://newlifex.com/core/json) | Công cụ Json hiệu năng cao, hỗ trợ tuần tự hóa trong nhiều tình huống phức tạp. |
| [Tuần tự hóa Xml](https://newlifex.com/core/xml) | Cung cấp tuần tự hóa và giải tuần tự hóa XML, hỗ trợ chuyển đổi giữa đối tượng và XML. |
| [Tuần tự hóa nhị phân](https://newlifex.com/core/binary) | Tuần tự hóa nhị phân hiệu năng cao, hỗ trợ đồ thị đối tượng phức tạp và kiểm soát phiên bản. |
| [Tuần tự hóa nhị phân nâng cao](https://newlifex.com/core/advanced_binary) | Hướng dẫn nâng cao về mã hóa và giải mã không cấp phát xuyên suốt các thông điệp giao thức. |
| [Bộ phân tích Csv CsvFile](https://newlifex.com/core/csv_file) | Đọc và ghi tệp CSV nhanh chóng, hỗ trợ dấu phân cách tùy chỉnh và liên kết dữ liệu. |
| [Cơ sở dữ liệu Csv CsvDb](https://newlifex.com/core/csv_db) | Dùng tệp CSV như một cơ sở dữ liệu, hỗ trợ các thao tác tạo, đọc, cập nhật và xóa cơ bản. |
| [Trình đọc Excel nhẹ ExcelReader](https://newlifex.com/core/excel_reader) | Đọc Excel nhanh chóng mà không cần phụ thuộc Office, hỗ trợ khối lượng dữ liệu lớn. |

</details>

<details>
<summary><b>Cache</b> (7)</summary>

| Tính năng | Đặc điểm chính |
| --- | --- |
| [Giao diện cache thống nhất ICache](https://newlifex.com/core/icache) | Định nghĩa các thao tác cache chuẩn, cung cấp nhiều triển khai như bộ nhớ và Redis. |
| [Kiến trúc cache ICacheProvider](https://newlifex.com/core/icacheprovider) | Quản lý và cung cấp các thực thể ICache, hỗ trợ nhiều cache cùng tồn tại. |
| [Cache bộ nhớ MemoryCache](https://newlifex.com/core/memory_cache) | Cache bộ nhớ độc lập hiệu năng cao, hỗ trợ chính sách hết hạn và dung lượng. |
| [Bể đối tượng ObjectPool](https://newlifex.com/core/object_pool) | Tái sử dụng các đối tượng đắt đỏ để nâng cao hiệu năng và giảm áp lực GC. |
| [Bể đối tượng Pool](https://github.com/NewLifeX/X/blob/master/Doc/对象池Pool.md) | Bể đối tượng đa dụng hiệu năng cao dựa trên CAS, giúp giảm áp lực GC. |
| [Cache phân tán NewLife.Redis](https://newlifex.com/core/redis) | Triển khai cache phân tán dựa trên Redis, hỗ trợ nhiều cấu trúc dữ liệu. |
| [Kho vector IVectorStore](https://github.com/NewLifeX/X/blob/master/NewLife.Core/Data/IVectorStore.cs) | Giao diện quản lý tập vector hỗ trợ tìm kiếm tương đồng Top-K, cung cấp hạ tầng truy xuất vector cho ứng dụng AI. |

</details>

<details>
<summary><b>Bộ đệm hiệu năng cao</b> (7)</summary>

| Tính năng | Đặc điểm chính |
| --- | --- |
| [Gói dữ liệu IPacket](https://newlifex.com/core/packet) | Giao diện gói dữ liệu lõi cho cắt zero-copy và các gói xâu chuỗi. |
| [Bộ đệm Buffers](https://newlifex.com/core/buffers) | Thư viện thao tác bộ đệm hiệu năng cao, tập hợp các thành phần như Span và writer dùng chung. |
| [Writer dùng chung PooledByteBufferWriter](https://newlifex.com/core/pooled_byte_buffer_writer) | Writer bộ đệm dùng chung dựa trên ArrayPool, hỗ trợ mở rộng động. |
| [Bộ đọc Span SpanReader](https://newlifex.com/core/span_reader) | Bộ phân tích luồng nhị phân hiệu năng cao không cấp phát, hỗ trợ little/big endian. |
| [Bộ ghi Span SpanWriter](https://newlifex.com/core/span_writer) | Bộ ghi dữ liệu nhị phân hiệu năng cao không cấp phát, hỗ trợ little/big endian. |
| [Trợ giúp Span SpanHelper](https://newlifex.com/core/span_helper) | Tập hợp các phương thức mở rộng cho Span/ReadOnlySpan, giúp đơn giản hóa thao tác bộ nhớ. |
| [Bộ đọc chuỗi SequenceReader](https://github.com/NewLifeX/X/blob/dev/Doc/序列读取器SequenceReader.md) | Bộ đọc tuần tự xuyên phân đoạn (được bổ sung shim cho framework cũ, dùng được trên cả 13 TFM). |

</details>

<details>
<summary><b>Khung ứng dụng</b> (15)</summary>

| Tính năng | Đặc điểm chính |
| --- | --- |
| [Container đối tượng ObjectContainer](https://newlifex.com/core/object_container) | Tiêm phụ thuộc nhẹ, hỗ trợ nhiều vòng đời và mẫu tiêm. |
| [Máy chủ ứng dụng nhẹ Host](https://newlifex.com/core/host) | Đơn giản hóa việc host ứng dụng để dễ dàng xây dựng dịch vụ nền chạy lâu dài. |
| [Khung plugin IPlugin](https://newlifex.com/core/plugin) | Cung cấp cơ chế quản lý plugin chuẩn hóa cho phát triển ứng dụng theo mô-đun. |
| [Mô hình song song Actor](https://newlifex.com/core/actor) | Mô hình lập trình đồng thời được đơn giản hóa, nâng cao thông lượng nhờ xử lý qua hàng đợi thông điệp. |
| [Hàng đợi trì hoãn DeferredQueue](https://github.com/NewLifeX/X/blob/master/Doc/延迟队列DeferredQueue.md) | Gộp các thay đổi tần suất cao và ghi xuống theo lô, giảm khuếch đại ghi. |
| [Event Bus EventBus](https://github.com/NewLifeX/X/blob/master/Doc/事件总线EventBus.md) | Phân phối sự kiện trong tiến trình, hỗ trợ định tuyến theo chủ đề và thông điệp kiểu hàng đợi. |
| [Ủy thác tham chiếu yếu WeakAction](https://newlifex.com/core/weak_action) | Giải quyết vấn đề rò rỉ bộ nhớ của đăng ký sự kiện và cho phép xử lý sự kiện an toàn. |
| [Script Engine ScriptEngine](https://newlifex.com/core/script_engine) | Hỗ trợ biên dịch và thực thi C# động, mang lại khả năng mở rộng kịch bản linh hoạt. |
| [Nén và giải nén](https://newlifex.com/core/compression) | Tích hợp nhiều thuật toán nén và cung cấp giao diện thống nhất để nén dữ liệu. |
| [Nén lưu trữ Tar và 7Zip](https://github.com/NewLifeX/X/blob/master/Doc/压缩归档Tar与7Zip.md) | Bao gồm hướng dẫn sử dụng nâng cao nén lưu trữ cho Tar/Tar.Gz và 7Zip. |
| [Thông tin máy MachineInfo](https://newlifex.com/core/machine_info) | Lấy thông tin phần cứng toàn diện, hỗ trợ hệ thống Windows và Linux. |
| [Thư viện Pinyin PinYin](https://newlifex.com/core/pinyin) | Thư viện chuyển chữ Hán sang Pinyin hiệu quả, hỗ trợ phiên âm đầy đủ và viết tắt với hiệu năng vượt trội. |
| [Bảng dữ liệu DbTable](https://newlifex.com/core/dbtable) | Bảng dữ liệu trong bộ nhớ, thuận tiện cho xử lý và phân tích dữ liệu. |
| [Tham số phân trang PageParameter](https://newlifex.com/core/page_parameter) | Đóng gói logic phân trang, hỗ trợ phân trang trong nhiều tình huống như Web và API. |
| [Thuật toán Snowflake Snowflake](https://newlifex.com/core/snow_flake) | Thuật toán sinh ID duy nhất phân tán, đảm bảo tính duy nhất của ID dưới mức đồng thời cao. |

</details>

<details>
<summary><b>Bảo mật và token</b> (3)</summary>

| Tính năng | Đặc điểm chính |
| --- | --- |
| [Token chữ ký số phân tán TokenProvider](https://newlifex.com/core/token_provider) | Sinh và kiểm tra token phân tán, đảm bảo an toàn giữa nhiều nút. |
| [Token Web phổ dụng JwtBuilder](https://newlifex.com/core/jwt) | Cung cấp sinh, giải mã và kiểm tra token JWT, đơn giản hóa xác thực Web. |
| [Bộ lọc HTTP token TokenHttpFilter](https://github.com/NewLifeX/X/blob/master/Doc/令牌HTTP过滤器TokenHttpFilter.md) | Tự động chèn token vào yêu cầu HTTP, bắt 401/403 để tự động gia hạn. |

</details>

<details>
<summary><b>Mạng</b> (13)</summary>

| Tính năng | Đặc điểm chính |
| --- | --- |
| [Máy chủ mạng NetServer](https://newlifex.com/core/netserver) | Máy chủ TCP/UDP/Unix domain socket hiệu năng cao, đóng gói phiên và xử lý dữ liệu. |
| [Client mạng NetClient](https://github.com/NewLifeX/X/blob/master/Doc/网络客户端NetClient.md) | Client mạng TCP/UDP/Unix thống nhất, đơn giản hóa kết nối và gửi/nhận. |
| [Thông điệp IMessage](https://github.com/NewLifeX/X/blob/master/Doc/消息IMessage.md) | Khế ước thông điệp yêu cầu-phản hồi mang ngữ nghĩa hướng và đọc/ghi khung. |
| [Ngăn xếp giao thức thông điệp MessagePump](https://github.com/NewLifeX/X/blob/dev/Doc/消息协议栈.md) | Ngăn xếp đơn nhất gồm frame pump và codec không trạng thái, hỗ trợ thân khung dạng stream lớn và backpressure. |
| [Đường ống dữ liệu Pipe](https://github.com/NewLifeX/X/blob/dev/Doc/数据管道Pipe.md) | Đường ống dữ liệu zero-copy, tương thích hình dạng với System.IO.Pipelines. |
| [Giao thức trao đổi thông điệp từ xa đơn giản SRMP](https://newlifex.com/core/srmp) | Giao thức RPC nhẹ, hỗ trợ tuần tự hóa nhị phân và truyền tải UDP. |
| [Cân bằng tải và chuyển đổi dự phòng LoadBalancer](https://github.com/NewLifeX/X/blob/master/Doc/负载均衡与故障转移LoadBalancer.md) | Cung cấp ba chiến lược điều phối đa nút: Failover, polling và racing. |
| [Client HTTP ApiHttpClient](https://newlifex.com/core/api_http) | Dựa trên lớp bọc HttpClient, đơn giản hóa việc gọi và xử lý Web API. |
| [Máy chủ HTTP HttpServer (thiết bị nhúng)](https://newlifex.com/core/httpserver) | Máy chủ HTTP nhẹ, hỗ trợ pipeline middleware, định tuyến có tham số và phục vụ tệp tĩnh. |
| [Tải xuống qua mạng WebClientX](https://newlifex.com/core/webclient) | WebClient được tăng cường, hỗ trợ tải xuống đa luồng và tiếp tục tải. |
| [Máy chủ WebSocket (công cụ mạnh cho thông báo hạ nguồn IoT)](https://newlifex.com/core/websocket) | Máy chủ WebSocket hiệu năng cao, phù hợp để đẩy thông điệp IoT. |
| [Giao tiếp hai chiều WebSocket](https://github.com/NewLifeX/X/blob/master/Doc/WebSocket双向通信.md) | Giới thiệu các thực hành cho bắt tay, xử lý khung, nhịp tim và đóng kết nối. |
| [Client lưu trữ tệp EasyClient](https://github.com/NewLifeX/X/blob/master/NewLife.Core/IO/EasyClient.cs) | Client lưu trữ tệp qua HTTP cho EasyIO hoặc OSS. |

</details>

> RPC (`ApiServer`/`ApiClient`) đã chuyển sang [NewLife.Remoting](https://www.nuget.org/packages/NewLife.Remoting).

## Bản đồ hệ sinh thái

NewLife là một hệ sinh thái phân tầng gồm các dự án mã nguồn mở được đánh phiên bản độc lập. Bản đồ dưới đây được dùng nguyên văn ở mọi kho NewLife; mỗi dự án liên kết tới kho của nó và gói NuGet chính.

| Dự án | Chức năng | Lượt tải |
| --- | --- | --- |
| **Nền tảng** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Ghi log, cấu hình, cache, mạng, tuần tự hóa, lập lịch và tracing APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware dữ liệu: bảng đơn ở quy mô hàng chục tỷ dòng, tự động phân mảnh, tách đọc-ghi, hơn 10 cơ sở dữ liệu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Thư viện mạng hiệu năng cao: 1,77 triệu pps / 14,5 Gbps trên một máy (TCP 1KB, 2026-10), 4 triệu kết nối TCP dài hạn. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Giao tiếp giao thức và khung RPC cho ứng dụng client/server và thiết bị IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Cài đặt ứng dụng .NET như daemon của hệ điều hành: dịch vụ Windows và systemd trên Linux. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Mẫu dự án `dotnet new` cho console, web, API, dịch vụ, dữ liệu và IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Dữ liệu & nhắn tin** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Client Redis với độ trễ micro giây, hàng triệu thao tác/giây và hàng đợi thông điệp tích hợp. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Client RocketMQ thuần managed cho Apache RocketMQ và Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Client và máy chủ MQTT, bao gồm kết nối Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Cơ sở dữ liệu lai viết bằng C#: nhúng hoặc qua mạng, quan hệ, chuỗi thời gian, hàng đợi thông điệp và KV trong một. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Trình điều khiển MySql và lớp trợ giúp xây trên ngăn xếp dữ liệu NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Trình điều khiển TDengine ADO.NET thuần managed với truyền tải REST, WebSocket và RPC gốc, không phụ thuộc native. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Trình điều khiển Presto/Trino ADO.NET thuần C# không phụ thuộc bên thứ ba, tích hợp ORM XCode. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & phân tán** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Khung nền tảng quản trị nhanh: phân quyền, SSO, máy chủ OAuth và khung CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Mẫu front-end tách rời cho Cube: backend WebAPI kèm Swagger cùng client React, Vue và Blazor. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Nền tảng dịch vụ phân tán: quản lý nút, APM, trung tâm cấu hình, đăng ký và trung tâm phát hành. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Nền tảng lập lịch tác vụ phân tán và dữ liệu thời gian thực với phân mảnh, thử lại và backfill. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI & thị giác** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Client thống nhất cho 46 nhà cung cấp LLM cùng ChatAI, ứng dụng chat web sẵn sàng chạy. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Nền tảng xử lý ảnh thuần managed: mô hình pixel, khế ước codec, vẽ và siêu dữ liệu không phụ thuộc native. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Thuật toán thị giác: OCR, mã vạch, phát hiện đối tượng và nhận diện khuôn mặt trên nền NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Học máy dạng bảng cho .NET: biến bảng cơ sở dữ liệu và trang tính Excel thành mô hình dự đoán và phân loại có thể triển khai. | — |
| **Công nghiệp & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Thư viện chuẩn IoT định nghĩa khế ước giao thức và trừu tượng thiết bị. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Triển khai Modbus TCP/RTU/ASCII trên nền NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Giao thức PLC Siemens trên nền NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Giao thức PLC Omron trên nền NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Giao thức PLC Mitsubishi Melsec trên nền NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Trình điều khiển giao tiếp PLC Schneider xây trên Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Client OPC cho truy cập dữ liệu công nghiệp. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Ngăn xếp giao thức tự động hóa tòa nhà BACnet. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Giao thức diện rộng công suất thấp LoRaWAN cho kết nối IoT tầm xa. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Nền tảng IoT mã nguồn mở nhẹ với quản lý gateway và thiết bị. | — |
| **Telematics xe cộ** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Giao thức định vị xe JT/T 808: hơn 70 thân thông điệp, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Giao thức nền tảng-nền tảng JT/T 809 cho cơ quan quản lý giao thông. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Video trên xe JT/T 1078: phân tích RTP, remux FLV/fMP4 và phát trực tiếp. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Thành phần miền** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Một gói cho Excel, Word, PPT, PDF và hơn 15 định dạng tài liệu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Âm thanh đa nền tảng: codec, I/O thiết bị, DSP, container và streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Codec video, định dạng container, xử lý khung hình và streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Giao diện thống nhất trên Baidu, AMap, Tencent và Tianditu với mã hóa địa lý và chuyển đổi tọa độ. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Định vị địa lý IPv4 với cơ sở dữ liệu ánh xạ bộ nhớ ngoại tuyến và API trực tuyến dự phòng. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Thư viện nhận diện ngày lễ và ngày làm bù của Trung Quốc với dữ liệu theo năm tích hợp và hỗ trợ lễ âm lịch, hoàn toàn ngoại tuyến. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Công cụ & sản phẩm** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Hộp công cụ nhà phát triển: mạng, cổng nối tiếp, mã hóa, regex, Modbus và MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Tiện ích mở rộng kiểm thử đơn vị: lớp cơ sở test, test hướng dữ liệu và trợ giúp tiêm phụ thuộc. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Hệ thống quản lý mã nguồn Git tự lưu trữ. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Tự động cài đặt .NET runtime phù hợp khi được khởi chạy từ host cũ hơn. | — |

> Huy hiệu hiển thị gói chính của mỗi dự án; các gói theme, tiện ích mở rộng và vệ tinh được liệt kê trên trang NuGet tương ứng. Hơn 30 gói không có trong danh sách này (FTP, tiện ích Office, trình điều khiển giao thức, v.v.) có tại [tổ chức NewLifeX](https://github.com/NewLifeX) và trên [newlifex.com](https://newlifex.com).

## Tài liệu

### Hướng dẫn

- [Mục lục thư viện lõi](https://github.com/NewLifeX/X/blob/master/Doc/核心库目录.md): chỉ mục các bài viết về thành phần lõi, nhóm theo mô-đun
- [Phân tích tương thích AOT](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md): phạm vi NativeAOT, kết luận đã đo (smoke <!--aot-smoke:start-->31/31<!--aot-smoke:end-->), ma trận RID và các ranh giới đã biết
- [Bản địa hóa](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md): các ngôn ngữ được hỗ trợ và cách dùng cơ bản
- [Kiến trúc di động](https://github.com/NewLifeX/X/blob/dev/Doc/移动端技术架构.md): ngăn xếp .NET mobile, lựa chọn khung UI, đóng gói APK và lưu ý AOT
- [Mẫu](https://github.com/NewLifeX/X/tree/master/Samples): mẫu console, dịch vụ, Http, IoT và di động

### Ghi chú phát hành

- [ChangeLog.md](https://github.com/NewLifeX/X/blob/master/ChangeLog.md): lịch sử phiên bản

## Đóng góp

### Biên dịch và kiểm thử

Giải pháp có thể mở trong Visual Studio (bản phát hành mới nhất) và cũng biên dịch được bằng .NET CLI; các tệp dự án được giữ cố ý đơn giản để một bản sao mới có thể biên dịch ngay.

```bash
dotnet build NewLife.Core/NewLife.Core.csproj -c Release
dotnet test XUnitTest.Core -c Release
```

- Chạy song song toàn bộ: `Tools/Scripts/run-tests.ps1` (song song đa host, chốt thời gian chờ và tổng hợp trx)
- Smoke NativeAOT: `AotSmoke/`, CI trong `.github/workflows/aot.yml`
- Benchmark: `Benchmark/` (BenchmarkDotNet)

### Cấu trúc kho mã

| Thư mục | Mô tả |
| --- | --- |
| `NewLife.Core/` | Mã nguồn thư viện lõi (ghi log, mạng, cache, tuần tự hóa, …) |
| `NewLife.Core.SourceGenerator/` | Trình sinh mã nguồn được đóng gói dưới dạng `analyzers/` trong gói |
| `Doc/` | Tài liệu tính năng và chỉ mục bài viết |
| `Samples/` | Mẫu console / dịch vụ / Http / IoT / di động |
| `Benchmark/` | Benchmark hiệu năng BenchmarkDotNet |
| `XUnitTest.Core/` | Kiểm thử đơn vị chính (net8.0 / net9.0 / net10.0 / net11.0 and their `-windows` variants) | |
| `XUnitTest.Compat/`, `XUnitTest.Net6/` | Kiểm thử tương thích liên phiên bản |
| `AotSmoke/` | Dự án smoke NativeAOT |

### Phát hành

Đẩy một tag có tiền tố `v` (ví dụ `v12.1.2026.1201`) để kích hoạt `.github/workflows/publish.yml`. Quy trình sẽ đóng gói, phát hành lên NuGet.org và GitHub Packages, đồng thời tạo GitHub Release với ghi chú lấy từ phần tương ứng trong `ChangeLog.md` (tài nguyên gồm nupkg và snupkg). Chạy thủ công chỉ phát hành gói và không tạo Release.

### Tài liệu phát triển

Thư mục `Doc/` chứa bộ tài liệu năng lực phản chiếu mã nguồn: yêu cầu → theo dõi tính năng → kiến trúc. Các tài liệu này được viết bằng tiếng Trung.

- [Tài liệu yêu cầu](https://github.com/NewLifeX/X/blob/master/Doc/需求文档.md): tầm nhìn, mục tiêu cốt lõi và yêu cầu chức năng
- [Danh sách tính năng](https://github.com/NewLifeX/X/blob/master/Doc/功能清单.md): trạng thái triển khai, kiểm thử và chú thích của từng tính năng
- [Thiết kế kiến trúc](https://github.com/NewLifeX/X/blob/master/Doc/架构设计.md): phân tầng, thành phần và các quyết định thiết kế chính

### Phản hồi

- Trước khi gửi, hãy chắc rằng `dotnet build` và các bài kiểm thử đơn vị liên quan đều qua; tuân theo quy ước của kho về phong cách mã và thông điệp commit.
- Báo lỗi và góp ý qua [Issue](https://github.com/NewLifeX/X/issues); hoan nghênh Star và PR.

## Nhóm

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Thành lập năm 2002, nhóm NewLife đã dành hơn hai thập kỷ cho hệ sinh thái .NET và IoT, duy trì gần 100 dự án mã nguồn mở (44 dự án là nòng cốt của bản đồ này) và cung cấp giải pháp phần cứng, phần mềm tích hợp cho các ngành điện lực, logistics, y tế, điều khiển công nghiệp và internet. Chúng tôi theo đuổi phương châm “học vấn không phân thứ bậc — tinh thông ắt được tôn trọng”.

Các thành phần mã nguồn mở đã được tải <!--nuget-total:start-->6.48M<!--nuget-total:end--> lần từ NuGet (toàn hệ sinh thái, tính đến 2026-10).

Website: https://newlifex.com · Tổ chức mã nguồn mở: https://github.com/NewLifeX

<details>
<summary>Tài khoản WeChat chính thức: 智能大石头 (quét mã để theo dõi)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Giấy phép

Dự án này được cấp phép theo [MIT](https://github.com/NewLifeX/X/blob/master/LICENSE); chứng chỉ strong-name `newlife.snk` được công bố để bạn có thể tự biên dịch và thay thế assembly, và mã nguồn có thể được sửa đổi, phân phối lại mà không cần ghi công.

> Nếu dự án này hữu ích với bạn, hãy Star, chia sẻ với nhóm của bạn hoặc gửi góp ý cải tiến qua Issue/PR.
