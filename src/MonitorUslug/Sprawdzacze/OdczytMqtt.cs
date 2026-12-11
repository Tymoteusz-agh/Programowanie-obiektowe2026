using MonitorUslug.Model;
using MQTTnet;

namespace MonitorUslug.Sprawdzacze;

// Adapter: prawdziwy odczyt z serwera MQTT przez bibliotekę MQTTnet.
// Tylko słuchamy. Klient nie wysyła żadnych wiadomości i nie ustawia "ostatniej woli",
// a jego identyfikator jest losowy, żeby nigdy nie wyrzucić z serwera urządzeń Bramy.
public class OdczytMqtt : IOdczytMqtt
{
    private readonly string _uzytkownik;
    private readonly string _haslo;

    public OdczytMqtt(string uzytkownik, string haslo)
    {
        _uzytkownik = uzytkownik;
        _haslo = haslo;
    }

    public async Task<List<WiadomoscMqtt>> OdczytajAsync(string serwer, int port, List<string> tematy,
        int czasNasluchuMs, CancellationToken limitCzasu)
    {
        if (_uzytkownik == "" || _haslo == "")
        {
            throw new InvalidOperationException(
                "Brak loginu lub hasła MQTT (ustaw Monitor__MqttUzytkownik i Monitor__MqttHaslo)");
        }

        List<WiadomoscMqtt> odebrane = new List<WiadomoscMqtt>();

        // Połączenie szyfrowane (TLS) ze zwykłym sprawdzeniem certyfikatu serwera,
        // żeby login i hasło nie trafiły do podstawionego serwera.
        MqttClientOptions opcje = new MqttClientOptionsBuilder()
            .WithTcpServer(serwer, port)
            .WithCredentials(_uzytkownik, _haslo)
            .WithClientId("monitor-po-" + Guid.NewGuid().ToString("N").Substring(0, 8))
            .WithCleanSession()
            .WithTlsOptions(tls => tls.UseTls())
            .Build();

        using (IMqttClient klient = new MqttClientFactory().CreateMqttClient())
        {
            klient.ApplicationMessageReceivedAsync += zdarzenie =>
            {
                MqttApplicationMessage wiadomosc = zdarzenie.ApplicationMessage;
                lock (odebrane)
                {
                    odebrane.Add(new WiadomoscMqtt(wiadomosc.Topic, wiadomosc.ConvertPayloadToString(),
                        wiadomosc.Retain));
                }

                return Task.CompletedTask;
            };

            await klient.ConnectAsync(opcje, limitCzasu);

            MqttClientSubscribeOptionsBuilder subskrypcja = new MqttClientSubscribeOptionsBuilder();
            foreach (string temat in tematy)
            {
                subskrypcja.WithTopicFilter(temat);
            }

            await klient.SubscribeAsync(subskrypcja.Build(), limitCzasu);
            await Task.Delay(czasNasluchuMs, limitCzasu);
            await klient.DisconnectAsync(new MqttClientDisconnectOptions(), CancellationToken.None);
        }

        lock (odebrane)
        {
            return new List<WiadomoscMqtt>(odebrane);
        }
    }
}
