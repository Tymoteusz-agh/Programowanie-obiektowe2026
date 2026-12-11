using System.Text.Json;
using MonitorUslug.Model;

namespace MonitorUslug.Repozytoria;

// Wczytuje listę usług z pliku JSON (raz, przy starcie programu).
public class RepozytoriumUslugJson : IRepozytoriumUslug
{
    private readonly List<Usluga> _uslugi;

    public RepozytoriumUslugJson(string sciezkaPliku)
    {
        JsonSerializerOptions opcje = new JsonSerializerOptions();
        opcje.PropertyNameCaseInsensitive = true;      // "nazwa" w pliku = Nazwa w klasie
        opcje.ReadCommentHandling = JsonCommentHandling.Skip;   // plik może mieć komentarze //

        string tekst = File.ReadAllText(sciezkaPliku);
        List<Usluga>? uslugi = JsonSerializer.Deserialize<List<Usluga>>(tekst, opcje);

        if (uslugi == null)
        {
            throw new InvalidDataException("Plik " + sciezkaPliku + " nie zawiera listy usług");
        }

        _uslugi = uslugi;
    }

    public List<Usluga> PobierzWszystkie()
    {
        return _uslugi;
    }

    public Usluga? Znajdz(string id)
    {
        foreach (Usluga usluga in _uslugi)
        {
            if (usluga.Id == id)
            {
                return usluga;
            }
        }

        return null;
    }
}
