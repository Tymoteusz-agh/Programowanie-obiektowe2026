namespace MonitorUslug.Model;

// Jedna wiadomość odebrana z serwera MQTT.
public class WiadomoscMqtt
{
    public string Temat { get; set; } = "";
    public string Tresc { get; set; } = "";

    // true = wiadomość zapamiętana na serwerze (dostajemy ją od razu po zapisaniu się na temat, może być stara).
    // false = wiadomość nadana teraz, w trakcie naszego nasłuchu.
    public bool Zapamietana { get; set; }

    public WiadomoscMqtt()
    {
    }

    public WiadomoscMqtt(string temat, string tresc, bool zapamietana)
    {
        Temat = temat;
        Tresc = tresc;
        Zapamietana = zapamietana;
    }
}
