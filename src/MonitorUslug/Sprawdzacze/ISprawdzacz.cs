using MonitorUslug.Model;

namespace MonitorUslug.Sprawdzacze;

// Wspólny interfejs wszystkich sprawdzaczy (HTTP, ping, port).
public interface ISprawdzacz
{
    Task<WynikSprawdzenia> SprawdzAsync();
}
