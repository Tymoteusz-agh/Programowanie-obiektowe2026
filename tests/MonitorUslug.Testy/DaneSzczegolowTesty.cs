using MonitorUslug.Model;
using MonitorUslug.Panel;
using MonitorUslug.Testy.Atrapy;

namespace MonitorUslug.Testy;

public class DaneSzczegolowTesty
{
    private readonly UslugiWPamieci _uslugi = new UslugiWPamieci();
    private readonly HistoriaWPamieci _historia = new HistoriaWPamieci();
    private readonly DaneSzczegolow _dane;
    private readonly DateTime _dzisiaj = new DateTime(2026, 12, 11);

    public DaneSzczegolowTesty()
    {
        _dane = new DaneSzczegolow(_uslugi, _historia);
        Usluga usluga = new Usluga();
        usluga.Id = "strona";
        usluga.Nazwa = "Strona";
        usluga.Typ = "http";
        usluga.Adres = "https://example.com/";
        _uslugi.Uslugi.Add(usluga);
    }

    private void DodajWpis(DateTime czas, StanUslugi stan, long ms)
    {
        WpisHistorii wpis = new WpisHistorii();
        wpis.Czas = czas;
        wpis.IdUslugi = "strona";
        wpis.Stan = stan;
        wpis.CzasMs = ms;
        _historia.Dodaj(wpis);
    }

    [Fact]
    public void NieznanaUsluga_Null()
    {
        Assert.Null(_dane.Pobierz("nie-ma", _dzisiaj));
    }

    [Fact]
    public void Dostepnosc_DzisIZSiedmiuDni()
    {
        // Dzisiaj: 1 z 2 udane. Sześć dni temu (ostatni dzień z 7): 2 udane.
        // Siedem dni temu: awaria, która już nie wchodzi do 7 dni.
        DodajWpis(_dzisiaj.AddHours(10), StanUslugi.Dziala, 100);
        DodajWpis(_dzisiaj.AddHours(11), StanUslugi.Awaria, 0);
        DodajWpis(_dzisiaj.AddDays(-6).AddHours(10), StanUslugi.Ostrzezenie, 100);
        DodajWpis(_dzisiaj.AddDays(-6).AddHours(11), StanUslugi.Dziala, 100);
        DodajWpis(_dzisiaj.AddDays(-7).AddHours(10), StanUslugi.Awaria, 0);

        WidokSzczegolow? widok = _dane.Pobierz("strona", _dzisiaj);

        Assert.NotNull(widok);
        Assert.Equal((50.0).ToString("0.0") + "%", widok.DostepnoscDzis);
        Assert.Equal((75.0).ToString("0.0") + "%", widok.Dostepnosc7Dni);
    }

    [Fact]
    public void Wykres_OdNajstarszego_HistoriaIBledy_OdNajnowszego()
    {
        DodajWpis(_dzisiaj.AddDays(-2).AddHours(9), StanUslugi.Awaria, 0);
        DodajWpis(_dzisiaj.AddHours(10), StanUslugi.Dziala, 120);
        DodajWpis(_dzisiaj.AddHours(11), StanUslugi.Wolna, 2500);

        WidokSzczegolow? widok = _dane.Pobierz("strona", _dzisiaj);

        Assert.NotNull(widok);
        Assert.Equal(2, widok.Wykres.Count);
        Assert.Equal(120, widok.Wykres[0].Ms);
        Assert.Equal(2500, widok.Wykres[1].Ms);
        Assert.Equal("11:00:00", widok.Historia[0].Czas);
        Assert.Equal(2, widok.Bledy.Count);
        Assert.Equal("Wolna", widok.Bledy[0].Stan);
        Assert.Equal("Awaria", widok.Bledy[1].Stan);
    }
}
