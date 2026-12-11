using MonitorUslug.Model;

namespace MonitorUslug.Repozytoria;

// Skąd biorą się pilnowane usługi (u nas: z pliku JSON).
public interface IRepozytoriumUslug
{
    List<Usluga> PobierzWszystkie();

    // Usługa o podanym id albo null, gdy takiej nie ma.
    Usluga? Znajdz(string id);
}
