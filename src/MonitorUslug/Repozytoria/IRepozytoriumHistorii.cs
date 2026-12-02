using MonitorUslug.Model;

namespace MonitorUslug.Repozytoria;

// Historia sprawdzeń.
public interface IRepozytoriumHistorii
{
    void Dodaj(WpisHistorii wpis);

    // Wpisy z jednego dnia, od najstarszego do najnowszego.
    List<WpisHistorii> PobierzZDnia(DateTime dzien);
}
