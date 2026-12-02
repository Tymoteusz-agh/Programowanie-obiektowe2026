using MonitorUslug.Model;
using MonitorUslug.Monitorowanie;
using MonitorUslug.Panel;
using MonitorUslug.Powiadomienia;
using MonitorUslug.Repozytoria;
using MonitorUslug.Sprawdzacze;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// 1. Ustawienia z pliku appsettings.json (sekcja "Monitor").
Ustawienia ustawienia = new Ustawienia();
builder.Configuration.GetSection("Monitor").Bind(ustawienia);

// 2. Rejestracja zależności. Klasy dostają je przez konstruktor (wstrzykiwanie zależności).
builder.Services.AddSingleton(ustawienia);
builder.Services.AddSingleton<IRepozytoriumUslug>(new RepozytoriumUslugJson(ustawienia.PlikUslug));
builder.Services.AddSingleton<IRepozytoriumHistorii>(new RepozytoriumHistoriiPlik(ustawienia.KatalogDanych));
builder.Services.AddSingleton<IRepozytoriumPowiadomien>(new RepozytoriumPowiadomienPlik(ustawienia.KatalogDanych));
builder.Services.AddSingleton<IFabrykaSprawdzaczy, FabrykaSprawdzaczy>();

// Bez tematu ntfy powiadomienia idą tylko do konsoli (nic nie trafia na telefon).
if (ustawienia.NtfyTemat == "")
{
    builder.Services.AddSingleton<IPowiadamiacz, PowiadamiaczKonsola>();
}
else
{
    builder.Services.AddSingleton<IPowiadamiacz, PowiadamiaczNtfy>();
}

builder.Services.AddSingleton<NadzorcaUslug>();
builder.Services.AddSingleton<DanePanelu>();
builder.Services.AddHostedService<PetlaMonitora>();

// 3. Aplikacja: strona panelu z folderu wwwroot i trzy adresy z danymi.
WebApplication app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/uslugi", (DanePanelu panel) => panel.PobierzUslugi());
app.MapGet("/api/historia", (DanePanelu panel) => panel.PobierzHistorie());
app.MapGet("/api/bledy", (DanePanelu panel) => panel.PobierzBledy());

app.Run();
