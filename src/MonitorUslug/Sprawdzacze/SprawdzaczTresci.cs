using System.Text.Json;
using MonitorUslug.Model;

namespace MonitorUslug.Sprawdzacze;

// Sprawdza nie tylko kod HTTP, ale też to, co strona zwraca:
// oczekiwany tekst (np. tytuł strony logowania) albo pole JSON z adresu zdrowia usługi (np. "ok": true).
public class SprawdzaczTresci : SprawdzaczBazowy
{
    private readonly HttpClient _klient;

    public SprawdzaczTresci(Usluga usluga, HttpClient klient) : base(usluga)
    {
        _klient = klient;
    }

    protected override async Task<WynikSprawdzenia> SprawdzUslugeAsync(CancellationToken limitCzasu)
    {
        using (HttpResponseMessage odpowiedz = await _klient.GetAsync(Usluga.Adres, limitCzasu))
        {
            int kod = (int)odpowiedz.StatusCode;
            if (!odpowiedz.IsSuccessStatusCode)
            {
                return WynikSprawdzenia.Blad("http-" + kod, "Strona odpowiedziała kodem HTTP " + kod);
            }

            string tresc = await odpowiedz.Content.ReadAsStringAsync(limitCzasu);
            return OcenTresc(tresc);
        }
    }

    // Sama ocena treści, bez sieci, żeby dało się ją przetestować.
    public WynikSprawdzenia OcenTresc(string tresc)
    {
        if (Usluga.OczekiwanyTekst != "" && !tresc.Contains(Usluga.OczekiwanyTekst))
        {
            return WynikSprawdzenia.Blad("tresc-brak-tekstu", "W odpowiedzi brakuje tekstu \"" + Usluga.OczekiwanyTekst + "\"");
        }

        if (Usluga.PoleJson == "")
        {
            if (Usluga.OczekiwanaWartosc != "")
            {
                // np. literówka w nazwie "poleJson": bez tego sprawdzenie zawsze świeciłoby na zielono
                return WynikSprawdzenia.Blad("tresc-zla-konfiguracja", "Podano oczekiwaną wartość, ale brak pola JSON");
            }
            if (Usluga.OczekiwanyTekst == "")
            {
                return WynikSprawdzenia.Sukces("Strona odpowiada (nie podano tekstu ani pola JSON do sprawdzenia)");
            }
            return WynikSprawdzenia.Sukces("Jest oczekiwany tekst \"" + Usluga.OczekiwanyTekst + "\"");
        }

        return OcenPoleJson(tresc);
    }

    private WynikSprawdzenia OcenPoleJson(string tresc)
    {
        JsonDocument dokument;
        try
        {
            dokument = JsonDocument.Parse(tresc);
        }
        catch (JsonException)
        {
            return WynikSprawdzenia.Blad("tresc-zly-json", "Odpowiedź nie jest poprawnym JSON-em");
        }

        using (dokument)
        {
            JsonElement glowny = dokument.RootElement;
            JsonElement pole;
            if (glowny.ValueKind != JsonValueKind.Object || !glowny.TryGetProperty(Usluga.PoleJson, out pole))
            {
                return WynikSprawdzenia.Blad("tresc-brak-pola", "W odpowiedzi brakuje pola \"" + Usluga.PoleJson + "\"");
            }

            // Tekst bez cudzysłowów, a liczby i true/false tak, jak są zapisane w JSON-ie.
            string wartosc = pole.ValueKind == JsonValueKind.String ? pole.GetString() ?? "" : pole.GetRawText();
            if (Usluga.OczekiwanaWartosc != "" && wartosc != Usluga.OczekiwanaWartosc)
            {
                return WynikSprawdzenia.Blad("tresc-zla-wartosc",
                    "Pole \"" + Usluga.PoleJson + "\" = " + wartosc + ", oczekiwano " + Usluga.OczekiwanaWartosc);
            }

            return WynikSprawdzenia.Sukces("Pole \"" + Usluga.PoleJson + "\" = " + wartosc);
        }
    }
}
