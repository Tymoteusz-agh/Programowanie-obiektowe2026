using System.Diagnostics;
using MonitorUslug.Model;

namespace MonitorUslug.Sprawdzacze;

// Klasa bazowa sprawdzaczy (wzorzec metoda szablonowa).
// Tutaj jest to, co wspólne: ponowienia, pomiar czasu, limit czasu i łapanie wyjątków.
// Klasa pochodna pisze tylko metodę SprawdzUslugeAsync, czyli "jak zapytać usługę".
public abstract class SprawdzaczBazowy : ISprawdzacz
{
    protected Usluga Usluga { get; }

    protected SprawdzaczBazowy(Usluga usluga)
    {
        Usluga = usluga;
    }

    public async Task<WynikSprawdzenia> SprawdzAsync()
    {
        WynikSprawdzenia wynik = await JednaProbaAsync();

        // Nieudane sprawdzenie powtarzamy, żeby jedna zgubiona odpowiedź nie dawała alarmu.
        for (int i = 0; i < Usluga.Ponowienia; i++)
        {
            if (wynik.Udane)
            {
                break;
            }

            await Task.Delay(1000);
            wynik = await JednaProbaAsync();
        }

        return wynik;
    }

    private async Task<WynikSprawdzenia> JednaProbaAsync()
    {
        Stopwatch stoper = Stopwatch.StartNew();
        WynikSprawdzenia wynik;

        // Po upływie limitu czasu token zostaje anulowany i zapytanie się przerywa.
        using (CancellationTokenSource limitCzasu = new CancellationTokenSource(Usluga.LimitCzasuMs))
        {
            try
            {
                wynik = await SprawdzUslugeAsync(limitCzasu.Token);
            }
            catch (OperationCanceledException)
            {
                wynik = WynikSprawdzenia.Blad("limit-czasu", "Brak odpowiedzi w ciągu " + Usluga.LimitCzasuMs + " ms");
            }
            catch (Exception ex)
            {
                wynik = WynikSprawdzenia.Blad(ex.GetType().Name, ex.Message);
            }
        }

        stoper.Stop();
        wynik.CzasMs = stoper.ElapsedMilliseconds;
        return wynik;
    }

    // Właściwe sprawdzenie danym protokołem. Implementuje je klasa pochodna.
    protected abstract Task<WynikSprawdzenia> SprawdzUslugeAsync(CancellationToken limitCzasu);
}
