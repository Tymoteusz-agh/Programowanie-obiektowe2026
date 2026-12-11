using System.Globalization;
using MonitorUslug.Model;

namespace MonitorUslug.Sprawdzacze;

// Brama: czy radio domowe ma łączność z radiem przy bramie.
// Radio domowe co 5 sekund pyta radio przy bramie o diagnostykę i po każdej odpowiedzi nadaje ją w temacie
// brama/diag. Świeża diagnostyka w czasie nasłuchu = radio przy bramie właśnie odpowiedziało.
// Zapamiętana na serwerze diagnostyka niczego nie dowodzi, bo może być stara.
public class SprawdzaczLacznosciBramy : SprawdzaczBramyBazowy
{
    // Poniżej tego poziomu sygnał jest słaby (próg z instrukcji projektu Brama).
    private const int ProgSlabegoSygnaluDbm = -110;

    public SprawdzaczLacznosciBramy(Usluga usluga, IOdczytMqtt odczyt) : base(usluga, odczyt)
    {
    }

    // W 11 sekund radio domowe zdąży dwa razy zapytać bramę (co 5 s). Dłużej nie czekamy,
    // bo usługi są sprawdzane po kolei i długi nasłuch opóźniałby pozostałe.
    protected override int CzasNasluchuMs => 11000;

    public override WynikSprawdzenia Ocen(List<WiadomoscMqtt> wiadomosci)
    {
        string? stan = StanOnline(wiadomosci);
        if (stan == "offline")
        {
            return WynikSprawdzenia.Blad("brama-radio-domowe-offline",
                "Radio domowe jest rozłączone z serwerem MQTT, więc nie da się sprawdzić łączności z bramą");
        }

        if (stan == "brama-niedostepna")
        {
            return WynikSprawdzenia.Blad("brama-niedostepna",
                "Radio domowe zgłasza, że radio przy bramie nie odpowiada");
        }

        string? swieza = OstatniaTresc(wiadomosci, TematDiagnostyki, false);
        if (swieza == null)
        {
            return WynikSprawdzenia.Blad("brama-brak-diagnostyki",
                "Przez " + CzasNasluchuMs / 1000 + " s radio domowe nie przekazało żadnej odpowiedzi od radia przy bramie");
        }

        // Licznik seq rośnie przy każdej odpowiedzi bramy. Ten sam licznik co w starej wiadomości = pętla stoi.
        string? stara = OstatniaTresc(wiadomosci, TematDiagnostyki, true);
        string seq = TelemetriaBramy.Pole(swieza, "seq");
        if (stara != null && seq != "" && seq == TelemetriaBramy.Pole(stara, "seq"))
        {
            return WynikSprawdzenia.Blad("brama-petla-stoi",
                "Radio domowe powtarza starą diagnostykę (licznik " + seq + " stoi), brama nie jest odpytywana");
        }

        string rssi = TelemetriaBramy.Pole(swieza, "rssi");
        string snr = TelemetriaBramy.Pole(swieza, "snr");

        // Znak zapytania (albo brak pola) to nieudany odczyt z modułu radiowego, a nie słaby zasięg.
        if (rssi == "?" || snr == "?" || rssi == "" || snr == "")
        {
            return WynikSprawdzenia.Ostrzezenie("brama-pomiar-radia",
                "Radio przy bramie odpowiada, ale nie udał się pomiar siły sygnału (awaria modułu radiowego?)");
        }

        string opis = "Radio przy bramie odpowiada: sygnał " + rssi + " dBm, SNR " + snr + " dB";

        int poziom;
        if (int.TryParse(rssi, NumberStyles.Integer, CultureInfo.InvariantCulture, out poziom)
            && poziom < ProgSlabegoSygnaluDbm)
        {
            return WynikSprawdzenia.Ostrzezenie("brama-slaby-sygnal", opis + " – słaby sygnał");
        }

        return WynikSprawdzenia.Sukces(opis);
    }
}
