using MonitorUslug.Model;
using MonitorUslug.Monitorowanie;
using MonitorUslug.Repozytoria;

namespace MonitorUslug.Panel;

// Przygotowuje dane dla strony panelu: kafelki usług, historię i ostatnie błędy.
public class DanePanelu
{
    private readonly IRepozytoriumUslug _uslugi;
    private readonly IRepozytoriumHistorii _historia;

    public DanePanelu(IRepozytoriumUslug uslugi, IRepozytoriumHistorii historia)
    {
        _uslugi = uslugi;
        _historia = historia;
    }

    public List<WidokUslugi> PobierzUslugi()
    {
        List<WpisHistorii> dzisiaj = _historia.PobierzZDnia(CzasPolski.Teraz());
        List<WidokUslugi> widoki = new List<WidokUslugi>();

        foreach (Usluga usluga in _uslugi.PobierzWszystkie())
        {
            WidokUslugi widok = new WidokUslugi();
            widok.Id = usluga.Id;
            widok.Nazwa = usluga.Nazwa;
            widok.Grupa = usluga.Grupa;
            widok.Typ = usluga.Typ;
            widok.Stan = usluga.Stan.ToString();
            widok.NazwaStanu = NazwyStanow.Nazwa(usluga.Stan);
            widok.Opis = usluga.Opis;
            widok.Dostepnosc = Dostepnosc.Policz(dzisiaj, usluga.Id);
            widok.OstatnieSprawdzenie = OstatnieSprawdzenie(usluga);
            widok.CzasOdpowiedzi = CzasOdpowiedzi(usluga);
            widoki.Add(widok);
        }

        return widoki;
    }

    // Ostatnie sprawdzenia z dzisiaj, najnowsze pierwsze.
    public List<WidokWpisu> PobierzHistorie()
    {
        return OstatnieWpisy(50, false);
    }

    // Ostatnie sprawdzenia, w których usługa nie działała poprawnie.
    public List<WidokWpisu> PobierzBledy()
    {
        return OstatnieWpisy(20, true);
    }

    public static string OstatnieSprawdzenie(Usluga usluga)
    {
        if (usluga.OstatnieSprawdzenie == DateTime.MinValue)
        {
            return "-";
        }

        return CzasPolski.ZUtc(usluga.OstatnieSprawdzenie).ToString("HH:mm:ss");
    }

    public static string CzasOdpowiedzi(Usluga usluga)
    {
        if (usluga.OstatnieSprawdzenie == DateTime.MinValue)
        {
            return "-";
        }

        return usluga.CzasOdpowiedziMs + " ms";
    }

    private List<WidokWpisu> OstatnieWpisy(int ile, bool tylkoBledy)
    {
        List<WpisHistorii> wpisy = _historia.PobierzZDnia(CzasPolski.Teraz());
        List<WidokWpisu> wynik = new List<WidokWpisu>();

        // Idziemy od końca pliku, bo tam są najnowsze wpisy.
        for (int i = wpisy.Count - 1; i >= 0 && wynik.Count < ile; i--)
        {
            WpisHistorii wpis = wpisy[i];
            if (tylkoBledy && wpis.Stan == StanUslugi.Dziala)
            {
                continue;
            }

            wynik.Add(WidokWpisu.Utworz(wpis, NazwaUslugi(wpis.IdUslugi), "HH:mm:ss"));
        }

        return wynik;
    }

    private string NazwaUslugi(string id)
    {
        Usluga? usluga = _uslugi.Znajdz(id);
        if (usluga == null)
        {
            return id;
        }

        return usluga.Nazwa;
    }
}
