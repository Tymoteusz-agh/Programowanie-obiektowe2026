using MonitorUslug.Model;

namespace MonitorUslug.Sprawdzacze;

// Wspólny interfejs wszystkich sprawdzaczy (HTTP, treść, ochrona, certyfikat, ping, port, Minecraft).
public interface ISprawdzacz
{
    Task<WynikSprawdzenia> SprawdzAsync();
}
