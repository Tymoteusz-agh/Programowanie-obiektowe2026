using MonitorUslug.Model;
using MonitorUslug.Monitorowanie;

namespace MonitorUslug.Testy;

public class PetlaMonitoraTesty
{
    [Fact]
    public void NowaUsluga_OdRazuDoSprawdzenia()
    {
        Usluga usluga = new Usluga();

        Assert.True(PetlaMonitora.CzyPoraSprawdzic(usluga, DateTime.UtcNow));
    }

    [Fact]
    public void ZmianaCzasuNaZimowy_OdstepDalejLiczonyNormalnie()
    {
        Usluga usluga = new Usluga();
        usluga.CoIleSekund = 15;

        // 25 października 2026 o 01:00 UTC zegar w Polsce cofa się z 03:00 na 02:00.
        usluga.OstatnieSprawdzenie = new DateTime(2026, 10, 25, 0, 59, 50, DateTimeKind.Utc);

        Assert.False(PetlaMonitora.CzyPoraSprawdzic(usluga, new DateTime(2026, 10, 25, 1, 0, 0, DateTimeKind.Utc)));
        Assert.True(PetlaMonitora.CzyPoraSprawdzic(usluga, new DateTime(2026, 10, 25, 1, 0, 10, DateTimeKind.Utc)));
    }
}
