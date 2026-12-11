using MonitorUslug.Model;
using MonitorUslug.Sprawdzacze;

namespace MonitorUslug.Testy;

public class MinecraftTesty
{
    [Fact]
    public void VarInt_PrzykladyZDokumentacjiProtokolu()
    {
        Assert.Equal(new byte[] { 0x00 }, ProtokolMinecraft.ZakodujVarInt(0));
        Assert.Equal(new byte[] { 0xAC, 0x02 }, ProtokolMinecraft.ZakodujVarInt(300));
        Assert.Equal(new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0x0F }, ProtokolMinecraft.ZakodujVarInt(-1));
    }

    [Fact]
    public async Task VarInt_ZapisanaLiczbaDaSieOdczytac()
    {
        MemoryStream strumien = new MemoryStream(ProtokolMinecraft.ZakodujVarInt(25565));

        Assert.Equal(25565, await ProtokolMinecraft.CzytajVarIntAsync(strumien, CancellationToken.None));
    }

    [Fact]
    public void PakietPowitania_MaDlugoscNumerIProsbeOStatus()
    {
        byte[] pakiet = ProtokolMinecraft.PakietPowitania("mc", 25565);

        // długość, numer 0, wersja -1 (5 bajtów), "mc" (długość + 2 litery), port (2 bajty), stan 1
        Assert.Equal(pakiet.Length - 1, pakiet[0]);
        Assert.Equal(0x00, pakiet[1]);
        Assert.Equal(0x63, pakiet[pakiet.Length - 3]);   // 25565 = 0x63DD
        Assert.Equal(0xDD, pakiet[pakiet.Length - 2]);
        Assert.Equal(0x01, pakiet[pakiet.Length - 1]);
    }

    [Fact]
    public async Task OdpowiedzSerwera_OdczytanyJson()
    {
        // Odpowiedź: długość, numer pakietu 0, długość tekstu, tekst JSON
        string json = "{\"a\":1}";
        List<byte> pakiet = new List<byte>();
        pakiet.Add(0x00);
        pakiet.Add((byte)json.Length);
        pakiet.AddRange(System.Text.Encoding.UTF8.GetBytes(json));
        pakiet.Insert(0, (byte)pakiet.Count);

        string odczytany = await ProtokolMinecraft.CzytajOdpowiedzAsync(new MemoryStream(pakiet.ToArray()),
            CancellationToken.None);

        Assert.Equal(json, odczytany);
    }

    [Fact]
    public void Status_OpisZWersjaIGraczami()
    {
        string json = "{\"version\":{\"name\":\"1.21.11\",\"protocol\":774},"
                      + "\"players\":{\"max\":20,\"online\":2},\"description\":{\"text\":\"§aParkour\"}}";

        WynikSprawdzenia wynik = SprawdzaczMinecraft.OpiszStatus(json);

        Assert.True(wynik.Udane);
        Assert.Contains("1.21.11", wynik.Opis);
        Assert.Contains("2/20", wynik.Opis);
        Assert.Contains("Parkour", wynik.Opis);
        Assert.DoesNotContain("§", wynik.Opis);
    }

    [Fact]
    public void Status_OpisZKawalkowExtra_SklejaTekst()
    {
        string json = "{\"version\":{\"name\":\"1.21\",\"protocol\":767},"
                      + "\"players\":{\"max\":10,\"online\":0},"
                      + "\"description\":{\"text\":\"\",\"extra\":[{\"text\":\"Witaj \"},\"na serwerze\",{\"text\":5}]}}";

        WynikSprawdzenia wynik = SprawdzaczMinecraft.OpiszStatus(json);

        Assert.True(wynik.Udane);
        Assert.Contains("Witaj na serwerze", wynik.Opis);
    }

    [Fact]
    public void Status_BezWersji_Awaria()
    {
        WynikSprawdzenia wynik = SprawdzaczMinecraft.OpiszStatus("{\"players\":{\"max\":20,\"online\":0}}");

        Assert.False(wynik.Udane);
        Assert.Equal("minecraft-zla-odpowiedz", wynik.KodBledu);
    }
}
