namespace MonitorUslug.Panel;

// Okno szczegółów jednej usługi: dane usługi, dostępność, wykres, historia i błędy.
public class WidokSzczegolow
{
    public string Id { get; set; } = "";
    public string Nazwa { get; set; } = "";
    public string Grupa { get; set; } = "";
    public string Typ { get; set; } = "";
    public string Adres { get; set; } = "";
    public int CoIleSekund { get; set; }
    public string Stan { get; set; } = "";
    public string NazwaStanu { get; set; } = "";
    public string Opis { get; set; } = "";
    public string OstatnieSprawdzenie { get; set; } = "";
    public string CzasOdpowiedzi { get; set; } = "";
    public string DostepnoscDzis { get; set; } = "";
    public string Dostepnosc7Dni { get; set; } = "";

    // Punkty wykresu czasu odpowiedzi, od najstarszego do najnowszego
    public List<PunktWykresu> Wykres { get; set; } = new List<PunktWykresu>();

    // Ostatnie sprawdzenia z dzisiaj i ostatnie problemy z 7 dni, najnowsze pierwsze
    public List<WidokWpisu> Historia { get; set; } = new List<WidokWpisu>();
    public List<WidokWpisu> Bledy { get; set; } = new List<WidokWpisu>();
}
