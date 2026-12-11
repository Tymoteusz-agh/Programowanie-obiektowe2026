namespace MonitorUslug.Model;

// Jedna pilnowana usługa: dane z pliku uslugi.json oraz wynik ostatniego sprawdzenia.
public class Usluga
{
    // --- Dane z pliku konfiguracyjnego ---
    public string Id { get; set; } = "";
    public string Nazwa { get; set; } = "";
    public string Grupa { get; set; } = "";

    // http, tresc, ochrona, certyfikat, ping, tcp, minecraft, brama-radio-domowe albo brama-lacznosc
    public string Typ { get; set; } = "";

    // Adres strony (http, tresc, ochrona) albo nazwa komputera (ping, tcp, minecraft, certyfikat, serwer MQTT Bramy)
    public string Adres { get; set; } = "";
    public int Port { get; set; }

    // Typ "tresc": tekst, który musi być w odpowiedzi, albo pole JSON i jego oczekiwana wartość
    public string OczekiwanyTekst { get; set; } = "";
    public string PoleJson { get; set; } = "";
    public string OczekiwanaWartosc { get; set; } = "";

    // Typ "ochrona": początek adresu strony logowania, na którą musi przekierować strona bez logowania
    public string AdresLogowania { get; set; } = "";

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
