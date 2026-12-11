namespace MonitorUslug.Model;

// Możliwe stany usługi.
// Historia zapisuje stan jako liczbę, dlatego nowe stany dopisujemy tylko na końcu.
public enum StanUslugi
{
    Nieznany,
    Dziala,
    Wolna,
    Awaria,

    // Usługa działa, ale coś wymaga uwagi (np. certyfikat niedługo wygaśnie).
    Ostrzezenie
}
