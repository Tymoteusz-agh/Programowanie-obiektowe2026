using MonitorUslug.Model;

namespace MonitorUslug.Sprawdzacze;

// Wspólna część sprawdzeń projektu Brama (sterowanie bramą przez radio).
// Radio domowe łączy się z serwerem MQTT i przez radio rozmawia z radiem przy bramie.
// Stan obu radiów czytamy z tematów MQTT, które radio domowe samo nadaje. Monitor tylko słucha:
// nie wysyła żadnych wiadomości, więc nie może niczego zmienić w działaniu bramy.
public abstract class SprawdzaczBramyBazowy : SprawdzaczBazowy
{
    public const string TematOnline = "brama/online";
    public const string TematDiagnostyki = "brama/diag";

    private readonly IOdczytMqtt _odczyt;

    protected SprawdzaczBramyBazowy(Usluga usluga, IOdczytMqtt odczyt) : base(usluga)
    {
        _odczyt = odczyt;
    }

    // Jak długo słuchać. Musi być krótsze niż limit czasu usługi.
    protected abstract int CzasNasluchuMs { get; }

    protected override async Task<WynikSprawdzenia> SprawdzUslugeAsync(CancellationToken limitCzasu)
    {
        // Limit czasu musi zmieścić nasłuch i połączenie z serwerem (zapas 2 s), inaczej sprawdzenie zawsze by padało.
        if (Usluga.LimitCzasuMs < CzasNasluchuMs + 2000)
        {
            return WynikSprawdzenia.Blad("brama-zly-limit",
                "Za mały limitCzasuMs w uslugi.json: potrzeba co najmniej " + (CzasNasluchuMs + 2000) + " ms");
        }

        int port = Usluga.Port;
        if (port == 0)
        {
            port = 8883;
        }

        List<string> tematy = new List<string>();
        tematy.Add(TematOnline);
        tematy.Add(TematDiagnostyki);

        List<WiadomoscMqtt> wiadomosci = await _odczyt.OdczytajAsync(Usluga.Adres, port, tematy, CzasNasluchuMs,
            limitCzasu);
        return Ocen(wiadomosci);
    }

    // Ocena odebranych wiadomości. Bez sieci, więc łatwo ją przetestować.
    public abstract WynikSprawdzenia Ocen(List<WiadomoscMqtt> wiadomosci);

    // Treść ostatniej wiadomości z tematu (tylko zapamiętane albo tylko nowe) albo null, gdy takiej nie było.
    protected static string? OstatniaTresc(List<WiadomoscMqtt> wiadomosci, string temat, bool zapamietana)
    {
        string? tresc = null;
        foreach (WiadomoscMqtt wiadomosc in wiadomosci)
        {
            if (wiadomosc.Temat == temat && wiadomosc.Zapamietana == zapamietana)
            {
                tresc = wiadomosc.Tresc;
            }
        }

        return tresc;
    }

    // Stan radia domowego z tematu brama/online: "online", "brama-niedostepna" albo "offline".
    // Serwer pamięta ostatni stan, więc dostajemy go od razu po zapisaniu się na temat.
    protected static string? StanOnline(List<WiadomoscMqtt> wiadomosci)
    {
        string? stan = OstatniaTresc(wiadomosci, TematOnline, false);
        if (stan == null)
        {
            stan = OstatniaTresc(wiadomosci, TematOnline, true);
        }

        return stan;
    }
}
