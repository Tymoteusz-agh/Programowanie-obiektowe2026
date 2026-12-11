using System.Text;

namespace MonitorUslug.Sprawdzacze;

// Pakiety protokołu statusu Minecrafta (Server List Ping), tego samego, którego używa lista serwerów w grze.
// Pakiet = długość + numer pakietu + dane. Liczby są zapisane jako VarInt: 7 bitów liczby w bajcie,
// najstarszy bit mówi "jest jeszcze kolejny bajt".
// Opis protokołu: https://minecraft.wiki/w/Java_Edition_protocol/Server_List_Ping
public static class ProtokolMinecraft
{
    // Największa długość pakietu dozwolona w protokole
    private const int MaksDlugoscPakietu = 2097151;

    public static byte[] ZakodujVarInt(int liczba)
    {
        List<byte> bajty = new List<byte>();
        uint reszta = (uint)liczba;   // liczby ujemne zapisuje się jako 32 bity bez znaku

        do
        {
            byte bajt = (byte)(reszta & 0x7F);
            reszta = reszta >> 7;
            if (reszta != 0)
            {
                bajt = (byte)(bajt | 0x80);
            }

            bajty.Add(bajt);
        }
        while (reszta != 0);

        return bajty.ToArray();
    }

    public static async Task<int> CzytajVarIntAsync(Stream strumien, CancellationToken limitCzasu)
    {
        byte[] bufor = new byte[1];
        int wynik = 0;

        // VarInt ma najwyżej 5 bajtów
        for (int i = 0; i < 5; i++)
        {
            await strumien.ReadExactlyAsync(bufor, limitCzasu);
            wynik = wynik | ((bufor[0] & 0x7F) << (7 * i));
            if ((bufor[0] & 0x80) == 0)
            {
                return wynik;
            }
        }

        throw new InvalidDataException("Za długa liczba VarInt w odpowiedzi serwera");
    }

    // Pakiet powitania (handshake): wersja protokołu, adres, port i prośba o status.
    public static byte[] PakietPowitania(string adres, int port)
    {
        using (MemoryStream dane = new MemoryStream())
        {
            dane.Write(ZakodujVarInt(0x00));   // numer pakietu
            dane.Write(ZakodujVarInt(-1));     // wersja protokołu: -1 = "dowolna", wystarcza do statusu

            byte[] tekst = Encoding.UTF8.GetBytes(adres);
            dane.Write(ZakodujVarInt(tekst.Length));
            dane.Write(tekst);

            dane.WriteByte((byte)(port >> 8));   // port: 2 bajty, starszy pierwszy
            dane.WriteByte((byte)(port & 0xFF));
            dane.Write(ZakodujVarInt(1));        // następny stan: 1 = status

            return ZDlugoscia(dane.ToArray());
        }
    }

    // Prośba o status: pusty pakiet numer 0.
    public static byte[] PakietZapytania()
    {
        return ZDlugoscia(ZakodujVarInt(0x00));
    }

    // Czyta odpowiedź serwera i zwraca zawarty w niej tekst JSON.
    public static async Task<string> CzytajOdpowiedzAsync(Stream strumien, CancellationToken limitCzasu)
    {
        int dlugosc = await CzytajVarIntAsync(strumien, limitCzasu);
        if (dlugosc <= 0 || dlugosc > MaksDlugoscPakietu)
        {
            throw new InvalidDataException("Niepoprawna długość pakietu: " + dlugosc);
        }

        byte[] pakiet = new byte[dlugosc];
        await strumien.ReadExactlyAsync(pakiet, limitCzasu);

        using (MemoryStream tresc = new MemoryStream(pakiet))
        {
            int numerPakietu = await CzytajVarIntAsync(tresc, limitCzasu);
            if (numerPakietu != 0x00)
            {
                throw new InvalidDataException("Oczekiwano pakietu statusu, przyszedł pakiet " + numerPakietu);
            }

            int dlugoscTekstu = await CzytajVarIntAsync(tresc, limitCzasu);
            if (dlugoscTekstu < 0 || dlugoscTekstu > pakiet.Length - tresc.Position)
            {
                throw new InvalidDataException("Długość tekstu wychodzi poza pakiet");
            }

            return Encoding.UTF8.GetString(pakiet, (int)tresc.Position, dlugoscTekstu);
        }
    }

    // Dokleja na początku długość pakietu.
    private static byte[] ZDlugoscia(byte[] dane)
    {
        List<byte> pakiet = new List<byte>();
        pakiet.AddRange(ZakodujVarInt(dane.Length));
        pakiet.AddRange(dane);
        return pakiet.ToArray();
    }
}
