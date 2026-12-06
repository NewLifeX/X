# NewLife.Core - Kernbibliotheek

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

**NewLife.Core** is de basis van het NewLife-ecosysteem: één pakket voor logboekregistratie, configuratie, caching, netwerken, serialisatie, planning, objectcontainer en APM-tracing. Het is NativeAOT-gereed, levert runtimemeldingen in <!--locale-count:start-->31<!--locale-count:end--> talen, ondersteunt 13 frameworks van net45 tot net11.0 en drijft XCode, Cube, Redis, Stardust en meer dan 30 zusterprojecten aan.

Handleiding voor de kernbibliotheek: [https://newlifex.com/core](https://newlifex.com/core)  

> ⚠️ Deze vertaling kan verouderd zijn; de [Engelse README](README.md) is de gezaghebbende versie.

**Inhoud**: [Snelstart](#snelstart) · [Waarom NewLife.Core](#waarom-newlifecore) · [Hoofdfuncties](#hoofdfuncties) · [Ecosysteemkaart](#ecosysteemkaart) · [Documentatie](#documentatie) · [Bijdragen](#bijdragen) · [Team](#team) · [Licentie](#licentie)

## Snelstart

### Installatie

```bash
dotnet add package NewLife.Core
```

### Minimaal voorbeeld

```csharp
using NewLife.Caching;
using NewLife.Log;

XTrace.UseConsole();                    // console log (also writes to file)
XTrace.WriteLine("Hello NewLife");

var cache = new MemoryCache();          // in-memory cache
cache.Set("key", "value", 60);          // expires in 60 seconds
var value = cache.Get<String>("key");   // read back
```

### Projectsjabloon

Voer de volgende opdrachten uit in een opdrachtregel om de NewLife-componenten snel te verkennen:

```
dotnet new install NewLife.Templates
dotnet new nconsole --name test
cd test
dotnet run
```

### Platformondersteuning

| Item | Dekking |
| --- | --- |
| Doelframeworks | 13 in één pakket: net45, net461, net462, netstandard2.0, netstandard2.1, net6.0, net6.0-windows, net8.0, net8.0-windows, net10.0, net10.0-windows, net11.0, net11.0-windows |
| Besturingssysteem en architectuur | Windows, Linux, macOS, Android, iOS; x64, x86, arm64, arm, loongarch64, riscv64, s390x |
| NativeAOT | <!--aot-scenarios:start-->31<!--aot-scenarios:end--> kernscenario's gemeten; multi-RID-CI-smokematrix (win-x64, linux-x64, linux-arm64 en linux-loongarch64 zijn blokkerende gates). Plugins en scripting zijn door het ontwerp niet AOT-compatibel — zie [AOT-compatibiliteitsanalyse](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md) |
| Runtimelokalisatie | <!--locale-count:start-->31<!--locale-count:end--> ingebouwde talen; log- en uitzonderingsberichten worden tijdens de uitvoering gelokaliseerd zonder aanroepen aan te passen (zie [Lokalisatie](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md)) |
| Verouderde frameworks | net40: `dotnet add package NewLife.Core --version 10.10.2024.801-net40` (net40/net45/net461); net20: `--version 10.10.2024.701-net20` (alleen net20). Bevroren builds uit 2024-08 die de hoofdlijn niet volgen. |

## Waarom NewLife.Core

- **Eén pakket voor gemeenschappelijke infrastructuur**: logboekregistratie, configuratie, caching, netwerken, serialisatie, planning, objectcontainer en DI — één verwijzing volstaat.
- **Brede dekking, moderne runtime**: 13 doelframeworks in één pakket (net45 → net11.0, inclusief Windows-varianten), NativeAOT-gereed op het kernpad en runtimemeldingen gelokaliseerd in <!--locale-count:start-->31<!--locale-count:end--> talen — dezelfde API voor verouderde systemen en nieuwe projecten.
- **Bewezen op ecosysteemschaal**: dezelfde basis draait XCode (enkele tabellen met 10 miljard rijen), Net (1,77 miljoen pps / 14,5 Gbps, TCP 1KB), Redis en Stardust (tientallen miljarden records).
- **Terughoudende afhankelijkheden, ruime licentie**: alleen BCL- en Microsoft-compatibiliteitspakketten; MIT, dus je kunt de broncode aanpassen en van een nieuwe naam voorzien (zie [Licentie](#licentie)).

## Hoofdfuncties

<details>
<summary><b>Basisextensies</b> (10)</summary>

| Functie | Kernkenmerken |
| --- | --- |
| [Hulpprogramma voor typeconversie Utility](https://newlifex.com/core/utility) | Biedt efficiënte typeconversie met ondersteuning voor verschillende indelingen en uitzonderingsafhandeling. |
| [Tekenreeksextensies StringHelper](https://newlifex.com/core/string_helper) | Omvat diverse tekenreeksbewerkingen zoals inkorten, coderen en opmaken. |
| [Padextensies PathHelper](https://newlifex.com/core/path_helper) | Verwerkt meerdere padindelingen intelligent en maakt code platformonafhankelijk. |
| [IO-extensies IOHelper](https://newlifex.com/core/io_helper) | Optimaliseert IO-bewerkingen en biedt efficiënte conversie tussen gegevensstromen en byte-arrays. |
| [Procesextensies ProcessHelper](https://newlifex.com/core/process_helper) | Vereenvoudigt procesbewerkingen met handige methoden om procesinformatie op te vragen en te beheren. |
| [Runtime-informatie Runtime](https://newlifex.com/core/runtime) | Biedt eenvoudige methoden om runtime-informatie van de toepassing op te vragen, handig voor foutopsporing en diagnose. |
| [Disposable-basisklasse DisposeBase](https://newlifex.com/core/disposebase) | Biedt een standaardpatroon voor het vrijgeven van resources dat geheugen- en resourcelekken effectief voorkomt. |
| [Reflectie-extensies Reflect](https://newlifex.com/core/reflect) | Hoogperformante reflectiehulpmiddelen voor het snel lezen en schrijven van objectleden. |
| [Beveiligingsextensies SecurityHelper](https://newlifex.com/core/security_helper) | Integreert versleutelings- en ontsleutelingsalgoritmen zoals RSA/AES/DES/MD5 en vereenvoudigt beveiligingsbewerkingen. |
| [Breedte-/lengtegraadhash GeoHash](https://newlifex.com/core/geo_hash) | Codeert breedte- en lengtegraad in tekenreeksen voor het zoeken naar nabijgelegen locaties. |

</details>

<details>
<summary><b>Logboekregistratie en tracing</b> (2)</summary>

| Functie | Kernkenmerken |
| --- | --- |
| [Logboekregistratie ILog](https://newlifex.com/core/log) | Ondersteunt meerdere vormen van loguitvoer en biedt krachtig asynchroon schrijven. |
| [Tracing ITracer](https://newlifex.com/core/tracer) | Krachtige APM-prestatietracing met ondersteuning voor integratie met het Stardust-platform. |

</details>

<details>
<summary><b>Planning</b> (3)</summary>

| Functie | Kernkenmerken |
| --- | --- |
| [Geavanceerde timer TimerX](https://newlifex.com/core/timerx) | Zeer nauwkeurige timer met ondersteuning voor Cron-planning en asynchrone periodieke uitvoering. |
| [Cron-expressies](https://newlifex.com/core/cron) | Biedt geplande taken zoals Linux Cron, met matching op seconde. |
| [Tijdprovider TimeProvider](https://newlifex.com/core/timerx_timeprovider) | Uniforme tijdsabstractie en nauwkeurige berekening van verstreken tijd, handig voor compatibiliteit over versies heen. |

</details>

<details>
<summary><b>Configuratiesysteem</b> (4)</summary>

| Functie | Kernkenmerken |
| --- | --- |
| [Configuratiesysteem Config](https://newlifex.com/core/config) | Uniform configuratieframework met ondersteuning voor meerdere indelingen, meerdere bronnen en hot reload. |
| [Configuratieprovider IConfigProvider](https://github.com/NewLifeX/X/blob/master/Doc/配置提供者IConfigProvider.md) | Uniforme configuratie-interface met ondersteuning voor callbacks en een configuratieknooppuntmodel. |
| [Kernconfiguratie Setting](https://newlifex.com/core/setting) | Beheert de configuratie van kerncomponenten en stuurt basisgedrag zoals logboekregistratie en netwerken. |
| [Systeemconfiguratie SysConfig](https://newlifex.com/core/sysconfig) | Beheert de systeemconfiguratie van de toepassing met ondersteuning voor lokale, gedistribueerde en versleutelde configuratie. |

</details>

<details>
<summary><b>Serialisatie</b> (7)</summary>

| Functie | Kernkenmerken |
| --- | --- |
| [JSON-serialisatie](https://newlifex.com/core/json) | Hoogperformante JSON-tool met ondersteuning voor serialisatie in diverse complexe scenario's. |
| [XML-serialisatie](https://newlifex.com/core/xml) | Biedt XML-serialisatie en -deserialisatie, met conversie tussen objecten en XML in beide richtingen. |
| [Binaire serialisatie](https://newlifex.com/core/binary) | Hoogperformante binaire serialisatie met ondersteuning voor complexe objectgrafen en versiebeheer. |
| [Geavanceerde binaire serialisatie](https://newlifex.com/core/advanced_binary) | Een gevorderde handleiding voor toewijzingsvrije codering en decodering in de volledige berichtstroom van het protocol. |
| [CSV-parser CsvFile](https://newlifex.com/core/csv_file) | Snel lezen en schrijven van CSV-bestanden met ondersteuning voor aangepaste scheidingstekens en gegevensbinding. |
| [CSV-database CsvDb](https://newlifex.com/core/csv_db) | Gebruikt CSV-bestanden als database met ondersteuning voor eenvoudige create-, read-, update- en delete-bewerkingen. |
| [Lichtgewichtige Excel-lezer ExcelReader](https://newlifex.com/core/excel_reader) | Leest Excel snel zonder Office-afhankelijkheden en ondersteunt grote gegevensvolumes. |

</details>

<details>
<summary><b>Caching</b> (7)</summary>

| Functie | Kernkenmerken |
| --- | --- |
| [Uniforme cache-interface ICache](https://newlifex.com/core/icache) | Definieert standaard cachebewerkingen en biedt meerdere implementaties, zoals geheugen en Redis. |
| [Cache-architectuur ICacheProvider](https://newlifex.com/core/icacheprovider) | Beheert en levert ICache-exemplaren en ondersteunt meerdere gelijktijdig bestaande caches. |
| [Geheugencache MemoryCache](https://newlifex.com/core/memory_cache) | Hoogperformante zelfstandige geheugencache met ondersteuning voor verval- en capaciteitsbeleid. |
| [Objectpool ObjectPool](https://newlifex.com/core/object_pool) | Hergebruikt kostbare objecten om de prestaties te verbeteren en de GC-druk te verlagen. |
| [Objectpool Pool](https://github.com/NewLifeX/X/blob/master/Doc/对象池Pool.md) | Hoogperformante algemene objectpool op CAS-basis die de GC-druk verlaagt. |
| [Gedistribueerde cache NewLife.Redis](https://newlifex.com/core/redis) | Op Redis gebaseerde gedistribueerde cache-implementatie met ondersteuning voor meerdere gegevensstructuren. |
| [Vectoropslag IVectorStore](https://github.com/NewLifeX/X/blob/master/NewLife.Core/Data/IVectorStore.cs) | Interface voor het beheren van vectorverzamelingen met ondersteuning voor Top-K-gelijkeniszoekopdrachten; levert de infrastructuur voor vectorretrieval voor AI-toepassingen. |

</details>

<details>
<summary><b>Hoogperformante buffers</b> (7)</summary>

| Functie | Kernkenmerken |
| --- | --- |
| [Datapakket IPacket](https://newlifex.com/core/packet) | Centrale datapakket-interface voor zero-copy-slicing en geketende pakketten. |
| [Buffers](https://newlifex.com/core/buffers) | Hoogperformante bibliotheek voor bufferbewerkingen die componenten zoals Span en gepoolde writers bundelt. |
| [Gepoolde writer PooledByteBufferWriter](https://newlifex.com/core/pooled_byte_buffer_writer) | Op ArrayPool gebaseerde gepoolde bufferwriter met ondersteuning voor dynamische uitbreiding. |
| [Span-lezer SpanReader](https://newlifex.com/core/span_reader) | Toewijzingsvrije hoogperformante parser voor binaire stromen met ondersteuning voor little/big endian. |
| [Span-writer SpanWriter](https://newlifex.com/core/span_writer) | Toewijzingsvrije hoogperformante writer voor binaire gegevens met ondersteuning voor little/big endian. |
| [Span-hulpen SpanHelper](https://newlifex.com/core/span_helper) | Een verzameling Span/ReadOnlySpan-extensiemethoden die geheugenbewerkingen vereenvoudigt. |
| [Sequentiële lezer SequenceReader](https://github.com/NewLifeX/X/blob/dev/Doc/序列读取器SequenceReader.md) | Sequentiële lezer over segmentgrenzen heen (met shims aangevuld voor oudere frameworks; beschikbaar op alle 13 TFM's). |

</details>

<details>
<summary><b>Applicatieframework</b> (15)</summary>

| Functie | Kernkenmerken |
| --- | --- |
| [Objectcontainer ObjectContainer](https://newlifex.com/core/object_container) | Lichtgewicht dependency injection met ondersteuning voor meerdere levensduurmodellen en injectiepatronen. |
| [Lichtgewichtige applicatiehost Host](https://newlifex.com/core/host) | Vereenvoudigt het hosten van toepassingen en het bouwen van langlopende achtergrondservices. |
| [Plugin-framework IPlugin](https://newlifex.com/core/plugin) | Biedt een gestandaardiseerd plugin-beheermechanisme voor modulaire toepassingsontwikkeling. |
| [Parallel model Actor](https://newlifex.com/core/actor) | Vereenvoudigd model voor gelijktijdige programmering dat de doorvoer verhoogt via verwerking van berichtenwachtrijen. |
| [Uitgestelde wachtrij DeferredQueue](https://github.com/NewLifeX/X/blob/master/Doc/延迟队列DeferredQueue.md) | Bundelt wijzigingen met hoge frequentie en slaat ze in batches op, waardoor write amplification afneemt. |
| [Eventbus EventBus](https://github.com/NewLifeX/X/blob/master/Doc/事件总线EventBus.md) | Gebeurtenisverzending binnen het proces met ondersteuning voor topic-routing en wachtrijachtige berichten. |
| [Zwakke-referentiedelegatie WeakAction](https://newlifex.com/core/weak_action) | Lost het geheugenlekprobleem van gebeurtenisabonnementen op en maakt veilige gebeurtenisafhandeling mogelijk. |
| [Script-engine ScriptEngine](https://newlifex.com/core/script_engine) | Ondersteunt dynamische C#-compilatie en -uitvoering en biedt flexibele scriptuitbreidbaarheid. |
| [Compressie en decompressie](https://newlifex.com/core/compression) | Integreert meerdere compressiealgoritmen en biedt een uniforme interface voor gegevenscompressie. |
| [Archiefcompressie Tar en 7Zip](https://github.com/NewLifeX/X/blob/master/Doc/压缩归档Tar与7Zip.md) | Behandelt geavanceerd gebruik van archiefcompressie voor Tar/Tar.Gz en 7Zip. |
| [Machine-informatie MachineInfo](https://newlifex.com/core/machine_info) | Haalt uitgebreide hardware-informatie op met ondersteuning voor Windows- en Linux-systemen. |
| [Pinyin-bibliotheek PinYin](https://newlifex.com/core/pinyin) | Efficiënte bibliotheek voor het omzetten van Chinese tekens naar pinyin, met volledige en afgekorte spelling en superieure prestaties. |
| [Gegevenstabel DbTable](https://newlifex.com/core/dbtable) | Een in-memory gegevenstabel voor eenvoudige gegevensverwerking en -analyse. |
| [Paginaparameter PageParameter](https://newlifex.com/core/page_parameter) | Kapselt de pagineringslogica in en ondersteunt paginering in scenario's zoals Web en API. |
| [Snowflake-algoritme Snowflake](https://newlifex.com/core/snow_flake) | Algoritme voor het genereren van gedistribueerde unieke ID's dat uniciteit bij hoge gelijktijdigheid garandeert. |

</details>

<details>
<summary><b>Beveiliging en tokens</b> (3)</summary>

| Functie | Kernkenmerken |
| --- | --- |
| [Gedistribueerd digitaal handtekeningtoken TokenProvider](https://newlifex.com/core/token_provider) | Genereert en valideert gedistribueerde tokens en waarborgt de veiligheid tussen meerdere knooppunten. |
| [Algemeen webtoken JwtBuilder](https://newlifex.com/core/jwt) | Biedt generatie, decodering en validatie van JWT-tokens en vereenvoudigt webauthenticatie. |
| [Token-HTTP-filter TokenHttpFilter](https://github.com/NewLifeX/X/blob/master/Doc/令牌HTTP过滤器TokenHttpFilter.md) | Voegt automatisch tokens toe aan HTTP-verzoeken en vangt 401/403 op voor automatische vernieuwing. |

</details>

<details>
<summary><b>Netwerken</b> (13)</summary>

| Functie | Kernkenmerken |
| --- | --- |
| [Netwerkserver NetServer](https://newlifex.com/core/netserver) | Hoogperformante TCP/UDP/Unix-domeinsocket-server die sessies en gegevensafhandeling inkapselt. |
| [Netwerkclient NetClient](https://github.com/NewLifeX/X/blob/master/Doc/网络客户端NetClient.md) | Uniforme TCP/UDP/Unix-netwerkclient die verbinden en verzenden/ontvangen vereenvoudigt. |
| [Bericht IMessage](https://github.com/NewLifeX/X/blob/master/Doc/消息IMessage.md) | Contract voor request-responsberichten met richtingsemantiek en het lezen/schrijven van frames. |
| [Berichtenprotocolstack MessagePump](https://github.com/NewLifeX/X/blob/dev/Doc/消息协议栈.md) | Eén stack van framepomp en staatloze codec met ondersteuning voor grote streaming-framebodies en backpressure. |
| [Datapijplijn Pipe](https://github.com/NewLifeX/X/blob/dev/Doc/数据管道Pipe.md) | Zero-copy-datapijplijn die aansluit bij de vorm van System.IO.Pipelines. |
| [Eenvoudig remote berichtuitwisselingsprotocol SRMP](https://newlifex.com/core/srmp) | Lichtgewicht RPC-protocol met ondersteuning voor binaire serialisatie en UDP-transport. |
| [Taakverdeling en failover LoadBalancer](https://github.com/NewLifeX/X/blob/master/Doc/负载均衡与故障转移LoadBalancer.md) | Biedt drie strategieën voor planning over meerdere knooppunten: failover, polling en racing. |
| [HTTP-client ApiHttpClient](https://newlifex.com/core/api_http) | Gebaseerd op een HttpClient-wrapper, vereenvoudigt het aanroepen en afhandelen van web-API's. |
| [HTTP-server HttpServer (ingebedde apparaten)](https://newlifex.com/core/httpserver) | Lichtgewicht HTTP-server met ondersteuning voor middleware-pipelines, geparametriseerde routing en het aanbieden van statische bestanden. |
| [Netwerkdownload WebClientX](https://newlifex.com/core/webclient) | Uitgebreide WebClient met ondersteuning voor multithreaded en hervatbare downloads. |
| [WebSocket-server (krachtig hulpmiddel voor IoT-downlinkmeldingen)](https://newlifex.com/core/websocket) | Hoogperformante WebSocket-server, geschikt voor het pushen van IoT-berichten. |
| [Bidirectionele WebSocket-communicatie](https://github.com/NewLifeX/X/blob/master/Doc/WebSocket双向通信.md) | Introduceert werkwijzen voor handshake, frameafhandeling, heartbeat en het sluiten van verbindingen. |
| [Bestandsopslagclient EasyClient](https://github.com/NewLifeX/X/blob/master/NewLife.Core/IO/EasyClient.cs) | HTTP-client voor bestandsopslag voor EasyIO of OSS. |

</details>

> RPC (`ApiServer`/`ApiClient`) is verplaatst naar [NewLife.Remoting](https://www.nuget.org/packages/NewLife.Remoting).

## Ecosysteemkaart

NewLife is een gelaagd ecosysteem van onafhankelijk geversioneerde open-sourceprojecten. De onderstaande kaart wordt woordelijk gedeeld door elke NewLife-repository; elk project linkt naar zijn repository en zijn primaire NuGet-pakket.

| Project | Wat het doet | Downloads |
| --- | --- | --- |
| **Fundament** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Logboekregistratie, configuratie, caching, netwerken, serialisatie, planning en APM-tracing. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Data-middleware: enkele tabellen op de schaal van tientallen miljarden rijen, automatische sharding, lees-/schrijfsplitsing, meer dan 10 databases. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Hoogperformante netwerkbibliotheek: 1,77 miljoen pps / 14,5 Gbps op één machine (TCP 1KB, 2026-10), 4 miljoen langdurige TCP-verbindingen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Protocolcommunicatie en RPC-framework voor client/server-toepassingen en IoT-apparaten. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Installeert .NET-toepassingen als OS-daemons: Windows-services en Linux-systemd. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | `dotnet new`-projectsjablonen voor console-, web-, API-, service-, data- en IoT-projecten. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Data en messaging** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Redis-client met latentie in microseconden, miljoenen bewerkingen per seconde en ingebouwde berichtenwachtrijen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Volledig beheerde RocketMQ-client voor Apache RocketMQ en Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | MQTT-client en -server, inclusief connectiviteit met Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Hybride database in C#: ingebed of via het netwerk, relationeel, tijdreeksen, berichtenwachtrij en KV in één. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | MySql-stuurprogramma en hulplaag bovenop de NewLife-gegevensstack. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Volledig beheerd TDengine ADO.NET-stuurprogramma met REST-, WebSocket- en native RPC-transport, zonder native afhankelijkheden. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Zuiver C# ADO.NET-stuurprogramma voor Presto/Trino zonder afhankelijkheden van derden, met XCode-ORM-integratie. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web en gedistribueerd** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Snel framework voor beheerplatforms: machtigingen, SSO, OAuth-server en CRUD-scaffolding. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Ontkoppeld front-endvoorbeeld voor Cube: WebAPI-backend met Swagger plus React-, Vue- en Blazor-clients. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Gedistribueerd serviceplatform: knooppuntbeheer, APM, configuratiecentrum, registry en releasecentrum. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Platform voor gedistribueerde taken en realtime gegevensplanning met sharding, herhalingen en backfill. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI en vision** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Uniforme client voor 46 LLM-aanbieders plus ChatAI, een direct bruikbare webchattoepassing. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Volledig beheerde imaging-basis: pixelmodel, codec-contracten, tekenen en metadata zonder native afhankelijkheden. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Vision-algoritmen: OCR, barcodes, objectdetectie en gezichtsherkenning bovenop NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Tabelgebaseerd machine learning voor .NET: zet databasetabellen en Excel-bladen om in inzetbare voorspellings- en classificatiemodellen. | — |
| **Industrie en IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | IoT-standaardbibliotheek met protocolcontracten en apparaatabstracties. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Modbus TCP/RTU/ASCII-implementatie bovenop NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Siemens-PLC-protocol bovenop NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Omron-PLC-protocol bovenop NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Mitsubishi Melsec-PLC-protocol bovenop NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Communicatiestuurprogramma voor Schneider-PLC's, gebouwd op Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | OPC-client voor industriële gegevenstoegang. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | BACnet-protocolstack voor gebouwautomatisering. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | LoRaWAN-protocol met laag energieverbruik voor IoT-verbindingen over lange afstand. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Lichtgewicht open-source-IoT-platform met gateway- en apparaatbeheer. | — |
| **Voertuigtelemetrie** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | JT/T 808-protocol voor voertuigpositionering: meer dan 70 berichtlichamen, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | JT/T 809-platform-naar-platformprotocol voor vervoersautoriteiten. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T 1078-voertuigvideo: RTP-parsing, FLV/fMP4-remuxing en live streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Domeincomponenten** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Eén pakket voor Excel, Word, PPT, PDF en meer dan 15 documentindelingen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Platformonafhankelijke audio: codecs, apparaat-I/O, DSP, containers en streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Videocodecs, containerindelingen, frameverwerking en streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Uniforme interface voor Baidu, AMap, Tencent en Tianditu met geocodering en coördinatenconversie. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | IPv4-geolocatie met een offline memory-mapped database en een online-API als terugvaloptie. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Bibliotheek voor het herkennen van Chinese feestdagen en compensatiewerkdagen, met ingebouwde jaarlijkse gegevens en ondersteuning voor maanfeesten, volledig offline. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Hulpmiddelen en producten** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Ontwikkelaarstoolbox: netwerk, seriële poort, crypto, regex, Modbus en MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Uitbreidingen voor unit-tests: testbasisklassen, datagestuurde tests en hulpmiddelen voor dependency injection. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Zelf gehost Git-systeem voor broncodebeheer. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Installeert automatisch de juiste .NET-runtime wanneer het vanuit een oudere host wordt gestart. | — |

> Badges tonen het primaire pakket van elk project; thema-, extensie- en satellietpakketten staan op de bijbehorende NuGet-pagina's. De meer dan 30 pakketten die hier niet zijn vermeld (FTP, Office-extensies, protocolstuurprogramma's en meer) zijn beschikbaar binnen de [NewLifeX-organisatie](https://github.com/NewLifeX) en op [newlifex.com](https://newlifex.com).

## Documentatie

### Handleidingen

- [Inhoud van de kernbibliotheek](https://github.com/NewLifeX/X/blob/master/Doc/核心库目录.md): index van artikelen over kerncomponenten, gegroepeerd per module
- [AOT-compatibiliteitsanalyse](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md): NativeAOT-scope, gemeten conclusies (smoke <!--aot-smoke:start-->31/31<!--aot-smoke:end-->), RID-matrix en bekende grenzen
- [Lokalisatie](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md): ondersteunde talen en basisgebruik
- [Mobiele architectuur](https://github.com/NewLifeX/X/blob/dev/Doc/移动端技术架构.md): .NET-mobielstack, keuze van het UI-framework, APK-verpakking en AOT-opmerkingen
- [Voorbeelden](https://github.com/NewLifeX/X/tree/master/Samples): voorbeelden voor console, service, Http, IoT en mobiel

### Releaseopmerkingen

- [ChangeLog.md](https://github.com/NewLifeX/X/blob/master/ChangeLog.md): versiegeschiedenis

## Bijdragen

### Bouwen en testen

De oplossing opent in Visual Studio (nieuwste release) en bouwt ook met de .NET CLI; de projectbestanden blijven bewust eenvoudig, zodat een nieuwe clone direct bouwt.

```bash
dotnet build NewLife.Core/NewLife.Core.csproj -c Release
dotnet test XUnitTest.Core -c Release
```

- Volledig parallelle uitvoering: `Tools/Scripts/run-tests.ps1` (parallel op meerdere hosts, time-outbeveiliging en trx-samenvatting)
- NativeAOT-smoke: `AotSmoke/`, CI in `.github/workflows/aot.yml`
- Benchmarks: `Benchmark/` (BenchmarkDotNet)

### Repository-indeling

| Map | Beschrijving |
| --- | --- |
| `NewLife.Core/` | Bronnen van de kernbibliotheek (logboekregistratie, netwerken, caching, serialisatie, …) |
| `NewLife.Core.SourceGenerator/` | Broncodegenerator die als `analyzers/` in het pakket wordt meegeleverd |
| `Doc/` | Functiedocumentatie en artikelindex |
| `Samples/` | Voorbeelden voor console / service / Http / IoT / mobiel |
| `Benchmark/` | Prestatiebenchmarks met BenchmarkDotNet |
| `XUnitTest.Core/` | Belangrijkste unit-tests (net8.0 / net9.0 / net10.0 / net11.0 and their `-windows` variants) | |
| `XUnitTest.Compat/`, `XUnitTest.Net6/` | Compatibiliteitstests over versies heen |
| `AotSmoke/` | NativeAOT-smokeproject |

### Release

Push een tag met het voorvoegsel `v` (bijvoorbeeld `v12.1.2026.1201`) om `.github/workflows/publish.yml` te starten. De workflow pakt het pakket, publiceert het naar NuGet.org en GitHub Packages en maakt een GitHub Release waarvan de opmerkingen uit het bijbehorende gedeelte van `ChangeLog.md` komen (de artefacten omvatten nupkg en snupkg). Een handmatige uitvoering publiceert alleen pakketten en maakt geen Release.

### Ontwikkelaarsdocumentatie

De map `Doc/` bevat een documentatieset over de mogelijkheden die de code weerspiegelt: vereisten → functietracking → architectuur. Deze documenten zijn in het Chinees geschreven.

- [Vereisten](https://github.com/NewLifeX/X/blob/master/Doc/需求文档.md): visie, kerndoelen en functionele vereisten
- [Functielijst](https://github.com/NewLifeX/X/blob/master/Doc/功能清单.md): implementatie-, test- en commentaarstatus van elke functie
- [Architectuurontwerp](https://github.com/NewLifeX/X/blob/master/Doc/架构设计.md): gelaagdheid, componenten en belangrijke ontwerpbeslissingen

### Feedback

- Controleer vóór het indienen dat `dotnet build` en de relevante unit-tests slagen; volg de repositoryconventies voor codestijl en commitberichten.
- Meld bugs en suggesties via [Issue](https://github.com/NewLifeX/X/issues); stars en PR's zijn welkom.

## Team

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Het NewLife-team is opgericht in 2002 en werkt al meer dan twee decennia aan het .NET- en IoT-ecosysteem. Het onderhoudt bijna 100 open-sourceprojecten (waarvan 44 kernprojecten in deze kaart) en levert geïntegreerde software- en hardwareoplossingen voor de energie-, logistiek-, gezondheidszorg-, industriële automatiserings- en internetsector. Ons motto is “leren kent geen anciënniteit — beheersing verdient respect”.

De open-sourcecomponenten zijn <!--nuget-total:start-->6.48M<!--nuget-total:end--> keer gedownload van NuGet (ecosysteembreed, stand 2026-10).

Website: https://newlifex.com · Open-sourceorganisatie: https://github.com/NewLifeX

<details>
<summary>WeChat-officieel account: 智能大石头 (scan om te volgen)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Licentie

Dit project valt onder de [MIT](https://github.com/NewLifeX/X/blob/master/LICENSE)-licentie; het strong-name-certificaat `newlife.snk` is gepubliceerd zodat je zelf assembly's kunt bouwen en vervangen, en de broncode mag zonder naamsvermelding worden gewijzigd en herverdeeld.

> Als dit project nuttig voor je is, geef het dan een ster, deel het met je team of dien verbeteringen in via Issue/PR.
