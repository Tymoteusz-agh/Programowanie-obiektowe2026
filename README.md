# Monitor usług (wersja prosta)

Projekt zaliczeniowy z programowania obiektowego (C#, .NET 10). Program co jakiś czas sprawdza usługi
(strony WWW, ping, porty TCP, serwery Minecraft), zapisuje wyniki do historii, pokazuje je na stronie WWW
i wysyła powiadomienie na telefon (przez [ntfy](https://docs.ntfy.sh/)), gdy coś przestaje działać.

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

## Jak to działa

1. `PetlaMonitora` co sekundę przegląda usługi i wybiera te, którym minął ich odstęp `coIleSekund`.
2. `NadzorcaUslug` bierze z fabryki sprawdzacz, sprawdza usługę i ustala stan: działa, wolna albo awaria.
3. Wynik trafia do historii (jeden plik na dzień, jeden wpis w linii).
4. Przy problemie wysyłane jest powiadomienie. Ten sam błąd tej samej usługi zgłaszamy najwyżej raz na
   dzień według czasu polskiego. Gdy usługa znowu działa, nie wysyłamy nic.
5. Strona panelu co 10 sekund pobiera dane z `/api/uslugi`, `/api/historia` i `/api/bledy`.

## Foldery

| Folder | Co jest w środku |
|---|---|
| `Model` | proste klasy z danymi: usługa, wynik sprawdzenia, wpis historii, ustawienia |
| `Sprawdzacze` | interfejs, klasa bazowa, sprawdzacze HTTP, ping i portu oraz fabryka |
| `Repozytoria` | odczyt usług z JSON, historia w plikach, zapamiętane powiadomienia |
| `Powiadomienia` | wysyłka do ntfy albo do konsoli |
| `Monitorowanie` | pętla w tle i jedno sprawdzenie usługi |
| `Panel` | dane dla strony WWW |
| `wwwroot` | strona panelu (HTML, JS, CSS) |

## Wzorce i dobre praktyki

- **Interfejsy i abstrakcja**: `ISprawdzacz`, `IPowiadamiacz` i repozytoria to interfejsy, więc reszta programu nie zależy od konkretnych klas.
- **Dziedziczenie i metoda szablonowa**: `SprawdzaczBazowy` mierzy czas, pilnuje limitu i ponowień, a klasy pochodne piszą tylko samo zapytanie.
- **Fabryka**: `FabrykaSprawdzaczy` zwykłym `switch` zamienia pole `typ` z pliku na odpowiedni sprawdzacz.
- **Adapter**: `PowiadamiaczNtfy` tłumaczy nasze powiadomienie na format usługi ntfy.
- **Repozytorium**: `RepozytoriumUslugJson`, `RepozytoriumHistoriiPlik` i `RepozytoriumPowiadomienPlik` ukrywają, że dane leżą w plikach.
- **Wstrzykiwanie zależności**: w `Program.cs` rejestrujemy klasy, a one dostają zależności przez konstruktor; w testach podajemy atrapy.
- **Konfiguracja z pliku**: ustawienia w `appsettings.json`, lista usług w `uslugi.json`.

## Testy

`dotnet test` sprawdza bez internetu: ocenę stanu, powiadomienie raz na dzień (także na granicy północy
czasu polskiego), brak powiadomienia „znów działa”, ponowną próbę po nieudanej wysyłce, fabrykę,
sprawdzanie portu na własnym komputerze, wczytanie `uslugi.json` i zapis do plików.

## Czego ta wersja nie ma (w porównaniu z pełną)

Sprawdzania certyfikatów TLS, protokołu statusu Minecrafta (serwer sprawdzamy jak zwykły port), dziennika
zdarzeń (wystarcza historia), wykresu czasu odpowiedzi, statystyk tygodniowych (panel liczy dostępność
z dzisiaj), usuwania starych plików historii i plików do Dockera. Powiadomienie ntfy ma zawsze wysoki
priorytet i nie obsługuje serwera ntfy z logowaniem (tokenu).

Usługi są sprawdzane po kolei w jednej pętli, a nie każda w osobnej. Gdy któraś długo nie odpowiada
(limit czasu i ponowienia), pozostałe zostaną sprawdzone kilka sekund później niż zwykle.
