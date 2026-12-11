using MonitorUslug.Model;

namespace MonitorUslug.Sprawdzacze;

// Sprawdza, czy prywatna strona jest schowana za logowaniem (u nas Authentik).
// Wchodzimy bez ciasteczek i bez przechodzenia przekierowań: dobra odpowiedź to przekierowanie
// na stronę logowania, a alarm to treść strony pokazana komuś niezalogowanemu.
public class SprawdzaczOchrony : SprawdzaczBazowy
{
    private readonly HttpClient _klientBezPrzekierowan;

    public SprawdzaczOchrony(Usluga usluga, HttpClient klientBezPrzekierowan) : base(usluga)
    {
        _klientBezPrzekierowan = klientBezPrzekierowan;
    }

    protected override async Task<WynikSprawdzenia> SprawdzUslugeAsync(CancellationToken limitCzasu)
    {
        using (HttpResponseMessage odpowiedz = await _klientBezPrzekierowan.GetAsync(Usluga.Adres, limitCzasu))
        {
            string lokalizacja = "";
            if (odpowiedz.Headers.Location != null)
            {
                lokalizacja = odpowiedz.Headers.Location.ToString();
            }

            return OcenOdpowiedz((int)odpowiedz.StatusCode, lokalizacja, Usluga.AdresLogowania);
        }
    }

    // Sama ocena, bez sieci, żeby dało się ją przetestować.
    public static WynikSprawdzenia OcenOdpowiedz(int kod, string lokalizacja, string adresLogowania)
    {
        if (kod >= 200 && kod < 300)
        {
            return WynikSprawdzenia.Blad("ochrona-brak", "Strona pokazuje treść bez logowania (kod " + kod + ")!");
        }

        if (kod >= 300 && kod < 400)
        {
            bool doLogowania = adresLogowania != ""
                               && lokalizacja.StartsWith(adresLogowania, StringComparison.OrdinalIgnoreCase);
            if (doLogowania)
            {
                return WynikSprawdzenia.Sukces("Bez logowania przekierowuje do strony logowania (kod " + kod + ")");
            }

            return WynikSprawdzenia.Blad("ochrona-przekierowanie", "Przekierowanie w inne miejsce: " + lokalizacja);
        }

        return WynikSprawdzenia.Blad("http-" + kod, "Strona odpowiedziała kodem HTTP " + kod);
    }
}
