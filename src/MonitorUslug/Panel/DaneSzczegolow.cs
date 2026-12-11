using MonitorUslug.Model;
using MonitorUslug.Monitorowanie;
using MonitorUslug.Repozytoria;

namespace MonitorUslug.Panel;

// Przygotowuje szczegóły jednej usługi do okna, które otwiera się po kliknięciu kafelka.
public class DaneSzczegolow
{
    private const int PunktowNaWykresie = 100;
    private const int WpisowHistorii = 20;
    private const int WpisowBledow = 10;
    private const int DniStatystyki = 7;

    private readonly IRepozytoriumUslug _uslugi;
    private readonly IRepozytoriumHistorii _historia;

    public DaneSzczegolow(IRepozytoriumUslug uslugi, IRepozytoriumHistorii historia)
    {
        _uslugi = uslugi;
        _historia = historia;
    }

    public WidokSzczegolow? Pobierz(string id)
    {
        return Pobierz(id, CzasPolski.Teraz());
    }

    // "dzisiaj" jako parametr, żeby w testach podać dowolny dzień.
    public WidokSzczegolow? Pobierz(string id, DateTime dzisiaj)
    {
        Usluga? usluga = _uslugi.Znajdz(id);
        if (usluga == null)
        {
            return null;
        }

        List<WpisHistorii> zDzisiaj = WpisyUslugi(_historia.PobierzZDnia(dzisiaj), id);
        List<WpisHistorii> zTygodnia = new List<WpisHistorii>();
        for (int i = DniStatystyki - 1; i >= 1; i--)
        {
            zTygodnia.AddRange(WpisyUslugi(_historia.PobierzZDnia(dzisiaj.AddDays(-i)), id));
        }
        zTygodnia.AddRange(zDzisiaj); // dzisiejszy plik już przeczytany wyżej

        WidokSzczegolow widok = new WidokSzczegolow();
        widok.Id = usluga.Id;
        widok.Nazwa = usluga.Nazwa;
        widok.Grupa = usluga.Grupa;
        widok.Typ = usluga.Typ;
        widok.Adres = Adres(usluga);
        widok.CoIleSekund = usluga.CoIleSekund;
        widok.Stan = usluga.Stan.ToString();
        widok.NazwaStanu = NazwyStanow.Nazwa(usluga.Stan);
        widok.Opis = usluga.Opis;
        widok.OstatnieSprawdzenie = DanePanelu.OstatnieSprawdzenie(usluga);
        widok.CzasOdpowiedzi = DanePanelu.CzasOdpowiedzi(usluga);
        widok.DostepnoscDzis = Dostepnosc.Policz(zDzisiaj, id);
        widok.Dostepnosc7Dni = Dostepnosc.Policz(zTygodnia, id);

        // Wykres: ostatnie punkty z dzisiaj, od najstarszego
        int start = Math.Max(0, zDzisiaj.Count - PunktowNaWykresie);
        for (int i = start; i < zDzisiaj.Count; i++)
        {
            PunktWykresu punkt = new PunktWykresu();
            punkt.Czas = zDzisiaj[i].Czas.ToString("HH:mm:ss");
            punkt.Ms = zDzisiaj[i].CzasMs;
            punkt.Stan = zDzisiaj[i].Stan.ToString();
            widok.Wykres.Add(punkt);
        }

        // Historia i błędy: od najnowszego
        for (int i = zDzisiaj.Count - 1; i >= 0 && widok.Historia.Count < WpisowHistorii; i--)
        {
            widok.Historia.Add(WidokWpisu.Utworz(zDzisiaj[i], usluga.Nazwa, "HH:mm:ss"));
        }

        for (int i = zTygodnia.Count - 1; i >= 0 && widok.Bledy.Count < WpisowBledow; i--)
        {
            if (zTygodnia[i].Stan != StanUslugi.Dziala)
            {
                widok.Bledy.Add(WidokWpisu.Utworz(zTygodnia[i], usluga.Nazwa, "dd.MM HH:mm:ss"));
            }
        }

        return widok;
    }

    private static List<WpisHistorii> WpisyUslugi(List<WpisHistorii> wpisy, string id)
    {
        List<WpisHistorii> wynik = new List<WpisHistorii>();
        foreach (WpisHistorii wpis in wpisy)
        {
            if (wpis.IdUslugi == id)
            {
                wynik.Add(wpis);
            }
        }

        return wynik;
    }

    // Adres do pokazania: strona albo komputer z portem.
    private static string Adres(Usluga usluga)
    {
        if (usluga.Port > 0)
        {
            return usluga.Adres + ":" + usluga.Port;
        }

        return usluga.Adres;
    }
}
