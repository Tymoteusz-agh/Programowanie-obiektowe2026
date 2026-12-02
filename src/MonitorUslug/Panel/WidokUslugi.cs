namespace MonitorUslug.Panel;

// Kafelek usługi w panelu. Wszystkie pola to gotowe teksty do wyświetlenia.
public class WidokUslugi
{
    public string Id { get; set; } = "";
    public string Nazwa { get; set; } = "";
    public string Grupa { get; set; } = "";
    public string Typ { get; set; } = "";
    public string Stan { get; set; } = "";
    public string NazwaStanu { get; set; } = "";
    public string Opis { get; set; } = "";
    public string OstatnieSprawdzenie { get; set; } = "";
    public string CzasOdpowiedzi { get; set; } = "";
    public string Dostepnosc { get; set; } = "";
}
