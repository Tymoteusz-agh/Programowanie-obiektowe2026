using MonitorUslug.Model;

namespace MonitorUslug.Panel;

// Liczy dostępność usługi: procent sprawdzeń, w których działała (także wolno albo z ostrzeżeniem).
public static class Dostepnosc
{
    public static string Policz(List<WpisHistorii> wpisy, string idUslugi)
    {
        int wszystkie = 0;
        int udane = 0;

        foreach (WpisHistorii wpis in wpisy)
        {
            if (wpis.IdUslugi != idUslugi)
            {
                continue;
            }

            wszystkie++;
            if (CzyDostepna(wpis.Stan))
            {
                udane++;
            }
        }

        if (wszystkie == 0)
        {
            return "brak danych";
        }

        double procent = 100.0 * udane / wszystkie;
        return procent.ToString("0.0") + "%";
    }

    public static bool CzyDostepna(StanUslugi stan)
    {
        return stan == StanUslugi.Dziala || stan == StanUslugi.Wolna || stan == StanUslugi.Ostrzezenie;
    }
}
