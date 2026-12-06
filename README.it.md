# NewLife.Core - Libreria principale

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

**NewLife.Core** è il fondamento dell'ecosistema NewLife: un unico pacchetto per logging, configurazione, caching, rete, serializzazione, pianificazione, contenitore di oggetti e tracciamento APM. È pronto per NativeAOT, distribuisce messaggi di runtime in <!--locale-count:start-->31<!--locale-count:end--> lingue, supporta 13 framework da net45 a net11.0 e alimenta XCode, Cube, Redis, Stardust e oltre 30 progetti gemelli.

Tutorial della libreria principale: [https://newlifex.com/core](https://newlifex.com/core)  

> ⚠️ Questa traduzione può essere meno aggiornata; il [README in inglese](README.md) è la versione di riferimento.

**Indice**: [Avvio rapido](#avvio-rapido) · [Perché NewLife.Core](#perché-newlifecore) · [Funzionalità principali](#funzionalità-principali) · [Mappa dell'ecosistema](#mappa-dellecosistema) · [Documentazione](#documentazione) · [Contribuire](#contribuire) · [Team](#team) · [Licenza](#licenza)

## Avvio rapido

### Installazione

```bash
dotnet add package NewLife.Core
```

### Esempio minimo

```csharp
using NewLife.Caching;
using NewLife.Log;

XTrace.UseConsole();                    // console log (also writes to file)
XTrace.WriteLine("Hello NewLife");

var cache = new MemoryCache();          // in-memory cache
cache.Set("key", "value", 60);          // expires in 60 seconds
var value = cache.Get<String>("key");   // read back
```

### Scaffolding del template

Esegui i seguenti comandi in una riga di comando per provare rapidamente i componenti NewLife:

```
dotnet new install NewLife.Templates
dotnet new nconsole --name test
cd test
dotnet run
```

### Supporto delle piattaforme

| Elemento | Copertura |
| --- | --- |
| Framework di destinazione | 13 in un unico pacchetto: net45, net461, net462, netstandard2.0, netstandard2.1, net6.0, net6.0-windows, net8.0, net8.0-windows, net10.0, net10.0-windows, net11.0, net11.0-windows |
| Sistema operativo e architettura | Windows, Linux, macOS, Android, iOS; x64, x86, arm64, arm, loongarch64, riscv64, s390x |
| NativeAOT | <!--aot-scenarios:start-->31<!--aot-scenarios:end--> scenari principali misurati; matrice smoke CI multi-RID (win-x64, linux-x64, linux-arm64 e linux-loongarch64 sono gate bloccanti). Plugin e scripting non sono compatibili con AOT per scelta progettuale — vedi [Analisi della compatibilità AOT](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md) |
| Localizzazione a runtime | <!--locale-count:start-->31<!--locale-count:end--> lingue integrate; i messaggi di log ed eccezione vengono localizzati a runtime senza modificare i punti di chiamata (vedi [Localizzazione](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md)) |
| Framework legacy | net40: `dotnet add package NewLife.Core --version 10.10.2024.801-net40` (net40/net45/net461); net20: `--version 10.10.2024.701-net20` (solo net20). Build congelate di 2024-08 che non seguono gli aggiornamenti della linea principale. |

## Perché NewLife.Core

- **Un solo pacchetto per l'infrastruttura comune**: logging, configurazione, caching, rete, serializzazione, pianificazione, contenitore di oggetti e DI — basta un unico riferimento.
- **Ampia copertura, runtime moderno**: 13 framework di destinazione in un unico pacchetto (net45 → net11.0, incluse le varianti Windows), pronto per NativeAOT sul percorso principale e messaggi di runtime localizzati in <!--locale-count:start-->31<!--locale-count:end--> lingue — la stessa API per sistemi legacy e nuovi progetti.
- **Provato su scala ecosistemica**: la stessa base esegue XCode (tabelle singole da 10 miliardi di righe), Net (1,77 M pps / 14,5 Gbps, TCP 1KB), Redis e Stardust (decine di miliardi di record).
- **Dipendenze contenute, licenza permissiva**: solo BCL e pacchetti di compatibilità Microsoft; MIT, quindi puoi modificare e rinominare (vedi [Licenza](#licenza)).

## Funzionalità principali

<details>
<summary><b>Estensioni di base</b> (10)</summary>

| Funzionalità | Caratteristiche principali |
| --- | --- |
| [Utility di conversione dei tipi](https://newlifex.com/core/utility) | Offre una conversione dei tipi efficiente, con supporto a vari formati e alla gestione delle eccezioni. |
| [Estensioni per stringhe StringHelper](https://newlifex.com/core/string_helper) | Include diverse operazioni sulle stringhe, come troncamento, codifica e formattazione. |
| [Estensioni per percorsi PathHelper](https://newlifex.com/core/path_helper) | Gestisce in modo intelligente più formati di percorso, rendendo il codice compatibile tra piattaforme. |
| [Estensioni dati IOHelper](https://newlifex.com/core/io_helper) | Ottimizza le operazioni di IO, offrendo una conversione efficiente tra flussi di dati e array di byte. |
| [Estensioni di processo ProcessHelper](https://newlifex.com/core/process_helper) | Semplifica le operazioni sui processi con metodi comodi per ottenere e gestire le informazioni di processo. |
| [Informazioni di runtime Runtime](https://newlifex.com/core/runtime) | Fornisce metodi semplici per ottenere informazioni di runtime dell'applicazione, utili per debug e diagnostica. |
| [Classe base Disposable DisposeBase](https://newlifex.com/core/disposebase) | Fornisce un modello standard di rilascio delle risorse che previene efficacemente perdite di memoria e di risorse. |
| [Estensioni di reflection Reflect](https://newlifex.com/core/reflect) | Strumenti di reflection ad alte prestazioni per leggere e scrivere rapidamente i membri degli oggetti. |
| [Estensioni di sicurezza SecurityHelper](https://newlifex.com/core/security_helper) | Integra algoritmi di cifratura e decifratura come RSA/AES/DES/MD5, semplificando le operazioni di sicurezza. |
| [Hash di latitudine/longitudine GeoHash](https://newlifex.com/core/geo_hash) | Codifica latitudine e longitudine in stringhe per la ricerca di luoghi nelle vicinanze. |

</details>

<details>
<summary><b>Logging e tracciamento</b> (2)</summary>

| Funzionalità | Caratteristiche principali |
| --- | --- |
| [Logging ILog](https://newlifex.com/core/log) | Supporta più modalità di output dei log e offre una potente scrittura asincrona. |
| [Tracciamento ITracer](https://newlifex.com/core/tracer) | Potente tracciamento delle prestazioni APM con supporto all'integrazione con la piattaforma Stardust. |

</details>

<details>
<summary><b>Pianificazione</b> (3)</summary>

| Funzionalità | Caratteristiche principali |
| --- | --- |
| [Timer avanzato TimerX](https://newlifex.com/core/timerx) | Timer ad alta precisione con supporto alla pianificazione Cron e all'esecuzione periodica asincrona. |
| [Espressioni Cron](https://newlifex.com/core/cron) | Offre attività pianificate simili a Cron di Linux con corrispondenza al secondo. |
| [Provider di tempo TimeProvider](https://newlifex.com/core/timerx_timeprovider) | Astrazione del tempo unificata e calcolo ad alta precisione del tempo trascorso, utili per la compatibilità tra versioni. |

</details>

<details>
<summary><b>Sistema di configurazione</b> (4)</summary>

| Funzionalità | Caratteristiche principali |
| --- | --- |
| [Sistema di configurazione Config](https://newlifex.com/core/config) | Framework di configurazione unificato con supporto a più formati, più origini e hot reload. |
| [Provider di configurazione IConfigProvider](https://github.com/NewLifeX/X/blob/master/Doc/配置提供者IConfigProvider.md) | Interfaccia di configurazione unificata con supporto a callback e a un modello a nodi di configurazione. |
| [Configurazione di base Setting](https://newlifex.com/core/setting) | Gestisce la configurazione dei componenti principali, controllando comportamenti di base come logging e rete. |
| [Configurazione di sistema SysConfig](https://newlifex.com/core/sysconfig) | Gestisce la configurazione di sistema dell'applicazione con supporto a configurazione locale, distribuita e cifrata. |

</details>

<details>
<summary><b>Serializzazione</b> (7)</summary>

| Funzionalità | Caratteristiche principali |
| --- | --- |
| [Serializzazione JSON](https://newlifex.com/core/json) | Strumento JSON ad alte prestazioni con supporto alla serializzazione in diversi scenari complessi. |
| [Serializzazione XML](https://newlifex.com/core/xml) | Offre serializzazione e deserializzazione XML, con conversione tra oggetti e XML. |
| [Serializzazione binaria](https://newlifex.com/core/binary) | Serializzazione binaria ad alte prestazioni con supporto a grafi di oggetti complessi e controllo di versione. |
| [Serializzazione binaria avanzata](https://newlifex.com/core/advanced_binary) | Guida avanzata alla codifica e decodifica senza allocazioni lungo l'intero flusso dei messaggi di protocollo. |
| [Parser CSV CsvFile](https://newlifex.com/core/csv_file) | Lettura e scrittura veloce di file CSV con supporto a delimitatori personalizzati e data binding. |
| [Database CSV CsvDb](https://newlifex.com/core/csv_db) | Usa file CSV come database, con supporto alle operazioni di base di creazione, lettura, aggiornamento ed eliminazione. |
| [Reader Excel leggero ExcelReader](https://newlifex.com/core/excel_reader) | Legge Excel rapidamente senza dipendenze da Office, con supporto a grandi volumi di dati. |

</details>

<details>
<summary><b>Caching</b> (7)</summary>

| Funzionalità | Caratteristiche principali |
| --- | --- |
| [Interfaccia cache unificata ICache](https://newlifex.com/core/icache) | Definisce le operazioni standard di cache, offrendo più implementazioni come memoria e Redis. |
| [Architettura della cache ICacheProvider](https://newlifex.com/core/icacheprovider) | Gestisce e fornisce istanze ICache, con supporto a più cache coesistenti. |
| [Cache in memoria MemoryCache](https://newlifex.com/core/memory_cache) | Cache in memoria autonoma ad alte prestazioni con supporto a criteri di scadenza e capacità. |
| [Pool di oggetti ObjectPool](https://newlifex.com/core/object_pool) | Riusa oggetti costosi per migliorare le prestazioni e ridurre la pressione sul GC. |
| [Pool di oggetti Pool](https://github.com/NewLifeX/X/blob/master/Doc/对象池Pool.md) | Pool di oggetti generico ad alte prestazioni basato su CAS, che riduce la pressione sul GC. |
| [Cache distribuita NewLife.Redis](https://newlifex.com/core/redis) | Implementazione di cache distribuita basata su Redis con supporto a più strutture dati. |
| [Vector store IVectorStore](https://github.com/NewLifeX/X/blob/master/NewLife.Core/Data/IVectorStore.cs) | Interfaccia di gestione di collezioni vettoriali con supporto alla ricerca per similarità Top-K, che fornisce l'infrastruttura di recupero vettoriale per le applicazioni di IA. |

</details>

<details>
<summary><b>Buffer ad alte prestazioni</b> (7)</summary>

| Funzionalità | Caratteristiche principali |
| --- | --- |
| [Pacchetto dati IPacket](https://newlifex.com/core/packet) | Interfaccia centrale del pacchetto dati per lo slicing zero-copy e i pacchetti concatenati. |
| [Buffer](https://newlifex.com/core/buffers) | Libreria ad alte prestazioni per le operazioni sui buffer, che aggrega componenti come Span e writer poolizzati. |
| [Writer poolizzato PooledByteBufferWriter](https://newlifex.com/core/pooled_byte_buffer_writer) | Writer di buffer poolizzato basato su ArrayPool con supporto all'espansione dinamica. |
| [Span Reader SpanReader](https://newlifex.com/core/span_reader) | Parser ad alte prestazioni per flussi binari senza allocazioni, con supporto a little/big endian. |
| [Span Writer SpanWriter](https://newlifex.com/core/span_writer) | Writer ad alte prestazioni per dati binari senza allocazioni, con supporto a little/big endian. |
| [Helper Span SpanHelper](https://newlifex.com/core/span_helper) | Raccolta di metodi di estensione per Span/ReadOnlySpan che semplifica le operazioni di memoria. |
| [Sequence Reader SequenceReader](https://github.com/NewLifeX/X/blob/dev/Doc/序列读取器SequenceReader.md) | Lettore sequenziale tra segmenti (integrato con shim per i framework meno recenti, disponibile su tutti i 13 TFM). |

</details>

<details>
<summary><b>Framework applicativo</b> (15)</summary>

| Funzionalità | Caratteristiche principali |
| --- | --- |
| [Contenitore di oggetti ObjectContainer](https://newlifex.com/core/object_container) | Dependency injection leggera con supporto a più cicli di vita e pattern di iniezione. |
| [Host applicativo leggero Host](https://newlifex.com/core/host) | Semplifica l'hosting delle applicazioni per creare facilmente servizi in background di lunga durata. |
| [Framework di plugin IPlugin](https://newlifex.com/core/plugin) | Offre un meccanismo standardizzato di gestione dei plugin per lo sviluppo modulare delle applicazioni. |
| [Modello parallelo Actor](https://newlifex.com/core/actor) | Modello di programmazione concorrente semplificato che migliora il throughput tramite l'elaborazione di code di messaggi. |
| [Coda differita DeferredQueue](https://github.com/NewLifeX/X/blob/master/Doc/延迟队列DeferredQueue.md) | Aggrega le modifiche ad alta frequenza e le persiste in batch, riducendo la write amplification. |
| [Event bus EventBus](https://github.com/NewLifeX/X/blob/master/Doc/事件总线EventBus.md) | Dispatch di eventi all'interno del processo con supporto a routing per argomento e messaggi in stile coda. |
| [Delegato a riferimento debole WeakAction](https://newlifex.com/core/weak_action) | Risolve il problema delle perdite di memoria delle sottoscrizioni agli eventi e consente una gestione sicura degli eventi. |
| [Motore di script ScriptEngine](https://newlifex.com/core/script_engine) | Supporta la compilazione e l'esecuzione dinamica di C#, offrendo una flessibile estensibilità tramite script. |
| [Compressione e decompressione](https://newlifex.com/core/compression) | Integra diversi algoritmi di compressione e offre un'interfaccia unificata per la compressione dei dati. |
| [Compressione di archivio Tar e 7Zip](https://github.com/NewLifeX/X/blob/master/Doc/压缩归档Tar与7Zip.md) | Copre l'uso avanzato della compressione di archivio per Tar/Tar.Gz e 7Zip. |
| [Informazioni macchina MachineInfo](https://newlifex.com/core/machine_info) | Ottiene informazioni complete sull'hardware con supporto ai sistemi Windows e Linux. |
| [Libreria Pinyin PinYin](https://newlifex.com/core/pinyin) | Libreria efficiente per la conversione di caratteri cinesi in pinyin, con supporto alla scrittura completa e abbreviata e prestazioni superiori. |
| [Tabella dati DbTable](https://newlifex.com/core/dbtable) | Una tabella dati in memoria per un'elaborazione e un'analisi comoda dei dati. |
| [Parametro di paginazione PageParameter](https://newlifex.com/core/page_parameter) | Incapsula la logica di paginazione, con supporto alla paginazione in vari scenari come Web e API. |
| [Algoritmo Snowflake Snowflake](https://newlifex.com/core/snow_flake) | Algoritmo distribuito di generazione di ID univoci che garantisce l'unicità degli ID in condizioni di elevata concorrenza. |

</details>

<details>
<summary><b>Sicurezza e token</b> (3)</summary>

| Funzionalità | Caratteristiche principali |
| --- | --- |
| [Token di firma digitale distribuito TokenProvider](https://newlifex.com/core/token_provider) | Genera e convalida token distribuiti, garantendo la sicurezza tra più nodi. |
| [Token Web generico JwtBuilder](https://newlifex.com/core/jwt) | Offre generazione, decodifica e convalida di token JWT, semplificando l'autenticazione Web. |
| [Filtro HTTP per token TokenHttpFilter](https://github.com/NewLifeX/X/blob/master/Doc/令牌HTTP过滤器TokenHttpFilter.md) | Inserisce automaticamente i token nelle richieste HTTP e intercetta 401/403 per il rinnovo automatico. |

</details>

<details>
<summary><b>Rete</b> (13)</summary>

| Funzionalità | Caratteristiche principali |
| --- | --- |
| [Server di rete NetServer](https://newlifex.com/core/netserver) | Server TCP/UDP/Unix domain socket ad alte prestazioni che incapsula sessioni e gestione dei dati. |
| [Client di rete NetClient](https://github.com/NewLifeX/X/blob/master/Doc/网络客户端NetClient.md) | Client di rete unificato TCP/UDP/Unix che semplifica la connessione e l'invio/ricezione. |
| [Messaggio IMessage](https://github.com/NewLifeX/X/blob/master/Doc/消息IMessage.md) | Contratto di messaggio request-response che trasporta semantica di direzione e lettura/scrittura dei frame. |
| [Stack del protocollo di messaggistica MessagePump](https://github.com/NewLifeX/X/blob/dev/Doc/消息协议栈.md) | Stack unico con frame pump e codec stateless, con supporto a corpi di frame in streaming di grandi dimensioni e backpressure. |
| [Pipeline di dati Pipe](https://github.com/NewLifeX/X/blob/dev/Doc/数据管道Pipe.md) | Pipeline di dati zero-copy allineata alla forma di System.IO.Pipelines. |
| [Protocollo semplice di scambio messaggi remoti SRMP](https://newlifex.com/core/srmp) | Protocollo RPC leggero con supporto alla serializzazione binaria e al trasporto UDP. |
| [Bilanciamento del carico e failover LoadBalancer](https://github.com/NewLifeX/X/blob/master/Doc/负载均衡与故障转移LoadBalancer.md) | Offre tre strategie di scheduling multi-nodo: failover, polling e racing. |
| [Client HTTP ApiHttpClient](https://newlifex.com/core/api_http) | Basato su un wrapper di HttpClient, semplifica la chiamata e la gestione delle API Web. |
| [Server HTTP HttpServer (dispositivi embedded)](https://newlifex.com/core/httpserver) | Server HTTP leggero con supporto a pipeline middleware, routing parametrizzato e distribuzione di file statici. |
| [Download di rete WebClientX](https://newlifex.com/core/webclient) | WebClient potenziato con supporto a download multithread e ripristinabili. |
| [Server WebSocket (strumento potente per le notifiche downlink IoT)](https://newlifex.com/core/websocket) | Server WebSocket ad alte prestazioni adatto al push di messaggi IoT. |
| [Comunicazione bidirezionale WebSocket](https://github.com/NewLifeX/X/blob/master/Doc/WebSocket双向通信.md) | Presenta le pratiche per handshake, gestione dei frame, heartbeat e chiusura della connessione. |
| [Client di archiviazione file EasyClient](https://github.com/NewLifeX/X/blob/master/NewLife.Core/IO/EasyClient.cs) | Client HTTP di archiviazione file per EasyIO o OSS. |

</details>

> RPC (`ApiServer`/`ApiClient`) è stato spostato in [NewLife.Remoting](https://www.nuget.org/packages/NewLife.Remoting).

## Mappa dell'ecosistema

NewLife è un ecosistema a livelli di progetti open source con versioni indipendenti. La mappa seguente è condivisa testualmente da ogni repository NewLife; ogni progetto rimanda al proprio repository e al pacchetto NuGet principale.

| Progetto | Funzione | Download |
| --- | --- | --- |
| **Fondamenta** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Logging, configurazione, caching, rete, serializzazione, pianificazione e tracciamento APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware dati: tabelle singole su scala di decine di miliardi di righe, sharding automatico, separazione lettura/scrittura, oltre 10 database. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Libreria di rete ad alte prestazioni: 1,77 M pps / 14,5 Gbps su una singola macchina (TCP 1KB, 2026-10), 4 M connessioni TCP persistenti. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Comunicazione di protocollo e framework RPC per applicazioni client/server e dispositivi IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Installa applicazioni .NET come servizi di sistema operativo: servizi Windows e systemd di Linux. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Modelli di progetto `dotnet new` per console, web, API, servizi, dati e IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Dati e messaggistica** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Client Redis con latenza in microsecondi, milioni di operazioni al secondo e code di messaggi integrate. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Client RocketMQ interamente gestito per Apache RocketMQ e Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Client e server MQTT, inclusa la connettività IoT di Alibaba Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Database ibrido in C#: embedded o in rete, relazionale, serie temporali, coda di messaggi e KV in un unico prodotto. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Driver MySql e livello di supporto basati sullo stack dati NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Driver ADO.NET TDengine interamente gestito con trasporti REST, WebSocket e RPC nativo, senza dipendenze native. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Driver ADO.NET Presto/Trino in puro C# senza dipendenze di terze parti e con integrazione dell'ORM XCode. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web e distribuzione** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Framework rapido per piattaforme di amministrazione: permessi, SSO, server OAuth e scaffolding CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Esempio front-end disaccoppiato per Cube: back-end WebAPI con Swagger e client React, Vue e Blazor. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Piattaforma di servizi distribuiti: gestione dei nodi, APM, centro di configurazione, registry e centro di rilascio. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Piattaforma di scheduling per attività distribuite e dati in tempo reale con sharding, nuovi tentativi e backfill. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **IA e visione** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Client unificato per 46 provider LLM, più ChatAI, un'applicazione web di chat pronta all'uso. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Base di imaging interamente gestita: modello di pixel, contratti dei codec, disegno e metadati senza alcuna dipendenza nativa. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Algoritmi di visione: OCR, codici a barre, rilevamento di oggetti e riconoscimento facciale su NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Machine learning tabellare per .NET: trasforma tabelle di database e fogli Excel in modelli di previsione e classificazione distribuibili. | — |
| **Industriale e IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Libreria standard IoT che definisce contratti di protocollo e astrazioni dei dispositivi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Implementazione Modbus TCP/RTU/ASCII su NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Protocollo per PLC Siemens su NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Protocollo per PLC Omron su NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Protocollo per PLC Mitsubishi Melsec su NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Driver di comunicazione per PLC Schneider basato su Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Client OPC per l'accesso ai dati industriali. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Stack del protocollo BACnet per l'automazione degli edifici. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Protocollo LoRaWAN a basso consumo per connettività IoT a lungo raggio. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Piattaforma IoT open source leggera con gestione di gateway e dispositivi. | — |
| **Telematica veicolare** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Protocollo di posizionamento veicolare JT/T 808: oltre 70 corpi di messaggio, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protocollo piattaforma-piattaforma JT/T 809 per le autorità dei trasporti. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Video a bordo veicolo JT/T 1078: parsing RTP, remuxing FLV/fMP4 e streaming live. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Componenti di dominio** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Un unico pacchetto per Excel, Word, PPT, PDF e oltre 15 formati di documento. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Audio multipiattaforma: codec, I/O dei dispositivi, DSP, container e streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Codec video, formati di container, elaborazione dei frame e streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Interfaccia unificata per Baidu, AMap, Tencent e Tianditu con geocodifica e conversione di coordinate. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Geolocalizzazione IPv4 con database offline mappato in memoria e fallback su API online. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Libreria per l'identificazione delle festività cinesi e dei giorni lavorativi compensati, con dati annuali integrati e supporto alle festività lunari, completamente offline. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Strumenti e prodotti** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Cassetta degli attrezzi per sviluppatori: rete, porta seriale, crittografia, regex, Modbus e MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Estensioni per gli unit test: classi base di test, test basati su dati e supporto alla dependency injection. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Sistema di gestione del codice sorgente Git ospitato autonomamente. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Installa automaticamente il runtime .NET corrispondente quando viene avviato da un host meno recente. | — |

> I badge mostrano il pacchetto principale di ogni progetto; i pacchetti di tema, estensione e satellite sono elencati nelle rispettive pagine NuGet. Gli oltre 30 pacchetti non elencati qui (FTP, estensioni Office, driver di protocollo e altro) sono disponibili nell'[organizzazione NewLifeX](https://github.com/NewLifeX) e su [newlifex.com](https://newlifex.com).

## Documentazione

### Guide

- [Contenuto della libreria principale](https://github.com/NewLifeX/X/blob/master/Doc/核心库目录.md): indice degli articoli sui componenti principali, raggruppati per modulo
- [Analisi della compatibilità AOT](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md): ambito NativeAOT, conclusioni misurate (smoke <!--aot-smoke:start-->31/31<!--aot-smoke:end-->), matrice RID e limiti noti
- [Localizzazione](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md): lingue supportate e uso di base
- [Architettura mobile](https://github.com/NewLifeX/X/blob/dev/Doc/移动端技术架构.md): stack mobile .NET, scelta del framework UI, packaging APK e note su AOT
- [Esempi](https://github.com/NewLifeX/X/tree/master/Samples): esempi per console, servizi, Http, IoT e mobile

### Note di rilascio

- [ChangeLog.md](https://github.com/NewLifeX/X/blob/master/ChangeLog.md): cronologia delle versioni

## Contribuire

### Compilazione e test

La soluzione si apre in Visual Studio (versione più recente) e si compila anche con la CLI .NET; i file di progetto restano volutamente semplici, così un clone appena creato compila senza configurazione aggiuntiva.

```bash
dotnet build NewLife.Core/NewLife.Core.csproj -c Release
dotnet test XUnitTest.Core -c Release
```

- Esecuzione completamente parallela: `Tools/Scripts/run-tests.ps1` (parallelismo multi-host, protezione tramite timeout e riepilogo trx)
- Smoke NativeAOT: `AotSmoke/`, CI in `.github/workflows/aot.yml`
- Benchmark: `Benchmark/` (BenchmarkDotNet)

### Struttura del repository

| Directory | Descrizione |
| --- | --- |
| `NewLife.Core/` | Sorgenti della libreria principale (logging, rete, caching, serializzazione, …) |
| `NewLife.Core.SourceGenerator/` | Generatore di sorgenti distribuito come `analyzers/` all'interno del pacchetto |
| `Doc/` | Documentazione delle funzionalità e indice degli articoli |
| `Samples/` | Esempi per console / servizi / Http / IoT / mobile |
| `Benchmark/` | Benchmark delle prestazioni con BenchmarkDotNet |
| `XUnitTest.Core/` | Unit test principali (net8.0 / net9.0 / net10.0 / net11.0 and their `-windows` variants) | |
| `XUnitTest.Compat/`, `XUnitTest.Net6/` | Test di compatibilità tra versioni |
| `AotSmoke/` | Progetto smoke NativeAOT |

### Rilascio

Un tag con prefisso `v` (ad esempio `v12.1.2026.1201`) attiva `.github/workflows/publish.yml`. Il workflow crea il pacchetto, lo pubblica su NuGet.org e GitHub Packages e crea una GitHub Release le cui note provengono dalla sezione corrispondente di `ChangeLog.md` (gli asset includono nupkg e snupkg). Un'esecuzione manuale pubblica solo i pacchetti e non crea una Release.

### Documentazione di sviluppo

La directory `Doc/` contiene un insieme di documentazione delle funzionalità che rispecchia il codice: requisiti → tracciamento delle funzionalità → architettura. Questi documenti sono scritti in cinese.

- [Requisiti](https://github.com/NewLifeX/X/blob/master/Doc/需求文档.md): visione, obiettivi principali e requisiti funzionali
- [Elenco delle funzionalità](https://github.com/NewLifeX/X/blob/master/Doc/功能清单.md): stato di implementazione, test e commenti di ogni funzionalità
- [Progettazione dell'architettura](https://github.com/NewLifeX/X/blob/master/Doc/架构设计.md): livelli, componenti e decisioni di progettazione chiave

### Feedback

- Prima di inviare, assicurati che `dotnet build` e gli unit test pertinenti abbiano esito positivo; segui le convenzioni del repository per lo stile del codice e i messaggi di commit.
- Segnala bug e suggerimenti tramite [Issue](https://github.com/NewLifeX/X/issues); gli Star e le PR sono benvenuti.

## Team

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Fondato nel 2002, il team NewLife si occupa da più di due decenni dell'ecosistema .NET e IoT, mantiene quasi 100 progetti open source (44 dei quali sono il nucleo di questa mappa) e offre soluzioni integrate hardware e software per i settori energia, logistica, sanità, controllo industriale e internet. Il nostro motto è "l'apprendimento non ha anzianità — la padronanza conquista il rispetto".

I componenti open source sono stati scaricati <!--nuget-total:start-->6.48M<!--nuget-total:end--> volte da NuGet (a livello di ecosistema, al 2026-10).

Sito web: https://newlifex.com · Organizzazione open source: https://github.com/NewLifeX

<details>
<summary>Account ufficiale WeChat: 智能大石头 (scansiona per seguire)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Licenza

Questo progetto è distribuito con licenza [MIT](https://github.com/NewLifeX/X/blob/master/LICENSE); il certificato strong-name `newlife.snk` è pubblicato per consentirti di compilare e sostituire le assembly autonomamente, e i sorgenti possono essere modificati e ridistribuiti senza attribuzione.

> Se questo progetto ti è utile, lasciagli una Star, condividilo con il tuo team o invia suggerimenti di miglioramento tramite Issue/PR.
