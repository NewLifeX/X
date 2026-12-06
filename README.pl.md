# NewLife.Core - Biblioteka podstawowa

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

**NewLife.Core** to fundament ekosystemu NewLife: jeden pakiet zapewniający logowanie, konfigurację, pamięć podręczną, obsługę sieci, serializację, harmonogram zadań, kontener obiektów i śledzenie APM. Jest gotowy na NativeAOT, dostarcza komunikaty czasu działania w <!--locale-count:start-->31<!--locale-count:end--> językach, obsługuje 13 platform docelowych od net45 do net11.0 i napędza XCode, Cube, Redis, Stardust oraz ponad 30 pokrewnych projektów.

Samouczek biblioteki podstawowej: [https://newlifex.com/core](https://newlifex.com/core)  

> ⚠️ To tłumaczenie może być nieaktualne; wiążąca jest [wersja angielska README](README.md).

**Spis treści**: [Szybki start](#szybki-start) · [Dlaczego NewLife.Core](#dlaczego-newlifecore) · [Główne funkcje](#główne-funkcje) · [Mapa ekosystemu](#mapa-ekosystemu) · [Dokumentacja](#dokumentacja) · [Współtworzenie](#współtworzenie) · [Zespół](#zespół) · [Licencja](#licencja)

## Szybki start

### Instalacja

```bash
dotnet add package NewLife.Core
```

### Minimalny przykład

```csharp
using NewLife.Caching;
using NewLife.Log;

XTrace.UseConsole();                    // console log (also writes to file)
XTrace.WriteLine("Hello NewLife");

var cache = new MemoryCache();          // in-memory cache
cache.Set("key", "value", 60);          // expires in 60 seconds
var value = cache.Get<String>("key");   // read back
```

### Szkielet projektu z szablonu

Uruchom następujące polecenia w wierszu poleceń, aby szybko wypróbować komponenty NewLife:

```
dotnet new install NewLife.Templates
dotnet new nconsole --name test
cd test
dotnet run
```

### Obsługa platform

| Element | Pokrycie |
| --- | --- |
| Platformy docelowe | 13 w jednym pakiecie: net45, net461, net462, netstandard2.0, netstandard2.1, net6.0, net6.0-windows, net8.0, net8.0-windows, net10.0, net10.0-windows, net11.0, net11.0-windows |
| System operacyjny i architektura | Windows, Linux, macOS, Android, iOS; x64, x86, arm64, arm, loongarch64, riscv64, s390x |
| NativeAOT | <!--aot-scenarios:start-->31<!--aot-scenarios:end--> scenariuszy podstawowych objętych pomiarem; macierz testów dymnych CI dla wielu RID (win-x64, linux-x64, linux-arm64 i linux-loongarch64 to blokujące bramki). Wtyczki i skrypty z założenia nie są zgodne z AOT — zobacz [Analiza zgodności z AOT](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md) |
| Lokalizacja czasu działania | <!--locale-count:start-->31<!--locale-count:end--> wbudowanych języków; komunikaty logów i wyjątków są lokalizowane w czasie działania bez zmiany miejsc wywołań (zobacz [Lokalizacja](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md)) |
| Starsze platformy | net40: `dotnet add package NewLife.Core --version 10.10.2024.801-net40` (net40/net45/net461); net20: `--version 10.10.2024.701-net20` (tylko net20). Zamrożone kompilacje z 2024-08, które nie śledzą aktualizacji głównej linii. |

## Dlaczego NewLife.Core

- **Jeden pakiet dla wspólnej infrastruktury**: logowanie, konfiguracja, pamięć podręczna, obsługa sieci, serializacja, harmonogram zadań, kontener obiektów i DI — jedno odwołanie wystarczy.
- **Szerokie pokrycie, nowoczesne środowisko uruchomieniowe**: 13 platform docelowych w jednym pakiecie (net45 → net11.0, w tym warianty Windows), gotowość na NativeAOT na ścieżce podstawowej oraz komunikaty czasu działania przetłumaczone na <!--locale-count:start-->31<!--locale-count:end--> języków — to samo API dla systemów dziedziczonych i nowych projektów.
- **Sprawdzony w skali ekosystemu**: ten sam fundament napędza XCode (pojedyncze tabele z 10 miliardami wierszy), Net (1,77 mln pps / 14,5 Gbps, TCP 1KB), Redis i Stardust (dziesiątki miliardów rekordów).
- **Powściągliwe zależności, liberalna licencja**: tylko BCL i pakiety zgodności firmy Microsoft; licencja MIT, więc możesz modyfikować kod i zmieniać markę (zobacz [Licencja](#licencja)).

## Główne funkcje

<details>
<summary><b>Podstawowe rozszerzenia</b> (10)</summary>

| Funkcja | Kluczowe cechy |
| --- | --- |
| [Narzędzie konwersji typów Utility](https://newlifex.com/core/utility) | Zapewnia wydajną konwersję typów z obsługą różnych formatów i obsługą wyjątków. |
| [Rozszerzenia ciągów znaków StringHelper](https://newlifex.com/core/string_helper) | Zawiera różne operacje na ciągach znaków, takie jak obcinanie, kodowanie i formatowanie. |
| [Rozszerzenia ścieżek PathHelper](https://newlifex.com/core/path_helper) | Inteligentnie obsługuje wiele formatów ścieżek, zapewniając zgodność kodu między platformami. |
| [Rozszerzenia danych IOHelper](https://newlifex.com/core/io_helper) | Optymalizuje operacje we/wy, zapewniając wydajną konwersję między strumieniami danych a tablicami bajtów. |
| [Rozszerzenia procesów ProcessHelper](https://newlifex.com/core/process_helper) | Upraszcza operacje na procesach wygodnymi metodami pobierania informacji o procesach i zarządzania nimi. |
| [Informacje o środowisku Runtime](https://newlifex.com/core/runtime) | Zapewnia proste metody pobierania informacji o środowisku uruchomieniowym aplikacji, wygodne przy debugowaniu i diagnostyce. |
| [Klasa bazowa DisposeBase](https://newlifex.com/core/disposebase) | Zapewnia standardowy wzorzec zwalniania zasobów, który skutecznie zapobiega wyciekom pamięci i zasobów. |
| [Rozszerzenia refleksji Reflect](https://newlifex.com/core/reflect) | Wydajne narzędzia refleksji do szybkiego odczytu i zapisu składowych obiektów. |
| [Rozszerzenia zabezpieczeń SecurityHelper](https://newlifex.com/core/security_helper) | Integruje algorytmy szyfrowania i odszyfrowywania, takie jak RSA/AES/DES/MD5, upraszczając operacje związane z bezpieczeństwem. |
| [Hash szerokości i długości geograficznej GeoHash](https://newlifex.com/core/geo_hash) | Koduje szerokość i długość geograficzną w ciągi znaków na potrzeby wyszukiwania pobliskich miejsc. |

</details>

<details>
<summary><b>Logowanie i śledzenie</b> (2)</summary>

| Funkcja | Kluczowe cechy |
| --- | --- |
| [Logowanie ILog](https://newlifex.com/core/log) | Obsługuje wiele metod wyprowadzania logów i zapewnia wydajny zapis asynchroniczny. |
| [Śledzenie ITracer](https://newlifex.com/core/tracer) | Wydajne śledzenie wydajności APM z obsługą integracji z platformą Stardust. |

</details>

<details>
<summary><b>Harmonogram zadań</b> (3)</summary>

| Funkcja | Kluczowe cechy |
| --- | --- |
| [Zaawansowany zegar TimerX](https://newlifex.com/core/timerx) | Zegar o wysokiej precyzji obsługujący planowanie Cron i asynchroniczne wykonywanie okresowe. |
| [Wyrażenia Cron](https://newlifex.com/core/cron) | Zapewnia zadania planowane w stylu Crona linuksowego z dopasowaniem na poziomie sekund. |
| [Dostawca czasu TimeProvider](https://newlifex.com/core/timerx_timeprovider) | Ujednolicona abstrakcja czasu i obliczanie czasu upływu z wysoką precyzją, wygodne przy zgodności między wersjami. |

</details>

<details>
<summary><b>System konfiguracji</b> (4)</summary>

| Funkcja | Kluczowe cechy |
| --- | --- |
| [System konfiguracji Config](https://newlifex.com/core/config) | Ujednolicone ramy konfiguracji obsługujące wiele formatów, wiele źródeł i przeładowywanie na gorąco. |
| [Dostawca konfiguracji IConfigProvider](https://github.com/NewLifeX/X/blob/master/Doc/配置提供者IConfigProvider.md) | Ujednolicony interfejs konfiguracji obsługujący wywołania zwrotne i model węzłów konfiguracji. |
| [Konfiguracja rdzenia Setting](https://newlifex.com/core/setting) | Zarządza konfiguracją komponentów rdzenia, kontrolując podstawowe zachowania, takie jak logowanie i obsługa sieci. |
| [Konfiguracja systemowa SysConfig](https://newlifex.com/core/sysconfig) | Zarządza konfiguracją systemową aplikacji z obsługą konfiguracji lokalnej, rozproszonej i szyfrowanej. |

</details>

<details>
<summary><b>Serializacja</b> (7)</summary>

| Funkcja | Kluczowe cechy |
| --- | --- |
| [Serializacja JSON](https://newlifex.com/core/json) | Wydajne narzędzie JSON obsługujące serializację w różnych złożonych scenariuszach. |
| [Serializacja XML](https://newlifex.com/core/xml) | Zapewnia serializację i deserializację XML oraz konwersję między obiektami a XML. |
| [Serializacja binarna](https://newlifex.com/core/binary) | Wydajna serializacja binarna obsługująca złożone grafy obiektów i kontrolę wersji. |
| [Zaawansowana serializacja binarna](https://newlifex.com/core/advanced_binary) | Zaawansowany przewodnik po kodowaniu i dekodowaniu bez alokacji w całym przepływie komunikatów protokołu. |
| [Parser CSV CsvFile](https://newlifex.com/core/csv_file) | Szybki odczyt i zapis plików CSV z obsługą niestandardowych separatorów i wiązaniem danych. |
| [Baza danych CSV CsvDb](https://newlifex.com/core/csv_db) | Wykorzystuje pliki CSV jako bazę danych, obsługując podstawowe operacje tworzenia, odczytu, aktualizacji i usuwania. |
| [Lekki czytnik Excel ExcelReader](https://newlifex.com/core/excel_reader) | Szybko czyta pliki Excel bez zależności od pakietu Office, obsługując duże ilości danych. |

</details>

<details>
<summary><b>Pamięć podręczna</b> (7)</summary>

| Funkcja | Kluczowe cechy |
| --- | --- |
| [Ujednolicony interfejs pamięci podręcznej ICache](https://newlifex.com/core/icache) | Definiuje standardowe operacje pamięci podręcznej i udostępnia wiele implementacji, takich jak pamięć i Redis. |
| [Architektura pamięci podręcznej ICacheProvider](https://newlifex.com/core/icacheprovider) | Zarządza instancjami ICache i udostępnia je, obsługując wiele współistniejących pamięci podręcznych. |
| [Pamięć podręczna MemoryCache](https://newlifex.com/core/memory_cache) | Wydajna samodzielna pamięć podręczna obsługująca zasady wygasania i limitu pojemności. |
| [Pula obiektów ObjectPool](https://newlifex.com/core/object_pool) | Ponownie wykorzystuje kosztowne obiekty, poprawiając wydajność i zmniejszając obciążenie GC. |
| [Pula obiektów Pool](https://github.com/NewLifeX/X/blob/master/Doc/对象池Pool.md) | Wydajna uniwersalna pula obiektów oparta na CAS, która zmniejsza obciążenie GC. |
| [Pamięć podręczna rozproszona NewLife.Redis](https://newlifex.com/core/redis) | Implementacja rozproszonej pamięci podręcznej oparta na Redisie, obsługująca wiele struktur danych. |
| [Magazyn wektorów IVectorStore](https://github.com/NewLifeX/X/blob/master/NewLife.Core/Data/IVectorStore.cs) | Interfejs zarządzania kolekcjami wektorów obsługujący wyszukiwanie podobieństwa Top-K, zapewniający infrastrukturę wyszukiwania wektorowego dla aplikacji AI. |

</details>

<details>
<summary><b>Wydajne bufory</b> (7)</summary>

| Funkcja | Kluczowe cechy |
| --- | --- |
| [Pakiet danych IPacket](https://newlifex.com/core/packet) | Podstawowy interfejs pakietu danych do dzielenia bez kopiowania i łączenia pakietów w łańcuchy. |
| [Bufory Buffers](https://newlifex.com/core/buffers) | Wydajna biblioteka operacji na buforach, łącząca komponenty takie jak Span i pisarze oparte na pulach. |
| [Pisarz z puli PooledByteBufferWriter](https://newlifex.com/core/pooled_byte_buffer_writer) | Pisarz bufora z puli oparty na ArrayPool, obsługujący dynamiczne rozszerzanie. |
| [Czytnik Span SpanReader](https://newlifex.com/core/span_reader) | Bezalokacyjny wydajny parser strumienia binarnego obsługujący kolejność bajtów little/big endian. |
| [Pisarz Span SpanWriter](https://newlifex.com/core/span_writer) | Bezalokacyjny wydajny pisarz danych binarnych obsługujący kolejność bajtów little/big endian. |
| [Pomocnik Span SpanHelper](https://newlifex.com/core/span_helper) | Zbiór metod rozszerzających Span/ReadOnlySpan, który upraszcza operacje na pamięci. |
| [Czytnik sekwencji SequenceReader](https://github.com/NewLifeX/X/blob/dev/Doc/序列读取器SequenceReader.md) | Czytnik sekwencyjny działający między segmentami (uzupełniony podkładkami dla starszych platform, dostępny na wszystkich 13 TFM). |

</details>

<details>
<summary><b>Ramy aplikacji</b> (15)</summary>

| Funkcja | Kluczowe cechy |
| --- | --- |
| [Kontener obiektów ObjectContainer](https://newlifex.com/core/object_container) | Lekkie wstrzykiwanie zależności obsługujące wiele okresów życia i wzorców wstrzykiwania. |
| [Lekki host aplikacji Host](https://newlifex.com/core/host) | Upraszcza hostowanie aplikacji, ułatwiając budowanie długotrwale działających usług w tle. |
| [Ramy wtyczek IPlugin](https://newlifex.com/core/plugin) | Zapewnia standardowy mechanizm zarządzania wtyczkami dla modułowego rozwoju aplikacji. |
| [Model równoległości Actor](https://newlifex.com/core/actor) | Uproszczony model programowania współbieżnego, który zwiększa przepustowość przez przetwarzanie kolejek komunikatów. |
| [Kolejka odroczona DeferredQueue](https://github.com/NewLifeX/X/blob/master/Doc/延迟队列DeferredQueue.md) | Agreguje zmiany o wysokiej częstotliwości i zapisuje je partiami, zmniejszając amplifikację zapisu. |
| [Magistrala zdarzeń EventBus](https://github.com/NewLifeX/X/blob/master/Doc/事件总线EventBus.md) | Wysyłanie zdarzeń w obrębie procesu z obsługą trasowania tematów i komunikatów w stylu kolejki. |
| [Delegat słabej referencji WeakAction](https://newlifex.com/core/weak_action) | Rozwiązuje problem wycieku pamięci przy subskrypcji zdarzeń i umożliwia bezpieczną obsługę zdarzeń. |
| [Silnik skryptów ScriptEngine](https://newlifex.com/core/script_engine) | Obsługuje dynamiczną kompilację i wykonywanie kodu C#, zapewniając elastyczną rozszerzalność przez skrypty. |
| [Kompresja i dekompresja](https://newlifex.com/core/compression) | Integruje wiele algorytmów kompresji i zapewnia ujednolicony interfejs do kompresji danych. |
| [Kompresja archiwów Tar i 7Zip](https://github.com/NewLifeX/X/blob/master/Doc/压缩归档Tar与7Zip.md) | Obejmuje zaawansowane zastosowania kompresji archiwów Tar/Tar.Gz i 7Zip. |
| [Informacje o maszynie MachineInfo](https://newlifex.com/core/machine_info) | Kompleksowo pobiera informacje o sprzęcie z obsługą systemów Windows i Linux. |
| [Biblioteka Pinyin PinYin](https://newlifex.com/core/pinyin) | Wydajna biblioteka konwersji znaków chińskich na pinyin, obsługująca zapis pełny i skrócony, o doskonałej wydajności. |
| [Tabela danych DbTable](https://newlifex.com/core/dbtable) | Tabela danych w pamięci, wygodna do przetwarzania i analizy danych. |
| [Parametr stronicowania PageParameter](https://newlifex.com/core/page_parameter) | Hermetyzuje logikę stronicowania, obsługując paginację w różnych scenariuszach, takich jak Web i API. |
| [Algorytm Snowflake Snowflake](https://newlifex.com/core/snow_flake) | Algorytm generowania unikalnych identyfikatorów rozproszonych, gwarantujący unikalność identyfikatorów przy dużej współbieżności. |

</details>

<details>
<summary><b>Bezpieczeństwo i tokeny</b> (3)</summary>

| Funkcja | Kluczowe cechy |
| --- | --- |
| [Rozproszony token podpisu cyfrowego TokenProvider](https://newlifex.com/core/token_provider) | Generuje i weryfikuje tokeny rozproszone, zapewniając bezpieczeństwo między wieloma węzłami. |
| [Uniwersalny token webowy JwtBuilder](https://newlifex.com/core/jwt) | Zapewnia generowanie, dekodowanie i weryfikację tokenów JWT, upraszczając uwierzytelnianie w aplikacjach webowych. |
| [Filtr HTTP tokenów TokenHttpFilter](https://github.com/NewLifeX/X/blob/master/Doc/令牌HTTP过滤器TokenHttpFilter.md) | Automatycznie wstrzykuje tokeny do żądań HTTP i przechwytuje odpowiedzi 401/403, aby odnowić token. |

</details>

<details>
<summary><b>Obsługa sieci</b> (13)</summary>

| Funkcja | Kluczowe cechy |
| --- | --- |
| [Serwer sieciowy NetServer](https://newlifex.com/core/netserver) | Wydajny serwer gniazd TCP/UDP/Unix domain socket, hermetyzujący sesje i obsługę danych. |
| [Klient sieciowy NetClient](https://github.com/NewLifeX/X/blob/master/Doc/网络客户端NetClient.md) | Ujednolicony klient sieciowy TCP/UDP/Unix, który upraszcza nawiązywanie połączeń oraz wysyłanie i odbiór danych. |
| [Komunikat IMessage](https://github.com/NewLifeX/X/blob/master/Doc/消息IMessage.md) | Kontrakt komunikatu typu żądanie-odpowiedź przenoszący semantykę kierunku oraz odczyt i zapis ramek. |
| [Stos protokołu komunikatów MessagePump](https://github.com/NewLifeX/X/blob/dev/Doc/消息协议栈.md) | Jeden stos łączący pompę ramek i bezstanowy kodek, obsługujący duże treści ramek strumieniowych oraz backpressure. |
| [Potok danych Pipe](https://github.com/NewLifeX/X/blob/dev/Doc/数据管道Pipe.md) | Potok danych bez kopiowania, zgodny kształtem z System.IO.Pipelines. |
| [Prosty protokół wymiany komunikatów zdalnych SRMP](https://newlifex.com/core/srmp) | Lekki protokół RPC obsługujący serializację binarną i transport UDP. |
| [Równoważenie obciążenia i przełączanie awaryjne LoadBalancer](https://github.com/NewLifeX/X/blob/master/Doc/负载均衡与故障转移LoadBalancer.md) | Zapewnia trzy strategie planowania między węzłami: przełączanie awaryjne, odpytywanie i wyścig. |
| [Klient HTTP ApiHttpClient](https://newlifex.com/core/api_http) | Oparty na otoczce HttpClient, upraszcza wywoływanie interfejsów Web API i obsługę odpowiedzi. |
| [Serwer HTTP HttpServer (urządzenia wbudowane)](https://newlifex.com/core/httpserver) | Lekki serwer HTTP obsługujący potoki oprogramowania pośredniczącego, trasowanie z parametrami i udostępnianie plików statycznych. |
| [Pobieranie z sieci WebClientX](https://newlifex.com/core/webclient) | Rozszerzony WebClient obsługujący wielowątkowe i wznawialne pobieranie. |
| [Serwer WebSocket (potężne narzędzie do powiadomień downlink w IoT)](https://newlifex.com/core/websocket) | Wydajny serwer WebSocket odpowiedni do wypychania komunikatów IoT. |
| [Dwukierunkowa komunikacja WebSocket](https://github.com/NewLifeX/X/blob/master/Doc/WebSocket双向通信.md) | Przedstawia praktyki dotyczące uzgadniania połączenia, obsługi ramek, heartbeatu i zamykania połączenia. |
| [Klient przechowywania plików EasyClient](https://github.com/NewLifeX/X/blob/master/NewLife.Core/IO/EasyClient.cs) | Klient przechowywania plików przez HTTP dla EasyIO lub OSS. |

</details>

> RPC (`ApiServer`/`ApiClient`) zostało przeniesione do [NewLife.Remoting](https://www.nuget.org/packages/NewLife.Remoting).

## Mapa ekosystemu

NewLife to warstwowy ekosystem niezależnie wersjonowanych projektów open source. Poniższa mapa jest udostępniana dosłownie w każdym repozytorium NewLife; każdy projekt zawiera link do swojego repozytorium i głównego pakietu NuGet.

| Projekt | Co robi | Pobrania |
| --- | --- | --- |
| **Fundament** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Rejestrowanie logów, konfiguracja, pamięć podręczna, obsługa sieci, serializacja, harmonogram zadań i śledzenie APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Oprogramowanie pośredniczące do danych: pojedyncze tabele w skali dziesiątek miliardów wierszy, automatyczne fragmentowanie, rozdzielenie odczytu i zapisu, ponad 10 baz danych. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Wydajna biblioteka sieciowa: 1,77 mln pps / 14,5 Gbps na jednej maszynie (TCP 1KB, 2026-10), 4 mln długotrwałych połączeń TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Komunikacja protokołami i framework RPC dla aplikacji klient/serwer oraz urządzeń IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Instaluje aplikacje .NET jako demony systemowe: usługi Windows i systemd w Linuksie. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Szablony projektów `dotnet new` dla projektów konsolowych, web, API, usług, danych i IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Dane i komunikacja** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Klient Redis z opóźnieniem w mikrosekundach, milionami operacji na sekundę i wbudowanymi kolejkami komunikatów. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | W pełni zarządzany klient RocketMQ dla Apache RocketMQ i Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Klient i serwer MQTT, w tym łączność z Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Hybrydowa baza danych w C#: wbudowana lub sieciowa, relacyjna, szeregów czasowych, kolejka komunikatów i KV w jednym. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Sterownik MySql i warstwa pomocnicza zbudowana na stosie danych NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | W pełni zarządzany sterownik ADO.NET do TDengine z transportem REST, WebSocket i natywnym RPC, bez zależności natywnych. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Czysty sterownik ADO.NET Presto/Trino w C# bez zależności innych firm, z integracją z ORM XCode. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web i systemy rozproszone** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Framework do szybkiego budowania platform administracyjnych: uprawnienia, SSO, serwer OAuth i szkielet CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Rozdzielony przykład frontendu dla Cube: backend WebAPI z dokumentacją Swagger oraz klienci React, Vue i Blazor. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Rozproszona platforma usług: zarządzanie węzłami, APM, centrum konfiguracji, rejestr usług i centrum wydań. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Platforma do rozproszonych zadań i planowania danych w czasie rzeczywistym z fragmentowaniem, ponowieniami i uzupełnianiem zaległości. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI i wizja** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Ujednolicony klient dla 46 dostawców LLM oraz ChatAI — gotowa do uruchomienia aplikacja czatu webowego. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | W pełni zarządzany fundament przetwarzania obrazu: model pikseli, kontrakty kodeków, rysowanie i metadane bez zależności natywnych. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Algorytmy wizji komputerowej: OCR, kody kreskowe, wykrywanie obiektów i rozpoznawanie twarzy na bazie NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Uczenie maszynowe na danych tabelarycznych dla .NET: zamień tabele baz danych i arkusze Excel w gotowe do wdrożenia modele prognozowania i klasyfikacji. | — |
| **Przemysł i IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Standardowa biblioteka IoT definiująca kontrakty protokołów i abstrakcje urządzeń. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Implementacja Modbus TCP/RTU/ASCII na bazie NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Protokół sterowników Siemens PLC na bazie NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Protokół sterowników Omron PLC na bazie NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Protokół sterowników Mitsubishi Melsec PLC na bazie NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Sterownik komunikacji ze sterownikami Schneider zbudowany na Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Klient OPC do dostępu do danych przemysłowych. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Stos protokołów automatyki budynkowej BACnet. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Protokół LoRaWAN o małym zużyciu energii do łączności IoT na duże odległości. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Lekka platforma IoT open source z zarządzaniem bramami i urządzeniami. | — |
| **Telematyka pojazdów** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Protokół pozycjonowania pojazdów JT/T 808: ponad 70 typów treści komunikatów, wersje 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protokół platforma-platforma JT/T 809 dla organów transportu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Wideo pokładowe JT/T 1078: parsowanie RTP, remuksowanie do FLV/fMP4 i transmisja strumieniowa na żywo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Komponenty domenowe** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Jeden pakiet dla Excel, Word, PPT, PDF i ponad 15 formatów dokumentów. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Wieloplatformowe audio: kodeki, wejście/wyjście urządzeń, DSP, kontenery i strumieniowanie. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Kodeki wideo, formaty kontenerów, przetwarzanie klatek i strumieniowanie. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Ujednolicony interfejs dla Baidu, AMap, Tencent i Tianditu z geokodowaniem i konwersją współrzędnych. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Geolokalizacja IPv4 z bazą danych offline mapowaną w pamięci i zapasowym interfejsem API online. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Biblioteka rozpoznawania chińskich świąt i dni roboczych wyrównawczych z wbudowanymi danymi rocznymi i obsługą świąt księżycowych, w pełni offline. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Narzędzia i produkty** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Zestaw narzędzi dla programistów: sieć, port szeregowy, kryptografia, wyrażenia regularne, Modbus i MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Rozszerzenia testów jednostkowych: klasy bazowe testów, testy sterowane danymi i pomocniki wstrzykiwania zależności. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Samodzielnie hostowany system zarządzania kodem źródłowym Git. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Automatycznie instaluje pasujące środowisko uruchomieniowe .NET, gdy zostanie uruchomiony ze starszego hosta. | — |

> Odznaki pokazują główny pakiet każdego projektu; pakiety motywów, rozszerzeń i satelitarne są wymienione na ich stronach NuGet. Ponad 30 pakietów niewymienionych tutaj (FTP, rozszerzenia Office, sterowniki protokołów i inne) jest dostępnych w [organizacji NewLifeX](https://github.com/NewLifeX) i na [newlifex.com](https://newlifex.com).

## Dokumentacja

### Przewodniki

- [Zawartość biblioteki podstawowej](https://github.com/NewLifeX/X/blob/master/Doc/核心库目录.md): indeks artykułów o komponentach rdzenia, pogrupowanych według modułów
- [Analiza zgodności z AOT](https://github.com/NewLifeX/X/blob/master/Doc/AOT兼容性分析.md): zakres NativeAOT, zmierzone wnioski (test dymny <!--aot-smoke:start-->31/31<!--aot-smoke:end-->), macierz RID i znane ograniczenia
- [Lokalizacja](https://github.com/NewLifeX/X/blob/master/Doc/多语言本地化.md): obsługiwane języki i podstawowe użycie
- [Architektura mobilna](https://github.com/NewLifeX/X/blob/dev/Doc/移动端技术架构.md): stos mobilny .NET, wybór frameworka UI, pakowanie APK i uwagi dotyczące AOT
- [Przykłady](https://github.com/NewLifeX/X/tree/master/Samples): przykłady konsolowe, usługowe, Http, IoT i mobilne

### Informacje o wersjach

- [ChangeLog.md](https://github.com/NewLifeX/X/blob/master/ChangeLog.md): historia wersji

## Współtworzenie

### Kompilacja i testy

Rozwiązanie można otworzyć w Visual Studio (najnowsza wersja) i skompilować również za pomocą interfejsu wiersza poleceń .NET; pliki projektów pozostają celowo proste, dzięki czemu świeżo sklonowane repozytorium kompiluje się od razu.

```bash
dotnet build NewLife.Core/NewLife.Core.csproj -c Release
dotnet test XUnitTest.Core -c Release
```

- Pełne uruchomienie równoległe: `Tools/Scripts/run-tests.ps1` (wielohostowa równoległość, ochrona przed przekroczeniem limitu czasu i podsumowanie trx)
- Test dymny NativeAOT: `AotSmoke/`, CI w `.github/workflows/aot.yml`
- Benchmarki: `Benchmark/` (BenchmarkDotNet)

### Struktura repozytorium

| Katalog | Opis |
| --- | --- |
| `NewLife.Core/` | Źródła biblioteki podstawowej (logowanie, obsługa sieci, pamięć podręczna, serializacja, …) |
| `NewLife.Core.SourceGenerator/` | Generator kodu źródłowego dostarczany jako `analyzers/` w pakiecie |
| `Doc/` | Dokumentacja możliwości i indeks artykułów |
| `Samples/` | Przykłady konsolowe / usługowe / Http / IoT / mobilne |
| `Benchmark/` | Benchmarki wydajności BenchmarkDotNet |
| `XUnitTest.Core/` | Główne testy jednostkowe (net8.0 / net9.0 / net10.0 / net11.0 and their `-windows` variants) | |
| `XUnitTest.Compat/`, `XUnitTest.Net6/` | Testy zgodności między wersjami |
| `AotSmoke/` | Projekt testu dymnego NativeAOT |

### Wydanie

Wypchnij tag z prefiksem `v` (na przykład `v12.1.2026.1201`), aby uruchomić `.github/workflows/publish.yml`. Przepływ pracy pakuje pakiet, publikuje go w NuGet.org i GitHub Packages oraz tworzy wydanie GitHub, którego opis pochodzi z odpowiedniej sekcji `ChangeLog.md` (artefakty obejmują nupkg i snupkg). Ręczne uruchomienie tylko publikuje pakiety i nie tworzy wydania.

### Dokumentacja programistyczna

Katalog `Doc/` zawiera zestaw dokumentacji możliwości, który odwzorowuje kod: wymagania → śledzenie funkcji → architektura. Dokumenty te są napisane po chińsku.

- [Wymagania](https://github.com/NewLifeX/X/blob/master/Doc/需求文档.md): wizja, cele główne i wymagania funkcjonalne
- [Lista funkcji](https://github.com/NewLifeX/X/blob/master/Doc/功能清单.md): status implementacji, testów i komentarzy każdej funkcji
- [Projekt architektury](https://github.com/NewLifeX/X/blob/master/Doc/架构设计.md): warstwowanie, komponenty i kluczowe decyzje projektowe

### Opinie

- Przed zgłoszeniem upewnij się, że `dotnet build` i odpowiednie testy jednostkowe przechodzą; przestrzegaj konwencji repozytorium dotyczących stylu kodu i komunikatów zatwierdzeń.
- Zgłaszaj błędy i sugestie przez [Issue](https://github.com/NewLifeX/X/issues); gwiazdki i PR-y są mile widziane.

## Zespół

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Zespół NewLife, założony w 2002 roku, od ponad dwóch dekad działa w ekosystemie .NET i IoT, utrzymuje blisko 100 projektów open source (44 z nich to projekty kluczowe dla tej mapy) i dostarcza zintegrowane rozwiązania sprzętowo-programowe dla branż energetycznej, logistycznej, ochrony zdrowia, sterowania przemysłowego i internetowej. Kierujemy się motto „nauka nie ma starszeństwa — mistrzostwo budzi szacunek”.

Komponenty open source zostały pobrane z NuGet <!--nuget-total:start-->6.48M<!--nuget-total:end--> razy (w całym ekosystemie, stan na 2026-10).

Strona internetowa: https://newlifex.com · Organizacja open source: https://github.com/NewLifeX

<details>
<summary>Oficjalne konto WeChat: 智能大石头 (zeskanuj, aby obserwować)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Licencja

Ten projekt jest objęty licencją [MIT](https://github.com/NewLifeX/X/blob/master/LICENSE); certyfikat silnej nazwy `newlife.snk` jest publikowany, abyś mógł samodzielnie kompilować i zastępować zestawy, a kod źródłowy może być modyfikowany i redystrybuowany bez podawania autorstwa.

> Jeśli ten projekt jest dla Ciebie pomocny, zostaw gwiazdkę, udostępnij go swojemu zespołowi lub zgłoś sugestie ulepszeń przez Issue/PR.
