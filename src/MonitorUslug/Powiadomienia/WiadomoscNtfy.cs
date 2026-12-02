namespace MonitorUslug.Powiadomienia;

// Wiadomość w formacie, którego oczekuje ntfy (pola zamieniane na małe litery: topic, title...).
public class WiadomoscNtfy
{
    public string Topic { get; set; } = "";
    public string Title { get; set; } = "";
    public string Message { get; set; } = "";
    public int Priority { get; set; }
}
