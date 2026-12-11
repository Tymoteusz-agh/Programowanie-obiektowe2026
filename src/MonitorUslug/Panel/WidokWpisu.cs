using MonitorUslug.Model;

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

    // formatCzasu: "HH:mm:ss" dla dzisiejszych wpisów, "dd.MM HH:mm:ss" dla starszych
    public static WidokWpisu Utworz(WpisHistorii wpis, string nazwaUslugi, string formatCzasu)
    {
        WidokWpisu widok = new WidokWpisu();
        widok.Czas = wpis.Czas.ToString(formatCzasu);
        widok.Usluga = nazwaUslugi;
        widok.Stan = wpis.Stan.ToString();
        widok.NazwaStanu = NazwyStanow.Nazwa(wpis.Stan);
        widok.CzasOdpowiedzi = wpis.CzasMs + " ms";
        widok.Opis = wpis.Opis;
        return widok;
    }
}
