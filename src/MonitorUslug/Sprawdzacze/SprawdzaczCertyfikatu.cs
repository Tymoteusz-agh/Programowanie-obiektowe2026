using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using MonitorUslug.Model;

namespace MonitorUslug.Sprawdzacze;

// Sprawdza certyfikat HTTPS serwera: czy pasuje do domeny i ile dni zostało do jego wygaśnięcia.
public class SprawdzaczCertyfikatu : SprawdzaczBazowy
{
    public const int DniOstrzezenia = 14;
    public const int DniAwarii = 3;

    public SprawdzaczCertyfikatu(Usluga usluga) : base(usluga)
    {
    }

    protected override async Task<WynikSprawdzenia> SprawdzUslugeAsync(CancellationToken limitCzasu)
    {
        int port = Usluga.Port;
        if (port == 0)
        {
            port = 443;
        }

        using (TcpClient tcp = new TcpClient())
        {
            await tcp.ConnectAsync(Usluga.Adres, port, limitCzasu);

            DateTime? waznyDoUtc = null;
            SslPolicyErrors bledy = SslPolicyErrors.None;

            SslClientAuthenticationOptions opcje = new SslClientAuthenticationOptions();
            opcje.TargetHost = Usluga.Adres;
            // Przyjmujemy każdy certyfikat, bo chcemy go tylko obejrzeć. Ocenę robimy sami w OcenCertyfikat.
            opcje.RemoteCertificateValidationCallback = (nadawca, certyfikat, lancuch, bledyPolityki) =>
            {
                X509Certificate2? x509 = certyfikat as X509Certificate2;
                if (x509 != null)
                {
                    waznyDoUtc = x509.NotAfter.ToUniversalTime();
                }

                bledy = bledyPolityki;
                return true;
            };

            using (SslStream ssl = new SslStream(tcp.GetStream()))
            {
                await ssl.AuthenticateAsClientAsync(opcje, limitCzasu);
            }

            if (waznyDoUtc == null)
            {
                return WynikSprawdzenia.Blad("certyfikat-brak", "Serwer nie przesłał certyfikatu");
            }

            return OcenCertyfikat(waznyDoUtc.Value, bledy, DateTime.UtcNow);
        }
    }

    // Sama ocena, bez sieci, żeby dało się ją przetestować.
    public static WynikSprawdzenia OcenCertyfikat(DateTime waznyDoUtc, SslPolicyErrors bledy, DateTime terazUtc)
    {
        double dni = (waznyDoUtc - terazUtc).TotalDays;
        int pelneDni = (int)Math.Floor(dni);
        string data = waznyDoUtc.ToString("dd.MM.yyyy");

        if ((bledy & SslPolicyErrors.RemoteCertificateNameMismatch) != 0)
        {
            return WynikSprawdzenia.Blad("certyfikat-domena", "Certyfikat nie pasuje do domeny");
        }

        // Wygasły certyfikat ma też błąd łańcucha, dlatego datę sprawdzamy wcześniej (czytelniejszy opis).
        if (dni < 0)
        {
            return WynikSprawdzenia.Blad("certyfikat-wygasl", "Certyfikat wygasł " + data);
        }

        if (bledy != SslPolicyErrors.None)
        {
            return WynikSprawdzenia.Blad("certyfikat-nieprawidlowy", "Certyfikat nieprawidłowy: " + bledy);
        }

        string opis = "Certyfikat ważny jeszcze " + pelneDni + " dni (do " + data + ")";

        if (dni < DniAwarii)
        {
            return WynikSprawdzenia.Blad("certyfikat-wygasa", opis);
        }

        if (dni < DniOstrzezenia)
        {
            return WynikSprawdzenia.Ostrzezenie("certyfikat-wygasa-wkrotce", opis);
        }

        return WynikSprawdzenia.Sukces(opis);
    }
}
