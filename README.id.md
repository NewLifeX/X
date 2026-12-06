# NewLife.Core - Pustaka Inti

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

**NewLife.Core** adalah fondasi ekosistem NewLife: satu paket untuk logging, konfigurasi, caching, jaringan, serialisasi, penjadwalan, kontainer objek, dan tracing APM. Paket ini siap NativeAOT, mengirimkan pesan runtime dalam <!--locale-count:start-->31<!--locale-count:end--> bahasa, menargetkan 13 kerangka kerja dari net45 hingga net11.0, serta menggerakkan XCode, Cube, Redis, Stardust, dan 30+ proyek saudara.

Tutorial pustaka inti: [https://newlifex.com/core](https://newlifex.com/core)  

> ⚠️ Terjemahan ini mungkin sudah usang; acuan resminya adalah [README bahasa Inggris](README.md).

**Isi**: [Mulai Cepat](#mulai-cepat) · [Mengapa NewLife.Core](#mengapa-newlifecore) · [Fitur Utama](#fitur-utama) · [Peta Ekosistem](#peta-ekosistem) · [Dokumentasi](#dokumentasi) · [Berkontribusi](#berkontribusi) · [Tim](#tim) · [Lisensi](#lisensi)

## Mulai Cepat

### Instalasi

```bash
dotnet add package NewLife.Core
```

### Contoh minimal

```csharp
using NewLife.Caching;
using NewLife.Log;

XTrace.UseConsole();                    // console log (also writes to file)
XTrace.WriteLine("Hello NewLife");

var cache = new MemoryCache();          // in-memory cache
cache.Set("key", "value", 60);          // expires in 60 seconds
var value = cache.Get<String>("key");   // read back
```

### Kerangka template

Jalankan perintah berikut di baris perintah untuk mencoba komponen NewLife dengan cepat:

```
dotnet new install NewLife.Templates
dotnet new nconsole --name test
cd test
dotnet run
```

### Dukungan platform

| Item | Cakupan |
| --- | --- |
| Kerangka target | 13 dalam satu paket: net45, net461, net462, netstandard2.0, netstandard2.1, net6.0, net6.0-windows, net8.0, net8.0-windows, net10.0, net10.0-windows, net11.0, net11.0-windows |
| Sistem operasi dan arsitektur | Windows, Linux, macOS, Android, iOS; x64, x86, arm64, arm, loongarch64, riscv64, s390x |
| NativeAOT | <!--aot-scenarios:start-->31<!--aot-scenarios:end--> skenario inti yang diukur; matriks smoke CI multi-RID (win-x64, linux-x64, linux-arm64, dan linux-loongarch64 merupakan gerbang yang memblokir). Plugin dan skrip tidak kompatibel dengan AOT secara desain — lihat [Analisis Kompatibilitas AOT](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md) |
| Lokalisasi runtime | <!--locale-count:start-->31<!--locale-count:end--> lokal bawaan; pesan log dan pengecualian dilokalkan saat runtime tanpa mengubah lokasi pemanggilan (lihat [Lokalisasi](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md)) |
| Kerangka kerja lama | net40: `dotnet add package NewLife.Core --version 10.10.2024.801-net40` (net40/net45/net461); net20: `--version 10.10.2024.701-net20` (hanya net20). Build beku dari 2024-08 yang tidak mengikuti pembaruan jalur utama. |

## Mengapa NewLife.Core

- **Satu paket untuk infrastruktur umum**: logging, konfigurasi, caching, jaringan, serialisasi, penjadwalan, kontainer objek, dan DI — satu referensi sudah cukup.
- **Cakupan luas, runtime modern**: 13 kerangka target dalam satu paket (net45 → net11.0, termasuk varian Windows), siap NativeAOT pada jalur inti, dan pesan runtime dilokalkan ke <!--locale-count:start-->31<!--locale-count:end--> bahasa — API yang sama untuk sistem lama maupun proyek baru.
- **Terbukti pada skala ekosistem**: fondasi yang sama menjalankan XCode (tabel tunggal 10 miliar baris), Net (1,77 juta pps / 14,5 Gbps, TCP 1KB), Redis, dan Stardust (puluhan miliar catatan).
- **Dependensi minimal, lisensi permisif**: hanya BCL dan paket kompatibilitas Microsoft; MIT, sehingga Anda dapat memodifikasi dan mengganti merek (lihat [Lisensi](#lisensi)).

## Fitur Utama

<details>
<summary><b>Ekstensi Dasar</b> (10)</summary>

| Fitur | Karakteristik Utama |
| --- | --- |
| [Utilitas Konversi Tipe Utility](https://newlifex.com/core/utility) | Menyediakan konversi tipe yang efisien dengan dukungan berbagai format dan penanganan pengecualian. |
| [Ekstensi String StringHelper](https://newlifex.com/core/string_helper) | Mencakup berbagai operasi string seperti pemotongan, pengodean, dan pemformatan. |
| [Ekstensi Path PathHelper](https://newlifex.com/core/path_helper) | Menangani berbagai format path secara cerdas sehingga kode menjadi kompatibel lintas platform. |
| [Ekstensi Data IOHelper](https://newlifex.com/core/io_helper) | Mengoptimalkan operasi IO dan menyediakan konversi efisien antara aliran data dan array byte. |
| [Ekstensi Proses ProcessHelper](https://newlifex.com/core/process_helper) | Menyederhanakan operasi proses dengan metode praktis untuk memperoleh dan mengelola informasi proses. |
| [Informasi Runtime Runtime](https://newlifex.com/core/runtime) | Menyediakan metode sederhana untuk memperoleh informasi runtime aplikasi sehingga memudahkan debugging dan diagnostik. |
| [Disposable DisposeBase](https://newlifex.com/core/disposebase) | Menyediakan pola pelepasan sumber daya standar yang secara efektif mencegah kebocoran memori dan sumber daya. |
| [Ekstensi Refleksi Reflect](https://newlifex.com/core/reflect) | Perkakas refleksi berperforma tinggi untuk membaca dan menulis anggota objek dengan cepat. |
| [Ekstensi Keamanan SecurityHelper](https://newlifex.com/core/security_helper) | Mengintegrasikan berbagai algoritma enkripsi dan dekripsi seperti RSA/AES/DES/MD5 serta menyederhanakan operasi keamanan. |
| [Hash Lintang/Bujur GeoHash](https://newlifex.com/core/geo_hash) | Mengodekan garis lintang dan bujur menjadi string untuk pencarian lokasi terdekat. |

</details>

<details>
<summary><b>Logging dan Tracing</b> (2)</summary>

| Fitur | Karakteristik Utama |
| --- | --- |
| [Logging ILog](https://newlifex.com/core/log) | Mendukung beberapa cara keluaran log dan menyediakan penulisan asinkron yang andal. |
| [Tracing ITracer](https://newlifex.com/core/tracer) | Tracing performa APM yang andal dengan dukungan integrasi terhadap platform Stardust. |

</details>

<details>
<summary><b>Penjadwalan</b> (3)</summary>

| Fitur | Karakteristik Utama |
| --- | --- |
| [Timer Lanjutan TimerX](https://newlifex.com/core/timerx) | Timer presisi tinggi yang mendukung penjadwalan Cron dan eksekusi periodik asinkron. |
| [Ekspresi Cron](https://newlifex.com/core/cron) | Menyediakan tugas terjadwal seperti Cron Linux dengan pencocokan hingga tingkat detik. |
| [Penyedia Waktu TimeProvider](https://newlifex.com/core/timerx_timeprovider) | Abstraksi waktu terpadu dan perhitungan waktu berjalan presisi tinggi, praktis untuk kompatibilitas lintas versi. |

</details>

<details>
<summary><b>Sistem Konfigurasi</b> (4)</summary>

| Fitur | Karakteristik Utama |
| --- | --- |
| [Sistem Konfigurasi Config](https://newlifex.com/core/config) | Kerangka konfigurasi terpadu yang mendukung berbagai format, berbagai sumber, dan hot reload. |
| [Penyedia Konfigurasi IConfigProvider](https://github.com/NewLifeX/X/blob/master/Doc/配置提供者IConfigProvider.md) | Antarmuka konfigurasi terpadu yang mendukung callback dan model simpul konfigurasi. |
| [Konfigurasi Inti Setting](https://newlifex.com/core/setting) | Mengelola konfigurasi komponen inti dan mengendalikan perilaku dasar seperti logging dan jaringan. |
| [Konfigurasi Sistem SysConfig](https://newlifex.com/core/sysconfig) | Mengelola konfigurasi sistem aplikasi dengan dukungan konfigurasi lokal, terdistribusi, dan terenkripsi. |

</details>

<details>
<summary><b>Serialisasi</b> (7)</summary>

| Fitur | Karakteristik Utama |
| --- | --- |
| [Serialisasi Json](https://newlifex.com/core/json) | Perkakas Json berperforma tinggi yang mendukung serialisasi dalam berbagai skenario kompleks. |
| [Serialisasi Xml](https://newlifex.com/core/xml) | Menyediakan serialisasi dan deserialisasi XML serta mendukung konversi antara objek dan XML. |
| [Serialisasi Biner](https://newlifex.com/core/binary) | Serialisasi biner berperforma tinggi yang mendukung grafik objek kompleks dan kontrol versi. |
| [Serialisasi Biner Lanjutan](https://newlifex.com/core/advanced_binary) | Panduan lanjutan untuk pengodean dan pendekodean tanpa alokasi pada seluruh pesan protokol. |
| [Parser Csv CsvFile](https://newlifex.com/core/csv_file) | Pembacaan dan penulisan file CSV yang cepat dengan dukungan pemisah kustom dan pengikatan data. |
| [Basis Data Csv CsvDb](https://newlifex.com/core/csv_db) | Menggunakan file CSV sebagai basis data dan mendukung operasi dasar buat, baca, ubah, serta hapus. |
| [Pembaca Excel Ringan ExcelReader](https://newlifex.com/core/excel_reader) | Membaca Excel dengan cepat tanpa dependensi Office dan mendukung volume data besar. |

</details>

<details>
<summary><b>Caching</b> (7)</summary>

| Fitur | Karakteristik Utama |
| --- | --- |
| [Antarmuka Cache Terpadu ICache](https://newlifex.com/core/icache) | Mendefinisikan operasi cache standar dan menyediakan berbagai implementasi seperti memori dan Redis. |
| [Arsitektur Cache ICacheProvider](https://newlifex.com/core/icacheprovider) | Mengelola dan menyediakan instans ICache serta mendukung beberapa cache yang berdampingan. |
| [Cache Memori MemoryCache](https://newlifex.com/core/memory_cache) | Cache memori mandiri berperforma tinggi yang mendukung kebijakan kedaluwarsa dan kapasitas. |
| [Kumpulan Objek ObjectPool](https://newlifex.com/core/object_pool) | Menggunakan ulang objek yang mahal untuk meningkatkan performa dan mengurangi tekanan GC. |
| [Kumpulan Objek Pool](https://github.com/NewLifeX/X/blob/master/Doc/对象池Pool.md) | Kumpulan objek serbaguna berperforma tinggi berbasis CAS yang mengurangi tekanan GC. |
| [Cache Terdistribusi NewLife.Redis](https://newlifex.com/core/redis) | Implementasi cache terdistribusi berbasis Redis yang mendukung berbagai struktur data. |
| [Penyimpanan Vektor IVectorStore](https://github.com/NewLifeX/X/blob/master/NewLife.Core/Data/IVectorStore.cs) | Antarmuka pengelolaan koleksi vektor yang mendukung pencarian kemiripan Top-K dan menyediakan infrastruktur pengambilan vektor untuk aplikasi AI. |

</details>

<details>
<summary><b>Buffer Berperforma Tinggi</b> (7)</summary>

| Fitur | Karakteristik Utama |
| --- | --- |
| [Paket Data IPacket](https://newlifex.com/core/packet) | Antarmuka paket data inti untuk pemotongan zero-copy dan paket berantai. |
| [Buffer Buffers](https://newlifex.com/core/buffers) | Pustaka operasi buffer berperforma tinggi yang menggabungkan komponen seperti Span dan writer terpool. |
| [Writer Terpool PooledByteBufferWriter](https://newlifex.com/core/pooled_byte_buffer_writer) | Writer buffer terpool berbasis ArrayPool yang mendukung perluasan dinamis. |
| [Pembaca Span SpanReader](https://newlifex.com/core/span_reader) | Parser aliran biner berperforma tinggi tanpa alokasi yang mendukung little/big endian. |
| [Penulis Span SpanWriter](https://newlifex.com/core/span_writer) | Penulis data biner berperforma tinggi tanpa alokasi yang mendukung little/big endian. |
| [Pembantu Span SpanHelper](https://newlifex.com/core/span_helper) | Kumpulan metode ekstensi Span/ReadOnlySpan yang menyederhanakan operasi memori. |
| [Pembaca Berurutan SequenceReader](https://github.com/NewLifeX/X/blob/dev/Doc/序列读取器SequenceReader.md) | Pembaca berurutan lintas segmen (ditambal dengan shim untuk kerangka lama, tersedia di semua 13 TFM). |

</details>

<details>
<summary><b>Kerangka Aplikasi</b> (15)</summary>

| Fitur | Karakteristik Utama |
| --- | --- |
| [Kontainer Objek ObjectContainer](https://newlifex.com/core/object_container) | Injeksi dependensi ringan yang mendukung berbagai masa hidup dan pola injeksi. |
| [Host Aplikasi Ringan Host](https://newlifex.com/core/host) | Menyederhanakan hosting aplikasi sehingga mudah membangun layanan latar belakang yang berjalan lama. |
| [Kerangka Plugin IPlugin](https://newlifex.com/core/plugin) | Menyediakan mekanisme pengelolaan plugin standar untuk pengembangan aplikasi modular. |
| [Model Paralel Actor](https://newlifex.com/core/actor) | Model pemrograman konkuren yang disederhanakan dan meningkatkan throughput melalui pemrosesan antrean pesan. |
| [Antrean Tertunda DeferredQueue](https://github.com/NewLifeX/X/blob/master/Doc/延迟队列DeferredQueue.md) | Menggabungkan perubahan berfrekuensi tinggi dan menyimpannya secara batch sehingga mengurangi write amplification. |
| [Event Bus EventBus](https://github.com/NewLifeX/X/blob/master/Doc/事件总线EventBus.md) | Pengiriman peristiwa di dalam proses yang mendukung perutean topik dan pesan bergaya antrean. |
| [Delegasi Referensi Lemah WeakAction](https://newlifex.com/core/weak_action) | Menyelesaikan masalah kebocoran memori pada langganan peristiwa dan memungkinkan penanganan peristiwa yang aman. |
| [Mesin Skrip ScriptEngine](https://newlifex.com/core/script_engine) | Mendukung kompilasi dan eksekusi C# dinamis serta menyediakan ekstensibilitas skrip yang fleksibel. |
| [Kompresi dan Dekompresi](https://newlifex.com/core/compression) | Mengintegrasikan berbagai algoritma kompresi dan menyediakan antarmuka terpadu untuk kompresi data. |
| [Kompresi Arsip Tar dan 7Zip](https://github.com/NewLifeX/X/blob/master/Doc/压缩归档Tar与7Zip.md) | Mencakup penggunaan lanjutan kompresi arsip untuk Tar/Tar.Gz dan 7Zip. |
| [Informasi Mesin MachineInfo](https://newlifex.com/core/machine_info) | Memperoleh informasi perangkat keras secara menyeluruh dengan dukungan sistem Windows dan Linux. |
| [Pustaka Pinyin PinYin](https://newlifex.com/core/pinyin) | Pustaka konversi karakter Tionghoa ke Pinyin yang efisien, mendukung ejaan lengkap dan singkat dengan performa unggul. |
| [Tabel Data DbTable](https://newlifex.com/core/dbtable) | Tabel data dalam memori untuk pemrosesan dan analisis data yang praktis. |
| [Parameter Halaman PageParameter](https://newlifex.com/core/page_parameter) | Mengenkapsulasi logika paging dan mendukung paginasi dalam berbagai skenario seperti Web dan API. |
| [Algoritma Snowflake Snowflake](https://newlifex.com/core/snow_flake) | Algoritma pembangkitan ID unik terdistribusi yang menjamin keunikan ID pada konkurensi tinggi. |

</details>

<details>
<summary><b>Keamanan dan Token</b> (3)</summary>

| Fitur | Karakteristik Utama |
| --- | --- |
| [Token Tanda Tangan Digital Terdistribusi TokenProvider](https://newlifex.com/core/token_provider) | Membangkitkan dan memvalidasi token terdistribusi serta memastikan keamanan antar beberapa node. |
| [Token Web Umum JwtBuilder](https://newlifex.com/core/jwt) | Menyediakan pembangkitan, pendekodean, dan validasi token JWT sehingga menyederhanakan autentikasi Web. |
| [Filter HTTP Token TokenHttpFilter](https://github.com/NewLifeX/X/blob/master/Doc/令牌HTTP过滤器TokenHttpFilter.md) | Secara otomatis menyuntikkan token ke permintaan HTTP dan mencegat 401/403 untuk pembaruan otomatis. |

</details>

<details>
<summary><b>Jaringan</b> (13)</summary>

| Fitur | Karakteristik Utama |
| --- | --- |
| [Server Jaringan NetServer](https://newlifex.com/core/netserver) | Server TCP/UDP/Unix domain socket berperforma tinggi yang mengenkapsulasi sesi dan penanganan data. |
| [Klien Jaringan NetClient](https://github.com/NewLifeX/X/blob/master/Doc/网络客户端NetClient.md) | Klien jaringan TCP/UDP/Unix terpadu yang menyederhanakan koneksi serta pengiriman/penerimaan. |
| [Pesan IMessage](https://github.com/NewLifeX/X/blob/master/Doc/消息IMessage.md) | Kontrak pesan request-response yang membawa semantik arah dan baca/tulis frame. |
| [Tumpukan Protokol Pesan MessagePump](https://github.com/NewLifeX/X/blob/dev/Doc/消息协议栈.md) | Tumpukan tunggal pump frame + codec tanpa status yang mendukung bodi frame streaming besar dan backpressure. |
| [Pipeline Data Pipe](https://github.com/NewLifeX/X/blob/dev/Doc/数据管道Pipe.md) | Pipeline data zero-copy yang selaras dengan bentuk System.IO.Pipelines. |
| [Protokol Pertukaran Pesan Jarak Jauh Sederhana SRMP](https://newlifex.com/core/srmp) | Protokol RPC ringan yang mendukung serialisasi biner dan transport UDP. |
| [Penyeimbangan Beban dan Failover LoadBalancer](https://github.com/NewLifeX/X/blob/master/Doc/负载均衡与故障转移LoadBalancer.md) | Menyediakan tiga strategi penjadwalan multi-node: Failover, polling, dan racing. |
| [Klien HTTP ApiHttpClient](https://newlifex.com/core/api_http) | Berbasis pembungkus HttpClient yang menyederhanakan pemanggilan dan penanganan Web API. |
| [Server HTTP HttpServer (Perangkat Tertanam)](https://newlifex.com/core/httpserver) | Server Http ringan yang mendukung pipeline middleware, perutean berparameter, dan penyajian file statis. |
| [Unduhan Jaringan WebClientX](https://newlifex.com/core/webclient) | WebClient yang disempurnakan dengan dukungan unduhan multi-thread dan yang dapat dilanjutkan. |
| [Server WebSocket (alat andal untuk notifikasi downlink IoT)](https://newlifex.com/core/websocket) | Server WebSocket berperforma tinggi yang cocok untuk push pesan IoT. |
| [Komunikasi Dua Arah WebSocket](https://github.com/NewLifeX/X/blob/master/Doc/WebSocket双向通信.md) | Memperkenalkan praktik handshake, penanganan frame, heartbeat, dan penutupan koneksi. |
| [Klien Penyimpanan File EasyClient](https://github.com/NewLifeX/X/blob/master/NewLife.Core/IO/EasyClient.cs) | Klien penyimpanan file HTTP untuk EasyIO atau OSS. |

</details>

> RPC (`ApiServer`/`ApiClient`) telah dipindahkan ke [NewLife.Remoting](https://www.nuget.org/packages/NewLife.Remoting).

## Peta Ekosistem

NewLife adalah ekosistem berlapis yang terdiri dari proyek sumber terbuka dengan versi independen. Peta di bawah ini dibagikan secara identik oleh setiap repositori NewLife; setiap proyek menautkan ke repositorinya dan paket NuGet utamanya.

| Proyek | Fungsinya | Unduhan |
| --- | --- | --- |
| **Fondasi** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Logging, konfigurasi, caching, jaringan, serialisasi, penjadwalan, dan tracing APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware data: tabel tunggal pada skala puluhan miliar baris, sharding otomatis, pemisahan baca-tulis, 10+ basis data. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Pustaka jaringan berperforma tinggi: 1,77 juta pps / 14,5 Gbps pada satu mesin (TCP 1KB, 2026-10), 4 juta koneksi TCP berumur panjang. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Komunikasi protokol dan kerangka RPC untuk aplikasi klien/server dan perangkat IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Memasang aplikasi .NET sebagai daemon sistem operasi: layanan Windows dan systemd Linux. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Template proyek `dotnet new` untuk proyek konsol, web, API, layanan, data, dan IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Data & Pesan** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Klien Redis dengan latensi mikrodetik, jutaan operasi per detik, dan antrean pesan bawaan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Klien RocketMQ sepenuhnya managed untuk Apache RocketMQ dan Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Klien dan server MQTT, termasuk konektivitas Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Basis data hibrida dalam C#: tertanam atau melalui jaringan, relasional, deret waktu, antrean pesan, dan KV dalam satu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Driver MySql dan lapisan pembantu yang dibangun di atas tumpukan data NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Driver ADO.NET TDengine sepenuhnya managed dengan transport REST, WebSocket, dan RPC native, tanpa dependensi native. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Driver ADO.NET Presto/Trino C# murni tanpa dependensi pihak ketiga dengan integrasi ORM XCode. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & Terdistribusi** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Kerangka platform admin yang cepat: izin, SSO, server OAuth, dan scaffolding CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Contoh front-end terpisah untuk Cube: backend WebAPI dengan Swagger plus klien React, Vue, dan Blazor. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Platform layanan terdistribusi: manajemen node, APM, pusat konfigurasi, registry, dan pusat rilis. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Platform penjadwalan tugas terdistribusi dan data real-time dengan sharding, retry, dan backfill. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI & Visi** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Klien terpadu untuk 46 penyedia LLM plus ChatAI, aplikasi obrolan web siap pakai. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Fondasi imaging sepenuhnya managed: model piksel, kontrak codec, penggambaran, dan metadata tanpa dependensi native. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Algoritma visi: OCR, barcode, deteksi objek, dan pengenalan wajah di atas NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Machine learning tabular untuk .NET: mengubah tabel basis data dan lembar Excel menjadi model prediksi serta klasifikasi yang siap diterapkan. | — |
| **Industri & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Pustaka standar IoT yang mendefinisikan kontrak protokol dan abstraksi perangkat. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Implementasi Modbus TCP/RTU/ASCII di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Protokol PLC Siemens di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Protokol PLC Omron di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Protokol PLC Mitsubishi Melsec di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Driver komunikasi PLC Schneider yang dibangun di atas Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Klien OPC untuk akses data industri. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Tumpukan protokol otomasi gedung BACnet. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Protokol area luas berdaya rendah LoRaWAN untuk konektivitas IoT jarak jauh. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Platform IoT sumber terbuka yang ringan dengan manajemen gateway dan perangkat. | — |
| **Telematika Kendaraan** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Protokol penentuan posisi kendaraan JT/T 808: 70+ badan pesan, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protokol platform-ke-platform JT/T 809 untuk otoritas transportasi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Video dalam kendaraan JT/T 1078: parsing RTP, remuxing FLV/fMP4, dan streaming langsung. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Komponen Domain** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Satu paket untuk Excel, Word, PPT, PDF, dan 15+ format dokumen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Audio lintas platform: codec, I/O perangkat, DSP, kontainer, dan streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Codec video, format kontainer, pemrosesan frame, dan streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Antarmuka terpadu atas Baidu, AMap, Tencent, dan Tianditu dengan geocoding dan konversi koordinat. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Geolokasi IPv4 dengan basis data offline memory-mapped dan API online sebagai fallback. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Pustaka identifikasi hari libur Tiongkok dan hari kerja pengganti dengan data tahunan bawaan serta dukungan festival lunar, sepenuhnya offline. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Perkakas & Produk** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Kotak alat pengembang: jaringan, port serial, kripto, regex, Modbus, dan MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Ekstensi unit test: kelas dasar pengujian, pengujian berbasis data, dan pembantu injeksi dependensi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Sistem manajemen kode sumber Git yang dihosting sendiri. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Memasang runtime .NET yang sesuai secara otomatis saat diluncurkan dari host yang lebih lama. | — |

> Badge menampilkan paket utama setiap proyek; paket tema, ekstensi, dan satelit tercantum di halaman NuGet masing-masing. 30+ paket yang tidak tercantum di sini (FTP, ekstensi Office, driver protokol, dan lainnya) tersedia di [organisasi NewLifeX](https://github.com/NewLifeX) dan di [newlifex.com](https://newlifex.com).

## Dokumentasi

### Panduan

- [Daftar Isi Pustaka Inti](https://github.com/NewLifeX/X/blob/master/Doc/核心库目录.md): indeks artikel komponen inti, dikelompokkan per modul
- [Analisis Kompatibilitas AOT](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md): cakupan NativeAOT, kesimpulan terukur (smoke <!--aot-smoke:start-->31/31<!--aot-smoke:end-->), matriks RID, dan batasan yang diketahui
- [Lokalisasi](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md): bahasa yang didukung dan penggunaan dasar
- [Arsitektur mobile](https://github.com/NewLifeX/X/blob/dev/Doc/移动端技术架构.md): tumpukan mobile .NET, pemilihan kerangka UI, pengemasan APK, dan catatan AOT
- [Contoh](https://github.com/NewLifeX/X/tree/master/Samples): contoh konsol, layanan, Http, IoT, dan mobile

### Catatan rilis

- [ChangeLog.md](https://github.com/NewLifeX/X/blob/master/ChangeLog.md): riwayat versi

## Berkontribusi

### Build dan pengujian

Solusi dapat dibuka di Visual Studio (rilis terbaru) dan juga dibangun dengan .NET CLI; file proyek sengaja dibuat sederhana agar klon baru dapat langsung dibangun tanpa penyiapan tambahan.

```bash
dotnet build NewLife.Core/NewLife.Core.csproj -c Release
dotnet test XUnitTest.Core -c Release
```

- Eksekusi paralel penuh: `Tools/Scripts/run-tests.ps1` (paralel multi-host, pengaman timeout, dan ringkasan trx)
- Smoke NativeAOT: `AotSmoke/`, CI di `.github/workflows/aot.yml`
- Benchmark: `Benchmark/` (BenchmarkDotNet)

### Struktur repositori

| Direktori | Deskripsi |
| --- | --- |
| `NewLife.Core/` | Sumber pustaka inti (logging, jaringan, caching, serialisasi, …) |
| `NewLife.Core.SourceGenerator/` | Source generator yang dikirim sebagai `analyzers/` di dalam paket |
| `Doc/` | Dokumentasi kemampuan dan indeks artikel |
| `Samples/` | Contoh konsol / layanan / Http / IoT / mobile |
| `Benchmark/` | Benchmark performa BenchmarkDotNet |
| `XUnitTest.Core/` | Unit test utama (net8.0 / net9.0 / net10.0 / net11.0 and their `-windows` variants) | |
| `XUnitTest.Compat/`, `XUnitTest.Net6/` | Pengujian kompatibilitas lintas versi |
| `AotSmoke/` | Proyek smoke NativeAOT |

### Rilis

Push tag berawalan `v` (misalnya `v12.1.2026.1201`) untuk memicu `.github/workflows/publish.yml`. Alur kerja tersebut mengemas paket, menerbitkannya ke NuGet.org dan GitHub Packages, serta membuat GitHub Release yang catatannya diambil dari bagian `ChangeLog.md` yang sesuai (aset mencakup nupkg dan snupkg). Menjalankan secara manual hanya menerbitkan paket dan tidak membuat Release.

### Dokumentasi pengembangan

Direktori `Doc/` menyimpan kumpulan dokumentasi kemampuan yang mencerminkan kode: kebutuhan → pelacakan fitur → arsitektur. Dokumen-dokumen ini ditulis dalam bahasa Tionghoa.

- [Dokumen Kebutuhan](https://github.com/NewLifeX/X/blob/master/Doc/需求文档.md): visi, tujuan inti, dan kebutuhan fungsional
- [Daftar Fitur](https://github.com/NewLifeX/X/blob/master/Doc/功能清单.md): status implementasi, pengujian, dan komentar setiap fitur
- [Desain Arsitektur](https://github.com/NewLifeX/X/blob/master/Doc/架构设计.md): pelapisan, komponen, dan keputusan desain utama

### Umpan balik

- Sebelum mengirimkan, pastikan `dotnet build` dan unit test terkait lulus; ikuti konvensi repositori untuk gaya kode dan pesan commit.
- Laporkan bug dan saran melalui [Issue](https://github.com/NewLifeX/X/issues); Star dan PR sangat diterima.

## Tim

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Didirikan pada tahun 2002, tim NewLife telah berkecimpung lebih dari dua dekade di ekosistem .NET dan IoT, memelihara hampir 100 proyek sumber terbuka (44 di antaranya menjadi inti peta ini), dan menghadirkan solusi perangkat lunak serta perangkat keras terintegrasi untuk industri energi, logistik, kesehatan, kendali industri, dan internet. Kami berpegang pada semboyan "belajar tidak mengenal senioritas — penguasaan yang mendatangkan rasa hormat".

Komponen sumber terbuka telah diunduh <!--nuget-total:start-->6.48M<!--nuget-total:end--> kali dari NuGet (seluruh ekosistem, per 2026-10).

Situs web: https://newlifex.com · Organisasi sumber terbuka: https://github.com/NewLifeX

<details>
<summary>Akun Resmi WeChat: 智能大石头 (pindai untuk mengikuti)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Lisensi

Proyek ini dilisensikan di bawah [MIT](https://github.com/NewLifeX/X/blob/master/LICENSE); sertifikat strong-name `newlife.snk` dipublikasikan agar Anda dapat membangun dan mengganti assembly sendiri, dan kode sumbernya boleh dimodifikasi serta didistribusikan ulang tanpa atribusi.

> Jika proyek ini bermanfaat bagi Anda, silakan beri Star, bagikan kepada tim Anda, atau sampaikan saran perbaikan melalui Issue/PR.
