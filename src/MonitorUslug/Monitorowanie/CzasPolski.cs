namespace MonitorUslug.Monitorowanie;

// Zamiana czasu UTC na czas polski. "Raz na dzień" liczymy według polskiego kalendarza.
public static class CzasPolski
{
    private static readonly TimeZoneInfo StrefaPolska = TimeZoneInfo.FindSystemTimeZoneById("Europe/Warsaw");

    public static DateTime ZUtc(DateTime czasUtc)
    {
        return TimeZoneInfo.ConvertTimeFromUtc(czasUtc, StrefaPolska);
    }

    public static DateTime Teraz()
    {
        return ZUtc(DateTime.UtcNow);
    }
}
