# Dokumentacja techniczna - SportSwipe

## Spis treści

1. [Opis projektu](#opis-projektu)
2. [Architektura rozwiązania](#architektura-rozwiazania)
3. [Użyte technologie](#uzyte-technologie)
4. [Struktura bazy danych](#struktura-bazy-danych)
5. [Opis komponentów](#opis-komponentow)
6. [Najważniejsze zaimplementowane funkcjonalności](#najwazniejsze-zaimplementowane-funkcjonalnosci)
7. [Uwierzytelnianie i autoryzacja](#uwierzytelnianie-i-autoryzacja)
8. [Seedowanie danych](#seedowanie-danych)

---

## Opis projektu

**SportSwipe** to aplikacja webowa służąca do wyszukiwania wydarzeń sportowych. Użytkownik może przeglądać wydarzenia w formie kart, filtrować je według wybranych kryteriów, zapisywać interesujące wydarzenia oraz zgłaszać nowe wydarzenia przez formularz.

Aplikacja posiada również panel administracyjny CMS, dostępny po zalogowaniu administratora. Panel umożliwia zarządzanie wydarzeniami, akceptowanie zgłoszeń użytkowników oraz edycję wybranych treści widocznych na stronie.

---

## Architektura rozwiązania

Aplikacja została przygotowana w architekturze **MVC (Model–View–Controller)**.

W projekcie kontrolery obsługują żądania użytkownika, modele opisują dane aplikacji, a widoki `.cshtml` odpowiadają za prezentację stron. Dane są zapisywane i odczytywane z bazy SQL Server LocalDB za pomocą Entity Framework Core oraz klasy `AppDbContext`.

Część logiki związanej z wydarzeniami została wydzielona do serwisu `EventService`, dzięki czemu kontrolery nie muszą zawierać całej logiki obsługi wydarzeń.

```
Przeglądarka (klient)
        |
        v
   Kontroler (Controller)
    - odbiera akcję użytkownika, np. wejście na stronę lub użycie filtra
    - pobiera albo zapisuje dane przez model, bazę danych lub serwis
    - przekazuje dane do widoku
        |
        v
    Widok Razor (.cshtml)
    -  wyświetla gotową stronę użytkownikowi
```
---

## Użyte technologie

W projekcie wykorzystano:

- C#
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- SQL Server LocalDB
- Razor Views (`.cshtml`)
- HTML5, CSS3 i JavaScript
- Visual Studio 2022
- Git i GitHub

---

## Struktura bazy danych

Aplikacja korzysta z lokalnej bazy danych SQL Server LocalDB. Struktura bazy danych jest tworzona na podstawie modeli znajdujących się w folderze `Models` oraz migracji Entity Framework Core.

Główne tabele bazy danych:

* `Users` - użytkownicy aplikacji
* `Events` - wydarzenia sportowe
* `Categories` - kategorie wydarzeń
* `SavedEvents` - zapisane wydarzenia użytkowników
* `PageContents` - treści stron edytowane z poziomu panelu CMS

### `Events`

Tabela `Events` przechowuje informacje o wydarzeniach sportowych.

| Kolumna | Opis |
|---|---|
| `Id` | identyfikator wydarzenia |
| `Name` | nazwa wydarzenia |
| `Description` | opis wydarzenia |
| `SportType` | rodzaj wydarzenia sportowego |
| `CategoryId` | identyfikator kategorii |
| `Date` | data wydarzenia |
| `City` | miasto wydarzenia |
| `Country` | kraj wydarzenia |
| `Price` | cena udziału w wydarzeniu |
| `DifficultyLevel` | poziom trudności |
| `ImageUrl` | adres obrazka wydarzenia |
| `RegistrationLink` | link do zapisów |
| `CreatedAt` | data utworzenia wydarzenia |
| `Approved` | informacja, czy wydarzenie zostało zaakceptowane przez administratora |

### `Users`

Tabela `Users` przechowuje informacje o użytkownikach aplikacji.

| Kolumna | Opis |
|---|---|
| `id` | identyfikator użytkownika |
| `UserName` | nazwa użytkownika |
| `Email` | adres e-mail użytkownika |
| `PasswordHash` | zahashowane hasło |
| `Role` | rola użytkownika, np. `User` lub `Admin` |
| `CreatedAt` | data utworzenia konta |

### `SavedEvents`

Tabela `SavedEvents` przechowuje informacje o wydarzeniach zapisanych przez użytkowników.

| Kolumna | Opis |
|---|---|
| `Id` | identyfikator zapisu |
| `UserId` | identyfikator użytkownika |
| `EventId` | identyfikator wydarzenia |
| `Status` | status zapisanego wydarzenia |
| `CreatedAt` | data zapisania wydarzenia |

### `Categories`

Tabela `Categories` przechowuje kategorie wydarzeń.

| Kolumna | Opis |
|---|---|
| `Id` | identyfikator kategorii |
| `Name` | nazwa kategorii |

### `PageContents`

Tabela `PageContents` przechowuje treści edytowane w panelu CMS.

| Kolumna | Opis |
|---|---|
| `Id` | identyfikator wpisu |
| `SectionName` | nazwa sekcji strony |
| `Title` | tytuł sekcji |
| `Content` | treść sekcji |
| `UpdatedAt` | data ostatniej aktualizacji |


Modele `LoginViewModel` oraz `ErrorViewModel` są modelami pomocniczymi wykorzystywanymi przez widoki. Nie odpowiadają osobnym tabelom w bazie danych, dlatego nie zostały ujęte w strukturze bazy danych.

---

## Opis komponentów

### Kontrolery

#### `HomeController`

Obsługuje główną część publiczną aplikacji. Odpowiada za wyświetlanie strony głównej, strony polityki prywatności, pobieranie treści CMS z tabeli `PageContents` oraz obsługę formularza zgłoszenia nowego wydarzenia przez użytkownika.

Wydarzenia zgłoszone przez użytkownika są zapisywane z wartością `Approved = false`, dzięki czemu wymagają późniejszej akceptacji przez administratora.

#### `EventsController`

Obsługuje część aplikacji związaną z wydarzeniami sportowymi. Odpowiada za wyświetlanie wydarzeń, filtrowanie ich według miasta, typu sportu i poziomu trudności, wyświetlanie szczegółów pojedynczego wydarzenia oraz obsługę reakcji użytkownika na wydarzenie.

Kontroler korzysta z `IEventService`, dzięki czemu logika pobierania, filtrowania i zapisywania reakcji na wydarzenia jest wydzielona poza kontroler.

#### `AdminLoginController`

Obsługuje logowanie i wylogowanie administratora z panelu CMS. Kontroler sprawdza dane logowania na podstawie użytkowników zapisanych w tabeli `Users`, weryfikuje zahashowane hasło oraz tworzy ciasteczko uwierzytelniające z rolą użytkownika.

Dostęp do wylogowania jest ograniczony do użytkownika z rolą `Admin`.

#### `AdminController`

Obsługuje główny widok panelu administracyjnego. Kontroler jest dostępny tylko dla użytkowników z rolą `Admin` i przekazuje do widoku listę wydarzeń pobranych z bazy danych.

#### `AdminEventController`

Obsługuje zarządzanie wydarzeniami w panelu administracyjnym. Kontroler pozwala administratorowi przeglądać wydarzenia zaakceptowane oraz wydarzenia oczekujące na akceptację, wyszukiwać wydarzenia po nazwie lub identyfikatorze, dodawać nowe wydarzenia, edytować istniejące oraz usuwać wydarzenia z bazy danych.

Wydarzenia są rozróżniane za pomocą pola `Approved`. Wartość `true` oznacza wydarzenie zaakceptowane, natomiast `false` oznacza wydarzenie oczekujące na weryfikację. Wydarzenia dodane bezpośrednio przez administratora są zapisywane jako zaakceptowane.

Kontroler obsługuje również dodawanie zdjęcia wydarzenia - administrator może podać link do obrazu albo przesłać plik z dysku.

#### `AdminContentController`

Obsługuje zarządzanie treściami strony z poziomu panelu administracyjnego. Kontroler jest dostępny tylko dla użytkowników z rolą `Admin`.

Pozwala administratorowi wyświetlać listę sekcji treści zapisanych w tabeli `PageContents`, dodawać nowe sekcje, edytować istniejące treści oraz usuwać wybrane sekcje z bazy danych.

---      

### Serwisy

Logika związana z pobieraniem, filtrowaniem i zapisywaniem reakcji na wydarzenia została wydzielona do warstwy serwisów.

`IEventService` definiuje operacje związane z wydarzeniami, a `EventService` zawiera ich implementację. Serwis jest wykorzystywany między innymi przez `HomeController` oraz `EventsController`, dzięki czemu kontrolery nie zawierają bezpośrednio całej logiki obsługi wydarzeń.

---

### Widoki i zasoby statyczne

Widoki aplikacji znajdują się w folderze `Views` i są przygotowane jako pliki Razor `.cshtml`. Odpowiadają za prezentację danych użytkownikowi oraz wygląd poszczególnych stron aplikacji.

Pliki statyczne, takie jak style CSS, skrypty JavaScript oraz grafiki, znajdują się w folderze `wwwroot`.

---

## Najważniejsze zaimplementowane funkcjonalności

### Część publiczna aplikacji

W części publicznej użytkownik może przeglądać wydarzenia sportowe w formie kart. Aplikacja umożliwia filtrowanie wydarzeń według miasta, typu sportu oraz poziomu trudności. Użytkownik może także wyświetlić szczegóły wydarzenia, oznaczyć wydarzenie jako interesujące oraz przejść do listy polubionych wydarzeń.

Użytkownik może również zgłosić nowe wydarzenie za pomocą formularza dostępnego na stronie głównej. Takie wydarzenie jest zapisywane z wartością `Approved = false`, dlatego wymaga późniejszej akceptacji przez administratora.

### Panel administracyjny

Panel administracyjny jest dostępny po zalogowaniu administratora. Administrator może przeglądać wydarzenia zaakceptowane oraz wydarzenia oczekujące na akceptację, wyszukiwać wydarzenia po nazwie lub identyfikatorze, dodawać nowe wydarzenia, edytować istniejące oraz usuwać wydarzenia z bazy danych.

Administrator może również zaakceptować wydarzenie zgłoszone przez użytkownika. Po akceptacji wydarzenie otrzymuje wartość `Approved = true`.

### Zarządzanie treścią CMS

Aplikacja zawiera prosty mechanizm CMS oparty na tabeli `PageContents`. Administrator może zarządzać wybranymi treściami strony, dodawać nowe sekcje, edytować istniejące wpisy oraz usuwać wybrane sekcje z bazy danych.

### Logowanie administratora

Aplikacja posiada mechanizm logowania administratora. Po poprawnym zalogowaniu tworzona jest sesja/cookie uwierzytelniające, a dostęp do panelu administracyjnego jest ograniczony do użytkowników z rolą `Admin`.

---

## Uwierzytelnianie i autoryzacja

Aplikacja korzysta z mechanizmu Cookie Authentication dostępnego w ASP.NET Core. Po poprawnym zalogowaniu administratora tworzone jest ciasteczko uwierzytelniające, które pozwala na dostęp do panelu administracyjnego.

Dostęp do panelu administratora oraz kontrolerów administracyjnych jest ograniczony za pomocą atrybutu `[Authorize(Roles = "Admin")]`. Niezalogowany użytkownik jest przekierowywany na stronę logowania `/AdminLogin/Login`.

Hasła użytkowników są przechowywane w bazie danych w postaci zahashowanej.

---

## Seedowanie danych

Plik `Data/DataSeeder.cs` odpowiada za dodanie danych startowych do bazy danych przy uruchomieniu aplikacji.

Seeder dodaje między innymi:

- testowe konto administratora,
- domyślne treści stron wykorzystywane przez CMS,
- kategorie wydarzeń,
- przykładowe wydarzenia sportowe.

Dane logowania administratora zapisane w seederze służą wyłącznie do testowania aplikacji w środowisku lokalnym.


