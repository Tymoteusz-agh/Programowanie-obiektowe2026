namespace MonitorUslug.Panel;

// Wiersz tabeli z historią sprawdzeń w panelu.
public class WidokWpisu
{
    public string Czas { get; set; } = "";
    public string Usluga { get; set; } = "";
    public string Stan { get; set; } = "";
    public string NazwaStanu { get; set; } = "";
    public string CzasOdpowiedzi { get; set; } = "";
    public string Opis { get; set; } = "";
}
