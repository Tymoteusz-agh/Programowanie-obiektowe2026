namespace MonitorUslug.Panel;

// Jeden punkt na wykresie czasu odpowiedzi.
public class PunktWykresu
{
    public string Czas { get; set; } = "";
    public long Ms { get; set; }
    public string Stan { get; set; } = "";
}
