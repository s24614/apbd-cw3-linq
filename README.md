# Ćwiczenie 3 — analiza danych uczelni z użyciem LINQ

Aplikacja konsolowa (C#/.NET) do zapytań LINQ na kolekcjach w pamięci: studenci,
przedmioty, prowadzący i zapisy. Szkielet projektu (`Program.cs`, modele, `DaneUczelni`)
został dostarczony gotowy — **cała implementacja znajduje się w jednym pliku**:
`LinqConsoleLab.PL/Exercises/ZadaniaLinq.cs`.

## Uruchomienie

Wymagany .NET SDK (projekt celuje w `net9.0`).

```powershell
cd LinqConsoleLab.PL\LinqConsoleLab.PL
dotnet build
dotnet run
```

W menu wybierz numer opcji (0–20) — każda odpowiadza jednej metodzie w `ZadaniaLinq`.
Litera `x` kończy program. Opcja `0` pokazuje podsumowanie danych wejściowych.

> **Uwaga dla tej masziny:** zainstalowane są runtime'y .NET 8 i 10, ale brak .NET 9.
> Build (SDK 10) działa normalnie; do uruchomienia użyj roll-forward na nowszy runtime:
>
> ```powershell
> $env:DOTNET_ROLL_FORWARD = "Major"
> dotnet run
> ```
>
> (Na maszynie z zainstalowanym .NET 9 wystarczy zwykłe `dotnet run`.)

## Co zaimplementowano

Wszystkie 16 zadań podstawowych + 4 wyzwania (metody `ZadaniaLinq` 1–20),
zgodnie z komentarzami i odpowiednikami SQL nad każdą metodą:

| # | Operator | Zadanie |
|---|----------|---------|
| 1 | `Where` | studenci z Warsaw (indeks, imię + nazwisko, miasto) |
| 2 | `Select` | projekcja tylko adresów e-mail |
| 3 | `OrderBy` + `ThenBy` | studenci wg nazwiska, potem imienia |
| 4 | `FirstOrDefault` | pierwszy przedmiot Analytics (+ komunikat, gdy brak) |
| 5 | `Any` | czy istnieje nieaktywny zapis (Tak/Nie) |
| 6 | `All` | czy każdy prowadzący ma katedrę (Tak/Nie) |
| 7 | `Count` | liczba aktywnych zapisów |
| 8 | `Distinct` + `OrderBy` | unikalne miasta rosnąco |
| 9 | `OrderByDescending` + `Take` | 3 najnowsze zapisy |
| 10 | `OrderBy` + `Skip`/`Take` | paginacja przedmiotów (strona 2, rozmiar 2) |
| 11 | `Join` | studenci × zapisy po `StudentId` |
| 12 | `SelectMany` | pary student–przedmiot spłaszczone z zapisów |
| 13 | `GroupBy` | przedmiot + liczba zapisów |
| 14 | `Average` | średnia ocena końcowa na przedmiot (pominięte `null`) |
| 15 | `GroupJoin` | prowadzący + liczba przedmiotów (semantyka LEFT JOIN, łącznie z 0) |
| 16 | `Max` | najwyższa ocena studenta (pominięci ci bez ocen) |
| 17 | Where+GroupBy+Join | studenci z >1 aktywnym zapisem + liczba |
| 18 | Where+Join+GroupBy | przedmioty startujące w kwietniu 2026 bez żadnych ocen końcowych |
| 19 | GroupJoin+SelectMany+Average | średnia ocen prowadzącego; prowadzący bez ocen pozostaje ("brak ocen") |
| 20 | Where+Join+GroupBy | miasta + liczba aktywnych zapisów, malejąco |

## Podejście (LINQ ↔ SQL)

Każda metoda to dosłowny przepis zapytania SQL z komentarza na **składnię metod LINQ**,
w kolejności odpowiadającej klauzułom SQL:

- `WHERE` → `Where`, `SELECT` (kolumny) → `Select`, `ORDER BY` → `OrderBy`/`ThenBy`
- `JOIN` → `Join` (wewnętrzny), `LEFT JOIN` → `GroupJoin` (elementy bez dopasowania
  zostają z pustą podkolekcją — dzięki temu zad. 15 zwraca prowadzących z liczbą 0,
  a wyzwanie 3 pozostawia prowadzących bez ocen)
- `GROUP BY` + agregaty → `GroupBy` + `Count/Average/Max`; `HAVING` → `Where` po grupach
- `OFFSET … FETCH NEXT` → `Skip` + `Take`; `TOP` → `Take`/`FirstOrDefault`
- spłaszczanie (`SelectMany`) w zad. 12 odpowiada połączeniu dwóch `JOIN` w jednym `SELECT`

Drobne decyzje:

- **Deterministyczny porządek** tam, gdzie SQL nie podaje `ORDER BY` (np. zad. 11, 13) —
  wynik jest powtarzalny przy każdym uruchomieniu.
- **Liczby/średnie** formatowane w kulturze `InvariantCulture` (`4.38`, nie `4,38`),
  daty jako `yyyy-MM-dd`.
- **Wyzwanie 2**: w dostarczonych danych oba przedmioty startujące w kwietniu 2026
  mają oceny końcowe, więc poprawny wynik to pusty zbiór — metoda zwraca wtedy
  czytelny komunikat "Brak przedmiotów spełniających kryteria…".
- Pomocnicza metoda `Plural(...)` poprawnie odmienia polskie liczebniki
  (1 przedmiot / 2 przedmioty / 5 przedmiotów).

## Weryfikacja

- `dotnet build` — **0 błędów, 0 ostrzeżeń**.
- Uruchomienie aplikacji — menu działa, żadna opcja nie rzuca wyjątku.
- Wszystkie 21 akcji (0–20) uruchomiono w całości (harness weryfikacyjny
  w `AppData\Local\Temp\2\opencode\Cw3Verify`) — wyniki zgodne z ręcznym policzeniem,
  m.in.: 13 aktywnych zapisów, średnie: Bazy Danych 4.75, Chmura 4.25;
  prowadzący: Morawska 4.38, Sowa 3.83; miasta: Warsaw 5, Krakow/Lublin/Poznan 2,
  Gdansk/Wroclaw 1.
