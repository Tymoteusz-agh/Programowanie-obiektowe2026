// Okno ze szczegółami usługi (natywny <dialog>).
// Korzysta z funkcji z app.js: pobierz, dodaj, pokazTabele, odswiez.

var okno = document.getElementById("okno");
var otwarteId = null; // id usługi pokazywanej w oknie, null gdy okno zamknięte

function ustawTekst(id, tekst) {
  document.getElementById(id).textContent = tekst;
}

// Komunikat o błędzie w oknie; pusty tekst go ukrywa
function pokazBladOkna(tekst) {
  var blad = document.getElementById("s-blad");
  blad.textContent = tekst;
  blad.hidden = (tekst == "");
}

function pokazSzczegoly(d) {
  ustawTekst("s-nazwa", d.nazwa);
  var stan = document.getElementById("s-stan");
  stan.textContent = d.nazwaStanu;
  stan.className = "stan " + d.stan;
  ustawTekst("s-opis", d.opis);
  ustawTekst("s-adres", d.adres || "-");
  ustawTekst("s-grupa", d.grupa);
  ustawTekst("s-typ", d.typ);
  ustawTekst("s-interwal", d.coIleSekund + " s");
  ustawTekst("s-ostatnie", d.ostatnieSprawdzenie);
  ustawTekst("s-czas", d.czasOdpowiedzi);
  ustawTekst("s-dzis", d.dostepnoscDzis);
  ustawTekst("s-7dni", d.dostepnosc7Dni);

  rysujWykres(document.getElementById("s-wykres"), d.wykres);
  pokazTabele("s-historia", d.historia, ["czas", "stan", "czasOdpowiedzi", "opis"]);
  pokazTabele("s-bledy", d.bledy, ["czas", "stan", "opis"]);
  document.getElementById("s-zawartosc").hidden = false;
}

// Pobiera szczegóły otwartej usługi i uzupełnia okno (bez zamykania i przewijania)
async function odswiezSzczegoly() {
  var id = otwarteId;
  try {
    var dane = await pobierz("/api/uslugi/" + encodeURIComponent(id));
    if (id === otwarteId) { // w międzyczasie okno mogło się zamknąć albo zmienić usługę
      pokazSzczegoly(dane);
      pokazBladOkna("");
    }
  } catch (e) {
    if (id === otwarteId) {
      pokazBladOkna("Nie udało się pobrać szczegółów usługi");
    }
  }
}

function otworzSzczegoly(id) {
  otwarteId = id;
  ustawTekst("s-nazwa", "Wczytywanie…");
  document.getElementById("s-zawartosc").hidden = true;
  // przycisk mógł zostać w stanie "Sprawdzam…" po poprzedniej usłudze
  var przycisk = document.getElementById("s-sprawdz");
  przycisk.disabled = false;
  przycisk.textContent = "Sprawdź teraz";
  pokazBladOkna("");
  if (!okno.open) {
    okno.showModal();
  }
  odswiezSzczegoly();
}

// Wysyła sprawdzenie usługi od razu i pokazuje wynik w oknie
async function sprawdzTeraz() {
  var id = otwarteId;
  var przycisk = document.getElementById("s-sprawdz");
  przycisk.disabled = true;
  przycisk.textContent = "Sprawdzam…";
  pokazBladOkna("");
  try {
    var odpowiedz = await fetch("/api/uslugi/" + encodeURIComponent(id) + "/sprawdz", { method: "POST" });
    if (!odpowiedz.ok) {
      throw new Error("Błąd serwera: " + odpowiedz.status);
    }
    var dane = await odpowiedz.json();
    if (id === otwarteId) {
      pokazSzczegoly(dane);
    }
    odswiez();
  } catch (e) {
    if (id === otwarteId) {
      pokazBladOkna("Sprawdzenie nie powiodło się, spróbuj ponownie");
    }
  } finally {
    if (id === otwarteId) { // inna usługa w oknie ma już swój stan przycisku
      przycisk.disabled = false;
      przycisk.textContent = "Sprawdź teraz";
    }
  }
}

document.getElementById("s-zamknij").onclick = function () {
  okno.close();
};

// Kliknięcie w tło (czyli w samo okno poza jego zawartością) zamyka okno
okno.onclick = function (zdarzenie) {
  if (zdarzenie.target === okno) {
    okno.close();
  }
};

// Zamknięcie (przyciskiem, Esc albo tłem) zeruje wybraną usługę
okno.onclose = function () {
  otwarteId = null;
};

document.getElementById("s-sprawdz").onclick = sprawdzTeraz;
