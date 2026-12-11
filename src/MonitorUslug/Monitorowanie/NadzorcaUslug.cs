using MonitorUslug.Model;
using MonitorUslug.Powiadomienia;
using MonitorUslug.Repozytoria;
using MonitorUslug.Sprawdzacze;

namespace MonitorUslug.Monitorowanie;

// Jedno sprawdzenie jednej usługi: sprawdź, oceń stan, zapisz historię, w razie problemu powiadom.
// Wszystkie zależności dostaje przez konstruktor (wstrzykiwanie zależności), więc w testach można podać atrapy.
public class NadzorcaUslug
{
    private readonly IFabrykaSprawdzaczy _fabryka;
    private readonly IRepozytoriumHistorii _historia;
    private readonly IRepozytoriumPowiadomien _wyslane;
    private readonly IPowiadamiacz _powiadamiacz;

    public NadzorcaUslug(IFabrykaSprawdzaczy fabryka, IRepozytoriumHistorii historia,
        IRepozytoriumPowiadomien wyslane, IPowiadamiacz powiadamiacz)
    {
        _fabryka = fabryka;
        _historia = historia;
        _wyslane = wyslane;
        _powiadamiacz = powiadamiacz;
    }

    // Pętla w tle i przycisk "Sprawdź teraz" mogą wywołać sprawdzenie w tym samym momencie.
    // Bez blokady oba widziałyby "jeszcze nie wysłano" i ten sam błąd poszedłby dwa razy tego samego dnia.
    private readonly SemaphoreSlim _jednoNaraz = new SemaphoreSlim(1, 1);

    public async Task SprawdzAsync(Usluga usluga, DateTime terazUtc)
    {
        await _jednoNaraz.WaitAsync();
        try
        {
            await SprawdzJednaAsync(usluga, terazUtc);
        }
        finally
        {
            _jednoNaraz.Release();
        }
    }

    private async Task SprawdzJednaAsync(Usluga usluga, DateTime terazUtc)
    {
        DateTime teraz = CzasPolski.ZUtc(terazUtc);

        // 1. Sprawdzenie i ocena stanu
        ISprawdzacz sprawdzacz = _fabryka.Utworz(usluga);
        WynikSprawdzenia wynik = await sprawdzacz.SprawdzAsync();
        StanUslugi stan = OcenStan(usluga, wynik);

        string opis = wynik.Opis;
        if (stan == StanUslugi.Wolna)
        {
            opis = "Wolna odpowiedź: " + wynik.CzasMs + " ms (próg " + usluga.ProgWolnejMs + " ms)";
        }

        usluga.Stan = stan;
        usluga.Opis = opis;
        usluga.OstatnieSprawdzenie = terazUtc;
        usluga.CzasOdpowiedziMs = wynik.CzasMs;

        // 2. Zapis do historii
        WpisHistorii wpis = new WpisHistorii();
        wpis.Czas = teraz;
        wpis.IdUslugi = usluga.Id;
        wpis.Stan = stan;
        wpis.CzasMs = wynik.CzasMs;
        wpis.Opis = opis;
        _historia.Dodaj(wpis);

        // 3. Powiadomienie. Gdy usługa działa, nic nie wysyłamy (celowo bez "usługa znów działa").
        if (stan == StanUslugi.Dziala)
        {
            return;
        }

        // Ten sam błąd tej samej usługi zgłaszamy najwyżej raz na dzień (według czasu polskiego).
        string klucz = usluga.Id + ";" + KodProblemu(stan, wynik);
        if (_wyslane.CzyWyslano(klucz, teraz))
        {
            return;
        }

        string tytul = usluga.Nazwa + ": " + NazwyStanow.Nazwa(stan);
        bool wyslano = await _powiadamiacz.WyslijAsync(tytul, opis);

        // Zapamiętujemy tylko udaną wysyłkę, żeby po błędzie sieci spróbować ponownie.
        if (wyslano)
        {
            _wyslane.ZapiszWyslanie(klucz, teraz);
        }
    }

    private static StanUslugi OcenStan(Usluga usluga, WynikSprawdzenia wynik)
    {
        if (!wynik.Udane)
        {
            return StanUslugi.Awaria;
        }

        if (wynik.CzyOstrzezenie)
        {
            return StanUslugi.Ostrzezenie;
        }

        if (usluga.ProgWolnejMs > 0 && wynik.CzasMs > usluga.ProgWolnejMs)
        {
            return StanUslugi.Wolna;
        }

        return StanUslugi.Dziala;
    }

    private static string KodProblemu(StanUslugi stan, WynikSprawdzenia wynik)
    {
        if (stan == StanUslugi.Wolna)
        {
            return "wolna";
        }

        return wynik.KodBledu;
    }
}
