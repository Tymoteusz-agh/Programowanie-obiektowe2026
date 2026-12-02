using System.Net.Sockets;
using MonitorUslug.Model;

namespace MonitorUslug.Sprawdzacze;

// Sprawdza, czy port TCP przyjmuje połączenia (tak sprawdzamy też serwery Minecraft).
public class SprawdzaczPortu : SprawdzaczBazowy
{
    public SprawdzaczPortu(Usluga usluga) : base(usluga)
    {
    }

    protected override async Task<WynikSprawdzenia> SprawdzUslugeAsync(CancellationToken limitCzasu)
    {
        using (TcpClient klient = new TcpClient())
        {
            await klient.ConnectAsync(Usluga.Adres, Usluga.Port, limitCzasu);
            return WynikSprawdzenia.Sukces("Port " + Usluga.Port + " przyjmuje połączenia");
        }
    }
}
