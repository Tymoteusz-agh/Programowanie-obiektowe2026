using MonitorUslug.Model;

namespace MonitorUslug.Sprawdzacze;

// Odczyt wiadomości z serwera MQTT. Tylko słuchamy: nic nie wysyłamy.
// Interfejs pozwala w testach podstawić atrapę zamiast prawdziwego serwera.
public interface IOdczytMqtt
{
    // Zapisuje się na tematy, zbiera wiadomości przez podany czas i zwraca wszystkie odebrane.
    Task<List<WiadomoscMqtt>> OdczytajAsync(string serwer, int port, List<string> tematy, int czasNasluchuMs,
        CancellationToken limitCzasu);
}
