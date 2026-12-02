// Panel "Monitor usług": pobiera dane z API i pokazuje je na stronie.

// Pobiera JSON spod podanego adresu
async function pobierz(adres) {
  var odpowiedz = await fetch(adres);
  if (!odpowiedz.ok) {
    throw new Error("Błąd serwera: " + odpowiedz.status);
  }
  return await odpowiedz.json();
}

// Tworzy element z tekstem (textContent, więc dane z serwera są bezpieczne)
function dodaj(rodzic, tag, tekst, klasa) {
  var element = document.createElement(tag);
  element.textContent = tekst;
  if (klasa) {
    element.className = klasa;
  }
  rodzic.appendChild(element);
  return element;
}

function pokazKafelki(uslugi) {
  var miejsce = document.getElementById("kafelki");
  miejsce.textContent = "";
  for (var i = 0; i < uslugi.length; i++) {
    var u = uslugi[i];
    var kafel = dodaj(miejsce, "div", "", "kafel");
    dodaj(kafel, "h3", u.nazwa);
    dodaj(kafel, "p", u.grupa + ", " + u.typ, "szare");
    dodaj(kafel, "span", u.nazwaStanu, "stan " + u.stan);
    dodaj(kafel, "p", u.opis);
    dodaj(kafel, "p", "Ostatnio: " + u.ostatnieSprawdzenie + ", " + u.czasOdpowiedzi);
    dodaj(kafel, "p", "Dostępność dzisiaj: " + u.dostepnosc);
  }
}

// Wypełnia tabelę; "pola" to nazwy pól z API, po jednym na kolumnę
function pokazTabele(idTabeli, wpisy, pola) {
  var tabela = document.getElementById(idTabeli);
  tabela.textContent = "";
  if (wpisy.length == 0) {
    var pustyWiersz = dodaj(tabela, "tr", "");
    var komorka = dodaj(pustyWiersz, "td", "Brak wpisów");
    komorka.colSpan = pola.length;
  }
  for (var i = 0; i < wpisy.length; i++) {
    var wiersz = dodaj(tabela, "tr", "");
    for (var j = 0; j < pola.length; j++) {
      if (pola[j] == "stan") {
        dodaj(wiersz, "td", wpisy[i].nazwaStanu, "stan " + wpisy[i].stan);
      } else {
        dodaj(wiersz, "td", wpisy[i][pola[j]]);
      }
    }
  }
}

async function odswiez() {
  var blad = document.getElementById("blad");
  try {
    var uslugi = await pobierz("/api/uslugi");
    var historia = await pobierz("/api/historia");
    var bledy = await pobierz("/api/bledy");
    pokazKafelki(uslugi);
    pokazTabele("tabela-bledy", bledy, ["czas", "usluga", "stan", "opis"]);
    pokazTabele("tabela-historia", historia, ["czas", "usluga", "stan", "czasOdpowiedzi", "opis"]);
    document.getElementById("odswiezenie").textContent = new Date().toLocaleTimeString("pl-PL");
    blad.hidden = true;
  } catch (e) {
    blad.hidden = false;
  }
}

odswiez();
setInterval(odswiez, 10000);
