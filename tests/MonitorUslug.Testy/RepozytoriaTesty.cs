using MonitorUslug.Model;
using MonitorUslug.Repozytoria;
using MonitorUslug.Sprawdzacze;
using MonitorUslug.Testy.Atrapy;

namespace MonitorUslug.Testy;

public class RepozytoriaTesty
{
    private static string NowyKatalog()
    {
        return Path.Combine(Path.GetTempPath(), "monitor-testy-" + Guid.NewGuid());
    }

    [Fact]
    public void PlikUslug_WczytujeSieIKazdaUslugaMaZnanyTyp()
    {
        // uslugi.json z projektu aplikacji jest kopiowany obok testów.
        RepozytoriumUslugJson repozytorium = new RepozytoriumUslugJson("uslugi.json");
        List<Usluga> uslugi = repozytorium.PobierzWszystkie();

        Assert.NotEmpty(uslugi);
        FabrykaSprawdzaczy fabryka = new FabrykaSprawdzaczy(new SztucznyOdczytMqtt());
        foreach (Usluga usluga in uslugi)
        {
            Assert.NotEqual("", usluga.Id);
            Assert.NotNull(fabryka.Utworz(usluga));
        }
    }

    [Fact]
    public void Historia_ZapisanyWpisDaSieOdczytac()
    {
        string katalog = NowyKatalog();
        RepozytoriumHistoriiPlik historia = new RepozytoriumHistoriiPlik(katalog);
        WpisHistorii wpis = new WpisHistorii();
        wpis.Czas = new DateTime(2026, 12, 2, 10, 0, 0);
        wpis.IdUslugi = "strona";
        wpis.Stan = StanUslugi.Awaria;
        wpis.Opis = "Kod 503";

        historia.Dodaj(wpis);
        List<WpisHistorii> dzisiaj = historia.PobierzZDnia(new DateTime(2026, 12, 2));
        List<WpisHistorii> wczoraj = historia.PobierzZDnia(new DateTime(2026, 12, 1));

        Assert.Single(dzisiaj);
        Assert.Equal("strona", dzisiaj[0].IdUslugi);
        Assert.Equal(StanUslugi.Awaria, dzisiaj[0].Stan);
        Assert.Empty(wczoraj);
        Directory.Delete(katalog, true);
    }

    [Fact]
    public void Historia_UrwanaIPustaLinia_SaPomijane()
    {
        string katalog = NowyKatalog();
        RepozytoriumHistoriiPlik historia = new RepozytoriumHistoriiPlik(katalog);
        WpisHistorii wpis = new WpisHistorii();
        wpis.Czas = new DateTime(2026, 12, 2, 10, 0, 0);
        wpis.IdUslugi = "strona";
        historia.Dodaj(wpis);

        // Tak wygląda plik, gdy program zostanie przerwany w trakcie zapisu.
        File.AppendAllText(Path.Combine(katalog, "historia-2026-12-02.txt"), "\n{\"Czas\":\"2026-12-02T10:");

        List<WpisHistorii> wpisy = historia.PobierzZDnia(new DateTime(2026, 12, 2));

        Assert.Single(wpisy);
        Directory.Delete(katalog, true);
    }

    [Fact]
    public void WyslanePowiadomienia_PamietaneWPliku()
    {
        string katalog = NowyKatalog();
        DateTime dzien = new DateTime(2026, 12, 2);

        new RepozytoriumPowiadomienPlik(katalog).ZapiszWyslanie("strona;http-503", dzien);
        // Nowy obiekt czyta ten sam plik, jak po restarcie programu.
        RepozytoriumPowiadomienPlik poRestarcie = new RepozytoriumPowiadomienPlik(katalog);

        Assert.True(poRestarcie.CzyWyslano("strona;http-503", dzien));
        Assert.False(poRestarcie.CzyWyslano("strona;http-503", dzien.AddDays(1)));
        Assert.False(poRestarcie.CzyWyslano("strona;http-404", dzien));
        Directory.Delete(katalog, true);
    }
}
