using System.Net.Security;
using MonitorUslug.Model;
using MonitorUslug.Sprawdzacze;

namespace MonitorUslug.Testy;

public class SprawdzaczCertyfikatuTesty
{
    private readonly DateTime _teraz = new DateTime(2026, 12, 11, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void WaznyDlugo_Dziala()
    {
        WynikSprawdzenia wynik = SprawdzaczCertyfikatu.OcenCertyfikat(_teraz.AddDays(60), SslPolicyErrors.None, _teraz);

        Assert.True(wynik.Udane);
        Assert.False(wynik.CzyOstrzezenie);
        Assert.Contains("60 dni", wynik.Opis);
    }

    [Fact]
    public void WygasaZaMniejNiz14Dni_Ostrzezenie()
    {
        WynikSprawdzenia wynik = SprawdzaczCertyfikatu.OcenCertyfikat(_teraz.AddDays(10), SslPolicyErrors.None, _teraz);

        Assert.True(wynik.Udane);
        Assert.True(wynik.CzyOstrzezenie);
        Assert.Contains("10 dni", wynik.Opis);
    }

    [Fact]
    public void WygasaZaMniejNiz3Dni_Awaria()
    {
        WynikSprawdzenia wynik = SprawdzaczCertyfikatu.OcenCertyfikat(_teraz.AddDays(2), SslPolicyErrors.None, _teraz);

        Assert.False(wynik.Udane);
    }

    [Fact]
    public void Wygasl_Awaria()
    {
        WynikSprawdzenia wynik = SprawdzaczCertyfikatu.OcenCertyfikat(_teraz.AddDays(-1),
            SslPolicyErrors.RemoteCertificateChainErrors, _teraz);

        Assert.False(wynik.Udane);
        Assert.Equal("certyfikat-wygasl", wynik.KodBledu);
    }

    [Fact]
    public void InnaDomena_Awaria()
    {
        WynikSprawdzenia wynik = SprawdzaczCertyfikatu.OcenCertyfikat(_teraz.AddDays(60),
            SslPolicyErrors.RemoteCertificateNameMismatch, _teraz);

        Assert.False(wynik.Udane);
        Assert.Equal("certyfikat-domena", wynik.KodBledu);
    }
}
