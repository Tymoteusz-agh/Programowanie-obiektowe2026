namespace MonitorUslug.Model;

// Jeden wiersz historii: kiedy i z jakim skutkiem sprawdzono usługę.
public class WpisHistorii
{
    // Czas polski
    public DateTime Czas { get; set; }
    public string IdUslugi { get; set; } = "";
    public StanUslugi Stan { get; set; }
    public long CzasMs { get; set; }
    public string Opis { get; set; } = "";
}
