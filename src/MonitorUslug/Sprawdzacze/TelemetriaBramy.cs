namespace MonitorUslug.Sprawdzacze;

// Telemetria Bramy to tekst w postaci "klucz=wartość klucz=wartość", np. "rssi=-100 snr=8.8 seq=72.172497".
public static class TelemetriaBramy
{
    // Zwraca wartość pola albo pusty tekst, gdy pola nie ma.
    public static string Pole(string tresc, string klucz)
    {
        string[] czesci = tresc.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (string czesc in czesci)
        {
            if (czesc.StartsWith(klucz + "="))
            {
                return czesc.Substring(klucz.Length + 1);
            }
        }

        return "";
    }

    // Zamienia liczbę sekund (np. "907451s") na opis "10 d 12 h". Zły format daje pusty tekst.
    public static string CzasDzialania(string sekundy)
    {
        long liczba;
        if (!long.TryParse(sekundy.TrimEnd('s'), out liczba))
        {
            return "";
        }

        TimeSpan czas = TimeSpan.FromSeconds(liczba);
        if (czas.TotalDays >= 1)
        {
            return (int)czas.TotalDays + " d " + czas.Hours + " h";
        }

        return czas.Hours + " h " + czas.Minutes + " min";
    }
}
