namespace MonitorUslug.Model;

// Jedna pilnowana usługa: dane z pliku uslugi.json oraz wynik ostatniego sprawdzenia.
public class Usluga
{
    // --- Dane z pliku konfiguracyjnego ---
    public string Id { get; set; } = "";
    public string Nazwa { get; set; } = "";
    public string Grupa { get; set; } = "";

    // http, ping, tcp albo minecraft
    public string Typ { get; set; } = "";

    // Adres strony (http) albo nazwa komputera (ping, tcp, minecraft)
    public string Adres { get; set; } = "";
    public int Port { get; set; }

    public int CoIleSekund { get; set; } = 60;
    public int LimitCzasuMs { get; set; } = 5000;

    // Powyżej tylu milisekund usługa jest "wolna" (0 = bez progu)
    public int ProgWolnejMs { get; set; }

    // Ile razy powtórzyć nieudane sprawdzenie
    public int Ponowienia { get; set; }

    // --- Wynik ostatniego sprawdzenia (nie ma go w pliku) ---
    public StanUslugi Stan { get; set; } = StanUslugi.Nieznany;
    public string Opis { get; set; } = "Jeszcze nie sprawdzono";
    public DateTime OstatnieSprawdzenie { get; set; } = DateTime.MinValue;   // czas UTC
    public long CzasOdpowiedziMs { get; set; }
}
