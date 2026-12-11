using System.Net;
using System.Net.Sockets;
using MonitorUslug.Model;
using MonitorUslug.Sprawdzacze;

namespace MonitorUslug.Testy;

public class SprawdzaczeTesty
{
    private static Usluga UslugaTypu(string typ)
    {
        Usluga usluga = new Usluga();
        usluga.Id = "test";
        usluga.Typ = typ;
        return usluga;
    }

    [Fact]
    public void Fabryka_TworzySprawdzaczPasujacyDoTypu()
    {
        FabrykaSprawdzaczy fabryka = new FabrykaSprawdzaczy();

        Assert.IsType<SprawdzaczHttp>(fabryka.Utworz(UslugaTypu("http")));
        Assert.IsType<SprawdzaczPing>(fabryka.Utworz(UslugaTypu("ping")));
        Assert.IsType<SprawdzaczPortu>(fabryka.Utworz(UslugaTypu("tcp")));
        Assert.IsType<SprawdzaczMinecraft>(fabryka.Utworz(UslugaTypu("minecraft")));
        Assert.IsType<SprawdzaczCertyfikatu>(fabryka.Utworz(UslugaTypu("certyfikat")));
        Assert.IsType<SprawdzaczOchrony>(fabryka.Utworz(UslugaTypu("ochrona")));
        Assert.IsType<SprawdzaczTresci>(fabryka.Utworz(UslugaTypu("tresc")));
    }

    [Fact]
    public void Fabryka_NieznanyTyp_RzucaWyjatek()
    {
        FabrykaSprawdzaczy fabryka = new FabrykaSprawdzaczy();

        Assert.Throws<ArgumentException>(() => fabryka.Utworz(UslugaTypu("ftp")));
    }

    [Fact]
    public async Task SprawdzaczPortu_OtwartyIZamknietyPort()
    {
        // Otwieramy port na własnym komputerze (bez internetu).
        TcpListener nasluch = new TcpListener(IPAddress.Loopback, 0);
        nasluch.Start();
        int port = ((IPEndPoint)nasluch.LocalEndpoint).Port;

        Usluga usluga = UslugaTypu("tcp");
        usluga.Adres = "127.0.0.1";
        usluga.Port = port;
        usluga.LimitCzasuMs = 2000;

        WynikSprawdzenia otwarty = await new SprawdzaczPortu(usluga).SprawdzAsync();
        nasluch.Stop();
        WynikSprawdzenia zamkniety = await new SprawdzaczPortu(usluga).SprawdzAsync();

        Assert.True(otwarty.Udane);
        Assert.False(zamkniety.Udane);
        Assert.NotEqual("", zamkniety.KodBledu);
    }
}
