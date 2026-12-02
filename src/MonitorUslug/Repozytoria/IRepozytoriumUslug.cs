using MonitorUslug.Model;

namespace MonitorUslug.Repozytoria;

// Skąd biorą się pilnowane usługi (u nas: z pliku JSON).
public interface IRepozytoriumUslug
{
    List<Usluga> PobierzWszystkie();
}
