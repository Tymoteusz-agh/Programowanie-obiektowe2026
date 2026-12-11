namespace MonitorUslug.Model;

// Wynik jednego sprawdzenia usługi.
public class WynikSprawdzenia
{
    public bool Udane { get; set; }

    // Usługa działa, ale coś wymaga uwagi (np. certyfikat wygasa za kilka dni).
    public bool CzyOstrzezenie { get; set; }

    public string Opis { get; set; } = "";

    // Krótki kod błędu, np. "http-503" albo "limit-czasu". Po nim poznajemy, że to "ten sam błąd".
    public string KodBledu { get; set; } = "";

    public long CzasMs { get; set; }

    public static WynikSprawdzenia Sukces(string opis)
    {
        WynikSprawdzenia wynik = new WynikSprawdzenia();
        wynik.Udane = true;
        wynik.Opis = opis;
        return wynik;
    }

    public static WynikSprawdzenia Ostrzezenie(string kodBledu, string opis)
    {
        WynikSprawdzenia wynik = Sukces(opis);
        wynik.CzyOstrzezenie = true;
        wynik.KodBledu = kodBledu;
        return wynik;
    }

    public static WynikSprawdzenia Blad(string kodBledu, string opis)
    {
        WynikSprawdzenia wynik = new WynikSprawdzenia();
        wynik.Udane = false;
        wynik.KodBledu = kodBledu;
        wynik.Opis = opis;
        return wynik;
    }
}
