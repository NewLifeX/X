# NewLife.Core - ไลบรารีหลัก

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

**NewLife.Core** คือรากฐานของระบบนิเวศ NewLife: แพ็กเกจเดียวที่รวมการบันทึก (logging), การกำหนดค่า, แคช, เครือข่าย, การทำให้เป็นอนุกรม (serialization), การจัดตารางเวลา, คอนเทนเนอร์ออบเจ็กต์ และ APM tracing รองรับ NativeAOT พร้อมข้อความขณะรันใน <!--locale-count:start-->31<!--locale-count:end--> ภาษา รองรับ 13 เฟรมเวิร์กตั้งแต่ net45 ถึง net11.0 และขับเคลื่อน XCode, Cube, Redis, Stardust รวมถึงโปรเจ็กต์พี่น้องอีกกว่า 30 โปรเจ็กต์

บทแนะนำไลบรารีหลัก: [https://newlifex.com/core](https://newlifex.com/core)  

> ⚠️ คำแปลนี้อาจล้าสมัย ฉบับที่ถือเป็นทางการคือ [README ภาษาอังกฤษ](README.md)

**สารบัญ**: [เริ่มต้นอย่างรวดเร็ว](#เริ่มต้นอย่างรวดเร็ว) · [ทำไมต้อง NewLife.Core](#ทำไมต้อง-newlifecore) · [คุณสมบัติหลัก](#คุณสมบัติหลัก) · [แผนผังระบบนิเวศ](#แผนผังระบบนิเวศ) · [เอกสาร](#เอกสาร) · [การมีส่วนร่วม](#การมีส่วนร่วม) · [ทีมงาน](#ทีมงาน) · [สัญญาอนุญาต](#สัญญาอนุญาต)

## เริ่มต้นอย่างรวดเร็ว

### การติดตั้ง

```bash
dotnet add package NewLife.Core
```

### ตัวอย่างขั้นต่ำ

```csharp
using NewLife.Caching;
using NewLife.Log;

XTrace.UseConsole();                    // console log (also writes to file)
XTrace.WriteLine("Hello NewLife");

var cache = new MemoryCache();          // in-memory cache
cache.Set("key", "value", 60);          // expires in 60 seconds
var value = cache.Get<String>("key");   // read back
```

### โครงร่างโปรเจ็กต์จากเทมเพลต

เรียกใช้คำสั่งต่อไปนี้ในบรรทัดคำสั่งเพื่อลองใช้คอมโพเนนต์ของ NewLife อย่างรวดเร็ว:

```
dotnet new install NewLife.Templates
dotnet new nconsole --name test
cd test
dotnet run
```

### การรองรับแพลตฟอร์ม

| รายการ | ความครอบคลุม |
| --- | --- |
| เฟรมเวิร์กเป้าหมาย | 13 รายการในแพ็กเกจเดียว: net45, net461, net462, netstandard2.0, netstandard2.1, net6.0, net6.0-windows, net8.0, net8.0-windows, net10.0, net10.0-windows, net11.0, net11.0-windows |
| ระบบปฏิบัติการและสถาปัตยกรรม | Windows, Linux, macOS, Android, iOS; x64, x86, arm64, arm, loongarch64, riscv64, s390x |
| NativeAOT | วัดแล้ว <!--aot-scenarios:start-->31<!--aot-scenarios:end--> สถานการณ์หลัก; เมทริกซ์ smoke หลาย RID บน CI (win-x64, linux-x64, linux-arm64 และ linux-loongarch64 เป็นเกตที่บล็อกการผ่าน). ปลั๊กอินและสคริปต์ไม่รองรับ AOT ตามการออกแบบ — ดู [การวิเคราะห์ความเข้ากันได้กับ AOT](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md) |
| การแปลภาษาขณะรัน | <!--locale-count:start-->31<!--locale-count:end--> ภาษาที่มีในตัว; ข้อความบันทึกและข้อยกเว้นถูกแปลขณะรันโดยไม่ต้องแก้จุดเรียกใช้ (ดู [การแปลภาษา](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md)) |
| เฟรมเวิร์กเก่า | net40: `dotnet add package NewLife.Core --version 10.10.2024.801-net40` (net40/net45/net461); net20: `--version 10.10.2024.701-net20` (net20 เท่านั้น). บิลด์แช่แข็งจากเดือน 2024-08 ที่ไม่ตามการอัปเดตของสายหลัก |

## ทำไมต้อง NewLife.Core

- **แพ็กเกจเดียวสำหรับโครงสร้างพื้นฐานทั่วไป**: การบันทึก, การกำหนดค่า, แคช, เครือข่าย, การทำให้เป็นอนุกรม, การจัดตารางเวลา, คอนเทนเนอร์ออบเจ็กต์ และ DI — อ้างอิงเพียงครั้งเดียวก็เพียงพอ
- **ครอบคลุมกว้าง รันไทม์ทันสมัย**: 13 เฟรมเวิร์กเป้าหมายในแพ็กเกจเดียว (net45 → net11.0 รวมตัวแปรสำหรับ Windows), พร้อม NativeAOT บนเส้นทางหลัก และข้อความขณะรันที่แปลเป็น <!--locale-count:start-->31<!--locale-count:end--> ภาษา — API เดียวกันสำหรับระบบเดิมและโปรเจ็กต์ใหม่
- **พิสูจน์แล้วในระดับระบบนิเวศ**: รากฐานเดียวกันขับเคลื่อน XCode (ตารางเดี่ยวระดับหมื่นล้านแถว), Net (1.77M pps / 14.5 Gbps, TCP 1KB), Redis และ Stardust (หลายหมื่นล้านเรกคอร์ด)
- **ดีเพนเดนซีจำกัด สัญญาอนุญาตเปิดกว้าง**: ใช้เฉพาะ BCL และแพ็กเกจความเข้ากันได้ของ Microsoft; MIT จึงแก้ไขและเปลี่ยนแบรนด์ได้ (ดู [สัญญาอนุญาต](#สัญญาอนุญาต))

## คุณสมบัติหลัก

<details>
<summary><b>ส่วนขยายพื้นฐาน</b> (10)</summary>

| ฟีเจอร์ | คุณลักษณะสำคัญ |
| --- | --- |
| [ยูทิลิตี้แปลงชนิดข้อมูล Utility](https://newlifex.com/core/utility) | ให้การแปลงชนิดข้อมูลอย่างมีประสิทธิภาพ รองรับหลายรูปแบบและการจัดการข้อยกเว้น |
| [ส่วนขยายสตริง StringHelper](https://newlifex.com/core/string_helper) | รวมการดำเนินการกับสตริงหลายรูปแบบ เช่น การตัดทอน การเข้ารหัส และการจัดรูปแบบ |
| [ส่วนขยายพาธ PathHelper](https://newlifex.com/core/path_helper) | จัดการรูปแบบพาธหลายแบบอย่างชาญฉลาด เพื่อให้โค้ดทำงานข้ามแพลตฟอร์มได้ |
| [ส่วนขยายข้อมูล IOHelper](https://newlifex.com/core/io_helper) | ปรับแต่งการดำเนินการ IO ให้มีการแปลงระหว่างสตรีมข้อมูลและไบต์อาร์เรย์อย่างมีประสิทธิภาพ |
| [ส่วนขยายโปรเซส ProcessHelper](https://newlifex.com/core/process_helper) | ลดความซับซ้อนของการดำเนินการกับโปรเซส ด้วยเมธอดที่สะดวกสำหรับการรับและจัดการข้อมูลโปรเซส |
| [ข้อมูลรันไทม์ Runtime](https://newlifex.com/core/runtime) | มีเมธอดง่าย ๆ สำหรับรับข้อมูลรันไทม์ของแอปพลิเคชัน สะดวกต่อการดีบักและวินิจฉัย |
| [รูปแบบการคืนทรัพยากร DisposeBase](https://newlifex.com/core/disposebase) | มีรูปแบบการคืนทรัพยากรมาตรฐานที่ป้องกันการรั่วไหลของหน่วยความจำและทรัพยากรได้อย่างมีประสิทธิภาพ |
| [ส่วนขยายรีเฟลกชัน Reflect](https://newlifex.com/core/reflect) | เครื่องมือรีเฟลกชันประสิทธิภาพสูงสำหรับอ่านและเขียนสมาชิกออบเจ็กต์อย่างรวดเร็ว |
| [ส่วนขยายความปลอดภัย SecurityHelper](https://newlifex.com/core/security_helper) | รวมอัลกอริทึมเข้ารหัสและถอดรหัส เช่น RSA/AES/DES/MD5 เพื่อลดความซับซ้อนของการดำเนินการด้านความปลอดภัย |
| [แฮชละติจูด/ลองจิจูด GeoHash](https://newlifex.com/core/geo_hash) | เข้ารหัสละติจูดและลองจิจูดเป็นสตริงสำหรับค้นหาสถานที่ใกล้เคียง |

</details>

<details>
<summary><b>การบันทึกและการติดตาม</b> (2)</summary>

| ฟีเจอร์ | คุณลักษณะสำคัญ |
| --- | --- |
| [การบันทึก ILog](https://newlifex.com/core/log) | รองรับหลายวิธีในการส่งออกบันทึก และมีการเขียนแบบอะซิงโครนัสที่ทรงพลัง |
| [การติดตาม ITracer](https://newlifex.com/core/tracer) | APM performance tracing อันทรงพลัง พร้อมรองรับการเชื่อมต่อกับแพลตฟอร์ม Stardust |

</details>

<details>
<summary><b>การจัดตารางเวลา</b> (3)</summary>

| ฟีเจอร์ | คุณลักษณะสำคัญ |
| --- | --- |
| [ตัวจับเวลาขั้นสูง TimerX](https://newlifex.com/core/timerx) | ตัวจับเวลาความแม่นยำสูง รองรับการจัดตารางแบบ Cron และการทำงานเป็นระยะแบบอะซิงโครนัส |
| [นิพจน์ Cron](https://newlifex.com/core/cron) | มีงานตั้งเวลาคล้าย Linux Cron พร้อมการจับคู่ระดับวินาที |
| [ผู้ให้บริการเวลา TimeProvider](https://newlifex.com/core/timerx_timeprovider) | นามธรรมของเวลาแบบรวมศูนย์และการคำนวณเวลาที่ผ่านไปด้วยความแม่นยำสูง สะดวกต่อความเข้ากันได้ข้ามเวอร์ชัน |

</details>

<details>
<summary><b>ระบบการกำหนดค่า</b> (4)</summary>

| ฟีเจอร์ | คุณลักษณะสำคัญ |
| --- | --- |
| [ระบบการกำหนดค่า Config](https://newlifex.com/core/config) | กรอบการกำหนดค่าแบบรวมศูนย์ รองรับหลายรูปแบบ หลายแหล่งที่มา และโหลดซ้ำทันที (hot reload) |
| [ผู้ให้บริการกำหนดค่า IConfigProvider](https://github.com/NewLifeX/X/blob/master/Doc/配置提供者IConfigProvider.md) | อินเทอร์เฟซการกำหนดค่าแบบรวมศูนย์ รองรับ callback และโมเดลโหนดการกำหนดค่า |
| [การกำหนดค่าหลัก Setting](https://newlifex.com/core/setting) | จัดการการกำหนดค่าของคอมโพเนนต์หลัก ควบคุมพฤติกรรมพื้นฐาน เช่น การบันทึกและการเชื่อมต่อเครือข่าย |
| [การกำหนดค่าระบบ SysConfig](https://newlifex.com/core/sysconfig) | จัดการการกำหนดค่าระบบของแอปพลิเคชัน รองรับการกำหนดค่าแบบโลคัล แบบกระจาย และแบบเข้ารหัส |

</details>

<details>
<summary><b>การทำให้เป็นอนุกรม</b> (7)</summary>

| ฟีเจอร์ | คุณลักษณะสำคัญ |
| --- | --- |
| [การทำให้เป็นอนุกรม JSON](https://newlifex.com/core/json) | เครื่องมือ JSON ประสิทธิภาพสูง รองรับการทำให้เป็นอนุกรมในหลายสถานการณ์ที่ซับซ้อน |
| [การทำให้เป็นอนุกรม XML](https://newlifex.com/core/xml) | มีการทำให้เป็นอนุกรมและกลับคืน XML รองรับการแปลงระหว่างออบเจ็กต์และ XML |
| [การทำให้เป็นอนุกรมแบบไบนารี](https://newlifex.com/core/binary) | การทำให้เป็นอนุกรมแบบไบนารีประสิทธิภาพสูง รองรับกราฟออบเจ็กต์ที่ซับซ้อนและการควบคุมเวอร์ชัน |
| [การทำให้เป็นอนุกรมแบบไบนารีขั้นสูง](https://newlifex.com/core/advanced_binary) | คู่มือขั้นสูงสำหรับการเข้ารหัสและถอดรหัสแบบไม่จัดสรรหน่วยความจำตลอดทั้งข้อความโปรโตคอล |
| [ตัวแยกวิเคราะห์ CSV CsvFile](https://newlifex.com/core/csv_file) | อ่านและเขียนไฟล์ CSV อย่างรวดเร็ว รองรับตัวคั่นที่กำหนดเองและการผูกข้อมูล |
| [ฐานข้อมูล CSV CsvDb](https://newlifex.com/core/csv_db) | ใช้ไฟล์ CSV เป็นฐานข้อมูล รองรับการสร้าง อ่าน อัปเดต และลบข้อมูลพื้นฐาน |
| [ตัวอ่าน Excel แบบเบา ExcelReader](https://newlifex.com/core/excel_reader) | อ่าน Excel ได้อย่างรวดเร็วโดยไม่ต้องพึ่ง Office รองรับข้อมูลปริมาณมาก |

</details>

<details>
<summary><b>แคช</b> (7)</summary>

| ฟีเจอร์ | คุณลักษณะสำคัญ |
| --- | --- |
| [อินเทอร์เฟซแคชแบบรวมศูนย์ ICache](https://newlifex.com/core/icache) | กำหนดการดำเนินการแคชมาตรฐาน พร้อมการใช้งานหลายแบบ เช่น หน่วยความจำและ Redis |
| [สถาปัตยกรรมแคช ICacheProvider](https://newlifex.com/core/icacheprovider) | จัดการและให้อินสแตนซ์ ICache รองรับแคชหลายตัวที่อยู่ร่วมกัน |
| [แคชหน่วยความจำ MemoryCache](https://newlifex.com/core/memory_cache) | แคชหน่วยความจำแบบสแตนด์อโลนประสิทธิภาพสูง รองรับนโยบายการหมดอายุและความจุ |
| [พูลออบเจ็กต์ ObjectPool](https://newlifex.com/core/object_pool) | นำออบเจ็กต์ที่มีต้นทุนสูงกลับมาใช้ซ้ำ เพื่อเพิ่มประสิทธิภาพและลดแรงกดดันต่อ GC |
| [พูลออบเจ็กต์ Pool](https://github.com/NewLifeX/X/blob/master/Doc/对象池Pool.md) | พูลออบเจ็กต์อเนกประสงค์ประสิทธิภาพสูงบนพื้นฐาน CAS ที่ลดแรงกดดันต่อ GC |
| [แคชแบบกระจาย NewLife.Redis](https://newlifex.com/core/redis) | การใช้งานแคชแบบกระจายบน Redis รองรับโครงสร้างข้อมูลหลายแบบ |
| [ที่จัดเก็บเวกเตอร์ IVectorStore](https://github.com/NewLifeX/X/blob/master/NewLife.Core/Data/IVectorStore.cs) | อินเทอร์เฟซจัดการคอลเลกชันเวกเตอร์ รองรับการค้นหาความคล้ายคลึง Top-K เพื่อเป็นโครงสร้างพื้นฐานการเรียกคืนเวกเตอร์สำหรับแอปพลิเคชัน AI |

</details>

<details>
<summary><b>บัฟเฟอร์ประสิทธิภาพสูง</b> (7)</summary>

| ฟีเจอร์ | คุณลักษณะสำคัญ |
| --- | --- |
| [แพ็กเก็ตข้อมูล IPacket](https://newlifex.com/core/packet) | อินเทอร์เฟซแพ็กเก็ตข้อมูลหลักสำหรับการแบ่งส่วนแบบ zero-copy และแพ็กเก็ตแบบเชื่อมโยง |
| [บัฟเฟอร์ Buffers](https://newlifex.com/core/buffers) | ไลบรารีดำเนินการบัฟเฟอร์ประสิทธิภาพสูง ที่รวบรวมคอมโพเนนต์อย่าง Span และตัวเขียนแบบพูล |
| [ตัวเขียนแบบพูล PooledByteBufferWriter](https://newlifex.com/core/pooled_byte_buffer_writer) | ตัวเขียนบัฟเฟอร์แบบพูลบนพื้นฐาน ArrayPool รองรับการขยายขนาดแบบไดนามิก |
| [ตัวอ่าน Span SpanReader](https://newlifex.com/core/span_reader) | ตัวแยกวิเคราะห์สตรีมไบนารีประสิทธิภาพสูงแบบไม่จัดสรรหน่วยความจำ รองรับ little/big endian |
| [ตัวเขียน Span SpanWriter](https://newlifex.com/core/span_writer) | ตัวเขียนข้อมูลไบนารีประสิทธิภาพสูงแบบไม่จัดสรรหน่วยความจำ รองรับ little/big endian |
| [ตัวช่วย Span SpanHelper](https://newlifex.com/core/span_helper) | ชุดเมธอดส่วนขยาย Span/ReadOnlySpan ที่ลดความซับซ้อนของการดำเนินการกับหน่วยความจำ |
| [ตัวอ่านลำดับ SequenceReader](https://github.com/NewLifeX/X/blob/dev/Doc/序列读取器SequenceReader.md) | ตัวอ่านลำดับข้ามเซกเมนต์ (เติม shim สำหรับเฟรมเวิร์กเก่า ใช้ได้กับทั้ง 13 TFM) |

</details>

<details>
<summary><b>กรอบแอปพลิเคชัน</b> (15)</summary>

| ฟีเจอร์ | คุณลักษณะสำคัญ |
| --- | --- |
| [คอนเทนเนอร์ออบเจ็กต์ ObjectContainer](https://newlifex.com/core/object_container) | การฉีดพึ่งพาแบบเบา รองรับหลายอายุการใช้งานและหลายรูปแบบการฉีด |
| [โฮสต์แอปพลิเคชันแบบเบา Host](https://newlifex.com/core/host) | ลดความซับซ้อนของการโฮสต์แอปพลิเคชัน เพื่อสร้างบริการเบื้องหลังที่ทำงานยาวนานได้ง่าย |
| [กรอบปลั๊กอิน IPlugin](https://newlifex.com/core/plugin) | มีกลไกจัดการปลั๊กอินที่เป็นมาตรฐานสำหรับการพัฒนาแอปพลิเคชันแบบโมดูลาร์ |
| [โมเดลการทำงานพร้อมกัน Actor](https://newlifex.com/core/actor) | โมเดลการเขียนโปรแกรมแบบคอนเคอร์เรนต์อย่างง่าย ที่เพิ่มปริมาณงานผ่านการประมวลผลคิวข้อความ |
| [คิวแบบเลื่อน DeferredQueue](https://github.com/NewLifeX/X/blob/master/Doc/延迟队列DeferredQueue.md) | รวบรวมการเปลี่ยนแปลงความถี่สูงและบันทึกเป็นชุด ลดการขยายการเขียน (write amplification) |
| [อีเวนต์บัส EventBus](https://github.com/NewLifeX/X/blob/master/Doc/事件总线EventBus.md) | การส่งอีเวนต์ภายในโปรเซส รองรับการกำหนดเส้นทางตามหัวข้อและข้อความแบบคิว |
| [ดีลีเกตแบบอ้างอิงอ่อน WeakAction](https://newlifex.com/core/weak_action) | แก้ปัญหาหน่วยความจำรั่วของการสมัครรับอีเวนต์ และทำให้จัดการอีเวนต์ได้อย่างปลอดภัย |
| [เอนจินสคริปต์ ScriptEngine](https://newlifex.com/core/script_engine) | รองรับการคอมไพล์และเรียกใช้ C# แบบไดนามิก ให้ความยืดหยุ่นในการขยายผ่านสคริปต์ |
| [การบีบอัดและการคลายบีบอัด](https://newlifex.com/core/compression) | รวมอัลกอริทึมบีบอัดหลายแบบ และมีอินเทอร์เฟซแบบรวมศูนย์สำหรับการบีบอัดข้อมูล |
| [การบีบอัดไฟล์เก็บถาวร Tar และ 7Zip](https://github.com/NewLifeX/X/blob/master/Doc/压缩归档Tar与7Zip.md) | ครอบคลุมการใช้งานขั้นสูงของการบีบอัดไฟล์เก็บถาวรสำหรับ Tar/Tar.Gz และ 7Zip |
| [ข้อมูลเครื่อง MachineInfo](https://newlifex.com/core/machine_info) | รับข้อมูลฮาร์ดแวร์อย่างครบถ้วน รองรับระบบ Windows และ Linux |
| [ไลบรารีพินอิน PinYin](https://newlifex.com/core/pinyin) | ไลบรารีแปลงอักษรจีนเป็นพินอินประสิทธิภาพสูง รองรับการเขียนแบบเต็มและแบบย่อ ด้วยประสิทธิภาพที่เหนือกว่า |
| [ตารางข้อมูล DbTable](https://newlifex.com/core/dbtable) | ตารางข้อมูลในหน่วยความจำสำหรับประมวลผลและวิเคราะห์ข้อมูลอย่างสะดวก |
| [พารามิเตอร์การแบ่งหน้า PageParameter](https://newlifex.com/core/page_parameter) | ห่อหุ้มตรรกะการแบ่งหน้า รองรับการแบ่งหน้าในหลายสถานการณ์ เช่น Web และ API |
| [อัลกอริทึม Snowflake Snowflake](https://newlifex.com/core/snow_flake) | อัลกอริทึมสร้าง ID เฉพาะแบบกระจาย ที่รับประกันความไม่ซ้ำของ ID ภายใต้การทำงานพร้อมกันสูง |

</details>

<details>
<summary><b>ความปลอดภัยและโทเค็น</b> (3)</summary>

| ฟีเจอร์ | คุณลักษณะสำคัญ |
| --- | --- |
| [โทเค็นลายเซ็นดิจิทัลแบบกระจาย TokenProvider](https://newlifex.com/core/token_provider) | สร้างและตรวจสอบโทเค็นแบบกระจาย เพื่อความปลอดภัยระหว่างหลายโหนด |
| [โทเค็น Web ทั่วไป JwtBuilder](https://newlifex.com/core/jwt) | มีฟังก์ชันสร้าง ถอดรหัส และตรวจสอบโทเค็น JWT ลดความซับซ้อนของการยืนยันตัวตนบน Web |
| [ตัวกรอง HTTP สำหรับโทเค็น TokenHttpFilter](https://github.com/NewLifeX/X/blob/master/Doc/令牌HTTP过滤器TokenHttpFilter.md) | แทรกโทเค็นลงในคำขอ HTTP โดยอัตโนมัติ ดักจับ 401/403 เพื่อต่ออายุอัตโนมัติ |

</details>

<details>
<summary><b>เครือข่าย</b> (13)</summary>

| ฟีเจอร์ | คุณลักษณะสำคัญ |
| --- | --- |
| [เซิร์ฟเวอร์เครือข่าย NetServer](https://newlifex.com/core/netserver) | เซิร์ฟเวอร์ TCP/UDP/Unix domain socket ประสิทธิภาพสูง ที่ห่อหุ้มเซสชันและการจัดการข้อมูล |
| [ไคลเอนต์เครือข่าย NetClient](https://github.com/NewLifeX/X/blob/master/Doc/网络客户端NetClient.md) | ไคลเอนต์เครือข่าย TCP/UDP/Unix แบบรวมศูนย์ ที่ลดความซับซ้อนของการเชื่อมต่อและการส่ง/รับ |
| [ข้อความ IMessage](https://github.com/NewLifeX/X/blob/master/Doc/消息IMessage.md) | สัญญาข้อความแบบ request-response ที่มีทิศทางกำกับ และการอ่าน/เขียนเฟรม |
| [สแตกโปรโตคอลข้อความ MessagePump](https://github.com/NewLifeX/X/blob/dev/Doc/消息协议栈.md) | สแตกเดียวที่รวม frame pump และ codec แบบไม่มีสถานะ รองรับ body ของเฟรมแบบสตรีมขนาดใหญ่และ backpressure |
| [ไปป์ไลน์ข้อมูล Pipe](https://github.com/NewLifeX/X/blob/dev/Doc/数据管道Pipe.md) | ไปป์ไลน์ข้อมูลแบบ zero-copy ที่มีรูปร่างสอดคล้องกับ System.IO.Pipelines |
| [โปรโตคอลแลกเปลี่ยนข้อความระยะไกลแบบง่าย SRMP](https://newlifex.com/core/srmp) | โปรโตคอล RPC แบบเบา รองรับการทำให้เป็นอนุกรมแบบไบนารีและการขนส่งผ่าน UDP |
| [การกระจายโหลดและการสลับเมื่อขัดข้อง LoadBalancer](https://github.com/NewLifeX/X/blob/master/Doc/负载均衡与故障转移LoadBalancer.md) | มีกลยุทธ์จัดตารางหลายโหนดสามแบบ: Failover, การวนรอบ (polling) และการแข่งกัน (racing) |
| [ไคลเอนต์ HTTP ApiHttpClient](https://newlifex.com/core/api_http) | อิงจากการห่อหุ้ม HttpClient ลดความซับซ้อนในการเรียกใช้และจัดการ Web API |
| [เซิร์ฟเวอร์ HTTP HttpServer (อุปกรณ์ฝังตัว)](https://newlifex.com/core/httpserver) | เซิร์ฟเวอร์ HTTP แบบเบา รองรับไปป์ไลน์มิดเดิลแวร์ การกำหนดเส้นทางแบบมีพารามิเตอร์ และการให้บริการไฟล์สแตติก |
| [ดาวน์โหลดผ่านเครือข่าย WebClientX](https://newlifex.com/core/webclient) | WebClient ที่เสริมความสามารถ รองรับการดาวน์โหลดแบบหลายเธรดและดาวน์โหลดต่อได้ |
| [เซิร์ฟเวอร์ WebSocket (เครื่องมือทรงพลังสำหรับการแจ้งเตือนขาลงของ IoT)](https://newlifex.com/core/websocket) | เซิร์ฟเวอร์ WebSocket ประสิทธิภาพสูง เหมาะสำหรับการพุชข้อความ IoT |
| [การสื่อสารสองทิศทางด้วย WebSocket](https://github.com/NewLifeX/X/blob/master/Doc/WebSocket双向通信.md) | แนะนำแนวปฏิบัติสำหรับแฮนด์เชก การจัดการเฟรม heartbeat และการปิดการเชื่อมต่อ |
| [ไคลเอนต์จัดเก็บไฟล์ EasyClient](https://github.com/NewLifeX/X/blob/master/NewLife.Core/IO/EasyClient.cs) | ไคลเอนต์จัดเก็บไฟล์ผ่าน HTTP สำหรับ EasyIO หรือ OSS |

</details>

> RPC (`ApiServer`/`ApiClient`) ย้ายไปที่ [NewLife.Remoting](https://www.nuget.org/packages/NewLife.Remoting) แล้ว

## แผนผังระบบนิเวศ

NewLife คือระบบนิเวศแบบหลายชั้นของโปรเจ็กต์โอเพนซอร์สที่แยกเวอร์ชันจากกัน แผนผังด้านล่างใช้ร่วมกันแบบคำต่อคำในทุกคลังของ NewLife; แต่ละโปรเจ็กต์ลิงก์ไปยังคลังของตนและแพ็กเกจ NuGet หลัก

| โปรเจ็กต์ | หน้าที่ | ดาวน์โหลด |
| --- | --- | --- |
| **รากฐาน** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | การบันทึก, การกำหนดค่า, แคช, เครือข่าย, การทำให้เป็นอนุกรม, การจัดตารางเวลา และ APM tracing | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | มิดเดิลแวร์ข้อมูล: ตารางเดี่ยวระดับหมื่นล้านแถว, sharding อัตโนมัติ, การแยกอ่าน/เขียน, ฐานข้อมูลกว่า 10 ตัว | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | ไลบรารีเครือข่ายประสิทธิภาพสูง: 1.77M pps / 14.5 Gbps บนเครื่องเดียว (TCP 1KB, 2026-10), การเชื่อมต่อ TCP อายุยาว 4M รายการ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | การสื่อสารโปรโตคอลและกรอบ RPC สำหรับแอปพลิเคชันไคลเอนต์/เซิร์ฟเวอร์และอุปกรณ์ IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | ติดตั้งแอปพลิเคชัน .NET เป็นดีมอนของระบบปฏิบัติการ: บริการ Windows และ systemd บน Linux | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | เทมเพลตโปรเจ็กต์ `dotnet new` สำหรับโปรเจ็กต์คอนโซล, เว็บ, API, บริการ, ข้อมูล และ IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **ข้อมูลและข้อความ** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | ไคลเอนต์ Redis ที่มีความหน่วงระดับไมโครวินาที ล้านครั้งต่อวินาที และคิวข้อความในตัว | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | ไคลเอนต์ RocketMQ แบบ managed ล้วน สำหรับ Apache RocketMQ และ Alibaba Cloud Message Queue | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | ไคลเอนต์และเซิร์ฟเวอร์ MQTT รวมถึงการเชื่อมต่อ Alibaba Cloud IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | ฐานข้อมูลไฮบริดใน C#: แบบฝังตัวหรือแบบเครือข่าย, รีเลชันแนล, อนุกรมเวลา, คิวข้อความ และ KV ในตัวเดียว | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | ไดรเวอร์ MySql และเลเยอร์ตัวช่วยที่สร้างบนสแตกข้อมูลของ NewLife | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | ไดรเวอร์ TDengine ADO.NET แบบ managed ล้วน พร้อมการขนส่ง REST, WebSocket และ RPC แบบเนทีฟ ไม่ต้องพึ่งไบนารีเนทีฟ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | ไดรเวอร์ Presto/Trino ADO.NET แบบ C# ล้วน ไม่มีดีเพนเดนซีจากบุคคลที่สาม และผสานกับ ORM ของ XCode | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **เว็บและระบบกระจาย** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | กรอบแพลตฟอร์มผู้ดูแลระบบที่รวดเร็ว: สิทธิ์, SSO, เซิร์ฟเวอร์ OAuth และโครง CRUD | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | ตัวอย่างฟรอนต์เอนด์แบบแยกส่วนสำหรับ Cube: แบ็กเอนด์ WebAPI พร้อม Swagger และไคลเอนต์ React, Vue และ Blazor | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | แพลตฟอร์มบริการแบบกระจาย: การจัดการโหนด, APM, ศูนย์การกำหนดค่า, registry และศูนย์ Release | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | แพลตฟอร์มจัดงานแบบกระจายและการจัดตารางข้อมูลแบบเรียลไทม์ พร้อม sharding, retry และ backfill | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI และ Vision** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | ไคลเอนต์แบบรวมศูนย์สำหรับผู้ให้บริการ LLM 46 ราย พร้อม ChatAI แอปแชทเว็บที่พร้อมใช้งาน | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | รากฐาน imaging แบบ managed ล้วน: โมเดลพิกเซล, สัญญา codec, การวาด และเมทาดาทา โดยไม่พึ่งไบนารีเนทีฟ | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | อัลกอริทึม Vision: OCR, บาร์โค้ด, การตรวจจับวัตถุ และการจดจำใบหน้า บนพื้นฐาน NewLife.Imaging | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | แมชชีนเลิร์นนิงแบบตารางสำหรับ .NET: เปลี่ยนตารางฐานข้อมูลและชีต Excel เป็นโมเดลพยากรณ์และจำแนกที่นำไปใช้ได้จริง | — |
| **อุตสาหกรรมและ IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | ไลบรารีมาตรฐาน IoT ที่กำหนดสัญญาโปรโตคอลและนามธรรมของอุปกรณ์ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | การใช้งาน Modbus TCP/RTU/ASCII บนพื้นฐาน NewLife.IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | โปรโตคอล PLC ของ Siemens บนพื้นฐาน NewLife.IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | โปรโตคอล PLC ของ Omron บนพื้นฐาน NewLife.IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | โปรโตคอล PLC Mitsubishi Melsec บนพื้นฐาน NewLife.IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | ไดรเวอร์สื่อสาร PLC ของ Schneider ที่สร้างบน Modbus TCP | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | ไคลเอนต์ OPC สำหรับการเข้าถึงข้อมูลอุตสาหกรรม | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | สแตกโปรโตคอล BACnet สำหรับระบบอัตโนมัติในอาคาร | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | โปรโตคอล LoRaWAN กำลังส่งต่ำแบบเครือข่ายกว้าง สำหรับการเชื่อมต่อ IoT ระยะไกล | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | แพลตฟอร์ม IoT โอเพนซอร์สแบบเบา พร้อมการจัดการเกตเวย์และอุปกรณ์ | — |
| **โทรมาติกส์ยานพาหนะ** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | โปรโตคอลระบุตำแหน่งยานพาหนะ JT/T 808: ข้อความกว่า 70 ชนิด, 2011/2013/2019 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | โปรโตคอลแพลตฟอร์มถึงแพลตฟอร์ม JT/T 809 สำหรับหน่วยงานขนส่ง | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | วิดีโอในรถ JT/T 1078: การแยกวิเคราะห์ RTP, remux เป็น FLV/fMP4 และการสตรีมสด | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **คอมโพเนนต์เฉพาะทาง** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | แพ็กเกจเดียวสำหรับ Excel, Word, PPT, PDF และรูปแบบเอกสารกว่า 15 แบบ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | เสียงข้ามแพลตฟอร์ม: codec, I/O อุปกรณ์, DSP, คอนเทนเนอร์ และสตรีมมิ่ง | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | codec วิดีโอ, รูปแบบคอนเทนเนอร์, การประมวลผลเฟรม และสตรีมมิ่ง | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | อินเทอร์เฟซแบบรวมศูนย์เหนือ Baidu, AMap, Tencent และ Tianditu พร้อม geocoding และการแปลงพิกัด | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | การระบุตำแหน่ง IPv4 ด้วยฐานข้อมูลออฟไลน์แบบ memory-mapped และ API ออนไลน์เป็นตัวสำรอง | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | ไลบรารีระบุวันหยุดจีนและวันทำการชดเชย พร้อมข้อมูลรายปีในตัวและรองรับเทศกาลจันทรคติ ทำงานแบบออฟไลน์ทั้งหมด | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **เครื่องมือและผลิตภัณฑ์** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | กล่องเครื่องมือนักพัฒนา: เครือข่าย, พอร์ตอนุกรม, การเข้ารหัส, regex, Modbus และ MQTT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | ส่วนขยายการทดสอบหน่วย: คลาสฐานสำหรับทดสอบ, การทดสอบแบบขับด้วยข้อมูล และตัวช่วย dependency injection | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | ระบบจัดการซอร์สโค้ด Git ที่โฮสต์เอง | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | ติดตั้งรันไทม์ .NET ที่ตรงกันโดยอัตโนมัติเมื่อเปิดจากโฮสต์รุ่นเก่า | — |

> ป้ายแสดงแพ็กเกจหลักของแต่ละโปรเจ็กต์; แพ็กเกจธีม ส่วนขยาย และแพ็กเกจดาวเทียมแสดงอยู่ในหน้า NuGet ของแต่ละโปรเจ็กต์ แพ็กเกจกว่า 30 รายการที่ไม่ได้ระบุไว้ที่นี่ (FTP, ส่วนขยาย Office, ไดรเวอร์โปรโตคอล และอื่น ๆ) มีอยู่ใน[องค์กร NewLifeX](https://github.com/NewLifeX) และบน [newlifex.com](https://newlifex.com)

## เอกสาร

### คู่มือ

- [เนื้อหาของไลบรารีหลัก](https://github.com/NewLifeX/X/blob/master/Doc/核心库目录.md): ดัชนีบทความของคอมโพเนนต์หลัก จัดกลุ่มตามโมดูล
- [การวิเคราะห์ความเข้ากันได้กับ AOT](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md): ขอบเขต NativeAOT, ข้อสรุปที่วัดแล้ว (smoke <!--aot-smoke:start-->31/31<!--aot-smoke:end-->), เมทริกซ์ RID และขอบเขตที่ทราบ
- [การแปลภาษา](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md): ภาษาที่รองรับและการใช้งานพื้นฐาน
- [สถาปัตยกรรมมือถือ](https://github.com/NewLifeX/X/blob/dev/Doc/移动端技术架构.md): สแตกมือถือ .NET, การเลือกกรอบ UI, การแพ็กเกจ APK และหมายเหตุ AOT
- [ตัวอย่าง](https://github.com/NewLifeX/X/tree/master/Samples): ตัวอย่างคอนโซล, บริการ, Http, IoT และมือถือ

### บันทึกการออกรุ่น

- [ChangeLog.md](https://github.com/NewLifeX/X/blob/master/ChangeLog.md): ประวัติเวอร์ชัน

## การมีส่วนร่วม

### การบิลด์และทดสอบ

โซลูชันเปิดได้ใน Visual Studio (รุ่นล่าสุด) และบิลด์ด้วย .NET CLI ได้เช่นกัน ไฟล์โปรเจ็กต์ถูกออกแบบให้เรียบง่ายโดยตั้งใจ เพื่อให้โคลนใหม่บิลด์ได้ทันที

```bash
dotnet build NewLife.Core/NewLife.Core.csproj -c Release
dotnet test XUnitTest.Core -c Release
```

- การรันแบบขนานเต็มรูปแบบ: `Tools/Scripts/run-tests.ps1` (ขนานหลายโฮสต์, ป้องกัน timeout และสรุป trx)
- NativeAOT smoke: `AotSmoke/`, CI ใน `.github/workflows/aot.yml`
- เบนช์มาร์ก: `Benchmark/` (BenchmarkDotNet)

### โครงสร้างคลัง

| โฟลเดอร์ | คำอธิบาย |
| --- | --- |
| `NewLife.Core/` | ซอร์สโค้ดของไลบรารีหลัก (การบันทึก, เครือข่าย, แคช, การทำให้เป็นอนุกรม, …) |
| `NewLife.Core.SourceGenerator/` | ซอร์สเจนเนอเรเตอร์ที่จัดส่งเป็น `analyzers/` ภายในแพ็กเกจ |
| `Doc/` | เอกสารความสามารถและดัชนีบทความ |
| `Samples/` | ตัวอย่างคอนโซล / บริการ / Http / IoT / มือถือ |
| `Benchmark/` | เบนช์มาร์กประสิทธิภาพด้วย BenchmarkDotNet |
| `XUnitTest.Core/` | การทดสอบหน่วยหลัก (net8.0 / net9.0 / net10.0 / net11.0 and their `-windows` variants) | |
| `XUnitTest.Compat/`, `XUnitTest.Net6/` | การทดสอบความเข้ากันได้ข้ามเวอร์ชัน |
| `AotSmoke/` | โปรเจ็กต์ smoke สำหรับ NativeAOT |

### การออกรุ่น

พุชแท็กที่ขึ้นต้นด้วย `v` (เช่น `v12.1.2026.1201`) เพื่อทริกเกอร์ `.github/workflows/publish.yml` เวิร์กโฟลว์จะแพ็กแพ็กเกจ เผยแพร่ไปยัง NuGet.org และ GitHub Packages และสร้าง GitHub Release ที่บันทึกหมายเหตุมาจากส่วนที่ตรงกันใน `ChangeLog.md` (อาร์ติแฟกต์รวม nupkg และ snupkg) การรันด้วยมือจะเผยแพร่เฉพาะแพ็กเกจและไม่สร้าง Release

### เอกสารการพัฒนา

โฟลเดอร์ `Doc/` เก็บชุดเอกสารความสามารถที่สะท้อนโค้ด: ความต้องการ → การติดตามฟีเจอร์ → สถาปัตยกรรม เอกสารเหล่านี้เขียนเป็นภาษาจีน

- [เอกสารความต้องการ](https://github.com/NewLifeX/X/blob/master/Doc/需求文档.md): วิสัยทัศน์ เป้าหมายหลัก และความต้องการเชิงฟังก์ชัน
- [รายการฟีเจอร์](https://github.com/NewLifeX/X/blob/master/Doc/功能清单.md): สถานะการใช้งาน การทดสอบ และความคิดเห็นของทุกฟีเจอร์
- [การออกแบบสถาปัตยกรรม](https://github.com/NewLifeX/X/blob/master/Doc/架构设计.md): การแบ่งชั้น คอมโพเนนต์ และการตัดสินใจออกแบบสำคัญ

### ข้อเสนอแนะ

- ก่อนส่ง ตรวจสอบว่า `dotnet build` และการทดสอบหน่วยที่เกี่ยวข้องผ่าน; ปฏิบัติตามแนวทางของคลังเรื่องสไตล์โค้ดและข้อความคอมมิต
- รายงานบั๊กและข้อเสนอแนะผ่าน [Issue](https://github.com/NewLifeX/X/issues); ยินดีรับ Star และ PR

## ทีมงาน

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

ทีม NewLife ก่อตั้งในปี 2002 และใช้เวลากว่าสองทศวรรษในระบบนิเวศ .NET และ IoT ดูแลโปรเจ็กต์โอเพนซอร์สเกือบ 100 โปรเจ็กต์ (44 โปรเจ็กต์เป็นแกนของแผนผังนี้) และส่งมอบโซลูชันซอฟต์แวร์และฮาร์ดแวร์แบบครบวงจรสำหรับอุตสาหกรรมพลังงาน โลจิสติกส์ การแพทย์ การควบคุมอุตสาหกรรม และอินเทอร์เน็ต เรายึดคติว่า "การเรียนรู้ไม่มีอาวุโส ผู้เชี่ยวชาญคือผู้ที่ได้รับความนับถือ"

คอมโพเนนต์โอเพนซอร์สถูกดาวน์โหลด <!--nuget-total:start-->6.48M<!--nuget-total:end--> ครั้งจาก NuGet (ทั้งระบบนิเวศ ณ 2026-10)

เว็บไซต์: https://newlifex.com · องค์กรโอเพนซอร์ส: https://github.com/NewLifeX

<details>
<summary>บัญชีทางการ WeChat: 智能大石头 (สแกนเพื่อติดตาม)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## สัญญาอนุญาต

โปรเจ็กต์นี้อยู่ภายใต้สัญญาอนุญาต [MIT](https://github.com/NewLifeX/X/blob/master/LICENSE); ใบรับรอง strong-name `newlife.snk` ถูกเผยแพร่เพื่อให้คุณบิลด์และแทนที่แอสเซมบลีได้เอง และซอร์สโค้ดสามารถแก้ไขและแจกจ่ายต่อได้โดยไม่ต้องระบุที่มา

> หากโปรเจ็กต์นี้มีประโยชน์กับคุณ ยินดีต้อนรับให้กด Star แชร์ให้ทีมของคุณ หรือเสนอข้อปรับปรุงผ่าน Issue/PR
