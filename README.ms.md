# NewLife.Core - Pustaka Teras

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md)
<!-- lang:end -->

**NewLife.Core** ialah asas ekosistem NewLife: satu pakej untuk pengelogan, konfigurasi, cache, rangkaian, serialisasi, penjadualan, kontena objek dan penjejakan APM. Ia sedia NativeAOT, menyediakan mesej masa jalan dalam <!--locale-count:start-->31<!--locale-count:end--> bahasa, menyasarkan 13 rangka kerja daripada net45 hingga net11.0, dan menggerakkan XCode, Cube, Redis, Stardust serta lebih 30 projek sekutu.

Tutorial pustaka teras: [https://newlifex.com/core](https://newlifex.com/core)  

> ⚠️ Terjemahan ini mungkin ketinggalan zaman; [English README](README.md) ialah versi muktamad.

**Kandungan**: [Mula Pantas](#mula-pantas) · [Mengapa NewLife.Core](#mengapa-newlifecore) · [Ciri-ciri Utama](#ciri-ciri-utama) · [Peta Ekosistem](#peta-ekosistem) · [Dokumentasi](#dokumentasi) · [Menyumbang](#menyumbang) · [Pasukan](#pasukan) · [Lesen](#lesen)

## Mula Pantas

### Pemasangan

```bash
dotnet add package NewLife.Core
```

### Contoh minimum

```csharp
using NewLife.Caching;
using NewLife.Log;

XTrace.UseConsole();                    // console log (also writes to file)
XTrace.WriteLine("Hello NewLife");

var cache = new MemoryCache();          // in-memory cache
cache.Set("key", "value", 60);          // expires in 60 seconds
var value = cache.Get<String>("key");   // read back
```

### Perancah templat

Jalankan arahan berikut dalam baris arahan untuk merasai komponen NewLife dengan pantas:

```
dotnet new install NewLife.Templates
dotnet new nconsole --name test
cd test
dotnet run
```

### Sokongan platform

| Item | Liputan |
| --- | --- |
| Rangka kerja sasaran | 13 dalam satu pakej: net45, net461, net462, netstandard2.0, netstandard2.1, net6.0, net6.0-windows, net8.0, net8.0-windows, net10.0, net10.0-windows, net11.0, net11.0-windows |
| Sistem pengendalian dan seni bina | Windows, Linux, macOS, Android, iOS; x64, x86, arm64, arm, loongarch64, riscv64, s390x |
| NativeAOT | <!--aot-scenarios:start-->31<!--aot-scenarios:end--> senario teras diukur; matriks smoke CI berbilang RID (win-x64, linux-x64, linux-arm64 dan linux-loongarch64 ialah gerbang penyekat). Pemalam dan penskripan tidak serasi AOT secara reka bentuk — lihat [Analisis Keserasian AOT](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md) |
| Penyetempatan masa jalan | <!--locale-count:start-->31<!--locale-count:end--> lokasi terbina dalam; mesej log dan pengecualian disetempatkan pada masa jalan tanpa mengubah tapak panggilan (lihat [Penyetempatan](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md)) |
| Rangka kerja legasi | net40: `dotnet add package NewLife.Core --version 10.10.2024.801-net40` (net40/net45/net461); net20: `--version 10.10.2024.701-net20` (net20 sahaja). Binaan beku 2024-08 yang tidak mengikut kemas kini garis utama. |

## Mengapa NewLife.Core

- **Satu pakej untuk infrastruktur biasa**: pengelogan, konfigurasi, cache, rangkaian, serialisasi, penjadualan, kontena objek dan DI — satu rujukan sudah memadai.
- **Liputan luas, masa jalan moden**: 13 rangka kerja sasaran dalam satu pakej (net45 → net11.0, termasuk varian Windows), sedia NativeAOT pada laluan teras, dan mesej masa jalan disetempatkan ke dalam <!--locale-count:start-->31<!--locale-count:end--> bahasa — API yang sama untuk sistem legasi dan projek baharu.
- **Terbukti pada skala ekosistem**: asas yang sama menjalankan XCode (jadual tunggal 10 bilion baris), Net (1.77 juta pps / 14.5 Gbps, TCP 1KB), Redis dan Stardust (puluhan bilion rekod).
- **Kebergantungan terkawal, lesen longgar**: hanya pakej keserasian BCL dan Microsoft; MIT, jadi anda boleh mengubah suai dan menjenama semula (lihat [Lesen](#lesen)).

## Ciri-ciri Utama

<details>
<summary><b>Sambungan Asas</b> (10)</summary>

| Ciri | Keistimewaan Utama |
| --- | --- |
| [Penukaran Jenis Utility](https://newlifex.com/core/utility) | Menyediakan penukaran jenis yang cekap dengan sokongan pelbagai format dan pengendalian pengecualian. |
| [Sambungan String StringHelper](https://newlifex.com/core/string_helper) | Merangkumi pelbagai operasi string seperti pemotongan, pengekodan dan pemformatan. |
| [Sambungan Laluan PathHelper](https://newlifex.com/core/path_helper) | Mengendalikan pelbagai format laluan secara pintar untuk mencapai keserasian kod merentas platform. |
| [Sambungan Data IOHelper](https://newlifex.com/core/io_helper) | Mengoptimumkan operasi IO, menyediakan penukaran cekap antara aliran data dan tatasusunan bait. |
| [Sambungan Proses ProcessHelper](https://newlifex.com/core/process_helper) | Memudahkan operasi proses dengan kaedah mudah untuk mendapatkan dan mengurus maklumat proses. |
| [Maklumat Masa Jalan Runtime](https://newlifex.com/core/runtime) | Menyediakan kaedah mudah untuk mendapatkan maklumat masa jalan aplikasi, memudahkan nyahpepijat dan diagnostik. |
| [Kelas Asas Disposable DisposeBase](https://newlifex.com/core/disposebase) | Menyediakan corak pelepasan sumber standard yang berkesan menghalang kebocoran memori dan sumber. |
| [Sambungan Refleksi Reflect](https://newlifex.com/core/reflect) | Alat refleksi berprestasi tinggi untuk pembacaan dan penulisan ahli objek dengan pantas. |
| [Sambungan Keselamatan SecurityHelper](https://newlifex.com/core/security_helper) | Mengintegrasikan RSA/AES/DES/MD5 dan algoritma penyulitan serta penyahsulitan lain, memudahkan operasi keselamatan. |
| [Hash Latitud/Longitud GeoHash](https://newlifex.com/core/geo_hash) | Mengekod latitud dan longitud ke dalam string untuk carian lokasi berdekatan. |

</details>

<details>
<summary><b>Pengelogan dan Penjejakan</b> (2)</summary>

| Ciri | Keistimewaan Utama |
| --- | --- |
| [Pengelogan ILog](https://newlifex.com/core/log) | Menyokong pelbagai kaedah output log dan menyediakan penulisan tak segerak yang berkuasa. |
| [Penjejakan ITracer](https://newlifex.com/core/tracer) | Penjejakan prestasi APM yang berkuasa dengan sokongan integrasi dengan platform Stardust. |

</details>

<details>
<summary><b>Penjadualan</b> (3)</summary>

| Ciri | Keistimewaan Utama |
| --- | --- |
| [Pemasa Lanjutan TimerX](https://newlifex.com/core/timerx) | Pemasa berketepatan tinggi yang menyokong penjadualan Cron dan pelaksanaan berkala tak segerak. |
| [Ungkapan Cron](https://newlifex.com/core/cron) | Menyediakan tugas berjadual seperti Cron Linux dengan padanan peringkat saat. |
| [Penyedia Masa TimeProvider](https://newlifex.com/core/timerx_timeprovider) | Abstraksi masa bersatu dan pengiraan masa berlalu berketepatan tinggi, memudahkan keserasian merentas versi. |

</details>

<details>
<summary><b>Sistem Konfigurasi</b> (4)</summary>

| Ciri | Keistimewaan Utama |
| --- | --- |
| [Sistem Konfigurasi Config](https://newlifex.com/core/config) | Rangka kerja konfigurasi bersatu yang menyokong pelbagai format, pelbagai sumber dan muat semula panas. |
| [Penyedia Konfigurasi IConfigProvider](https://github.com/NewLifeX/X/blob/master/Doc/配置提供者IConfigProvider.md) | Antara muka konfigurasi bersatu yang menyokong panggil balik dan model nod konfigurasi. |
| [Konfigurasi Teras Setting](https://newlifex.com/core/setting) | Mengurus konfigurasi komponen teras, mengawal tingkah laku asas seperti pengelogan dan rangkaian. |
| [Konfigurasi Sistem SysConfig](https://newlifex.com/core/sysconfig) | Mengurus konfigurasi sistem aplikasi dengan sokongan konfigurasi setempat, teragih dan disulitkan. |

</details>

<details>
<summary><b>Serialisasi</b> (7)</summary>

| Ciri | Keistimewaan Utama |
| --- | --- |
| [Serialisasi Json](https://newlifex.com/core/json) | Alat Json berprestasi tinggi yang menyokong serialisasi dalam pelbagai senario kompleks. |
| [Serialisasi Xml](https://newlifex.com/core/xml) | Menyediakan serialisasi dan nyahserialisasi XML, menyokong penukaran antara objek dan XML. |
| [Serialisasi Binari](https://newlifex.com/core/binary) | Serialisasi binari berprestasi tinggi yang menyokong graf objek kompleks dan kawalan versi. |
| [Serialisasi Binari Lanjutan](https://newlifex.com/core/advanced_binary) | Panduan lanjutan untuk pengekodan dan penyahkodan tanpa peruntukan di seluruh mesej protokol. |
| [Penghurai Csv CsvFile](https://newlifex.com/core/csv_file) | Pembacaan dan penulisan fail CSV yang pantas dengan sokongan pembatas tersuai dan pengikatan data. |
| [Pangkalan Data Csv CsvDb](https://newlifex.com/core/csv_db) | Menggunakan fail CSV sebagai pangkalan data, menyokong operasi cipta, baca, kemas kini dan padam asas. |
| [Pembaca Excel Ringan ExcelReader](https://newlifex.com/core/excel_reader) | Membaca Excel dengan pantas tanpa kebergantungan Office, menyokong jumlah data yang besar. |

</details>

<details>
<summary><b>Cache</b> (7)</summary>

| Ciri | Keistimewaan Utama |
| --- | --- |
| [Antara Muka Cache Bersatu ICache](https://newlifex.com/core/icache) | Mentakrifkan operasi cache standard, menyediakan pelbagai pelaksanaan seperti memori dan Redis. |
| [Seni Bina Cache ICacheProvider](https://newlifex.com/core/icacheprovider) | Mengurus dan menyediakan instans ICache, menyokong berbilang cache yang wujud bersama. |
| [Cache Memori MemoryCache](https://newlifex.com/core/memory_cache) | Cache memori kendiri berprestasi tinggi yang menyokong dasar luput dan kapasiti. |
| [Kolam Objek ObjectPool](https://newlifex.com/core/object_pool) | Menggunakan semula objek mahal untuk meningkatkan prestasi dan mengurangkan tekanan GC. |
| [Kolam Objek Pool](https://github.com/NewLifeX/X/blob/master/Doc/对象池Pool.md) | Kolam objek tujuan umum berprestasi tinggi berasaskan CAS yang mengurangkan tekanan GC. |
| [Cache Teragih NewLife.Redis](https://newlifex.com/core/redis) | Pelaksanaan cache teragih berasaskan Redis yang menyokong pelbagai struktur data. |
| [Storan Vektor IVectorStore](https://github.com/NewLifeX/X/blob/master/NewLife.Core/Data/IVectorStore.cs) | Antara muka pengurusan koleksi vektor yang menyokong carian kesamaan Top-K, menyediakan infrastruktur capaian vektor untuk aplikasi AI. |

</details>

<details>
<summary><b>Penimbal Berprestasi Tinggi</b> (7)</summary>

| Ciri | Keistimewaan Utama |
| --- | --- |
| [Paket Data IPacket](https://newlifex.com/core/packet) | Antara muka paket data teras untuk penghirisan tanpa salinan dan paket berantai. |
| [Penimbal Buffers](https://newlifex.com/core/buffers) | Pustaka operasi penimbal berprestasi tinggi yang menggabungkan komponen seperti Span dan penulis terkumpul. |
| [Penulis Terkumpul PooledByteBufferWriter](https://newlifex.com/core/pooled_byte_buffer_writer) | Penulis penimbal terkumpul berasaskan ArrayPool yang menyokong pengembangan dinamik. |
| [Pembaca Span SpanReader](https://newlifex.com/core/span_reader) | Penghurai aliran binari berprestasi tinggi tanpa peruntukan yang menyokong little/big endian. |
| [Penulis Span SpanWriter](https://newlifex.com/core/span_writer) | Penulis data binari berprestasi tinggi tanpa peruntukan yang menyokong little/big endian. |
| [Pembantu Span SpanHelper](https://newlifex.com/core/span_helper) | Koleksi kaedah sambungan Span/ReadOnlySpan yang memudahkan operasi memori. |
| [Pembaca Jujukan SequenceReader](https://github.com/NewLifeX/X/blob/dev/Doc/序列读取器SequenceReader.md) | Pembaca berjujukan merentas segmen (ditampal dengan shim untuk rangka kerja lama, tersedia pada kesemua 13 TFM). |

</details>

<details>
<summary><b>Rangka Kerja Aplikasi</b> (15)</summary>

| Ciri | Keistimewaan Utama |
| --- | --- |
| [Kontena Objek ObjectContainer](https://newlifex.com/core/object_container) | Suntikan kebergantungan ringan yang menyokong pelbagai jangka hayat dan corak suntikan. |
| [Hos Aplikasi Ringan Host](https://newlifex.com/core/host) | Memudahkan pengehosan aplikasi untuk membina perkhidmatan latar belakang jangka panjang dengan mudah. |
| [Rangka Kerja Pemalam IPlugin](https://newlifex.com/core/plugin) | Menyediakan mekanisme pengurusan pemalam piawai untuk pembangunan aplikasi modular. |
| [Model Selari Actor](https://newlifex.com/core/actor) | Model pengaturcaraan serentak yang dipermudahkan yang meningkatkan daya pemprosesan melalui pemprosesan baris gilir mesej. |
| [Baris Gilir Tertunda DeferredQueue](https://github.com/NewLifeX/X/blob/master/Doc/延迟队列DeferredQueue.md) | Mengagregat perubahan frekuensi tinggi dan menyimpannya secara berkelompok, mengurangkan penguatan tulisan. |
| [Bas Peristiwa EventBus](https://github.com/NewLifeX/X/blob/master/Doc/事件总线EventBus.md) | Penghantaran peristiwa dalam proses yang menyokong penghalaan topik dan mesej gaya baris gilir. |
| [Delegasi Rujukan Lemah WeakAction](https://newlifex.com/core/weak_action) | Menyelesaikan masalah kebocoran memori langganan peristiwa dan membolehkan pengendalian peristiwa yang selamat. |
| [Enjin Skrip ScriptEngine](https://newlifex.com/core/script_engine) | Menyokong penyusunan dan pelaksanaan C# dinamik, menyediakan kebolehlanjutan penskripan yang fleksibel. |
| [Pemampatan dan Penyahmampatan](https://newlifex.com/core/compression) | Mengintegrasikan pelbagai algoritma pemampatan dan menyediakan antara muka bersatu untuk pemampatan data. |
| [Pemampatan Arkib Tar dan 7Zip](https://github.com/NewLifeX/X/blob/master/Doc/压缩归档Tar与7Zip.md) | Meliputi penggunaan pemampatan arkib lanjutan untuk Tar/Tar.Gz dan 7Zip. |
| [Maklumat Mesin MachineInfo](https://newlifex.com/core/machine_info) | Mendapatkan maklumat perkakasan secara menyeluruh dengan sokongan sistem Windows dan Linux. |
| [Pustaka Pinyin PinYin](https://newlifex.com/core/pinyin) | Pustaka penukaran aksara Cina ke Pinyin yang cekap yang menyokong ejaan penuh dan singkatan dengan prestasi unggul. |
| [Jadual Data DbTable](https://newlifex.com/core/dbtable) | Jadual data dalam memori untuk pemprosesan dan analisis data yang mudah. |
| [Parameter Penomboran Halaman PageParameter](https://newlifex.com/core/page_parameter) | Mengenkapsulasi logik penomboran halaman, menyokong penomboran halaman dalam pelbagai senario seperti Web dan API. |
| [Algoritma Snowflake Snowflake](https://newlifex.com/core/snow_flake) | Algoritma penjanaan ID unik teragih yang menjamin keunikan ID di bawah konkurensi tinggi. |

</details>

<details>
<summary><b>Keselamatan dan Token</b> (3)</summary>

| Ciri | Keistimewaan Utama |
| --- | --- |
| [Token Tandatangan Digital Teragih TokenProvider](https://newlifex.com/core/token_provider) | Menjana dan mengesahkan token teragih, memastikan keselamatan antara berbilang nod. |
| [Token Umum Web JwtBuilder](https://newlifex.com/core/jwt) | Menyediakan penjanaan, penyahkodan dan pengesahan token JWT, memudahkan pengesahan Web. |
| [Penapis HTTP Token TokenHttpFilter](https://github.com/NewLifeX/X/blob/master/Doc/令牌HTTP过滤器TokenHttpFilter.md) | Menyuntik token secara automatik ke dalam permintaan HTTP, memintas 401/403 untuk pembaharuan automatik. |

</details>

<details>
<summary><b>Rangkaian</b> (13)</summary>

| Ciri | Keistimewaan Utama |
| --- | --- |
| [Pelayan Rangkaian NetServer](https://newlifex.com/core/netserver) | Pelayan soket domain TCP/UDP/Unix berprestasi tinggi yang mengenkapsulasi sesi dan pengendalian data. |
| [Klien Rangkaian NetClient](https://github.com/NewLifeX/X/blob/master/Doc/网络客户端NetClient.md) | Klien rangkaian TCP/UDP/Unix bersatu yang memudahkan sambungan dan penghantaran/penerimaan. |
| [Mesej IMessage](https://github.com/NewLifeX/X/blob/master/Doc/消息IMessage.md) | Kontrak mesej permintaan-respons yang membawa semantik arah dan baca/tulis bingkai. |
| [Timbunan Protokol Mesej MessagePump](https://github.com/NewLifeX/X/blob/dev/Doc/消息协议栈.md) | Timbunan tunggal pam bingkai + codec tanpa keadaan yang menyokong badan bingkai penstriman besar dan tekanan balik. |
| [Saluran Paip Data Pipe](https://github.com/NewLifeX/X/blob/dev/Doc/数据管道Pipe.md) | Saluran paip data tanpa salinan yang sejajar dengan bentuk System.IO.Pipelines. |
| [Protokol Pertukaran Mesej Jauh Ringkas SRMP](https://newlifex.com/core/srmp) | Protokol RPC ringan yang menyokong serialisasi binari dan pengangkutan UDP. |
| [Pengimbangan Beban dan Failover LoadBalancer](https://github.com/NewLifeX/X/blob/master/Doc/负载均衡与故障转移LoadBalancer.md) | Menyediakan tiga strategi penjadualan berbilang nod: Failover, pengundian dan perlumbaan. |
| [Klien HTTP ApiHttpClient](https://newlifex.com/core/api_http) | Berasaskan pembalut HttpClient, memudahkan pemanggilan dan pengendalian API Web. |
| [Pelayan HTTP HttpServer (Peranti Terbenam)](https://newlifex.com/core/httpserver) | Pelayan Http ringan yang menyokong saluran paip middleware, penghalaan berparameter dan penyampaian fail statik. |
| [Muat Turun Rangkaian WebClientX](https://newlifex.com/core/webclient) | WebClient dipertingkat yang menyokong muat turun berbilang benang dan boleh disambung semula. |
| [Pelayan WebSocket (alat berkuasa untuk pemberitahuan downlink IoT)](https://newlifex.com/core/websocket) | Pelayan WebSocket berprestasi tinggi yang sesuai untuk tolakan mesej IoT. |
| [Komunikasi Dua Hala WebSocket](https://github.com/NewLifeX/X/blob/master/Doc/WebSocket双向通信.md) | Memperkenalkan amalan untuk jabat tangan, pengendalian bingkai, degupan jantung dan penutupan sambungan. |
| [Klien Storan Fail EasyClient](https://github.com/NewLifeX/X/blob/master/NewLife.Core/IO/EasyClient.cs) | Klien storan fail HTTP untuk EasyIO atau OSS. |

</details>

> RPC (`ApiServer`/`ApiClient`) telah berpindah ke [NewLife.Remoting](https://www.nuget.org/packages/NewLife.Remoting).

## Peta Ekosistem

NewLife ialah ekosistem berlapis yang terdiri daripada projek sumber terbuka berversi secara bebas. Peta di bawah dikongsi secara verbatim oleh setiap repositori NewLife; setiap projek memaut ke repositorinya dan pakej NuGet utamanya.

| Projek | Fungsi | Muat Turun |
| --- | --- | --- |
| **Asas** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Pengelogan, konfigurasi, cache, rangkaian, serialisasi, penjadualan dan penjejakan APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware data: jadual tunggal pada skala puluhan bilion, penserpihan automatik, pemisahan baca-tulis, 10+ pangkalan data. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Pustaka rangkaian berprestasi tinggi: 1.77 juta pps / 14.5 Gbps pada satu mesin (TCP 1KB, 2026-10), 4 juta sambungan TCP jangka panjang. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Komunikasi protokol dan rangka kerja RPC untuk aplikasi klien/pelayan dan peranti IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Memasang aplikasi .NET sebagai daemon OS: perkhidmatan Windows dan systemd Linux. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Templat projek `dotnet new` untuk projek konsol, web, API, perkhidmatan, data dan IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Data & Pemesejan** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Klien Redis dengan kependaman mikrosaat, berjuta operasi/s dan baris gilir mesej terbina dalam. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Klien RocketMQ terurus sepenuhnya untuk Apache RocketMQ dan Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Klien dan pelayan MQTT, termasuk kesambungan Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Pangkalan data hibrid dalam C#: terbenam atau berangkaian, relasional, siri masa, baris gilir mesej dan KV dalam satu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Pemacu MySql dan lapisan pembantu yang dibina di atas timbunan data NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Pemacu ADO.NET TDengine terurus sepenuhnya dengan pengangkutan REST, WebSocket dan RPC asli, tanpa kebergantungan asli. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Pemacu ADO.NET Presto/Trino C# tulen tanpa kebergantungan pihak ketiga dan integrasi ORM XCode. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & Teragih** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Rangka kerja platform pentadbir pantas: kebenaran, SSO, pelayan OAuth dan perancah CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Contoh bahagian hadapan terpisah untuk Cube: bahagian belakang WebAPI dengan Swagger serta klien React, Vue dan Blazor. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Platform perkhidmatan teragih: pengurusan nod, APM, pusat konfigurasi, pendaftaran dan pusat pelepasan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Platform penjadualan tugas teragih dan data masa nyata dengan penserpihan, cubaan semula dan backfill. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI & Penglihatan** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Klien bersatu untuk 46 penyedia LLM serta ChatAI, aplikasi sembang web sedia guna. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Asas pengimejan terurus sepenuhnya: model piksel, kontrak codec, lukisan dan metadata tanpa kebergantungan asli. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Algoritma penglihatan: OCR, kod bar, pengesanan objek dan pengecaman wajah di atas NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Pembelajaran mesin jadual untuk .NET: tukar jadual pangkalan data dan helaian Excel menjadi model ramalan dan pengelasan yang boleh diguna pakai. | — |
| **Industri & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Pustaka piawai IoT yang mentakrifkan kontrak protokol dan abstraksi peranti. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Pelaksanaan Modbus TCP/RTU/ASCII di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Protokol PLC Siemens di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Protokol PLC Omron di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Protokol PLC Mitsubishi Melsec di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Pemacu komunikasi PLC Schneider yang dibina di atas Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Klien OPC untuk capaian data industri. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Timbunan protokol automasi bangunan BACnet. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Protokol luas kawasan berkuasa rendah LoRaWAN untuk kesambungan IoT jarak jauh. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Platform IoT sumber terbuka ringan dengan pengurusan gerbang dan peranti. | — |
| **Telematik Kenderaan** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Protokol kedudukan kenderaan JT/T 808: 70+ badan mesej, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protokol platform-ke-platform JT/T 809 untuk pihak berkuasa pengangkutan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Video dalam kenderaan JT/T 1078: penghuraian RTP, remux FLV/fMP4 dan penstriman langsung. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Komponen Domain** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Satu pakej untuk Excel, Word, PPT, PDF dan 15+ format dokumen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Audio merentas platform: codec, I/O peranti, DSP, kontena dan penstriman. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Codec video, format kontena, pemprosesan bingkai dan penstriman. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Antara muka bersatu untuk Baidu, AMap, Tencent dan Tianditu dengan geokod dan penukaran koordinat. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Geolokasi IPv4 dengan pangkalan data terpeta memori luar talian dan API dalam talian sebagai sandaran. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Pustaka pengenalpastian cuti China dan hari bekerja larasan dengan data tahunan terbina dalam dan sokongan perayaan lunar, sepenuhnya luar talian. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Alat & Produk** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Kotak alat pembangun: rangkaian, port bersiri, kripto, regex, Modbus dan MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Sambungan ujian unit: kelas asas ujian, ujian dipacu data dan pembantu suntikan kebergantungan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Sistem pengurusan kod sumber Git yang dihoskan sendiri. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Memasang runtime .NET yang sepadan secara automatik apabila dilancarkan daripada hos lama. | — |

> Lencana menunjukkan pakej utama setiap projek; pakej tema, sambungan dan satelit disenaraikan pada halaman NuGet masing-masing. 30+ pakej yang tidak disenaraikan di sini (FTP, sambungan Office, pemacu protokol dan banyak lagi) tersedia di bawah [organisasi NewLifeX](https://github.com/NewLifeX) dan di [newlifex.com](https://newlifex.com).

## Dokumentasi

### Panduan

- [Kandungan Pustaka Teras](https://github.com/NewLifeX/X/blob/master/Doc/核心库目录.md): indeks artikel komponen teras, dikumpulkan mengikut modul
- [Analisis Keserasian AOT](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md): skop NativeAOT, kesimpulan yang diukur (smoke <!--aot-smoke:start-->31/31<!--aot-smoke:end-->), matriks RID dan sempadan yang diketahui
- [Penyetempatan](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md): bahasa yang disokong dan penggunaan asas
- [Seni bina mudah alih](https://github.com/NewLifeX/X/blob/dev/Doc/移动端技术架构.md): timbunan mudah alih .NET, pemilihan rangka kerja UI, pembungkusan APK dan nota AOT
- [Contoh](https://github.com/NewLifeX/X/tree/master/Samples): contoh konsol, perkhidmatan, Http, IoT dan mudah alih

### Nota pelepasan

- [ChangeLog.md](https://github.com/NewLifeX/X/blob/master/ChangeLog.md): sejarah versi

## Menyumbang

### Bina dan uji

Penyelesaian ini boleh dibuka dalam Visual Studio (keluaran terkini) dan juga dibina dengan .NET CLI; fail projek sengaja dikekalkan ringkas supaya klon baharu boleh dibina terus tanpa persediaan tambahan.

```bash
dotnet build NewLife.Core/NewLife.Core.csproj -c Release
dotnet test XUnitTest.Core -c Release
```

- Larian selari penuh: `Tools/Scripts/run-tests.ps1` (selari berbilang hos, pengawal tamat masa dan ringkasan trx)
- Smoke NativeAOT: `AotSmoke/`, CI dalam `.github/workflows/aot.yml`
- Penanda aras: `Benchmark/` (BenchmarkDotNet)

### Susun atur repositori

| Direktori | Keterangan |
| --- | --- |
| `NewLife.Core/` | Sumber pustaka teras (pengelogan, rangkaian, cache, serialisasi, …) |
| `NewLife.Core.SourceGenerator/` | Penjana sumber yang dihantar sebagai `analyzers/` di dalam pakej |
| `Doc/` | Dokumen keupayaan dan indeks artikel |
| `Samples/` | Contoh konsol / perkhidmatan / Http / IoT / mudah alih |
| `Benchmark/` | Penanda aras prestasi BenchmarkDotNet |
| `XUnitTest.Core/` | Ujian unit utama (net8.0 / net9.0 / net10.0 / net11.0 and their `-windows` variants) | |
| `XUnitTest.Compat/`, `XUnitTest.Net6/` | Ujian keserasian merentas versi |
| `AotSmoke/` | Projek smoke NativeAOT |

### Pelepasan

Tolak tag berawalan `v` (contohnya `v12.1.2026.1201`) untuk mencetuskan `.github/workflows/publish.yml`. Aliran kerja itu membungkus pakej, menerbitkannya ke NuGet.org dan GitHub Packages, serta mencipta GitHub Release yang notanya diambil daripada bahagian `ChangeLog.md` yang sepadan (aset termasuk nupkg dan snupkg). Larian manual hanya menerbitkan pakej dan tidak mencipta Release.

### Dokumen pembangunan

Direktori `Doc/` menyimpan set dokumentasi keupayaan yang mencerminkan kod: keperluan → penjejakan ciri → seni bina. Dokumen-dokumen ini ditulis dalam bahasa Cina.

- [Keperluan](https://github.com/NewLifeX/X/blob/master/Doc/需求文档.md): visi, matlamat teras dan keperluan fungsi
- [Senarai Ciri](https://github.com/NewLifeX/X/blob/master/Doc/功能清单.md): status pelaksanaan, ujian dan komen bagi setiap ciri
- [Reka Bentuk Seni Bina](https://github.com/NewLifeX/X/blob/master/Doc/架构设计.md): lapisan, komponen dan keputusan reka bentuk utama

### Maklum balas

- Sebelum menghantar, pastikan `dotnet build` dan ujian unit berkaitan lulus; ikuti konvensyen repositori untuk gaya kod dan mesej commit.
- Laporkan pepijat dan cadangan melalui [Issue](https://github.com/NewLifeX/X/issues); Star dan PR dialu-alukan.

## Pasukan

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Ditubuhkan pada 2002, pasukan NewLife telah menghabiskan lebih dua dekad dalam ekosistem .NET dan IoT, menyelia hampir 100 projek sumber terbuka (44 daripadanya teras kepada peta ini), dan menyampaikan penyelesaian perisian serta perkakasan bersepadu untuk industri tenaga, logistik, penjagaan kesihatan, kawalan industri dan internet. Kami berpegang pada moto "ilmu tiada pangkat — penguasaan meraih penghormatan".

Komponen sumber terbuka telah dimuat turun <!--nuget-total:start-->6.48M<!--nuget-total:end--> kali daripada NuGet (seluruh ekosistem, setakat 2026-10).

Laman web: https://newlifex.com · Organisasi sumber terbuka: https://github.com/NewLifeX

<details>
<summary>Akaun Rasmi WeChat: 智能大石头 (imbas untuk mengikuti)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Lesen

Projek ini dilesenkan di bawah [MIT](https://github.com/NewLifeX/X/blob/master/LICENSE); sijil strong-name `newlife.snk` diterbitkan supaya anda boleh membina dan menggantikan assembly sendiri, dan sumbernya boleh diubah suai serta diedarkan semula tanpa atribusi.

> Jika projek ini membantu anda, dialu-alukan untuk memberi Star, berkongsi dengan pasukan anda atau memberikan cadangan penambahbaikan melalui Issue/PR.
