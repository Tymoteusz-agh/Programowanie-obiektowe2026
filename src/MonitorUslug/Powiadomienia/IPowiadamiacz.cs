namespace MonitorUslug.Powiadomienia;

// Kanał powiadomień. Zwraca true, gdy wiadomość udało się wysłać.
public interface IPowiadamiacz
{
    Task<bool> WyslijAsync(string tytul, string tresc);
}
