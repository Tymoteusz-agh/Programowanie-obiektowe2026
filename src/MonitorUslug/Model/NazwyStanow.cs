namespace MonitorUslug.Model;

// Zamienia stan usługi na polski tekst do panelu i powiadomień.
public static class NazwyStanow
{
    public static string Nazwa(StanUslugi stan)
    {
        switch (stan)
        {
            case StanUslugi.Dziala:
                return "działa";
            case StanUslugi.Wolna:
                return "wolna";
            case StanUslugi.Awaria:
                return "awaria";
            case StanUslugi.Ostrzezenie:
                return "ostrzeżenie";
            default:
                return "nieznany";
        }
    }
}
