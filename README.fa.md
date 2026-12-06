# NewLife.Core - کتابخانه هسته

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

**NewLife.Core** شالوده زیست‌بوم NewLife است: یک بسته برای ثبت لاگ، پیکربندی، حافظه نهان، شبکه، سریال‌سازی، زمان‌بندی، محفظه شیء و ردیابی APM. این کتابخانه آماده NativeAOT است، پیام‌های زمان اجرا را به <!--locale-count:start-->31<!--locale-count:end--> زبان عرضه می‌کند، 13 چارچوب هدف را از net45 تا net11.0 پوشش می‌دهد و نیروی محرکه XCode، Cube، Redis، Stardust و بیش از 30 پروژه خواهر است.

آموزش کتابخانه هسته: [https://newlifex.com/core](https://newlifex.com/core)  

> ⚠️ ممکن است این ترجمه از نسخه اصلی عقب‌تر باشد؛ نسخه معتبر [English README](README.md) است.

**محتوا**: [شروع سریع](#شروع-سریع) · [چرا NewLife.Core](#چرا-newlifecore) · [ویژگی‌های اصلی](#ویژگیهای-اصلی) · [نقشه زیست‌بوم](#نقشه-زیستبوم) · [مستندات](#مستندات) · [مشارکت](#مشارکت) · [تیم](#تیم) · [مجوز](#مجوز)

## شروع سریع

### نصب

```bash
dotnet add package NewLife.Core
```

### نمونه حداقلی

```csharp
using NewLife.Caching;
using NewLife.Log;

XTrace.UseConsole();                    // console log (also writes to file)
XTrace.WriteLine("Hello NewLife");

var cache = new MemoryCache();          // in-memory cache
cache.Set("key", "value", 60);          // expires in 60 seconds
var value = cache.Get<String>("key");   // read back
```

### ساخت پروژه از قالب

دستورهای زیر را در یک خط فرمان اجرا کنید تا به‌سرعت با مؤلفه‌های NewLife آشنا شوید:

```
dotnet new install NewLife.Templates
dotnet new nconsole --name test
cd test
dotnet run
```

### پشتیبانی پلتفرم

| مورد | پوشش |
| --- | --- |
| چارچوب‌های هدف | 13 مورد در یک بسته: net45, net461, net462, netstandard2.0, netstandard2.1, net6.0, net6.0-windows, net8.0, net8.0-windows, net10.0, net10.0-windows, net11.0, net11.0-windows |
| سیستم‌عامل و معماری | Windows, Linux, macOS, Android, iOS; x64, x86, arm64, arm, loongarch64, riscv64, s390x |
| NativeAOT | <!--aot-scenarios:start-->31<!--aot-scenarios:end--> سناریوی هسته اندازه‌گیری شده است؛ ماتریس دود چند RID در CI (win-x64، linux-x64، linux-arm64 و linux-loongarch64 دروازه‌های مسدودکننده هستند). افزونه‌ها و اسکریپت‌نویسی طبق طراحی با AOT سازگار نیستند — به [تحلیل سازگاری AOT](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md) مراجعه کنید |
| بومی‌سازی زمان اجرا | <!--locale-count:start-->31<!--locale-count:end--> زبان داخلی؛ پیام‌های لاگ و استثنا در زمان اجرا و بدون تغییر محل فراخوانی بومی‌سازی می‌شوند (به [بومی‌سازی](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md) مراجعه کنید) |
| چارچوب‌های قدیمی | net40: `dotnet add package NewLife.Core --version 10.10.2024.801-net40` (net40/net45/net461); net20: `--version 10.10.2024.701-net20` (فقط net20). بیلدهای منجمدشده 2024-08 که به‌روزرسانی‌های خط اصلی را دنبال نمی‌کنند. |

## چرا NewLife.Core

- **یک بسته برای زیرساخت‌های مشترک**: ثبت لاگ، پیکربندی، حافظه نهان، شبکه، سریال‌سازی، زمان‌بندی، محفظه شیء و DI — یک ارجاع کافی است.
- **پوشش گسترده، زمان اجرای مدرن**: 13 چارچوب هدف در یک بسته (net45 → net11.0، شامل انواع ویندوز)، آماده NativeAOT در مسیر هسته و پیام‌های زمان اجرا بومی‌سازی‌شده به <!--locale-count:start-->31<!--locale-count:end--> زبان — همان API برای سیستم‌های قدیمی و پروژه‌های جدید.
- **آزموده در مقیاس زیست‌بوم**: همین شالوده XCode (جدول‌های منفرد با 10 میلیارد ردیف)، Net (1.77M pps / 14.5 Gbps، TCP 1KB)، Redis و Stardust (ده‌ها میلیارد رکورد) را اجرا می‌کند.
- **وابستگی‌های محدود، مجوز آزاد**: فقط BCL و بسته‌های سازگاری مایکروسافت؛ MIT، بنابراین می‌توانید کد را تغییر دهید و علامت تجاری را جایگزین کنید (به [مجوز](#مجوز) مراجعه کنید).

## ویژگی‌های اصلی

<details>
<summary><b>افزونه‌های پایه</b> (10)</summary>

| ویژگی | مشخصه‌های کلیدی |
| --- | --- |
| [ابزار تبدیل نوع Utility](https://newlifex.com/core/utility) | تبدیل نوع کارآمد را با پشتیبانی از قالب‌های گوناگون و مدیریت استثنا ارائه می‌دهد. |
| [افزونه‌های رشته‌ای StringHelper](https://newlifex.com/core/string_helper) | عملیات گوناگون روی رشته مانند برش، رمزگذاری و قالب‌بندی را در بر می‌گیرد. |
| [افزونه‌های مسیر PathHelper](https://newlifex.com/core/path_helper) | قالب‌های مختلف مسیر را هوشمندانه مدیریت می‌کند تا سازگاری کد میان پلتفرم‌ها فراهم شود. |
| [افزونه‌های داده IOHelper](https://newlifex.com/core/io_helper) | عملیات IO را بهینه می‌کند و تبدیل کارآمد میان جریان‌های داده و آرایه‌های بایت را فراهم می‌سازد. |
| [افزونه‌های فرایند ProcessHelper](https://newlifex.com/core/process_helper) | عملیات فرایند را با روش‌های آسان برای دریافت و مدیریت اطلاعات فرایند ساده می‌کند. |
| [اطلاعات زمان اجرا Runtime](https://newlifex.com/core/runtime) | روش‌های ساده‌ای برای دریافت اطلاعات زمان اجرای برنامه فراهم می‌کند که برای اشکال‌زدایی و عیب‌یابی مناسب است. |
| [پایه آزادسازی منابع DisposeBase](https://newlifex.com/core/disposebase) | الگوی استاندارد آزادسازی منابع را ارائه می‌دهد که به‌طور مؤثر از نشت حافظه و منابع جلوگیری می‌کند. |
| [افزونه‌های بازتاب Reflect](https://newlifex.com/core/reflect) | ابزار بازتاب پرکارایی برای خواندن و نوشتن سریع اعضای شیء. |
| [افزونه‌های امنیت SecurityHelper](https://newlifex.com/core/security_helper) | الگوریتم‌های رمزگذاری و رمزگشایی مانند RSA/AES/DES/MD5 را یکجا جمع می‌کند و عملیات امنیتی را ساده می‌سازد. |
| [هش عرض/طول جغرافیایی GeoHash](https://newlifex.com/core/geo_hash) | عرض و طول جغرافیایی را به رشته کد می‌کند تا جستجوی مکان‌های نزدیک ممکن شود. |

</details>

<details>
<summary><b>ثبت لاگ و ردیابی</b> (2)</summary>

| ویژگی | مشخصه‌های کلیدی |
| --- | --- |
| [ثبت لاگ ILog](https://newlifex.com/core/log) | از روش‌های متعدد خروجی لاگ پشتیبانی می‌کند و نوشتن ناهمگام قدرتمندی ارائه می‌دهد. |
| [ردیابی ITracer](https://newlifex.com/core/tracer) | ردیابی کارایی APM قدرتمند با پشتیبانی از یکپارچگی با پلتفرم Stardust. |

</details>

<details>
<summary><b>زمان‌بندی</b> (3)</summary>

| ویژگی | مشخصه‌های کلیدی |
| --- | --- |
| [تایمر پیشرفته TimerX](https://newlifex.com/core/timerx) | تایمر با دقت بالا که زمان‌بندی Cron و اجرای دوره‌ای ناهمگام را پشتیبانی می‌کند. |
| [عبارت‌های Cron](https://newlifex.com/core/cron) | کارهای زمان‌بندی‌شده شبیه Cron لینوکس با تطبیق در سطح ثانیه ارائه می‌دهد. |
| [ارائه‌دهنده زمان TimeProvider](https://newlifex.com/core/timerx_timeprovider) | انتزاع یکپارچه زمان و محاسبه دقیق زمان سپری‌شده، مناسب برای سازگاری میان نسخه‌ها. |

</details>

<details>
<summary><b>سیستم پیکربندی</b> (4)</summary>

| ویژگی | مشخصه‌های کلیدی |
| --- | --- |
| [سیستم پیکربندی Config](https://newlifex.com/core/config) | چارچوب پیکربندی یکپارچه با پشتیبانی از قالب‌های متعدد، منابع متعدد و بارگذاری مجدد گرم. |
| [ارائه‌دهنده پیکربندی IConfigProvider](https://github.com/NewLifeX/X/blob/master/Doc/配置提供者IConfigProvider.md) | رابط یکپارچه پیکربندی با پشتیبانی از بازخوانی‌ها و مدل گره پیکربندی. |
| [پیکربندی هسته Setting](https://newlifex.com/core/setting) | پیکربندی مؤلفه‌های هسته را مدیریت می‌کند و رفتارهای پایه مانند ثبت لاگ و شبکه را کنترل می‌کند. |
| [پیکربندی سیستم SysConfig](https://newlifex.com/core/sysconfig) | پیکربندی سیستم برنامه را با پشتیبانی از پیکربندی محلی، توزیع‌شده و رمزگذاری‌شده مدیریت می‌کند. |

</details>

<details>
<summary><b>سریال‌سازی</b> (7)</summary>

| ویژگی | مشخصه‌های کلیدی |
| --- | --- |
| [سریال‌سازی Json](https://newlifex.com/core/json) | ابزار Json پرکارایی که سریال‌سازی را در سناریوهای پیچیده گوناگون پشتیبانی می‌کند. |
| [سریال‌سازی Xml](https://newlifex.com/core/xml) | سریال‌سازی و واکشی Xml را فراهم می‌کند و تبدیل میان اشیا و XML را پشتیبانی می‌کند. |
| [سریال‌سازی باینری](https://newlifex.com/core/binary) | سریال‌سازی باینری پرکارایی با پشتیبانی از گراف‌های پیچیده شیء و کنترل نسخه. |
| [سریال‌سازی باینری پیشرفته](https://newlifex.com/core/advanced_binary) | راهنمای پیشرفته رمزگذاری و رمزگشایی بدون تخصیص در سراسر پیام‌های پروتکل. |
| [تجزیه‌کننده Csv CsvFile](https://newlifex.com/core/csv_file) | خواندن و نوشتن سریع فایل‌های CSV با پشتیبانی از جداکننده‌های سفارشی و اتصال داده. |
| [پایگاه داده Csv CsvDb](https://newlifex.com/core/csv_db) | از فایل‌های CSV به‌عنوان پایگاه داده استفاده می‌کند و عملیات پایه ایجاد، خواندن، به‌روزرسانی و حذف را پشتیبانی می‌کند. |
| [خواننده سبک Excel ExcelReader](https://newlifex.com/core/excel_reader) | Excel را بدون وابستگی به Office و با پشتیبانی از حجم داده زیاد به‌سرعت می‌خواند. |

</details>

<details>
<summary><b>حافظه نهان</b> (7)</summary>

| ویژگی | مشخصه‌های کلیدی |
| --- | --- |
| [رابط یکپارچه حافظه نهان ICache](https://newlifex.com/core/icache) | عملیات استاندارد حافظه نهان را تعریف می‌کند و پیاده‌سازی‌های متعددی مانند حافظه و Redis ارائه می‌دهد. |
| [معماری حافظه نهان ICacheProvider](https://newlifex.com/core/icacheprovider) | نمونه‌های ICache را مدیریت و ارائه می‌کند و از چند حافظه نهان هم‌زمان پشتیبانی می‌کند. |
| [حافظه نهان درون‌حافظه‌ای MemoryCache](https://newlifex.com/core/memory_cache) | حافظه نهان مستقل و پرکارایی با پشتیبانی از سیاست‌های انقضا و ظرفیت. |
| [مخزن شیء ObjectPool](https://newlifex.com/core/object_pool) | اشیای پرهزینه را بازاستفاده می‌کند تا کارایی بهتر شود و فشار GC کاهش یابد. |
| [مخزن شیء Pool](https://github.com/NewLifeX/X/blob/master/Doc/对象池Pool.md) | مخزن شیء همه‌کاره و پرکارایی مبتنی بر CAS که فشار GC را کاهش می‌دهد. |
| [حافظه نهان توزیع‌شده NewLife.Redis](https://newlifex.com/core/redis) | پیاده‌سازی حافظه نهان توزیع‌شده مبتنی بر Redis با پشتیبانی از ساختارهای داده متعدد. |
| [مخزن برداری IVectorStore](https://github.com/NewLifeX/X/blob/master/NewLife.Core/Data/IVectorStore.cs) | رابط مدیریت مجموعه‌های برداری با پشتیبانی از جستجوی شباهت Top-K که زیرساخت بازیابی برداری برای برنامه‌های هوش مصنوعی فراهم می‌کند. |

</details>

<details>
<summary><b>بافرهای پرکارایی</b> (7)</summary>

| ویژگی | مشخصه‌های کلیدی |
| --- | --- |
| [بسته داده IPacket](https://newlifex.com/core/packet) | رابط اصلی بسته داده برای برش بدون کپی و بسته‌های زنجیره‌ای. |
| [بافرها](https://newlifex.com/core/buffers) | کتابخانه عملیات بافر پرکارایی که مؤلفه‌هایی مانند Span و نویسنده‌های مخزنی را یکجا جمع می‌کند. |
| [نویسنده مخزنی PooledByteBufferWriter](https://newlifex.com/core/pooled_byte_buffer_writer) | نویسنده بافر مخزنی مبتنی بر ArrayPool با پشتیبانی از گسترش پویا. |
| [خواننده Span SpanReader](https://newlifex.com/core/span_reader) | تجزیه‌کننده جریان دودویی پرکارایی و بدون تخصیص با پشتیبانی از little/big endian. |
| [نویسنده Span SpanWriter](https://newlifex.com/core/span_writer) | نویسنده داده دودویی پرکارایی و بدون تخصیص با پشتیبانی از little/big endian. |
| [کمک‌تابع‌های Span SpanHelper](https://newlifex.com/core/span_helper) | مجموعه‌ای از متدهای افزونه Span/ReadOnlySpan که عملیات حافظه را ساده می‌کند. |
| [خواننده دنباله SequenceReader](https://github.com/NewLifeX/X/blob/dev/Doc/序列读取器SequenceReader.md) | خواننده ترتیبی میان‌قطعه (برای چارچوب‌های قدیمی با شیم تکمیل شده و روی هر 13 TFM در دسترس است). |

</details>

<details>
<summary><b>چارچوب برنامه</b> (15)</summary>

| ویژگی | مشخصه‌های کلیدی |
| --- | --- |
| [محفظه شیء ObjectContainer](https://newlifex.com/core/object_container) | تزریق وابستگی سبک با پشتیبانی از چرخه‌های عمر و الگوهای تزریق متعدد. |
| [میزبان سبک برنامه Host](https://newlifex.com/core/host) | میزبانی برنامه را ساده می‌کند تا ساخت سرویس‌های پس‌زمینه دیرپا آسان شود. |
| [چارچوب افزونه IPlugin](https://newlifex.com/core/plugin) | سازوکار استاندارد مدیریت افزونه برای توسعه ماژولار برنامه فراهم می‌کند. |
| [مدل موازی Actor](https://newlifex.com/core/actor) | مدل برنامه‌نویسی هم‌روند ساده‌شده که از طریق پردازش صف پیام، توان عبوری را افزایش می‌دهد. |
| [صف تعویقی DeferredQueue](https://github.com/NewLifeX/X/blob/master/Doc/延迟队列DeferredQueue.md) | تغییرهای پربسامد را جمع می‌کند و آن‌ها را دسته‌ای ذخیره می‌کند و به این ترتیب تقویت نوشتن را کاهش می‌دهد. |
| [اتوبوس رویداد EventBus](https://github.com/NewLifeX/X/blob/master/Doc/事件总线EventBus.md) | ارسال رویداد درون‌فرایندی با پشتیبانی از مسیریابی موضوعی و پیام‌های سبک صف. |
| [نماینده ارجاع ضعیف WeakAction](https://newlifex.com/core/weak_action) | مشکل نشت حافظه اشتراک‌های رویداد را حل می‌کند و مدیریت امن رویداد را ممکن می‌سازد. |
| [موتور اسکریپت ScriptEngine](https://newlifex.com/core/script_engine) | کامپایل و اجرای پویای C# را پشتیبانی می‌کند و گسترش‌پذیری انعطاف‌پذیر اسکریپت را فراهم می‌سازد. |
| [فشرده‌سازی و بازکردن فشرده‌سازی](https://newlifex.com/core/compression) | الگوریتم‌های فشرده‌سازی متعدد را یکجا جمع می‌کند و رابط یکپارچه‌ای برای فشرده‌سازی داده فراهم می‌سازد. |
| [فشرده‌سازی بایگانی Tar و 7Zip](https://github.com/NewLifeX/X/blob/master/Doc/压缩归档Tar与7Zip.md) | کاربردهای پیشرفته فشرده‌سازی بایگانی برای Tar/Tar.Gz و 7Zip را پوشش می‌دهد. |
| [اطلاعات ماشین MachineInfo](https://newlifex.com/core/machine_info) | اطلاعات سخت‌افزاری را به‌صورت جامع دریافت می‌کند و از سیستم‌های Windows و Linux پشتیبانی می‌کند. |
| [کتابخانه پینیین PinYin](https://newlifex.com/core/pinyin) | کتابخانه کارآمد تبدیل نویسه‌های چینی به پینیین با پشتیبانی از املای کامل و مختصر و کارایی برتر. |
| [جدول داده DbTable](https://newlifex.com/core/dbtable) | جدول داده درون‌حافظه‌ای برای پردازش و تحلیل راحت داده. |
| [پارامتر صفحه‌بندی PageParameter](https://newlifex.com/core/page_parameter) | منطق صفحه‌بندی را کپسوله می‌کند و صفحه‌بندی را در سناریوهای گوناگون مانند Web و API پشتیبانی می‌کند. |
| [الگوریتم Snowflake Snowflake](https://newlifex.com/core/snow_flake) | الگوریتم تولید شناسه یکتای توزیع‌شده که یکتایی شناسه را در هم‌زمانی بالا تضمین می‌کند. |

</details>

<details>
<summary><b>امنیت و توکن</b> (3)</summary>

| ویژگی | مشخصه‌های کلیدی |
| --- | --- |
| [توکن امضای دیجیتال توزیع‌شده TokenProvider](https://newlifex.com/core/token_provider) | توکن‌های توزیع‌شده را تولید و اعتبارسنجی می‌کند و امنیت میان چند گره را تضمین می‌کند. |
| [توکن عمومی وب JwtBuilder](https://newlifex.com/core/jwt) | تولید، رمزگشایی و اعتبارسنجی توکن‌های JWT را فراهم می‌کند و احراز هویت وب را ساده می‌سازد. |
| [فیلتر HTTP توکن TokenHttpFilter](https://github.com/NewLifeX/X/blob/master/Doc/令牌HTTP过滤器TokenHttpFilter.md) | توکن‌ها را به‌طور خودکار به درخواست‌های HTTP تزریق می‌کند و 401/403 را برای تمدید خودکار رهگیری می‌کند. |

</details>

<details>
<summary><b>شبکه</b> (13)</summary>

| ویژگی | مشخصه‌های کلیدی |
| --- | --- |
| [سرور شبکه NetServer](https://newlifex.com/core/netserver) | سرور پرکارایی TCP/UDP/Unix domain socket که نشست‌ها و پردازش داده را کپسوله می‌کند. |
| [کلاینت شبکه NetClient](https://github.com/NewLifeX/X/blob/master/Doc/网络客户端NetClient.md) | کلاینت یکپارچه شبکه TCP/UDP/Unix که اتصال و ارسال/دریافت را ساده می‌کند. |
| [پیام IMessage](https://github.com/NewLifeX/X/blob/master/Doc/消息IMessage.md) | قرارداد پیام درخواست-پاسخ که معنای جهت و خواندن/نوشتن فریم را حمل می‌کند. |
| [پشته پروتکل پیام MessagePump](https://github.com/NewLifeX/X/blob/dev/Doc/消息协议栈.md) | پشته واحد شامل پمپ فریم و کدک بی‌حالت با پشتیبانی از بدنه‌های فریم جریانی بزرگ و فشار معکوس. |
| [خط لوله داده Pipe](https://github.com/NewLifeX/X/blob/dev/Doc/数据管道Pipe.md) | خط لوله داده بدون کپی، هم‌سو با شکل System.IO.Pipelines. |
| [پروتکل ساده تبادل پیام از راه دور SRMP](https://newlifex.com/core/srmp) | پروتکل RPC سبک با پشتیبانی از سریال‌سازی باینری و انتقال UDP. |
| [متعادل‌سازی بار و انتقال در صورت خرابی LoadBalancer](https://github.com/NewLifeX/X/blob/master/Doc/负载均衡与故障转移LoadBalancer.md) | سه راهبرد زمان‌بندی چندگره ارائه می‌دهد: Failover، نظرسنجی و مسابقه‌ای. |
| [کلاینت HTTP ApiHttpClient](https://newlifex.com/core/api_http) | بر پایه پوشش HttpClient، فراخوانی و مدیریت Web APIها را ساده می‌کند. |
| [سرور HTTP HttpServer (دستگاه‌های نهفته)](https://newlifex.com/core/httpserver) | سرور Http سبک با پشتیبانی از خط لوله میان‌واره، مسیریابی پارامتری و ارائه فایل ایستا. |
| [دانلود شبکه WebClientX](https://newlifex.com/core/webclient) | WebClient بهبودیافته با پشتیبانی از دانلود چندرشته‌ای و قابل ادامه. |
| [سرور WebSocket (ابزاری قدرتمند برای اعلان‌های پیوند پایین IoT)](https://newlifex.com/core/websocket) | سرور WebSocket پرکارایی مناسب برای فشار پیام IoT. |
| [ارتباط دوسویه WebSocket](https://github.com/NewLifeX/X/blob/master/Doc/WebSocket双向通信.md) | شیوه‌های دست‌دادن، پردازش فریم، ضربان قلب و بستن اتصال را معرفی می‌کند. |
| [کلاینت ذخیره‌سازی فایل EasyClient](https://github.com/NewLifeX/X/blob/master/NewLife.Core/IO/EasyClient.cs) | کلاینت ذخیره‌سازی فایل HTTP برای EasyIO یا OSS. |

</details>

> RPC (`ApiServer`/`ApiClient`) به [NewLife.Remoting](https://www.nuget.org/packages/NewLife.Remoting) منتقل شده است.

## نقشه زیست‌بوم

NewLife یک زیست‌بوم لایه‌ای از پروژه‌های متن‌باز با نسخه‌بندی مستقل است. نقشه زیر عیناً در همه مخزن‌های NewLife استفاده می‌شود؛ هر پروژه به مخزن خود و بسته اصلی NuGet خود پیوند دارد.

| پروژه | کارکرد | دانلودها |
| --- | --- | --- |
| **پایه** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | ثبت لاگ، پیکربندی، حافظه نهان، شبکه، سریال‌سازی، زمان‌بندی و ردیابی APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | میان‌افزار داده: جدول‌های منفرد در مقیاس ده‌ها میلیارد ردیف، شاردینگ خودکار، تفکیک خواندن/نوشتن، بیش از 10 پایگاه داده. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | کتابخانه شبکه پرکارایی: 1.77M pps / 14.5 Gbps روی یک ماشین (TCP 1KB، 2026-10)، 4M اتصال TCP دیرپا. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | چارچوب ارتباط پروتکلی و RPC برای برنامه‌های کلاینت/سرور و دستگاه‌های IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | برنامه‌های .NET را به‌عنوان دیمن سیستم‌عامل نصب می‌کند: سرویس‌های Windows و systemd لینوکس. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | قالب‌های پروژه `dotnet new` برای پروژه‌های کنسول، وب، API، سرویس، داده و IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **داده و پیام‌رسانی** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | کلاینت Redis با تأخیر میکروثانیه‌ای، میلیون‌ها عملیات در ثانیه و صف‌های پیام داخلی. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | کلاینت RocketMQ کاملاً مدیریت‌شده برای Apache RocketMQ و Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | کلاینت و سرور MQTT، شامل اتصال به Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | پایگاه داده هیبریدی به C#: نهفته یا شبکه‌ای، رابطه‌ای، سری زمانی، صف پیام و KV در یک بسته. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | درایور MySql و لایه کمکی ساخته‌شده روی پشته داده NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | درایور ADO.NET کاملاً مدیریت‌شده TDengine با انتقال‌های REST، WebSocket و RPC بومی، بدون وابستگی بومی. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | درایور ADO.NET کاملاً C# برای Presto/Trino بدون هیچ وابستگی شخص ثالث و با یکپارچگی ORM XCode. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **وب و توزیع‌شده** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | چارچوب سریع پلتفرم مدیریت: مجوزها، SSO، سرور OAuth و اسکلت‌بندی CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | نمونه فرانت‌اند جداشده برای Cube: بک‌اند WebAPI با Swagger به‌همراه کلاینت‌های React، Vue و Blazor. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | پلتفرم سرویس توزیع‌شده: مدیریت گره، APM، مرکز پیکربندی، رجیستری و مرکز انتشار. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | پلتفرم زمان‌بندی کارهای توزیع‌شده و داده بلادرنگ با شاردینگ، تلاش مجدد و پرکردن عقب‌افتاده. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **هوش مصنوعی و بینایی** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | کلاینت یکپارچه برای 46 ارائه‌دهنده LLM به‌همراه ChatAI، یک برنامه گفتگوی وب آماده اجرا. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | شالوده تصویرپردازی کاملاً مدیریت‌شده: مدل پیکسل، قراردادهای کدک، رسم و فراداده بدون هیچ وابستگی بومی. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | الگوریتم‌های بینایی: OCR، بارکد، تشخیص شیء و تشخیص چهره بر پایه NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | یادگیری ماشین جدولی برای .NET: جدول‌های پایگاه داده و برگه‌های Excel را به مدل‌های پیش‌بینی و طبقه‌بندی قابل استقرار تبدیل می‌کند. | — |
| **صنعتی و IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | کتابخانه استاندارد IoT که قراردادهای پروتکل و انتزاع‌های دستگاه را تعریف می‌کند. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | پیاده‌سازی Modbus TCP/RTU/ASCII بر پایه NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | پروتکل PLC زیمنس بر پایه NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | پروتکل PLC Omron بر پایه NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | پروتکل PLC Mitsubishi Melsec بر پایه NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | درایور ارتباط PLC Schneider ساخته‌شده روی Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | کلاینت OPC برای دسترسی به داده صنعتی. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | پشته پروتکل اتوماسیون ساختمان BACnet. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | پروتکل گسترده‌باند کم‌مصرف LoRaWAN برای اتصال IoT در فواصل دور. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | پلتفرم IoT متن‌باز سبک با مدیریت گیت‌وی و دستگاه. | — |
| **تله‌ماتیک خودرو** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | پروتکل موقعیت‌یابی خودرو JT/T 808: بیش از 70 بدنه پیام، 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | پروتکل پلتفرم به پلتفرم JT/T 809 برای سازمان‌های حمل‌ونقل. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | ویدیوی درون‌خودرو JT/T 1078: تجزیه RTP، بازبسته‌بندی FLV/fMP4 و پخش زنده. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **مؤلفه‌های دامنه** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | یک بسته برای Excel، Word، PPT، PDF و بیش از 15 قالب سند. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | صدای چندپلتفرمی: کدک‌ها، ورودی/خروجی دستگاه، DSP، ظرف‌ها و پخش جریانی. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | کدک‌های ویدیو، قالب‌های ظرف، پردازش فریم و پخش جریانی. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | رابط یکپارچه روی Baidu، AMap، Tencent و Tianditu با ژئوکدینگ و تبدیل مختصات. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | مکانیابی جغرافیایی IPv4 با پایگاه داده نگاشت‌شده در حافظه به‌صورت آفلاین و API آنلاین به‌عنوان جایگزین. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | کتابخانه تشخیص تعطیلات چین و روزهای کاری جابه‌جاشده با داده سالانه داخلی و پشتیبانی از جشن‌های قمری، کاملاً آفلاین. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **ابزارها و محصولات** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | جعبه ابزار توسعه‌دهنده: شبکه، پورت سریال، رمزنگاری، عبارت باقاعده، Modbus و MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | افزونه‌های آزمون واحد: کلاس‌های پایه آزمون، آزمون‌های داده‌گرا و کمک‌تابع‌های تزریق وابستگی. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | سیستم مدیریت کد منبع Git خودمیزبان. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | هنگام اجرا از یک میزبان قدیمی، زمان اجرای .NET متناسب را به‌طور خودکار نصب می‌کند. | — |

> نشان‌ها بسته اصلی هر پروژه را نشان می‌دهند؛ بسته‌های پوسته، افزونه و ماهواره‌ای در صفحه‌های NuGet هر پروژه فهرست شده‌اند. بیش از 30 بسته که در اینجا فهرست نشده‌اند (FTP، افزونه‌های Office، درایورهای پروتکل و بیشتر) در [سازمان NewLifeX](https://github.com/NewLifeX) و در [newlifex.com](https://newlifex.com) در دسترس هستند.

## مستندات

### راهنماها

- [فهرست کتابخانه هسته](https://github.com/NewLifeX/X/blob/master/Doc/核心库目录.md): فهرست مقاله‌های مؤلفه‌های اصلی، گروه‌بندی‌شده بر اساس ماژول
- [تحلیل سازگاری AOT](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md): دامنه NativeAOT، نتیجه‌های اندازه‌گیری‌شده (آزمون دود <!--aot-smoke:start-->31/31<!--aot-smoke:end-->)، ماتریس RID و مرزهای شناخته‌شده
- [بومی‌سازی](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md): زبان‌های پشتیبانی‌شده و کاربرد پایه
- [معماری موبایل](https://github.com/NewLifeX/X/blob/dev/Doc/移动端技术架构.md): پشته موبایل .NET، انتخاب چارچوب رابط کاربری، بسته‌بندی APK و نکته‌های AOT
- [نمونه‌ها](https://github.com/NewLifeX/X/tree/master/Samples): نمونه‌های کنسول، سرویس، Http، IoT و موبایل

### یادداشت‌های انتشار

- [ChangeLog.md](https://github.com/NewLifeX/X/blob/master/ChangeLog.md): تاریخچه نسخه‌ها

## مشارکت

### ساخت و آزمون

این راه‌حل در Visual Studio (آخرین نسخه) باز می‌شود و با .NET CLI هم ساخته می‌شود؛ فایل‌های پروژه عمداً ساده نگه داشته شده‌اند تا یک کلون تازه بدون هیچ تنظیم اضافه‌ای ساخته شود.

```bash
dotnet build NewLife.Core/NewLife.Core.csproj -c Release
dotnet test XUnitTest.Core -c Release
```

- اجرای موازی کامل: `Tools/Scripts/run-tests.ps1` (موازی چندمیزبانه، محافظ زمان‌بندی و خلاصه trx)
- آزمون دود NativeAOT: `AotSmoke/`، CI در `.github/workflows/aot.yml`
- محک‌های عملکرد: `Benchmark/` (BenchmarkDotNet)

### ساختار مخزن

| پوشه | توضیح |
| --- | --- |
| `NewLife.Core/` | کدهای منبع کتابخانه هسته (ثبت لاگ، شبکه، حافظه نهان، سریال‌سازی، …) |
| `NewLife.Core.SourceGenerator/` | مولد کد منبع که به‌صورت `analyzers/` درون بسته عرضه می‌شود |
| `Doc/` | مستندات قابلیت‌ها و فهرست مقاله‌ها |
| `Samples/` | نمونه‌های کنسول / سرویس / Http / IoT / موبایل |
| `Benchmark/` | محک‌های عملکرد BenchmarkDotNet |
| `XUnitTest.Core/` | آزمون‌های واحد اصلی (net8.0 / net9.0 / net10.0 / net11.0 and their `-windows` variants) | |
| `XUnitTest.Compat/`، `XUnitTest.Net6/` | آزمون‌های سازگاری میان نسخه‌ها |
| `AotSmoke/` | پروژه دود NativeAOT |

### انتشار

یک برچسب با پیشوند `v` (برای نمونه `v12.1.2026.1201`) را push کنید تا `.github/workflows/publish.yml` فعال شود. این گردش‌کار بسته را می‌سازد، آن را در NuGet.org و GitHub Packages منتشر می‌کند و یک GitHub Release ایجاد می‌کند که یادداشت‌هایش از بخش متناظر در `ChangeLog.md` گرفته می‌شود (دارایی‌ها شامل nupkg و snupkg هستند). اجرای دستی فقط بسته‌ها را منتشر می‌کند و Release نمی‌سازد.

### مستندات توسعه

پوشه `Doc/` مجموعه‌ای از مستندات قابلیت‌ها را نگه می‌دارد که آینه کد است: نیازمندی‌ها → پیگیری ویژگی‌ها → معماری. این مستندات به زبان چینی نوشته شده‌اند.

- [نیازمندی‌ها](https://github.com/NewLifeX/X/blob/master/Doc/需求文档.md): چشم‌انداز، هدف‌های اصلی و نیازمندی‌های کارکردی
- [فهرست ویژگی‌ها](https://github.com/NewLifeX/X/blob/master/Doc/功能清单.md): وضعیت پیاده‌سازی، آزمون و توضیحات هر ویژگی
- [طراحی معماری](https://github.com/NewLifeX/X/blob/master/Doc/架构设计.md): لایه‌بندی، مؤلفه‌ها و تصمیم‌های کلیدی طراحی

### بازخورد

- پیش از ارسال، مطمئن شوید `dotnet build` و آزمون‌های واحد مرتبط موفق می‌شوند؛ قراردادهای مخزن برای سبک کد و پیام‌های commit را رعایت کنید.
- خطاها و پیشنهادها را از طریق [Issue](https://github.com/NewLifeX/X/issues) گزارش دهید؛ Star و PR پذیرفته می‌شوند.

## تیم

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

تیم NewLife در سال 2002 بنیان‌گذاری شد و بیش از دو دهه را در زیست‌بوم .NET و IoT گذرانده است؛ نزدیک به 100 پروژه متن‌باز (که 44 از آن‌ها هسته این نقشه هستند) را نگهداری می‌کند و راه‌حل‌های یکپارچه نرم‌افزاری و سخت‌افزاری برای صنایع برق، لجستیک، بهداشت و درمان، کنترل صنعتی و اینترنت ارائه می‌دهد. شعار ما این است: «دانش ارشدیت نمی‌شناسد — تسلط، احترام می‌آورد».

مؤلفه‌های متن‌باز <!--nuget-total:start-->6.48M<!--nuget-total:end--> بار از NuGet دانلود شده‌اند (در کل زیست‌بوم، تا 2026-10).

وب‌سایت: https://newlifex.com · سازمان متن‌باز: https://github.com/NewLifeX

<details>
<summary>حساب رسمی WeChat: 智能大石头 (برای دنبال‌کردن اسکن کنید)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## مجوز

این پروژه تحت مجوز [MIT](https://github.com/NewLifeX/X/blob/master/LICENSE) منتشر شده است؛ گواهی strong-name به نام `newlife.snk` منتشر شده تا بتوانید خودتان اسمبلی‌ها را بسازید و جایگزین کنید، و کدهای منبع را می‌توان بدون ذکر منبع تغییر داد و بازتوزیع کرد.

> اگر این پروژه برای شما مفید است، خوشحال می‌شویم آن را Star کنید، با تیمتان به اشتراک بگذارید یا پیشنهادهای بهبود را از طریق Issue/PR ارسال کنید.
