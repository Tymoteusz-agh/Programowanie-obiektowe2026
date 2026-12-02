using System.Globalization;

namespace MonitorUslug.Repozytoria;

// Wysłane powiadomienia w pliku tekstowym, jedna linia na wysyłkę: "2026-12-02;example-com;http-503".
// Dzięki plikowi po restarcie programu nie wysyłamy drugi raz tego samego dnia.
public class RepozytoriumPowiadomienPlik : IRepozytoriumPowiadomien
{
    private readonly string _sciezka;

    public RepozytoriumPowiadomienPlik(string katalog)
    {
        Directory.CreateDirectory(katalog);
        _sciezka = Path.Combine(katalog, "wyslane-powiadomienia.txt");
    }

    public bool CzyWyslano(string klucz, DateTime dzien)
    {
        if (!File.Exists(_sciezka))
        {
            return false;
        }

        string szukanaLinia = Linia(klucz, dzien);
        foreach (string linia in File.ReadAllLines(_sciezka))
        {
            if (linia == szukanaLinia)
            {
                return true;
            }
        }

        return false;
    }

    public void ZapiszWyslanie(string klucz, DateTime dzien)
    {
        File.AppendAllText(_sciezka, Linia(klucz, dzien) + Environment.NewLine);
    }

    private static string Linia(string klucz, DateTime dzien)
    {
        return dzien.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ";" + klucz;
    }
}
