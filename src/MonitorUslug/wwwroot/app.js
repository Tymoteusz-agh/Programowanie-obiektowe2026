// Panel "Monitor usług": pobiera dane z API i pokazuje je na stronie.

var ostatnieUslugi = []; // ostatnio pobrane kafelki, żeby filtr działał bez ponownego pobierania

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

// localStorage bywa niedostępny (np. tryb prywatny), wtedy po prostu nic nie zapamiętujemy
function zapamietaj(klucz, wartosc) {
  try {
    localStorage.setItem(klucz, wartosc);
  } catch (e) {
    // brak zapisu to nie błąd, panel działa dalej
  }
}

function odczytaj(klucz) {
  try {
    return localStorage.getItem(klucz);
  } catch (e) {
    return null;
  }
}

// Tryb ciemny: klasa "ciemny" na body podmienia zmienne kolorów w CSS
function ustawTryb(ciemny) {
  document.body.classList.toggle("ciemny", ciemny);
  document.getElementById("przelacznik-trybu").textContent = ciemny ? "Tryb jasny" : "Tryb ciemny";
}

function przygotujTryb() {
  var zapisany = odczytaj("tryb");
  if (zapisany == null) {
    ustawTryb(window.matchMedia("(prefers-color-scheme: dark)").matches);
  } else {
    ustawTryb(zapisany == "ciemny");
  }
  document.getElementById("przelacznik-trybu").onclick = function () {
    var ciemny = !document.body.classList.contains("ciemny");
    ustawTryb(ciemny);
    zapamietaj("tryb", ciemny ? "ciemny" : "jasny");
  };
}

// Filtr "tylko problemy"
function przygotujFiltr() {
  var pole = document.getElementById("filtr-problemy");
  pole.checked = odczytaj("tylkoProblemy") == "1";
  pole.onchange = function () {
    zapamietaj("tylkoProblemy", pole.checked ? "1" : "0");
    pokazKafelki();
  };
}

// Liczniki: działa / problem (wolna, ostrzeżenie, awaria) / nieznane
function pokazLiczniki(uslugi) {
  var dziala = 0;
  var problemy = 0;
  var nieznane = 0;
  for (var i = 0; i < uslugi.length; i++) {
    if (uslugi[i].stan == "Dziala") {
      dziala++;
    } else if (uslugi[i].stan == "Nieznany") {
      nieznane++;
    } else {
      problemy++;
    }
  }
  document.getElementById("licznik-dziala").textContent = dziala;
  document.getElementById("licznik-problemy").textContent = problemy;
  document.getElementById("licznik-nieznane").textContent = nieznane;
}

// Szuka grupy o danej nazwie, a jak jej nie ma, dodaje na koniec (kolejność jak w danych)
function znajdzGrupe(grupy, nazwa) {
  for (var i = 0; i < grupy.length; i++) {
    if (grupy[i].nazwa == nazwa) {
      return grupy[i];
    }
  }
  var nowa = { nazwa: nazwa, uslugi: [] };
  grupy.push(nowa);
  return nowa;
}

// Jeden kafelek (przycisk, więc działa też z klawiatury); kolor stanu z klasy
function dodajKafel(rodzic, u) {
  var kafel = dodaj(rodzic, "button", "", "kafel " + u.stan);
  kafel.type = "button";
  kafel.onclick = function () {
    otworzSzczegoly(u.id);
  };
  var gora = dodaj(kafel, "span", "", "kafel-gora");
  dodaj(gora, "span", u.nazwa, "nazwa");
  dodaj(gora, "span", u.nazwaStanu, "stan");
  dodaj(kafel, "span", u.typ, "szare");
  dodaj(kafel, "span", u.opis);
  dodaj(kafel, "span", "Ostatnio: " + u.ostatnieSprawdzenie + ", " + u.czasOdpowiedzi, "szare");
  dodaj(kafel, "span", "Dostępność dzisiaj: " + u.dostepnosc, "szare");
}

function pokazKafelki() {
  var miejsce = document.getElementById("kafelki");
  miejsce.textContent = "";
  var tylkoProblemy = document.getElementById("filtr-problemy").checked;

  var grupy = [];
  for (var i = 0; i < ostatnieUslugi.length; i++) {
    var u = ostatnieUslugi[i];
    if (tylkoProblemy && (u.stan == "Dziala" || u.stan == "Nieznany")) { // jak w licznikach
      continue;
    }
    znajdzGrupe(grupy, u.grupa || "Inne").uslugi.push(u);
  }

  if (grupy.length == 0) {
    var komunikat = "Brak usług do pokazania";
    if (tylkoProblemy && ostatnieUslugi.length > 0) {
      // usługi jeszcze niesprawdzone nie są problemem, ale nie wiemy też, czy działają
      komunikat = document.getElementById("licznik-nieznane").textContent == "0"
        ? "Brak problemów, wszystko działa"
        : "Brak problemów wśród sprawdzonych usług";
    }
    dodaj(miejsce, "p", komunikat, "szare");
    return;
  }

  for (var g = 0; g < grupy.length; g++) {
    var sekcja = dodaj(miejsce, "div", "", "grupa");
    dodaj(sekcja, "h2", grupy[g].nazwa, "grupa-nazwa");
    var siatka = dodaj(sekcja, "div", "", "siatka");
    for (var j = 0; j < grupy[g].uslugi.length; j++) {
      dodajKafel(siatka, grupy[g].uslugi[j]);
    }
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
        var komorkaStanu = dodaj(wiersz, "td", "");
        dodaj(komorkaStanu, "span", wpisy[i].nazwaStanu, "stan " + wpisy[i].stan);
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
    ostatnieUslugi = uslugi;
    pokazLiczniki(uslugi);
    pokazKafelki();
    pokazTabele("tabela-bledy", bledy, ["czas", "usluga", "stan", "opis"]);
    pokazTabele("tabela-historia", historia, ["czas", "usluga", "stan", "czasOdpowiedzi", "opis"]);
    document.getElementById("odswiezenie").textContent = new Date().toLocaleTimeString("pl-PL");
    blad.hidden = true;
    // Otwartego okna nie odświeżamy co 10 s: szczegóły czytają historię z 7 dni,
    // więc pobieramy je tylko przy otwarciu i po "Sprawdź teraz".
  } catch (e) {
    blad.hidden = false;
  }
}

przygotujTryb();
przygotujFiltr();
odswiez();
setInterval(odswiez, 10000);
