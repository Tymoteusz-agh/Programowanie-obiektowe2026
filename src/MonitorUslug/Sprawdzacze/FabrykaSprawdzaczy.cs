using MonitorUslug.Model;

namespace MonitorUslug.Sprawdzacze;

// Wzorzec fabryka: z pola "typ" w pliku uslugi.json robi właściwy sprawdzacz.
// Nowy rodzaj sprawdzenia = nowa klasa i jeden nowy "case".
public class FabrykaSprawdzaczy : IFabrykaSprawdzaczy
{
    // Klienci HTTP są wspólni dla całego programu (tworzenie nowego przy każdym zapytaniu marnuje połączenia).
    private readonly HttpClient _klientHttp = NowyKlient(true);
    private readonly HttpClient _klientBezPrzekierowan = NowyKlient(false);

    public ISprawdzacz Utworz(Usluga usluga)
    {
        switch (usluga.Typ)
        {
            case "http":
                return new SprawdzaczHttp(usluga, _klientHttp);
            case "tresc":
                return new SprawdzaczTresci(usluga, _klientHttp);
            case "ochrona":
                return new SprawdzaczOchrony(usluga, _klientBezPrzekierowan);
            case "certyfikat":
                return new SprawdzaczCertyfikatu(usluga);
            case "ping":
                return new SprawdzaczPing(usluga);
            case "tcp":
                return new SprawdzaczPortu(usluga);
            case "minecraft":
                return new SprawdzaczMinecraft(usluga);
            default:
                throw new ArgumentException("Nieznany typ usługi '" + usluga.Typ + "' w usłudze " + usluga.Id);
        }
    }

    // Bez ciasteczek: każde sprawdzenie ma wyglądać jak wejście nowej osoby, niezalogowanej.
    private static HttpClient NowyKlient(bool przekierowania)
    {
        HttpClientHandler ustawienia = new HttpClientHandler();
        ustawienia.UseCookies = false;
        ustawienia.AllowAutoRedirect = przekierowania;
        return new HttpClient(ustawienia);
    }
}
