using MonitorUslug.Model;

namespace MonitorUslug.Sprawdzacze;

// Sprawdza stronę WWW: czy odpowiada kodem 2xx (przekierowania klient przechodzi sam).
public class SprawdzaczHttp : SprawdzaczBazowy
{
    private readonly HttpClient _klient;

    public SprawdzaczHttp(Usluga usluga, HttpClient klient) : base(usluga)
    {
        _klient = klient;
    }

    protected override async Task<WynikSprawdzenia> SprawdzUslugeAsync(CancellationToken limitCzasu)
    {
        using (HttpResponseMessage odpowiedz = await _klient.GetAsync(Usluga.Adres, limitCzasu))
        {
            int kod = (int)odpowiedz.StatusCode;

            if (odpowiedz.IsSuccessStatusCode)
            {
                return WynikSprawdzenia.Sukces("Kod HTTP " + kod);
            }

            return WynikSprawdzenia.Blad("http-" + kod, "Strona odpowiedziała kodem HTTP " + kod);
        }
    }
}
