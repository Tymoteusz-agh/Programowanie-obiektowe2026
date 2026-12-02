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
                if (CzyPoraSprawdzic(usluga))
                {
                    await SprawdzBezpiecznieAsync(usluga);
                }
            }

            await Task.Delay(1000);
        }
    }

    private bool CzyPoraSprawdzic(Usluga usluga)
    {
        DateTime nastepneSprawdzenie = usluga.OstatnieSprawdzenie.AddSeconds(usluga.CoIleSekund);
        return CzasPolski.Teraz() >= nastepneSprawdzenie;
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
            usluga.OstatnieSprawdzenie = CzasPolski.Teraz();
            usluga.Opis = "Błąd monitora: " + ex.Message;
            Console.WriteLine("Błąd przy sprawdzaniu usługi " + usluga.Id + ": " + ex.Message);
        }
    }
}
