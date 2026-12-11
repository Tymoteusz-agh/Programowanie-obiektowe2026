using System.Net.Sockets;
using System.Text.Json;
using MonitorUslug.Model;

namespace MonitorUslug.Sprawdzacze;

// Pyta serwer Minecraft o status, tak jak lista serwerów w grze: dostajemy wersję i liczbę graczy.
// To więcej niż samo otwarcie portu: odpowiada dopiero działający serwer (albo router przed nim).
public class SprawdzaczMinecraft : SprawdzaczBazowy
{
    public SprawdzaczMinecraft(Usluga usluga) : base(usluga)
    {
    }

    protected override async Task<WynikSprawdzenia> SprawdzUslugeAsync(CancellationToken limitCzasu)
    {
        int port = Usluga.Port;
        if (port == 0)
        {
            port = 25565;
        }

        using (TcpClient tcp = new TcpClient())
        {
            await tcp.ConnectAsync(Usluga.Adres, port, limitCzasu);
            NetworkStream strumien = tcp.GetStream();

            await strumien.WriteAsync(ProtokolMinecraft.PakietPowitania(Usluga.Adres, port), limitCzasu);
            await strumien.WriteAsync(ProtokolMinecraft.PakietZapytania(), limitCzasu);
            string json = await ProtokolMinecraft.CzytajOdpowiedzAsync(strumien, limitCzasu);

            return OpiszStatus(json);
        }
    }

    // Zamienia JSON z odpowiedzi na opis, np. "Wersja 1.21.11, gracze 2/20".
    public static WynikSprawdzenia OpiszStatus(string json)
    {
        try
        {
            using (JsonDocument dokument = JsonDocument.Parse(json))
            {
                JsonElement glowny = dokument.RootElement;
                JsonElement wersja;
                JsonElement gracze;
                if (!glowny.TryGetProperty("version", out wersja) || !glowny.TryGetProperty("players", out gracze))
                {
                    return WynikSprawdzenia.Blad("minecraft-zla-odpowiedz", "Odpowiedź serwera bez wersji albo graczy");
                }

                string nazwaWersji = wersja.GetProperty("name").GetString() ?? "?";
                int online = gracze.GetProperty("online").GetInt32();
                int maks = gracze.GetProperty("max").GetInt32();

                string opis = "Wersja " + nazwaWersji + ", gracze " + online + "/" + maks;
                string motd = OpisSerwera(glowny);
                if (motd != "")
                {
                    opis = opis + " – " + motd;
                }

                return WynikSprawdzenia.Sukces(opis);
            }
        }
        catch (Exception ex) when (ex is JsonException || ex is KeyNotFoundException || ex is InvalidOperationException || ex is FormatException)
        {
            // Zły JSON, brak pola albo pole innego typu niż oczekiwany
            return WynikSprawdzenia.Blad("minecraft-zla-odpowiedz", "Niepoprawna odpowiedź serwera: " + ex.Message);
        }
    }

    // Opis serwera (MOTD) bywa zwykłym tekstem albo obiektem z polem "text" i listą "extra" z dalszymi kawałkami.
    // Opis to tylko ozdoba, więc nietypowy format daje pusty opis, a nie awarię.
    private static string OpisSerwera(JsonElement glowny)
    {
        JsonElement opis;
        if (!glowny.TryGetProperty("description", out opis))
        {
            return "";
        }

        string tekst = TekstFragmentu(opis);
        if (opis.ValueKind == JsonValueKind.Object
            && opis.TryGetProperty("extra", out JsonElement dalej)
            && dalej.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement fragment in dalej.EnumerateArray())
            {
                tekst += TekstFragmentu(fragment);
            }
        }

        return BezKolorow(tekst).Trim();
    }

    private static string TekstFragmentu(JsonElement fragment)
    {
        if (fragment.ValueKind == JsonValueKind.String)
        {
            return fragment.GetString() ?? "";
        }
        if (fragment.ValueKind == JsonValueKind.Object
            && fragment.TryGetProperty("text", out JsonElement pole)
            && pole.ValueKind == JsonValueKind.String)
        {
            return pole.GetString() ?? "";
        }
        return "";
    }

    // Usuwa kody kolorów Minecrafta: znak § i jeden znak po nim (np. "§a").
    private static string BezKolorow(string tekst)
    {
        string wynik = "";
        for (int i = 0; i < tekst.Length; i++)
        {
            if (tekst[i] == '§')
            {
                i++;
                continue;
            }

            wynik = wynik + tekst[i];
        }

        return wynik;
    }
}
