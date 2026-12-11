using MonitorUslug.Model;
using MonitorUslug.Monitorowanie;
using MonitorUslug.Testy.Atrapy;

namespace MonitorUslug.Testy;

public class NadzorcaUslugTesty
{
    private readonly SztucznaFabryka _fabryka = new SztucznaFabryka();
    private readonly HistoriaWPamieci _historia = new HistoriaWPamieci();
    private readonly SztucznyPowiadamiacz _powiadamiacz = new SztucznyPowiadamiacz();
    private readonly NadzorcaUslug _nadzorca;
    private readonly Usluga _usluga = new Usluga();

    // 2 grudnia, 10:00 UTC (11:00 w Polsce)
    private readonly DateTime _rano = new DateTime(2026, 12, 2, 10, 0, 0, DateTimeKind.Utc);

    public NadzorcaUslugTesty()
    {
        _nadzorca = new NadzorcaUslug(_fabryka, _historia, new WyslaneWPamieci(), _powiadamiacz);
        _usluga.Id = "strona";
        _usluga.Nazwa = "Strona";
        _usluga.ProgWolnejMs = 1000;
    }

    private void UstawWynik(WynikSprawdzenia wynik)
    {
        _fabryka.Sprawdzacz.Wynik = wynik;
    }

    [Fact]
    public async Task DzialajacaUsluga_StanDziala_WpisWHistorii_BezPowiadomienia()
    {
        UstawWynik(WynikSprawdzenia.Sukces("Kod HTTP 200"));

        await _nadzorca.SprawdzAsync(_usluga, _rano);

        Assert.Equal(StanUslugi.Dziala, _usluga.Stan);
        Assert.Single(_historia.Wpisy);
        Assert.Equal("strona", _historia.Wpisy[0].IdUslugi);
        Assert.Empty(_powiadamiacz.Wyslane);
    }

    [Fact]
    public async Task Awaria_WysylaPowiadomienie()
    {
        UstawWynik(WynikSprawdzenia.Blad("http-503", "Kod 503"));

        await _nadzorca.SprawdzAsync(_usluga, _rano);

        Assert.Equal(StanUslugi.Awaria, _usluga.Stan);
        Assert.Single(_powiadamiacz.Wyslane);
    }

    [Fact]
    public async Task WolnaOdpowiedz_StanWolna_IPowiadomienie()
    {
        WynikSprawdzenia wynik = WynikSprawdzenia.Sukces("Kod HTTP 200");
        wynik.CzasMs = 2500;
        UstawWynik(wynik);

        await _nadzorca.SprawdzAsync(_usluga, _rano);

        Assert.Equal(StanUslugi.Wolna, _usluga.Stan);
        Assert.Single(_powiadamiacz.Wyslane);
    }

    [Fact]
    public async Task Ostrzezenie_StanOstrzezenie_IJednoPowiadomienieNaDzien()
    {
        UstawWynik(WynikSprawdzenia.Ostrzezenie("certyfikat-wygasa-wkrotce", "Certyfikat wygasa za 10 dni"));

        await _nadzorca.SprawdzAsync(_usluga, _rano);
        await _nadzorca.SprawdzAsync(_usluga, _rano.AddHours(1));

        Assert.Equal(StanUslugi.Ostrzezenie, _usluga.Stan);
        Assert.Single(_powiadamiacz.Wyslane);
    }

    [Fact]
    public async Task TenSamBladTegoSamegoDnia_TylkoJednoPowiadomienie()
    {
        UstawWynik(WynikSprawdzenia.Blad("http-503", "Kod 503"));

        await _nadzorca.SprawdzAsync(_usluga, _rano);
        await _nadzorca.SprawdzAsync(_usluga, _rano.AddHours(5));

        Assert.Single(_powiadamiacz.Wyslane);
        Assert.Equal(2, _historia.Wpisy.Count);
    }

    [Fact]
    public async Task InnyBladTegoSamegoDnia_NowePowiadomienie()
    {
        UstawWynik(WynikSprawdzenia.Blad("http-503", "Kod 503"));
        await _nadzorca.SprawdzAsync(_usluga, _rano);

        UstawWynik(WynikSprawdzenia.Blad("http-404", "Kod 404"));
        await _nadzorca.SprawdzAsync(_usluga, _rano.AddMinutes(1));

        Assert.Equal(2, _powiadamiacz.Wyslane.Count);
    }

    [Fact]
    public async Task TenSamBlad_PoPolnocyCzasuPolskiego_DrugiePowiadomienie()
    {
        UstawWynik(WynikSprawdzenia.Blad("limit-czasu", "Brak odpowiedzi"));

        // Zimą Polska to UTC+1: 22:59 UTC = 23:59, a 23:01 UTC = 00:01 następnego dnia.
        await _nadzorca.SprawdzAsync(_usluga, new DateTime(2026, 12, 1, 22, 59, 0, DateTimeKind.Utc));
        await _nadzorca.SprawdzAsync(_usluga, new DateTime(2026, 12, 1, 23, 1, 0, DateTimeKind.Utc));

        Assert.Equal(2, _powiadamiacz.Wyslane.Count);
    }

    [Fact]
    public async Task TenSamBlad_PrzedPolnocaCzasuPolskiego_JednoPowiadomienie()
    {
        UstawWynik(WynikSprawdzenia.Blad("limit-czasu", "Brak odpowiedzi"));

        // 23:01 UTC 1 grudnia i 22:00 UTC 2 grudnia to w Polsce ten sam dzień: 2 grudnia.
        await _nadzorca.SprawdzAsync(_usluga, new DateTime(2026, 12, 1, 23, 1, 0, DateTimeKind.Utc));
        await _nadzorca.SprawdzAsync(_usluga, new DateTime(2026, 12, 2, 22, 0, 0, DateTimeKind.Utc));

        Assert.Single(_powiadamiacz.Wyslane);
    }

    [Fact]
    public async Task PowrotDoDzialania_BezPowiadomieniaZnowDziala()
    {
        UstawWynik(WynikSprawdzenia.Blad("http-503", "Kod 503"));
        await _nadzorca.SprawdzAsync(_usluga, _rano);

        UstawWynik(WynikSprawdzenia.Sukces("Kod HTTP 200"));
        await _nadzorca.SprawdzAsync(_usluga, _rano.AddMinutes(1));

        Assert.Equal(StanUslugi.Dziala, _usluga.Stan);
        Assert.Single(_powiadamiacz.Wyslane);
    }

    [Fact]
    public async Task NieudanaWysylka_NastepneSprawdzenieProbujeZnowu()
    {
        UstawWynik(WynikSprawdzenia.Blad("http-503", "Kod 503"));

        _powiadamiacz.CzyDziala = false;
        await _nadzorca.SprawdzAsync(_usluga, _rano);

        _powiadamiacz.CzyDziala = true;
        await _nadzorca.SprawdzAsync(_usluga, _rano.AddMinutes(1));

        Assert.Single(_powiadamiacz.Wyslane);
    }
}
