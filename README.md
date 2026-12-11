# Monitor usług (wersja prosta)

Projekt zaliczeniowy z programowania obiektowego (C#, .NET 10). Program co jakiś czas sprawdza usługi,
zapisuje wyniki do historii, pokazuje je na stronie WWW i wysyła powiadomienie na telefon
(przez [ntfy](https://docs.ntfy.sh/)), gdy coś przestaje działać.

Nie sprawdzamy tylko, czy usługa "stoi". Monitor umie też zajrzeć głębiej: czy certyfikat HTTPS niedługo
nie wygaśnie, czy prywatna strona jest naprawdę schowana za logowaniem, czy usługa zwraca to, co powinna,
jaką wersję oraz ilu graczy ma serwer Minecraft i czy działa radiowe sterowanie bramą (projekt Brama).

![Panel monitora](docs/zrzut-panelu.png)

## Uruchomienie

Wymagany .NET SDK 10.

```bash
dotnet build
dotnet test
cd src/MonitorUslug
dotnet run
```

Panel: <http://127.0.0.1:18121>. Usługi do pilnowania są w pliku `src/MonitorUslug/uslugi.json`,
ustawienia w `src/MonitorUslug/appsettings.json`, a historia zapisuje się w folderze `src/MonitorUslug/dane/`.

Bez tematu ntfy powiadomienia pojawiają się tylko w konsoli. Żeby szły na telefon, podaj temat
w zmiennej środowiskowej (temat działa jak hasło, więc nie wpisujemy go do repozytorium):

```bash
# PowerShell: $env:Monitor__NtfyTemat = "moj-tajny-temat"
export Monitor__NtfyTemat=moj-tajny-temat
```

## Rodzaje sprawdzeń

Pole `typ` w `uslugi.json` wybiera sprawdzacz. Wspólne pola: `id`, `nazwa`, `grupa`, `adres`, `port`,
`coIleSekund`, `limitCzasuMs`, `progWolnejMs` (powyżej tylu ms usługa jest "wolna") i `ponowienia`.

| Typ | Co sprawdza | Dodatkowe pola |
|---|---|---|
| `http` | strona odpowiada kodem 2xx | |
| `tresc` | kod 2xx i treść: oczekiwany tekst albo pole JSON z oczekiwaną wartością (np. `"ok": true` z adresu zdrowia usługi) | `oczekiwanyTekst`, `poleJson`, `oczekiwanaWartosc` |
| `ochrona` | prywatna strona bez logowania przekierowuje na stronę logowania; alarm, gdy pokazuje treść komuś niezalogowanemu | `adresLogowania` |
| `certyfikat` | certyfikat HTTPS pasuje do domeny i ile dni jest jeszcze ważny: poniżej 14 dni ostrzeżenie, poniżej 3 dni, po wygaśnięciu albo przy złym certyfikacie awaria | (`port`, domyślnie 443) |
| `minecraft` | protokół statusu Minecrafta (ten sam, co lista serwerów w grze): wersja, gracze online i opis serwera | (`port`, domyślnie 25565) |
| `ping` | komputer odpowiada na ping | |
| `tcp` | port przyjmuje połączenia | `port` |
| `brama-radio-domowe` | radio domowe Bramy jest połączone z serwerem MQTT (opis: jak długo działa bez restartu) | `adres` i `port` serwera MQTT (domyślnie 8883) |
| `brama-lacznosc` | radio domowe ma łączność z radiem przy bramie: w ciągu 11 s przyszła świeża diagnostyka od bramy (opis: siła sygnału i SNR; słaby sygnał = ostrzeżenie) | `adres` i `port` serwera MQTT |

Przykład:

```json
{ "id": "pobieraczka", "nazwa": "Pobieraczka", "grupa": "Aplikacje", "typ": "tresc",
  "adres": "http://127.0.0.1:8790/healthz", "poleJson": "ok", "oczekiwanaWartosc": "true",
  "coIleSekund": 60, "limitCzasuMs": 5000 }
```

### Projekt Brama

Brama to osobny projekt: bramą steruje się z telefonu, a polecenia idą przez serwer MQTT do **radia domowego**,
które przez radio LoRa rozmawia z **radiem przy bramie**. Radio domowe samo nadaje swój stan w tematach MQTT,
więc monitor tylko ich słucha (`OdczytMqtt`):

- `brama/online` – `online`, `brama-niedostepna` (radio przy bramie nie odpowiada) albo `offline`
  (radio domowe zniknęło z serwera; wpisuje to sam serwer),
- `brama/diag` – co 5 sekund diagnostyka od bramy, np. `rssi=-100 snr=8.8 seq=72.172497 domup=907451s`.

Serwer pamięta ostatnią wiadomość z każdego tematu i oddaje ją od razu po zapisaniu się. Taka zapamiętana
diagnostyka może być stara, dlatego o łączności świadczy dopiero **nowa** wiadomość, która przyjdzie w trakcie
nasłuchu. Monitor niczego nie wysyła (nie zna nawet tematu poleceń), a identyfikator klienta jest losowy,
żeby nie wyrzucić z serwera urządzeń Bramy. Login i hasło do serwera MQTT podaje się w zmiennych
`Monitor__MqttUzytkownik` i `Monitor__MqttHaslo` (nie ma ich w repozytorium).

```json
{ "id": "brama-lacznosc", "nazwa": "Brama: łączność radia domowego z radiem przy bramie", "grupa": "Brama",
  "typ": "brama-lacznosc", "adres": "serwer-mqtt.example.com", "port": 8883, "coIleSekund": 120, "limitCzasuMs": 20000 }
```

`limitCzasuMs` musi być o co najmniej 2 s dłuższy niż nasłuch (3 s dla radia domowego, 11 s dla łączności);
za mały limit monitor zgłasza jako błąd konfiguracji `brama-zly-limit`. Połączenie z serwerem MQTT jest
szyfrowane i sprawdza certyfikat serwera.

Stany usługi: **działa**, **wolna** (za długa odpowiedź), **ostrzeżenie** (działa, ale coś wymaga uwagi,
np. certyfikat wkrótce wygaśnie) i **awaria**. Do dostępności liczą się działa, wolna i ostrzeżenie.

## Panel

- kafelki usług pogrupowane według pola `grupa`, z kolorem stanu i licznikami u góry,
- filtr "Tylko problemy" i tryb ciemny (wybór zapamiętuje przeglądarka),
- po kliknięciu kafelka okno szczegółów: adres, dostępność z dzisiaj i z 7 dni, wykres czasu odpowiedzi
  (rysowany w SVG, bez bibliotek), ostatnie sprawdzenia, błędy z 7 dni i przycisk **Sprawdź teraz**,
- pod kafelkami ostatnie błędy i historia sprawdzeń; strona odświeża się co 10 sekund.

![Szczegóły usługi z wykresem](docs/zrzut-szczegolow.png)

Adresy z danymi:

| Adres | Co zwraca |
|---|---|
| `GET /api/uslugi` | kafelki wszystkich usług |
| `GET /api/uslugi/{id}` | szczegóły jednej usługi (wykres, historia, błędy, dostępność) |
| `POST /api/uslugi/{id}/sprawdz` | sprawdza usługę od razu i zwraca jej szczegóły |
| `GET /api/historia`, `GET /api/bledy` | ostatnie sprawdzenia i problemy z dzisiaj |

## Jak to działa

1. `PetlaMonitora` co sekundę przegląda usługi i wybiera te, którym minął ich odstęp `coIleSekund`.
2. `NadzorcaUslug` bierze z fabryki sprawdzacz, sprawdza usługę i ustala stan. Naraz trwa tylko jedno
   sprawdzenie, więc pętla i przycisk "Sprawdź teraz" nie wyślą dwa razy tego samego powiadomienia.
3. Wynik trafia do historii (jeden plik na dzień, jeden wpis w linii).
4. Przy problemie wysyłane jest powiadomienie. Ten sam błąd tej samej usługi zgłaszamy najwyżej raz na
   dzień według czasu polskiego. Gdy usługa znowu działa, nie wysyłamy nic.
5. Strona panelu co 10 sekund pobiera dane z adresów opisanych wyżej.

## Foldery

| Folder | Co jest w środku |
|---|---|
| `Model` | proste klasy z danymi: usługa, wynik sprawdzenia, wpis historii, ustawienia |
| `Sprawdzacze` | interfejsy, klasy bazowe, dziewięć sprawdzaczy, protokół Minecrafta, odczyt MQTT i fabryka |
| `Repozytoria` | odczyt usług z JSON, historia w plikach, zapamiętane powiadomienia |
| `Powiadomienia` | wysyłka do ntfy albo do konsoli |
| `Monitorowanie` | pętla w tle i jedno sprawdzenie usługi |
| `Panel` | dane dla strony WWW: kafelki, szczegóły, dostępność |
| `wwwroot` | strona panelu (HTML, CSS, JavaScript bez bibliotek) |

## Wzorce i dobre praktyki

- **Interfejsy i abstrakcja**: `ISprawdzacz`, `IPowiadamiacz` i repozytoria to interfejsy, więc reszta programu nie zależy od konkretnych klas.
- **Dziedziczenie i metoda szablonowa**: `SprawdzaczBazowy` mierzy czas, pilnuje limitu i ponowień, a klasy pochodne piszą tylko samo zapytanie. Nowe sprawdzenie to nowa klasa pochodna.
- **Fabryka**: `FabrykaSprawdzaczy` zwykłym `switch` zamienia pole `typ` z pliku na odpowiedni sprawdzacz.
- **Adapter**: `PowiadamiaczNtfy` tłumaczy nasze powiadomienie na format usługi ntfy, a `OdczytMqtt` ukrywa bibliotekę MQTTnet za interfejsem `IOdczytMqtt` (w testach atrapa zamiast serwera).
- **Dwa poziomy dziedziczenia**: `SprawdzaczBramyBazowy` (pochodna `SprawdzaczBazowy`) zbiera wiadomości z MQTT, a `SprawdzaczRadiaDomowego` i `SprawdzaczLacznosciBramy` tylko je oceniają.
- **Repozytorium**: `RepozytoriumUslugJson`, `RepozytoriumHistoriiPlik` i `RepozytoriumPowiadomienPlik` ukrywają, że dane leżą w plikach.
- **Wstrzykiwanie zależności**: w `Program.cs` rejestrujemy klasy, a one dostają zależności przez konstruktor; w testach podajemy atrapy.
- **Konfiguracja z pliku**: ustawienia w `appsettings.json`, lista usług w `uslugi.json`.
- Ocena wyniku (certyfikatu, ochrony, treści, statusu Minecrafta) jest w osobnych metodach bez sieci, dzięki czemu da się ją przetestować.

## Testy

`dotnet test` sprawdza bez internetu: ocenę stanu, powiadomienie raz na dzień (także na granicy północy
czasu polskiego), brak powiadomienia "znów działa", ponowną próbę po nieudanej wysyłce, stan ostrzeżenia,
fabrykę, sprawdzanie portu na własnym komputerze, ocenę certyfikatu (dni, wygaśnięcie, zła domena), ochronę
(przekierowanie do logowania, treść bez logowania), treść i pola JSON, protokół Minecrafta (liczby VarInt,
pakiety, odczyt odpowiedzi i statusu), stan Bramy na przykładowych wiadomościach (radio rozłączone, brama
niedostępna, tylko stara diagnostyka, stojący licznik, słaby sygnał, brak hasła), dostępność z 7 dni i dane wykresu, wczytanie `uslugi.json` i zapis do plików.

## Wdrożenie na serwerze (Docker)

Monitor działa na naszym serwerze w kontenerze (`Dockerfile`, `docker-compose.yml`). Kontener korzysta
z sieci serwera, a panel słucha tylko na `127.0.0.1:18121`. Na świat wystawia go serwer WWW serwera
pod adresem <https://monitor.sandbox.gizanet.dedyn.io>, **wyłącznie po zalogowaniu** przez Authentika: bez
logowania każda strona panelu przekierowuje na stronę logowania (sprawdza to sam monitor sprawdzeniem typu `ochrona`).

```bash
# w folderze usługi na serwerze, obok docker-compose.yml:
#   uslugi.json - lista usług serwera (nie ma jej w repozytorium, bo zawiera adresy sieci domowej)
#   .env        - Monitor__NtfyTemat=..., Monitor__MqttUzytkownik=..., Monitor__MqttHaslo=... (poza repozytorium)
docker compose up -d --build
docker compose logs -f
```

Kontener działa jako zwykły użytkownik, z systemem plików tylko do odczytu, bez uprawnień poza pingiem
i z limitem pamięci i procesora. Historia leży w woluminie `dane`, więc przetrwa przebudowę obrazu.

## Czego ta wersja nie ma (w porównaniu z pełną)

Dziennika zdarzeń (wystarcza historia), usuwania starych plików historii, statystyk dłuższych niż 7 dni
i logowania do sprawdzanych usług (sprawdzamy je jak niezalogowany gość). Powiadomienie ntfy ma zawsze
wysoki priorytet i nie obsługuje serwera ntfy z logowaniem (tokenu).

Usługi są sprawdzane po kolei w jednej pętli, a nie każda w osobnej. Gdy któraś długo nie odpowiada
(limit czasu i ponowienia), pozostałe zostaną sprawdzone kilka sekund później niż zwykle.
