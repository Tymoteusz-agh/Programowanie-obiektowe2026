using MonitorUslug.Model;

namespace MonitorUslug.Sprawdzacze;

// Brama: czy radio domowe odpowiada, czyli czy jest połączone z serwerem MQTT.
// Radio domowe pisze swój stan w temacie brama/online. Gdy zniknie z sieci, serwer sam wpisuje tam "offline".
public class SprawdzaczRadiaDomowego : SprawdzaczBramyBazowy
{
    public SprawdzaczRadiaDomowego(Usluga usluga, IOdczytMqtt odczyt) : base(usluga, odczyt)
    {
    }

    // Stan z brama/online serwer oddaje od razu po zapisaniu się na temat, więc wystarczy krótki nasłuch.
    protected override int CzasNasluchuMs => 3000;

    public override WynikSprawdzenia Ocen(List<WiadomoscMqtt> wiadomosci)
    {
        string? stan = StanOnline(wiadomosci);
        if (stan == null)
        {
            return WynikSprawdzenia.Blad("brama-brak-stanu",
                "Serwer MQTT nie ma żadnej informacji od radia domowego (pusty temat brama/online)");
        }

        if (stan == "offline")
        {
            return WynikSprawdzenia.Blad("brama-radio-domowe-offline",
                "Radio domowe nie jest połączone z serwerem MQTT (serwer zgłosił jego rozłączenie)");
        }

        if (stan != "online" && stan != "brama-niedostepna")
        {
            return WynikSprawdzenia.Blad("brama-nieznany-stan", "Nieznany stan radia domowego: " + stan);
        }

        string opis = "Radio domowe jest połączone z serwerem MQTT";

        // Czas działania radia domowego bez restartu (pole domup z diagnostyki). Tylko przy stanie "online":
        // wtedy diagnostyka przychodzi co 5 s, więc zapamiętana jest świeża. Przy niedostępnej bramie może być stara.
        string? diagnostyka = OstatniaTresc(wiadomosci, TematDiagnostyki, false);
        if (diagnostyka == null)
        {
            diagnostyka = OstatniaTresc(wiadomosci, TematDiagnostyki, true);
        }

        if (stan == "online" && diagnostyka != null)
        {
            string czas = TelemetriaBramy.CzasDzialania(TelemetriaBramy.Pole(diagnostyka, "domup"));
            if (czas != "")
            {
                opis = opis + ", działa bez restartu od " + czas;
            }
        }

        return WynikSprawdzenia.Sukces(opis);
    }
}
