using MonitorUslug.Model;
using MonitorUslug.Sprawdzacze;
using MonitorUslug.Testy.Atrapy;

namespace MonitorUslug.Testy;

// Sprawdzenia projektu Brama na wiadomościach podobnych do prawdziwych (bez serwera MQTT).
public class BramaTesty
{
    private const string Diagnostyka =
        "up=8101294s mem=255kB gsi=ok rssi=-100 snr=8.8 seq=72.172497 domup=907451s rst=0 loss=1.3";
    private const string NowszaDiagnostyka =
        "up=8101299s mem=255kB gsi=ok rssi=-100 snr=9.3 seq=72.172498 domup=907456s rst=0 loss=1.3";

    private readonly SztucznyOdczytMqtt _mqtt = new SztucznyOdczytMqtt();

    private static Usluga UslugaBramy(string typ)
    {
        Usluga usluga = new Usluga();
        usluga.Id = "brama";
        usluga.Typ = typ;
        usluga.Adres = "serwer-mqtt";
        usluga.LimitCzasuMs = 30000;
        return usluga;
    }

    private void Nadano(string temat, string tresc, bool zapamietana)
    {
        _mqtt.Wiadomosci.Add(new WiadomoscMqtt(temat, tresc, zapamietana));
    }

    [Fact]
    public void Telemetria_OdczytPolaICzasuDzialania()
    {
        Assert.Equal("-100", TelemetriaBramy.Pole(Diagnostyka, "rssi"));
        Assert.Equal("72.172497", TelemetriaBramy.Pole(Diagnostyka, "seq"));
        Assert.Equal("", TelemetriaBramy.Pole(Diagnostyka, "brak"));
        Assert.Equal("10 d 12 h", TelemetriaBramy.CzasDzialania("907451s"));
    }

    [Fact]
    public async Task RadioDomowe_Online_SukcesZCzasemDzialania()
    {
        Nadano("brama/online", "online", true);
        Nadano("brama/diag", Diagnostyka, true);
        SprawdzaczRadiaDomowego sprawdzacz = new SprawdzaczRadiaDomowego(UslugaBramy("brama-radio-domowe"), _mqtt);

        WynikSprawdzenia wynik = await sprawdzacz.SprawdzAsync();

        Assert.True(wynik.Udane);
        Assert.Contains("10 d 12 h", wynik.Opis);
        Assert.DoesNotContain("brama/komenda", _mqtt.PytanoOTematy);
    }

    [Fact]
    public void RadioDomowe_GdyBramaNieOdpowiada_RadioDomoweDalejDziala()
    {
        Nadano("brama/online", "brama-niedostepna", true);
        Nadano("brama/diag", Diagnostyka, true);
        SprawdzaczRadiaDomowego sprawdzacz = new SprawdzaczRadiaDomowego(UslugaBramy("brama-radio-domowe"), _mqtt);

        WynikSprawdzenia wynik = sprawdzacz.Ocen(_mqtt.Wiadomosci);

        // Diagnostyka może być stara, bo brama nie odpowiada, więc nie podajemy czasu działania.
        Assert.True(wynik.Udane);
        Assert.DoesNotContain("bez restartu", wynik.Opis);
    }

    [Fact]
    public void RadioDomowe_OfflineAlboBrakStanu_Awaria()
    {
        SprawdzaczRadiaDomowego sprawdzacz = new SprawdzaczRadiaDomowego(UslugaBramy("brama-radio-domowe"), _mqtt);
        Assert.Equal("brama-brak-stanu", sprawdzacz.Ocen(_mqtt.Wiadomosci).KodBledu);

        Nadano("brama/online", "offline", true);
        WynikSprawdzenia wynik = sprawdzacz.Ocen(_mqtt.Wiadomosci);

        Assert.False(wynik.Udane);
        Assert.Equal("brama-radio-domowe-offline", wynik.KodBledu);
    }

    [Fact]
    public async Task Lacznosc_SwiezaDiagnostyka_SukcesZSygnalem()
    {
        Nadano("brama/online", "online", true);
        Nadano("brama/diag", Diagnostyka, true);
        Nadano("brama/diag", NowszaDiagnostyka, false);
        SprawdzaczLacznosciBramy sprawdzacz = new SprawdzaczLacznosciBramy(UslugaBramy("brama-lacznosc"), _mqtt);

        WynikSprawdzenia wynik = await sprawdzacz.SprawdzAsync();

        Assert.True(wynik.Udane);
        Assert.False(wynik.CzyOstrzezenie);
        Assert.Contains("-100 dBm", wynik.Opis);
    }

    [Fact]
    public void Lacznosc_TylkoStaraDiagnostyka_Awaria()
    {
        // Zapamiętana diagnostyka może pochodzić sprzed wielu godzin, więc nie dowodzi łączności.
        Nadano("brama/online", "online", true);
        Nadano("brama/diag", Diagnostyka, true);
        SprawdzaczLacznosciBramy sprawdzacz = new SprawdzaczLacznosciBramy(UslugaBramy("brama-lacznosc"), _mqtt);

        WynikSprawdzenia wynik = sprawdzacz.Ocen(_mqtt.Wiadomosci);

        Assert.False(wynik.Udane);
        Assert.Equal("brama-brak-diagnostyki", wynik.KodBledu);
    }

    [Fact]
    public void Lacznosc_BramaNiedostepna_Awaria()
    {
        Nadano("brama/online", "brama-niedostepna", true);
        SprawdzaczLacznosciBramy sprawdzacz = new SprawdzaczLacznosciBramy(UslugaBramy("brama-lacznosc"), _mqtt);

        Assert.Equal("brama-niedostepna", sprawdzacz.Ocen(_mqtt.Wiadomosci).KodBledu);
    }

    [Fact]
    public void Lacznosc_TenSamLicznikSeq_PetlaStoi()
    {
        Nadano("brama/diag", Diagnostyka, true);
        Nadano("brama/diag", Diagnostyka, false);
        SprawdzaczLacznosciBramy sprawdzacz = new SprawdzaczLacznosciBramy(UslugaBramy("brama-lacznosc"), _mqtt);

        Assert.Equal("brama-petla-stoi", sprawdzacz.Ocen(_mqtt.Wiadomosci).KodBledu);
    }

    [Fact]
    public void Lacznosc_SlabySygnalAlboBrakPomiaru_Ostrzezenie()
    {
        SprawdzaczLacznosciBramy sprawdzacz = new SprawdzaczLacznosciBramy(UslugaBramy("brama-lacznosc"), _mqtt);

        Nadano("brama/diag", "rssi=-115 snr=-2.0 seq=1.2", false);
        Assert.Equal("brama-slaby-sygnal", sprawdzacz.Ocen(_mqtt.Wiadomosci).KodBledu);

        _mqtt.Wiadomosci.Clear();
        Nadano("brama/diag", "rssi=? snr=? seq=1.3", false);
        WynikSprawdzenia wynik = sprawdzacz.Ocen(_mqtt.Wiadomosci);
        Assert.True(wynik.CzyOstrzezenie);
        Assert.Equal("brama-pomiar-radia", wynik.KodBledu);

        _mqtt.Wiadomosci.Clear();
        Nadano("brama/diag", "seq=1.4", false);
        Assert.Equal("brama-pomiar-radia", sprawdzacz.Ocen(_mqtt.Wiadomosci).KodBledu);
    }

    [Fact]
    public async Task BrakHaslaMqtt_CzytelnyBladKonfiguracji()
    {
        SprawdzaczRadiaDomowego sprawdzacz = new SprawdzaczRadiaDomowego(UslugaBramy("brama-radio-domowe"),
            new OdczytMqtt("", ""));

        WynikSprawdzenia wynik = await sprawdzacz.SprawdzAsync();

        Assert.False(wynik.Udane);
        Assert.Contains("Monitor__MqttHaslo", wynik.Opis);
    }

    [Fact]
    public async Task ZaMalyLimitCzasu_BladKonfiguracjiZamiastLimituCzasu()
    {
        Usluga usluga = UslugaBramy("brama-lacznosc");
        usluga.LimitCzasuMs = 5000;
        SprawdzaczLacznosciBramy sprawdzacz = new SprawdzaczLacznosciBramy(usluga, _mqtt);

        WynikSprawdzenia wynik = await sprawdzacz.SprawdzAsync();

        Assert.Equal("brama-zly-limit", wynik.KodBledu);
        Assert.Empty(_mqtt.PytanoOTematy);
    }
}
