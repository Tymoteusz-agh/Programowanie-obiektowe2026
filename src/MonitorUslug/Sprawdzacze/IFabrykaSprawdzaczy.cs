using MonitorUslug.Model;

namespace MonitorUslug.Sprawdzacze;

// Tworzy sprawdzacz pasujący do typu usługi.
public interface IFabrykaSprawdzaczy
{
    ISprawdzacz Utworz(Usluga usluga);
}
