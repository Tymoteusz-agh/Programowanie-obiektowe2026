// Wykres czasu odpowiedzi w SVG, bez bibliotek.
// Punkty: [{ czas: "HH:mm:ss", ms: 123, stan: "Dziala" }], od najstarszego do najnowszego.

var SZEROKOSC = 600;
var WYSOKOSC = 200;
var MARGINES_LEWY = 48;
var MARGINES_PRAWY = 14;
var MARGINES_GORNY = 12;
var MARGINES_DOLNY = 28;
var LINIE_SIATKI = 4; // tyle odcinków na osi Y (czyli 5 linii razem z zerem)

// Tworzy element SVG z podanymi atrybutami
function dodajSvg(rodzic, tag, atrybuty, tekst) {
  var element = document.createElementNS("http://www.w3.org/2000/svg", tag);
  for (var nazwa in atrybuty) {
    element.setAttribute(nazwa, atrybuty[nazwa]);
  }
  if (tekst) {
    element.textContent = tekst;
  }
  rodzic.appendChild(element);
  return element;
}

// Zaokrągla maksimum w górę do "ładnej" liczby (np. 123 -> 200, 1100 -> 2000)
function zaokraglijMaksimum(maksimum) {
  if (maksimum < 10) {
    return 10;
  }
  var rzad = Math.pow(10, Math.floor(Math.log10(maksimum)));
  return Math.ceil(maksimum / rzad) * rzad;
}

function najwiekszyCzas(punkty) {
  var maksimum = 0;
  for (var i = 0; i < punkty.length; i++) {
    if (punkty[i].ms > maksimum) {
      maksimum = punkty[i].ms;
    }
  }
  return maksimum;
}

function rysujWykres(miejsce, punkty) {
  miejsce.textContent = "";
  if (!punkty || punkty.length == 0) {
    dodaj(miejsce, "p", "Brak danych z dzisiaj", "szare");
    return;
  }

  var maksimum = zaokraglijMaksimum(najwiekszyCzas(punkty));
  var szerokoscWykresu = SZEROKOSC - MARGINES_LEWY - MARGINES_PRAWY;
  var wysokoscWykresu = WYSOKOSC - MARGINES_GORNY - MARGINES_DOLNY;

  // Pozycje punktu na osiach (jeden punkt ląduje na środku, bez dzielenia przez zero)
  function pozycjaX(numer) {
    if (punkty.length == 1) {
      return MARGINES_LEWY + szerokoscWykresu / 2;
    }
    return MARGINES_LEWY + numer * szerokoscWykresu / (punkty.length - 1);
  }
  function pozycjaY(ms) {
    return MARGINES_GORNY + wysokoscWykresu - ms / maksimum * wysokoscWykresu;
  }

  var svg = dodajSvg(miejsce, "svg", {
    viewBox: "0 0 " + SZEROKOSC + " " + WYSOKOSC,
    width: "100%",
    role: "img",
    "aria-label": "Wykres czasu odpowiedzi"
  });

  // Siatka i podpisy osi Y
  for (var i = 0; i <= LINIE_SIATKI; i++) {
    var wartosc = maksimum * i / LINIE_SIATKI;
    var y = pozycjaY(wartosc);
    dodajSvg(svg, "line", {
      x1: MARGINES_LEWY, x2: SZEROKOSC - MARGINES_PRAWY, y1: y, y2: y, "class": "siatka-wykresu"
    });
    dodajSvg(svg, "text", {
      x: MARGINES_LEWY - 6, y: y + 4, "text-anchor": "end", "class": "podpis"
    }, Math.round(wartosc * 10) / 10 + " ms");
  }

  // Linia czasu odpowiedzi
  var wspolrzedne = [];
  for (var j = 0; j < punkty.length; j++) {
    wspolrzedne.push(pozycjaX(j) + "," + pozycjaY(punkty[j].ms));
  }
  dodajSvg(svg, "polyline", { points: wspolrzedne.join(" "), "class": "linia" });

  // Kropki w kolorze stanu, w dymku czas i wartość
  for (var k = 0; k < punkty.length; k++) {
    var kropka = dodajSvg(svg, "circle", {
      cx: pozycjaX(k), cy: pozycjaY(punkty[k].ms), r: 3.5, "class": "kropka " + punkty[k].stan
    });
    dodajSvg(kropka, "title", {}, punkty[k].czas + ", " + punkty[k].ms + " ms");
  }

  // Podpis pierwszej i ostatniej godziny na osi X
  var podpisY = WYSOKOSC - 8;
  if (punkty.length == 1) {
    dodajSvg(svg, "text", {
      x: pozycjaX(0), y: podpisY, "text-anchor": "middle", "class": "podpis"
    }, punkty[0].czas);
  } else {
    dodajSvg(svg, "text", { x: MARGINES_LEWY, y: podpisY, "class": "podpis" }, punkty[0].czas);
    dodajSvg(svg, "text", {
      x: SZEROKOSC - MARGINES_PRAWY, y: podpisY, "text-anchor": "end", "class": "podpis"
    }, punkty[punkty.length - 1].czas);
  }
}
