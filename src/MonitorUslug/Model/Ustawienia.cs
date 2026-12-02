namespace MonitorUslug.Model;

// Ustawienia z pliku appsettings.json (sekcje "Monitor" i "Ntfy").
public class Ustawienia
{
    public string PlikUslug { get; set; } = "uslugi.json";
    public string KatalogDanych { get; set; } = "dane";

    public string NtfySerwer { get; set; } = "https://ntfy.sh";

    // Temat ntfy działa jak hasło, dlatego podaje się go w zmiennej środowiskowej Monitor__NtfyTemat.
    // Pusty temat = powiadomienia tylko w konsoli.
    public string NtfyTemat { get; set; } = "";
}
