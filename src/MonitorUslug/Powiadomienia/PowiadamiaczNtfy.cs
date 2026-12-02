using System.Net.Http.Json;
using MonitorUslug.Model;

namespace MonitorUslug.Powiadomienia;

// Adapter: tłumaczy nasze powiadomienie na format usługi ntfy (wiadomość na telefon).
// Dokumentacja ntfy: https://docs.ntfy.sh/publish/
public class PowiadamiaczNtfy : IPowiadamiacz
{
    private readonly HttpClient _klient = new HttpClient();
    private readonly Ustawienia _ustawienia;

    public PowiadamiaczNtfy(Ustawienia ustawienia)
    {
        _ustawienia = ustawienia;
        _klient.Timeout = TimeSpan.FromSeconds(10);
    }

    public async Task<bool> WyslijAsync(string tytul, string tresc)
    {
        WiadomoscNtfy wiadomosc = new WiadomoscNtfy();
        wiadomosc.Topic = _ustawienia.NtfyTemat;
        wiadomosc.Title = tytul;
        wiadomosc.Message = tresc;
        wiadomosc.Priority = 4;   // wysoki priorytet

        try
        {
            using (HttpResponseMessage odpowiedz = await _klient.PostAsJsonAsync(_ustawienia.NtfySerwer, wiadomosc))
            {
                return odpowiedz.IsSuccessStatusCode;
            }
        }
        catch (Exception ex)
        {
            // Nie udało się: powiadomienie nie zostanie zapamiętane, więc następne sprawdzenie spróbuje znowu.
            Console.WriteLine("Nie udało się wysłać powiadomienia ntfy: " + ex.Message);
            return false;
        }
    }
}
