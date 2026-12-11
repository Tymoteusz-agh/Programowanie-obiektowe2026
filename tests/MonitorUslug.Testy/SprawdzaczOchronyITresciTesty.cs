using MonitorUslug.Model;
using MonitorUslug.Sprawdzacze;

namespace MonitorUslug.Testy;

public class SprawdzaczOchronyITresciTesty
{
    private const string Logowanie = "https://auth.example.com/";

    [Fact]
    public void Ochrona_PrzekierowanieDoLogowania_Dziala()
    {
        WynikSprawdzenia wynik = SprawdzaczOchrony.OcenOdpowiedz(302,
            Logowanie + "outpost.goauthentik.io/start?rd=https://panel.example.com/", Logowanie);

        Assert.True(wynik.Udane);
    }

    [Fact]
    public void Ochrona_TrescBezLogowania_Alarm()
    {
        WynikSprawdzenia wynik = SprawdzaczOchrony.OcenOdpowiedz(200, "", Logowanie);

        Assert.False(wynik.Udane);
        Assert.Equal("ochrona-brak", wynik.KodBledu);
    }

    [Fact]
    public void Ochrona_PrzekierowanieGdzieIndziej_Alarm()
    {
        WynikSprawdzenia wynik = SprawdzaczOchrony.OcenOdpowiedz(302, "https://zly-adres.example/", Logowanie);

        Assert.False(wynik.Udane);
    }

    [Fact]
    public void Ochrona_BladSerwera_Awaria()
    {
        WynikSprawdzenia wynik = SprawdzaczOchrony.OcenOdpowiedz(502, "", Logowanie);

        Assert.False(wynik.Udane);
        Assert.Equal("http-502", wynik.KodBledu);
    }

    private static SprawdzaczTresci Tresc(string tekst, string pole, string wartosc)
    {
        Usluga usluga = new Usluga();
        usluga.OczekiwanyTekst = tekst;
        usluga.PoleJson = pole;
        usluga.OczekiwanaWartosc = wartosc;
        return new SprawdzaczTresci(usluga, new HttpClient());
    }

    [Fact]
    public void Tresc_OczekiwanyTekstJest_Dziala()
    {
        Assert.True(Tresc("authentik", "", "").OcenTresc("<title>authentik</title>").Udane);
    }

    [Fact]
    public void Tresc_BrakTekstu_Awaria()
    {
        WynikSprawdzenia wynik = Tresc("authentik", "", "").OcenTresc("<title>Błąd 500</title>");

        Assert.False(wynik.Udane);
        Assert.Equal("tresc-brak-tekstu", wynik.KodBledu);
    }

    [Fact]
    public void Tresc_PoleJsonZDobraWartoscia_Dziala()
    {
        Assert.True(Tresc("", "ok", "true").OcenTresc("{\"ok\":true}").Udane);
        Assert.True(Tresc("", "status", "gotowy").OcenTresc("{\"status\":\"gotowy\"}").Udane);
    }

    [Fact]
    public void Tresc_PoleJsonZInnaWartoscia_Awaria()
    {
        WynikSprawdzenia wynik = Tresc("", "ok", "true").OcenTresc("{\"ok\":false}");

        Assert.False(wynik.Udane);
        Assert.Equal("tresc-zla-wartosc", wynik.KodBledu);
    }

    [Fact]
    public void Tresc_BrakPolaAlboZlyJson_Awaria()
    {
        Assert.Equal("tresc-brak-pola", Tresc("", "ok", "true").OcenTresc("{\"inne\":1}").KodBledu);
        Assert.Equal("tresc-zly-json", Tresc("", "ok", "true").OcenTresc("<html>").KodBledu);
    }

    [Fact]
    public void Tresc_WartoscBezPolaJson_BladKonfiguracji()
    {
        WynikSprawdzenia wynik = Tresc("", "", "true").OcenTresc("{\"ok\":true}");

        Assert.False(wynik.Udane);
        Assert.Equal("tresc-zla-konfiguracja", wynik.KodBledu);
    }
}
