using System.Globalization;
using System.Text.Json;
using MonitorUslug.Model;

namespace MonitorUslug.Repozytoria;

// Historia w plikach tekstowych: jeden plik na dzień (np. historia-2026-12-02.txt),
// jeden wpis w formacie JSON w każdej linii.
public class RepozytoriumHistoriiPlik : IRepozytoriumHistorii
{
    private readonly string _katalog;

    // Pętla monitora zapisuje, a panel w tym samym czasie czyta, więc pilnujemy, żeby nie robiły tego naraz.
    private readonly object _blokada = new object();

    public RepozytoriumHistoriiPlik(string katalog)
    {
        _katalog = katalog;
        Directory.CreateDirectory(katalog);
    }

    public void Dodaj(WpisHistorii wpis)
    {
        string linia = JsonSerializer.Serialize(wpis);

        lock (_blokada)
        {
            File.AppendAllText(SciezkaPliku(wpis.Czas), linia + Environment.NewLine);
        }
    }

    public List<WpisHistorii> PobierzZDnia(DateTime dzien)
    {
        List<WpisHistorii> wpisy = new List<WpisHistorii>();
        string sciezka = SciezkaPliku(dzien);

        lock (_blokada)
        {
            if (!File.Exists(sciezka))
            {
                return wpisy;
            }

            foreach (string linia in File.ReadAllLines(sciezka))
            {
                if (linia.Trim() == "")
                {
                    continue;
                }

                try
                {
                    WpisHistorii? wpis = JsonSerializer.Deserialize<WpisHistorii>(linia);
                    if (wpis != null)
                    {
                        wpisy.Add(wpis);
                    }
                }
                catch (JsonException)
                {
                    // Urwana linia (np. program przerwany w trakcie zapisu): pomijamy ją.
                }
            }
        }

        return wpisy;
    }

    private string SciezkaPliku(DateTime dzien)
    {
        return Path.Combine(_katalog, "historia-" + dzien.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".txt");
    }
}
