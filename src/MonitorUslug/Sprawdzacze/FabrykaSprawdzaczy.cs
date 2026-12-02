using MonitorUslug.Model;

namespace MonitorUslug.Sprawdzacze;

// Wzorzec fabryka: z pola "typ" w pliku uslugi.json robi właściwy sprawdzacz.
// Nowy rodzaj sprawdzenia = nowa klasa i jeden nowy "case".
public class FabrykaSprawdzaczy : IFabrykaSprawdzaczy
{
    // Jeden klient HTTP na cały program (tworzenie nowego przy każdym zapytaniu marnuje połączenia).
    private readonly HttpClient _klientHttp = new HttpClient();

    public ISprawdzacz Utworz(Usluga usluga)
    {
        switch (usluga.Typ)
        {
            case "http":
                return new SprawdzaczHttp(usluga, _klientHttp);
            case "ping":
                return new SprawdzaczPing(usluga);
            case "tcp":
            case "minecraft":
                return new SprawdzaczPortu(usluga);
            default:
                throw new ArgumentException("Nieznany typ usługi '" + usluga.Typ + "' w usłudze " + usluga.Id);
        }
    }
}
