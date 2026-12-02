namespace MonitorUslug.Repozytoria;

// Pamięta, które powiadomienia już wysłano i którego dnia.
public interface IRepozytoriumPowiadomien
{
    bool CzyWyslano(string klucz, DateTime dzien);

    void ZapiszWyslanie(string klucz, DateTime dzien);
}
