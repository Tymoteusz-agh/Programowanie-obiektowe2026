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
            widok.Dostepnosc = Dostepnosc(dzisiaj, usluga.Id);

            if (usluga.OstatnieSprawdzenie == DateTime.MinValue)
            {
                widok.OstatnieSprawdzenie = "-";
                widok.CzasOdpowiedzi = "-";
            }
            else
            {
                widok.OstatnieSprawdzenie = CzasPolski.ZUtc(usluga.OstatnieSprawdzenie).ToString("HH:mm:ss");
                widok.CzasOdpowiedzi = usluga.CzasOdpowiedziMs + " ms";
            }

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

            WidokWpisu widok = new WidokWpisu();
            widok.Czas = wpis.Czas.ToString("HH:mm:ss");
            widok.Usluga = NazwaUslugi(wpis.IdUslugi);
            widok.Stan = wpis.Stan.ToString();
            widok.NazwaStanu = NazwyStanow.Nazwa(wpis.Stan);
            widok.CzasOdpowiedzi = wpis.CzasMs + " ms";
            widok.Opis = wpis.Opis;
            wynik.Add(widok);
        }

        return wynik;
    }

    // Procent sprawdzeń, w których usługa działała (także wolno).
    private static string Dostepnosc(List<WpisHistorii> wpisy, string idUslugi)
    {
        int wszystkie = 0;
        int udane = 0;

        foreach (WpisHistorii wpis in wpisy)
        {
            if (wpis.IdUslugi != idUslugi)
            {
                continue;
            }

            wszystkie++;
            if (wpis.Stan == StanUslugi.Dziala || wpis.Stan == StanUslugi.Wolna)
            {
                udane++;
            }
        }

        if (wszystkie == 0)
        {
            return "brak danych";
        }

        double procent = 100.0 * udane / wszystkie;
        return procent.ToString("0.0") + "%";
    }

    private string NazwaUslugi(string id)
    {
        foreach (Usluga usluga in _uslugi.PobierzWszystkie())
        {
            if (usluga.Id == id)
            {
                return usluga.Nazwa;
            }
        }

        return id;
    }
}
