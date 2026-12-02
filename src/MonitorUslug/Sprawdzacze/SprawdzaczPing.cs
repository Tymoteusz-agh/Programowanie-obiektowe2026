using System.Net.NetworkInformation;
using MonitorUslug.Model;

namespace MonitorUslug.Sprawdzacze;

// Sprawdza, czy komputer odpowiada na ping.
public class SprawdzaczPing : SprawdzaczBazowy
{
    public SprawdzaczPing(Usluga usluga) : base(usluga)
    {
    }

    protected override async Task<WynikSprawdzenia> SprawdzUslugeAsync(CancellationToken limitCzasu)
    {
        using (Ping ping = new Ping())
        {
            PingReply odpowiedz = await ping.SendPingAsync(Usluga.Adres, Usluga.LimitCzasuMs);

            if (odpowiedz.Status == IPStatus.Success)
            {
                return WynikSprawdzenia.Sukces("Ping " + odpowiedz.RoundtripTime + " ms");
            }

            return WynikSprawdzenia.Blad("ping-" + odpowiedz.Status, "Ping nieudany: " + odpowiedz.Status);
        }
    }
}
