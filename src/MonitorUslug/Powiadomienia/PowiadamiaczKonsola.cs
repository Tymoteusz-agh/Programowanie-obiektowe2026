namespace MonitorUslug.Powiadomienia;

// Powiadomienia wypisywane tylko w konsoli. Używane, gdy nie podano tematu ntfy
// (np. przy uruchomieniu na własnym komputerze), żeby nic nie szło na telefon.
public class PowiadamiaczKonsola : IPowiadamiacz
{
    public Task<bool> WyslijAsync(string tytul, string tresc)
    {
        Console.WriteLine("[POWIADOMIENIE] " + tytul + " - " + tresc);
        return Task.FromResult(true);
    }
}
