# NewLife.Core - Çekirdek Kitaplığı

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

**NewLife.Core**, NewLife ekosisteminin temelidir: günlük kaydı, yapılandırma, önbellek, ağ, serileştirme, zamanlama, nesne kapsayıcısı ve APM izleme için tek bir paket. NativeAOT'a hazırdır, çalışma zamanı iletilerini <!--locale-count:start-->31<!--locale-count:end--> dilde sunar, net45'ten net11.0'a kadar 13 çerçeveyi hedefler ve XCode, Cube, Redis, Stardust ile 30'dan fazla kardeş projeye güç verir.

Çekirdek kitaplık öğreticisi: [https://newlifex.com/core](https://newlifex.com/core)  

> ⚠️ Bu çeviri geride kalabilir; geçerli olan [İngilizce README](README.md) sürümüdür.

**İçindekiler**: [Hızlı Başlangıç](#hızlı-başlangıç) · [Neden NewLife.Core](#neden-newlifecore) · [Temel Özellikler](#temel-özellikler) · [Ekosistem Haritası](#ekosistem-haritası) · [Belgeler](#belgeler) · [Katkıda Bulunma](#katkıda-bulunma) · [Ekip](#ekip) · [Lisans](#lisans)

## Hızlı Başlangıç

### Kurulum

```bash
dotnet add package NewLife.Core
```

### Minimal örnek

```csharp
using NewLife.Caching;
using NewLife.Log;

XTrace.UseConsole();                    // console log (also writes to file)
XTrace.WriteLine("Hello NewLife");

var cache = new MemoryCache();          // in-memory cache
cache.Set("key", "value", 60);          // expires in 60 seconds
var value = cache.Get<String>("key");   // read back
```

### Şablon iskeleti

NewLife bileşenlerini hızlıca deneyimlemek için aşağıdaki komutları bir komut satırında çalıştırın:

```
dotnet new install NewLife.Templates
dotnet new nconsole --name test
cd test
dotnet run
```

### Platform desteği

| Öğe | Kapsam |
| --- | --- |
| Hedef çerçeveler | Tek pakette 13: net45, net461, net462, netstandard2.0, netstandard2.1, net6.0, net6.0-windows, net8.0, net8.0-windows, net10.0, net10.0-windows, net11.0, net11.0-windows |
| İşletim sistemi ve mimari | Windows, Linux, macOS, Android, iOS; x64, x86, arm64, arm, loongarch64, riscv64, s390x |
| NativeAOT | <!--aot-scenarios:start-->31<!--aot-scenarios:end--> temel senaryo ölçüldü; çoklu RID CI duman matrisi (win-x64, linux-x64, linux-arm64 ve linux-loongarch64 engelleyici kapılardır). Eklentiler ve betik oluşturma tasarım gereği AOT uyumlu değildir — bkz. [AOT Uyumluluk Analizi](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md) |
| Çalışma zamanı yerelleştirmesi | <!--locale-count:start-->31<!--locale-count:end--> yerleşik yerel ayar; günlük ve özel durum iletileri çağrı noktaları değiştirilmeden çalışma zamanında yerelleştirilir (bkz. [Yerelleştirme](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md)) |
| Eski çerçeveler | net40: `dotnet add package NewLife.Core --version 10.10.2024.801-net40` (net40/net45/net461); net20: `--version 10.10.2024.701-net20` (yalnızca net20). Ana hattı takip etmeyen, 2024-08 tarihli dondurulmuş derlemeler. |

## Neden NewLife.Core

- **Ortak altyapı için tek paket**: günlük kaydı, yapılandırma, önbellek, ağ, serileştirme, zamanlama, nesne kapsayıcısı ve DI — tek bir başvuru yeterlidir.
- **Geniş kapsam, modern çalışma zamanı**: tek pakette 13 hedef çerçeve (net45 → net11.0, Windows varyantları dahil), çekirdek yolda NativeAOT'a hazır ve çalışma zamanı iletileri <!--locale-count:start-->31<!--locale-count:end--> dile yerelleştirilmiş — eski sistemler ve yeni projeler için aynı API.
- **Ekosistem ölçeğinde kanıtlanmış**: aynı temel, XCode'u (10 milyar satırlık tek tablolar), Net'i (1,77M pps / 14,5 Gbps, TCP 1KB), Redis'i ve Stardust'ı (on milyarlarca kayıt) çalıştırır.
- **Ölçülü bağımlılıklar, esnek lisans**: yalnızca BCL ve Microsoft uyumluluk paketleri; MIT, bu nedenle değiştirip yeniden markalayabilirsiniz (bkz. [Lisans](#lisans)).

## Temel Özellikler

<details>
<summary><b>Temel Uzantılar</b> (10)</summary>

| Özellik | Temel Nitelikler |
| --- | --- |
| [Tür Dönüştürme Aracı Utility](https://newlifex.com/core/utility) | Çeşitli biçimleri ve özel durum işlemeyi destekleyen verimli tür dönüştürme sağlar. |
| [Dize Uzantıları StringHelper](https://newlifex.com/core/string_helper) | Kısaltma, kodlama ve biçimlendirme gibi çeşitli dize işlemlerini içerir. |
| [Yol Uzantıları PathHelper](https://newlifex.com/core/path_helper) | Kodun platformlar arası uyumluluğu için birden çok yol biçimini akıllıca işler. |
| [Veri Uzantıları IOHelper](https://newlifex.com/core/io_helper) | IO işlemlerini optimize eder; veri akışları ile bayt dizileri arasında verimli dönüşüm sağlar. |
| [Süreç Uzantıları ProcessHelper](https://newlifex.com/core/process_helper) | Süreç bilgilerini almak ve yönetmek için pratik yöntemlerle süreç işlemlerini basitleştirir. |
| [Çalışma Zamanı Bilgileri Runtime](https://newlifex.com/core/runtime) | Uygulamanın çalışma zamanı bilgilerini almak için basit yöntemler sunar; hata ayıklamayı ve tanılamayı kolaylaştırır. |
| [Tek Kullanımlık DisposeBase](https://newlifex.com/core/disposebase) | Bellek ve kaynak sızıntılarını etkili biçimde önleyen standart bir kaynak serbest bırakma deseni sağlar. |
| [Yansıma Uzantıları Reflect](https://newlifex.com/core/reflect) | Nesne üyelerini hızlıca okumak ve yazmak için yüksek performanslı yansıma araçları. |
| [Güvenlik Uzantıları SecurityHelper](https://newlifex.com/core/security_helper) | RSA/AES/DES/MD5 ve diğer şifreleme ile şifre çözme algoritmalarını entegre ederek güvenlik işlemlerini basitleştirir. |
| [Enlem/Boylam Karması GeoHash](https://newlifex.com/core/geo_hash) | Yakındaki konumları aramak için enlem ve boylamı dizelere kodlar. |

</details>

<details>
<summary><b>Günlük Kaydı ve İzleme</b> (2)</summary>

| Özellik | Temel Nitelikler |
| --- | --- |
| [Günlük Kaydı ILog](https://newlifex.com/core/log) | Birden çok günlük çıktısı yöntemini destekler ve güçlü zaman uyumsuz yazma sunar. |
| [İzleme ITracer](https://newlifex.com/core/tracer) | Stardust platformuyla entegrasyon desteği sunan güçlü APM performans izleme. |

</details>

<details>
<summary><b>Zamanlama</b> (3)</summary>

| Özellik | Temel Nitelikler |
| --- | --- |
| [Gelişmiş Zamanlayıcı TimerX](https://newlifex.com/core/timerx) | Cron zamanlamasını ve zaman uyumsuz periyodik yürütmeyi destekleyen yüksek hassasiyetli zamanlayıcı. |
| [Cron İfadeleri](https://newlifex.com/core/cron) | Saniye düzeyinde eşleştirme sunan Linux Cron benzeri zamanlanmış görevler sağlar. |
| [Zaman Sağlayıcısı TimeProvider](https://newlifex.com/core/timerx_timeprovider) | Birleşik zaman soyutlaması ve yüksek hassasiyetli geçen süre hesabı; sürümler arası uyumluluk için kullanışlıdır. |

</details>

<details>
<summary><b>Yapılandırma Sistemi</b> (4)</summary>

| Özellik | Temel Nitelikler |
| --- | --- |
| [Yapılandırma Sistemi Config](https://newlifex.com/core/config) | Birden çok biçimi, birden çok kaynağı ve sıcak yeniden yüklemeyi destekleyen birleşik yapılandırma çerçevesi. |
| [Yapılandırma Sağlayıcısı IConfigProvider](https://github.com/NewLifeX/X/blob/master/Doc/配置提供者IConfigProvider.md) | Geri çağırmaları ve yapılandırma düğümü modelini destekleyen birleşik yapılandırma arabirimi. |
| [Çekirdek Yapılandırma Setting](https://newlifex.com/core/setting) | Çekirdek bileşen yapılandırmasını yönetir; günlük kaydı ve ağ gibi temel davranışları denetler. |
| [Sistem Yapılandırması SysConfig](https://newlifex.com/core/sysconfig) | Uygulama sistem yapılandırmasını yönetir; yerel, dağıtık ve şifreli yapılandırmayı destekler. |

</details>

<details>
<summary><b>Serileştirme</b> (7)</summary>

| Özellik | Temel Nitelikler |
| --- | --- |
| [Json Serileştirme](https://newlifex.com/core/json) | Çeşitli karmaşık senaryolarda serileştirmeyi destekleyen yüksek performanslı Json aracı. |
| [Xml Serileştirme](https://newlifex.com/core/xml) | Nesneler ile XML arasında dönüşümü destekleyen XML serileştirme ve serileştirme kaldırma sağlar. |
| [İkili Serileştirme](https://newlifex.com/core/binary) | Karmaşık nesne grafiklerini ve sürüm denetimini destekleyen yüksek performanslı ikili serileştirme. |
| [Gelişmiş İkili Serileştirme](https://newlifex.com/core/advanced_binary) | Protokol iletileri boyunca sıfır ayırmalı kodlama ve kod çözme için gelişmiş kılavuz. |
| [Csv Ayrıştırıcı CsvFile](https://newlifex.com/core/csv_file) | Özel ayırıcıları ve veri bağlamayı destekleyen hızlı CSV dosyası okuma ve yazma. |
| [Csv Veritabanı CsvDb](https://newlifex.com/core/csv_db) | CSV dosyalarını veritabanı olarak kullanır; temel oluşturma, okuma, güncelleme ve silme işlemlerini destekler. |
| [Hafif Excel Okuyucu ExcelReader](https://newlifex.com/core/excel_reader) | Office bağımlılığı olmadan Excel'i hızla okur; büyük veri hacimlerini destekler. |

</details>

<details>
<summary><b>Önbellek</b> (7)</summary>

| Özellik | Temel Nitelikler |
| --- | --- |
| [Birleşik Önbellek Arabirimi ICache](https://newlifex.com/core/icache) | Standart önbellek işlemlerini tanımlar; bellek ve Redis gibi birden çok uygulama sunar. |
| [Önbellek Mimarisi ICacheProvider](https://newlifex.com/core/icacheprovider) | ICache örneklerini yönetir ve sunar; birden çok önbelleğin bir arada bulunmasını destekler. |
| [Bellek Önbelleği MemoryCache](https://newlifex.com/core/memory_cache) | Süre sonu ve kapasite ilkelerini destekleyen yüksek performanslı bağımsız bellek önbelleği. |
| [Nesne Havuzu ObjectPool](https://newlifex.com/core/object_pool) | Pahalı nesneleri yeniden kullanarak performansı artırır ve GC baskısını azaltır. |
| [Nesne Havuzu Pool](https://github.com/NewLifeX/X/blob/master/Doc/对象池Pool.md) | GC baskısını azaltan, CAS tabanlı yüksek performanslı genel amaçlı nesne havuzu. |
| [Dağıtık Önbellek NewLife.Redis](https://newlifex.com/core/redis) | Birden çok veri yapısını destekleyen Redis tabanlı dağıtık önbellek uygulaması. |
| [Vektör Deposu IVectorStore](https://github.com/NewLifeX/X/blob/master/NewLife.Core/Data/IVectorStore.cs) | Top-K benzerlik aramasını destekleyen vektör koleksiyonu yönetim arabirimi; yapay zeka uygulamaları için vektör erişim altyapısı sunar. |

</details>

<details>
<summary><b>Yüksek Performanslı Tamponlar</b> (7)</summary>

| Özellik | Temel Nitelikler |
| --- | --- |
| [Veri Paketi IPacket](https://newlifex.com/core/packet) | Sıfır kopyalı dilimleme ve zincirleme paketler için çekirdek veri paketi arabirimi. |
| [Tamponlar](https://newlifex.com/core/buffers) | Span ve havuzlu yazıcılar gibi bileşenleri bir araya getiren yüksek performanslı tampon işlemleri kitaplığı. |
| [Havuzlu Yazıcı PooledByteBufferWriter](https://newlifex.com/core/pooled_byte_buffer_writer) | Dinamik büyümeyi destekleyen ArrayPool tabanlı havuzlu tampon yazıcısı. |
| [Span Okuyucu SpanReader](https://newlifex.com/core/span_reader) | Küçük/büyük endian desteğiyle sıfır ayırmalı yüksek performanslı ikili akış ayrıştırıcısı. |
| [Span Yazıcı SpanWriter](https://newlifex.com/core/span_writer) | Küçük/büyük endian desteğiyle sıfır ayırmalı yüksek performanslı ikili veri yazıcısı. |
| [Span Yardımcıları SpanHelper](https://newlifex.com/core/span_helper) | Bellek işlemlerini basitleştiren Span/ReadOnlySpan uzantı yöntemleri koleksiyonu. |
| [Dizi Okuyucu SequenceReader](https://github.com/NewLifeX/X/blob/dev/Doc/序列读取器SequenceReader.md) | Segmentler arası sıralı okuyucu (eski çerçeveler için yamalarla tamamlanmış; 13 TFM'nin tamamında kullanılabilir). |

</details>

<details>
<summary><b>Uygulama Çerçevesi</b> (15)</summary>

| Özellik | Temel Nitelikler |
| --- | --- |
| [Nesne Kapsayıcısı ObjectContainer](https://newlifex.com/core/object_container) | Birden çok yaşam süresini ve enjeksiyon desenini destekleyen hafif bağımlılık enjeksiyonu. |
| [Hafif Uygulama Konağı Host](https://newlifex.com/core/host) | Uzun süre çalışan arka plan hizmetlerini kolayca oluşturmak için uygulama barındırmayı basitleştirir. |
| [Eklenti Çerçevesi IPlugin](https://newlifex.com/core/plugin) | Modüler uygulama geliştirme için standart bir eklenti yönetim mekanizması sağlar. |
| [Paralel Model Actor](https://newlifex.com/core/actor) | İleti kuyruğu işleme yoluyla verimi artıran basitleştirilmiş eşzamanlı programlama modeli. |
| [Ertelenmiş Kuyruk DeferredQueue](https://github.com/NewLifeX/X/blob/master/Doc/延迟队列DeferredQueue.md) | Yüksek sıklıktaki değişiklikleri toplar ve toplu olarak kalıcılaştırarak yazma çoğalmasını azaltır. |
| [Olay Veriyolu EventBus](https://github.com/NewLifeX/X/blob/master/Doc/事件总线EventBus.md) | Konu yönlendirmesini ve kuyruk tarzı iletileri destekleyen süreç içi olay dağıtımı. |
| [Zayıf Başvuru Temsilcisi WeakAction](https://newlifex.com/core/weak_action) | Olay aboneliklerinin bellek sızıntısı sorununu çözer ve güvenli olay işlemeyi mümkün kılar. |
| [Betik Motoru ScriptEngine](https://newlifex.com/core/script_engine) | Dinamik C# derlemesini ve yürütmesini destekleyerek esnek betik genişletilebilirliği sunar. |
| [Sıkıştırma ve Açma](https://newlifex.com/core/compression) | Birden çok sıkıştırma algoritmasını entegre eder ve veri sıkıştırma için birleşik bir arabirim sağlar. |
| [Arşiv Sıkıştırma Tar ve 7Zip](https://github.com/NewLifeX/X/blob/master/Doc/压缩归档Tar与7Zip.md) | Tar/Tar.Gz ve 7Zip için gelişmiş arşiv sıkıştırma kullanımını kapsar. |
| [Makine Bilgileri MachineInfo](https://newlifex.com/core/machine_info) | Windows ve Linux sistemlerini destekleyerek kapsamlı donanım bilgileri alır. |
| [Pinyin Kitaplığı PinYin](https://newlifex.com/core/pinyin) | Tam ve kısaltılmış yazımı destekleyen, üstün performanslı verimli Çince karakter-Pinyin kitaplığı. |
| [Veri Tablosu DbTable](https://newlifex.com/core/dbtable) | Rahat veri işleme ve analiz için bellek içi veri tablosu. |
| [Sayfalama Parametresi PageParameter](https://newlifex.com/core/page_parameter) | Web ve API gibi çeşitli senaryolarda sayfalamayı destekleyen sayfalama mantığını kapsar. |
| [Snowflake Algoritması Snowflake](https://newlifex.com/core/snow_flake) | Yüksek eşzamanlılık altında kimlik benzersizliğini garanti eden dağıtık benzersiz kimlik üretim algoritması. |

</details>

<details>
<summary><b>Güvenlik ve Belirteçler</b> (3)</summary>

| Özellik | Temel Nitelikler |
| --- | --- |
| [Dağıtık Dijital İmza Belirteci TokenProvider](https://newlifex.com/core/token_provider) | Dağıtık belirteçler üretir ve doğrular; birden çok düğüm arasında güvenliği sağlar. |
| [Web Genel Belirteci JwtBuilder](https://newlifex.com/core/jwt) | JWT belirteçlerinin üretimi, çözümlenmesi ve doğrulanmasını sağlayarak Web kimlik doğrulamayı basitleştirir. |
| [Belirteç HTTP Filtresi TokenHttpFilter](https://github.com/NewLifeX/X/blob/master/Doc/令牌HTTP过滤器TokenHttpFilter.md) | HTTP isteklerine otomatik olarak belirteç ekler; otomatik yenileme için 401/403 yanıtlarını yakalar. |

</details>

<details>
<summary><b>Ağ</b> (13)</summary>

| Özellik | Temel Nitelikler |
| --- | --- |
| [Ağ Sunucusu NetServer](https://newlifex.com/core/netserver) | Oturumları ve veri işlemeyi kapsayan yüksek performanslı TCP/UDP/Unix alan soketi sunucusu. |
| [Ağ İstemcisi NetClient](https://github.com/NewLifeX/X/blob/master/Doc/网络客户端NetClient.md) | Bağlantı ile gönderme/alma işlemlerini basitleştiren birleşik TCP/UDP/Unix ağ istemcisi. |
| [İleti IMessage](https://github.com/NewLifeX/X/blob/master/Doc/消息IMessage.md) | Yön anlamı ve çerçeve okuma/yazma taşıyan istek-yanıt ileti sözleşmesi. |
| [İleti Protokol Yığını MessagePump](https://github.com/NewLifeX/X/blob/dev/Doc/消息协议栈.md) | Büyük akış çerçeve gövdelerini ve geri basıncı destekleyen çerçeve pompası + durumsuz kodek tek yığını. |
| [Veri Boru Hattı Pipe](https://github.com/NewLifeX/X/blob/dev/Doc/数据管道Pipe.md) | System.IO.Pipelines biçimiyle uyumlu sıfır kopyalı veri boru hattı. |
| [Basit Uzak İleti Değişim Protokolü SRMP](https://newlifex.com/core/srmp) | İkili serileştirmeyi ve UDP aktarımını destekleyen hafif RPC protokolü. |
| [Yük Dengeleme ve Yük Devretme LoadBalancer](https://github.com/NewLifeX/X/blob/master/Doc/负载均衡与故障转移LoadBalancer.md) | Üç çok düğümlü zamanlama stratejisi sunar: Yük devretme, yoklama ve yarış. |
| [HTTP İstemcisi ApiHttpClient](https://newlifex.com/core/api_http) | HttpClient sarmalayıcısına dayanır; Web API'lerinin çağrılmasını ve işlenmesini basitleştirir. |
| [HTTP Sunucusu HttpServer (Gömülü Cihazlar)](https://newlifex.com/core/httpserver) | Ara yazılım boru hatlarını, parametreli yönlendirmeyi ve statik dosya sunumunu destekleyen hafif HTTP sunucusu. |
| [Ağ İndirme WebClientX](https://newlifex.com/core/webclient) | Çok iş parçacıklı ve kaldığı yerden devam eden indirmeleri destekleyen gelişmiş WebClient. |
| [WebSocket Sunucusu (IoT aşağı yönlü bildirimler için güçlü bir araç)](https://newlifex.com/core/websocket) | IoT ileti gönderimi için uygun yüksek performanslı WebSocket sunucusu. |
| [WebSocket Çift Yönlü İletişim](https://github.com/NewLifeX/X/blob/master/Doc/WebSocket双向通信.md) | El sıkışma, çerçeve işleme, kalp atışı ve bağlantı kapatma uygulamalarını tanıtır. |
| [Dosya Depolama İstemcisi EasyClient](https://github.com/NewLifeX/X/blob/master/NewLife.Core/IO/EasyClient.cs) | EasyIO veya OSS için HTTP dosya depolama istemcisi. |

</details>

> RPC (`ApiServer`/`ApiClient`) [NewLife.Remoting](https://www.nuget.org/packages/NewLife.Remoting) paketine taşındı.

## Ekosistem Haritası

NewLife, bağımsız olarak sürümlenen açık kaynak projelerden oluşan katmanlı bir ekosistemdir. Aşağıdaki harita her NewLife deposunda birebir paylaşılır; her proje kendi deposuna ve birincil NuGet paketine bağlantı verir.

| Proje | Ne yapar | İndirmeler |
| --- | --- | --- |
| **Temel** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Günlük kaydı, yapılandırma, önbellek, ağ, serileştirme, zamanlama ve APM izleme. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Veri ara yazılımı: on milyarlar ölçeğinde tek tablolar, otomatik parçalama, okuma-yazma ayrımı, 10'dan fazla veritabanı. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Yüksek performanslı ağ kitaplığı: tek makinede 1,77M pps / 14,5 Gbps (TCP 1KB, 2026-10), 4M uzun ömürlü TCP bağlantısı. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | İstemci/sunucu uygulamaları ve IoT cihazları için protokol iletişimi ve RPC çerçevesi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | .NET uygulamalarını işletim sistemi artalan süreçleri olarak yükler: Windows hizmetleri ve Linux systemd. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Konsol, web, API, hizmet, veri ve IoT projeleri için `dotnet new` proje şablonları. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Veri ve Mesajlaşma** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Mikrosaniye gecikmeli, saniyede milyonlarca işlem ve yerleşik ileti kuyrukları sunan Redis istemcisi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Apache RocketMQ ve Alibaba Cloud Message Queue için tamamen yönetilen RocketMQ istemcisi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Alibaba Cloud IoT bağlantısı dahil MQTT istemcisi ve sunucusu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | C# ile karma veritabanı: gömülü veya ağ üzerinden, ilişkisel, zaman serisi, ileti kuyruğu ve KV bir arada. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | NewLife veri yığını üzerine kurulu MySql sürücüsü ve yardımcı katmanı. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | REST, WebSocket ve yerel RPC aktarımları sunan, yerel bağımlılığı olmayan tamamen yönetilen TDengine ADO.NET sürücüsü. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Üçüncü taraf bağımlılığı olmayan saf C# Presto/Trino ADO.NET sürücüsü ve XCode ORM entegrasyonu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web ve Dağıtık** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Hızlı yönetim platformu çerçevesi: izinler, SSO, OAuth sunucusu ve CRUD iskeleti. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Cube için ayrıştırılmış ön uç örneği: Swagger'lı WebAPI arka ucu ile React, Vue ve Blazor istemcileri. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Dağıtık hizmet platformu: düğüm yönetimi, APM, yapılandırma merkezi, kayıt defteri ve sürüm merkezi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Parçalama, yeniden deneme ve geri doldurma ile dağıtık görev ve gerçek zamanlı veri zamanlama platformu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **Yapay Zeka ve Görü** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | 46 LLM sağlayıcısı için birleşik istemci ve kullanıma hazır bir web sohbet uygulaması olan ChatAI. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Tamamen yönetilen görüntüleme temeli: piksel modeli, kodek sözleşmeleri, çizim ve meta veriler, sıfır yerel bağımlılıkla. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Görü algoritmaları: NewLife.Imaging üzerinde OCR, barkodlar, nesne algılama ve yüz tanıma. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | .NET için tablosal makine öğrenmesi: veritabanı tablolarını ve Excel sayfalarını dağıtılabilir tahmin ve sınıflandırma modellerine dönüştürün. | — |
| **Endüstriyel ve IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Protokol sözleşmelerini ve cihaz soyutlamalarını tanımlayan IoT standart kitaplığı. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | NewLife.IoT üzerinde Modbus TCP/RTU/ASCII uygulaması. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | NewLife.IoT üzerinde Siemens PLC protokolü. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | NewLife.IoT üzerinde Omron PLC protokolü. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | NewLife.IoT üzerinde Mitsubishi Melsec PLC protokolü. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Modbus TCP üzerine kurulu Schneider PLC iletişim sürücüsü. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Endüstriyel veri erişimi için OPC istemcisi. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | BACnet bina otomasyonu protokol yığını. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Uzun menzilli IoT bağlantısı için LoRaWAN düşük güçlü geniş alan protokolü. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Ağ geçidi ve cihaz yönetimi sunan hafif açık kaynak IoT platformu. | — |
| **Araç Telematiği** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | JT/T 808 araç konumlandırma protokolü: 70'ten fazla ileti gövdesi, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Ulaştırma yetkilileri için JT/T 809 platformlar arası protokol. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T 1078 araç içi video: RTP ayrıştırma, FLV/fMP4 yeniden çoğullama ve canlı akış. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Alan Bileşenleri** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Excel, Word, PPT, PDF ve 15'ten fazla belge biçimi için tek paket. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Platformlar arası ses: kodekler, aygıt G/Ç, DSP, kapsayıcılar ve akış. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Video kodekleri, kapsayıcı biçimleri, çerçeve işleme ve akış. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Geokodlama ve koordinat dönüşümü ile Baidu, AMap, Tencent ve Tianditu üzerinde birleşik arabirim. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Çevrimdışı bellek eşlemeli veritabanı ve çevrimiçi API yedeği ile IPv4 coğrafi konumlandırma. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Yerleşik yıllık veriler ve ay festivali desteğiyle tamamen çevrimdışı çalışan Çin tatilleri ve telafi iş günleri tanımlama kitaplığı. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Araçlar ve Ürünler** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Geliştirici araç kutusu: ağ, seri bağlantı noktası, şifreleme, regex, Modbus ve MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Birim testi uzantıları: test temel sınıfları, veri odaklı testler ve bağımlılık enjeksiyonu yardımcıları. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Kendi barındırılan Git kaynak kodu yönetim sistemi. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Daha eski bir ana bilgisayardan başlatıldığında eşleşen .NET çalışma zamanını otomatik olarak yükler. | — |

> Rozetler her projenin birincil paketini gösterir; tema, uzantı ve uydu paketleri ilgili NuGet sayfalarında listelenir. Burada listelenmeyen 30'dan fazla paket (FTP, Office uzantıları, protokol sürücüleri ve daha fazlası) [NewLifeX kuruluşunda](https://github.com/NewLifeX) ve [newlifex.com](https://newlifex.com) adresinde mevcuttur.

## Belgeler

### Kılavuzlar

- [Çekirdek Kitaplık İçeriği](https://github.com/NewLifeX/X/blob/master/Doc/核心库目录.md): modüllere göre gruplandırılmış çekirdek bileşen makalelerinin dizini
- [AOT Uyumluluk Analizi](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md): NativeAOT kapsamı, ölçülen sonuçlar (duman testi <!--aot-smoke:start-->31/31<!--aot-smoke:end-->), RID matrisi ve bilinen sınırlar
- [Yerelleştirme](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md): desteklenen diller ve temel kullanım
- [Mobil mimari](https://github.com/NewLifeX/X/blob/dev/Doc/移动端技术架构.md): .NET mobil yığını, UI çerçevesi seçimi, APK paketleme ve AOT notları
- [Örnekler](https://github.com/NewLifeX/X/tree/master/Samples): konsol, hizmet, Http, IoT ve mobil örnekler

### Sürüm notları

- [ChangeLog.md](https://github.com/NewLifeX/X/blob/master/ChangeLog.md): sürüm geçmişi

## Katkıda Bulunma

### Derleme ve test

Çözüm Visual Studio'da (en son sürüm) açılır ve .NET CLI ile de derlenir; proje dosyaları bilinçli olarak sade tutulur, böylece yeni bir klon herhangi bir ek ayar olmadan derlenir.

```bash
dotnet build NewLife.Core/NewLife.Core.csproj -c Release
dotnet test XUnitTest.Core -c Release
```

- Tam paralel çalıştırma: `Tools/Scripts/run-tests.ps1` (çoklu ana bilgisayar paralelliği, zaman aşımı koruması ve trx özeti)
- NativeAOT duman testi: `AotSmoke/`, CI `.github/workflows/aot.yml` içinde
- Kıyaslamalar: `Benchmark/` (BenchmarkDotNet)

### Depo düzeni

| Dizin | Açıklama |
| --- | --- |
| `NewLife.Core/` | Çekirdek kitaplık kaynakları (günlük kaydı, ağ, önbellek, serileştirme, …) |
| `NewLife.Core.SourceGenerator/` | Paket içinde `analyzers/` olarak gönderilen kaynak oluşturucu |
| `Doc/` | Yetenek belgeleri ve makale dizini |
| `Samples/` | Konsol / hizmet / Http / IoT / mobil örnekler |
| `Benchmark/` | BenchmarkDotNet performans kıyaslamaları |
| `XUnitTest.Core/` | Ana birim testleri (net8.0 / net9.0 / net10.0 / net11.0 and their `-windows` variants) | |
| `XUnitTest.Compat/`, `XUnitTest.Net6/` | Sürümler arası uyumluluk testleri |
| `AotSmoke/` | NativeAOT duman testi projesi |

### Sürüm

`v` önekli bir etiket (örneğin `v12.1.2026.1201`) göndererek `.github/workflows/publish.yml` iş akışını tetikleyin. İş akışı paketi paketler, NuGet.org ve GitHub Packages'a yayımlar ve notları eşleşen `ChangeLog.md` bölümünden alınan bir GitHub Release oluşturur (varlıklar nupkg ve snupkg içerir). Manuel çalıştırma yalnızca paketleri yayımlar ve Release oluşturmaz.

### Geliştirme belgeleri

`Doc/` dizini kodu yansıtan bir yetenek belge seti barındırır: gereksinimler → özellik izleme → mimari. Bu belgeler Çince yazılmıştır.

- [Gereksinimler](https://github.com/NewLifeX/X/blob/master/Doc/需求文档.md): vizyon, temel hedefler ve işlevsel gereksinimler
- [Özellik Listesi](https://github.com/NewLifeX/X/blob/master/Doc/功能清单.md): her özelliğin uygulama, test ve açıklama durumu
- [Mimari Tasarım](https://github.com/NewLifeX/X/blob/master/Doc/架构设计.md): katmanlama, bileşenler ve temel tasarım kararları

### Geri bildirim

- Göndermeden önce `dotnet build` ve ilgili birim testlerinin geçtiğinden emin olun; kod stili ve commit iletileri için depo kurallarına uyun.
- Hataları ve önerileri [Issue](https://github.com/NewLifeX/X/issues) üzerinden bildirin; Star ve PR'lar memnuniyetle karşılanır.

## Ekip

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

2002 yılında kurulan NewLife ekibi, yirmi yılı aşkın süredir .NET ve IoT ekosistemi üzerinde çalışıyor, yaklaşık 100 açık kaynak projeyi (bunlardan 44'ü bu haritanın çekirdeğindedir) sürdürüyor ve enerji, lojistik, sağlık, endüstriyel kontrol ile internet sektörlerine yazılım ve donanım entegre çözümler sunuyor. “Öğrenmenin kıdemi olmaz — ustalık saygı kazandırır” sözüyle yaşıyoruz.

Açık kaynak bileşenleri NuGet'ten <!--nuget-total:start-->6.48M<!--nuget-total:end--> kez indirildi (ekosistem genelinde, 2026-10 itibarıyla).

Web sitesi: https://newlifex.com · Açık kaynak kuruluşu: https://github.com/NewLifeX

<details>
<summary>WeChat Resmi Hesabı: 智能大石头 (takip etmek için tarayın)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Lisans

Bu proje [MIT](https://github.com/NewLifeX/X/blob/master/LICENSE) lisansı altında lisanslanmıştır; `newlife.snk` güçlü ad sertifikası, derlemeleri kendiniz derleyip değiştirebilmeniz için yayımlanmıştır ve kaynaklar atıf yapılmadan değiştirilip yeniden dağıtılabilir.

> Bu proje size yardımcı oluyorsa, lütfen Star verin, ekibinizle paylaşın veya Issue/PR yoluyla iyileştirme önerileri sunun.
