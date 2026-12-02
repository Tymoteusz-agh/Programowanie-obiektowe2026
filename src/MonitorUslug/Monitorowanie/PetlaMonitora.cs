using MonitorUslug.Model;
using MonitorUslug.Repozytoria;

namespace MonitorUslug.Monitorowanie;

// Działa w tle przez cały czas pracy programu.
// Co sekundę przegląda usługi i sprawdza te, którym minął ich odstęp (CoIleSekund).
public class PetlaMonitora : BackgroundService
{
    private readonly IRepozytoriumUslug _uslugi;
    private readonly NadzorcaUslug _nadzorca;

    public PetlaMonitora(IRepozytoriumUslug uslugi, NadzorcaUslug nadzorca)
    {
        _uslugi = uslugi;
        _nadzorca = nadzorca;
    }

    protected override async Task ExecuteAsync(CancellationToken zatrzymanie)
    {
        Console.WriteLine("Start monitora, liczba usług: " + _uslugi.PobierzWszystkie().Count);

        while (!zatrzymanie.IsCancellationRequested)
        {
            foreach (Usluga usluga in _uslugi.PobierzWszystkie())
            {
                if (CzyPoraSprawdzic(usluga, DateTime.UtcNow))
                {
                    await SprawdzBezpiecznieAsync(usluga);
                }
            }

            await Task.Delay(1000, zatrzymanie);
        }
    }

    // Odstępy liczymy w czasie UTC, bo przy zmianie czasu letni/zimowy czas polski cofa się o godzinę.
    public static bool CzyPoraSprawdzic(Usluga usluga, DateTime terazUtc)
    {
        DateTime nastepneSprawdzenie = usluga.OstatnieSprawdzenie.AddSeconds(usluga.CoIleSekund);
        return terazUtc >= nastepneSprawdzenie;
    }

    // Błąd przy jednej usłudze nie może zatrzymać całej pętli.
    private async Task SprawdzBezpiecznieAsync(Usluga usluga)
    {
        try
        {
            await _nadzorca.SprawdzAsync(usluga, DateTime.UtcNow);
        }
        catch (Exception ex)
        {
            usluga.OstatnieSprawdzenie = DateTime.UtcNow;
            usluga.Opis = "Błąd monitora: " + ex.Message;
            Console.WriteLine("Błąd przy sprawdzaniu usługi " + usluga.Id + ": " + ex.Message);
        }
    }
}
