using MonitorUslug.Model;
using MonitorUslug.Powiadomienia;
using MonitorUslug.Repozytoria;
using MonitorUslug.Sprawdzacze;

namespace MonitorUslug.Testy.Atrapy;

// Sprawdzacz, który zwraca wynik ustawiony w teście.
public class SztucznySprawdzacz : ISprawdzacz
{
    public WynikSprawdzenia Wynik { get; set; } = WynikSprawdzenia.Sukces("OK");

    public Task<WynikSprawdzenia> SprawdzAsync()
    {
        return Task.FromResult(Wynik);
    }
}

// Fabryka, która zawsze oddaje ten sam sztuczny sprawdzacz.
public class SztucznaFabryka : IFabrykaSprawdzaczy
{
    public SztucznySprawdzacz Sprawdzacz { get; } = new SztucznySprawdzacz();

    public ISprawdzacz Utworz(Usluga usluga)
    {
        return Sprawdzacz;
    }
}

// Serwer MQTT na niby: oddaje wiadomości ustawione w teście i zapamiętuje, o co go pytano.
public class SztucznyOdczytMqtt : IOdczytMqtt
{
    public List<WiadomoscMqtt> Wiadomosci { get; } = new List<WiadomoscMqtt>();
    public List<string> PytanoOTematy { get; } = new List<string>();

    public Task<List<WiadomoscMqtt>> OdczytajAsync(string serwer, int port, List<string> tematy, int czasNasluchuMs,
        CancellationToken limitCzasu)
    {
        PytanoOTematy.AddRange(tematy);
        return Task.FromResult(new List<WiadomoscMqtt>(Wiadomosci));
    }
}

public class HistoriaWPamieci : IRepozytoriumHistorii
{
    public List<WpisHistorii> Wpisy { get; } = new List<WpisHistorii>();

    public void Dodaj(WpisHistorii wpis)
    {
        Wpisy.Add(wpis);
    }

    public List<WpisHistorii> PobierzZDnia(DateTime dzien)
    {
        List<WpisHistorii> zDnia = new List<WpisHistorii>();
        foreach (WpisHistorii wpis in Wpisy)
        {
            if (wpis.Czas.Date == dzien.Date)
            {
                zDnia.Add(wpis);
            }
        }

        return zDnia;
    }
}

public class UslugiWPamieci : IRepozytoriumUslug
{
    public List<Usluga> Uslugi { get; } = new List<Usluga>();

    public List<Usluga> PobierzWszystkie()
    {
        return Uslugi;
    }

    public Usluga? Znajdz(string id)
    {
        foreach (Usluga usluga in Uslugi)
        {
            if (usluga.Id == id)
            {
                return usluga;
            }
        }

        return null;
    }
}

public class WyslaneWPamieci : IRepozytoriumPowiadomien
{
    private readonly List<string> _linie = new List<string>();

    public bool CzyWyslano(string klucz, DateTime dzien)
    {
        return _linie.Contains(dzien.ToString("yyyy-MM-dd") + ";" + klucz);
    }

    public void ZapiszWyslanie(string klucz, DateTime dzien)
    {
        _linie.Add(dzien.ToString("yyyy-MM-dd") + ";" + klucz);
    }
}

// Zapamiętuje tytuły "wysłanych" powiadomień; można ustawić, że wysyłka się nie udaje.
public class SztucznyPowiadamiacz : IPowiadamiacz
{
    public List<string> Wyslane { get; } = new List<string>();
    public bool CzyDziala { get; set; } = true;

    public Task<bool> WyslijAsync(string tytul, string tresc)
    {
        if (CzyDziala)
        {
            Wyslane.Add(tytul);
        }

        return Task.FromResult(CzyDziala);
    }
}
