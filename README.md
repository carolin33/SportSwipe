# SportSwipe

SportSwipe to aplikacja webowa do wyszukiwania wydarzeń sportowych. Projekt umożliwia przeglądanie wydarzeń w formie kart, filtrowanie ich według wybranych kryteriów, zapisywanie interesujących wydarzeń oraz zgłaszanie nowych wydarzeń przez formularz.

Aplikacja posiada również panel administracyjny CMS, który umożliwia zarządzanie wydarzeniami oraz edycję treści widocznych na stronie.

---
## Funkcjonalności

### Część publiczna aplikacji

* strona główna aplikacji
* rejestracja i logowanie użytkownika
* przeglądanie wydarzeń sportowych w formie kart
* filtrowanie wydarzeń według:

  * rodzaju wydarzenia
  * lokalizacji
  * poziomu trudności

* oznaczanie wydarzeń jako interesujące
* pomijanie wydarzeń
* przeglądanie listy zapisanych wydarzeń
* formularz zgłoszenia nowego wydarzenia
* sekcja „O nas”
* sekcja „Prywatność”
* responsywny widok dostosowany do urządzeń mobilnych

### Panel administracyjny CMS

* logowanie administratora
* pulpit administratora
* lista wydarzeń
* wyszukiwanie wydarzeń po nazwie lub ID
* dodawanie wydarzeń
* edycja wydarzeń
* usuwanie wydarzeń
* obsługa wydarzeń zgłoszonych przez użytkowników
* akceptacja wydarzeń przed ich publikacją
* zarządzanie treściami widocznymi na stronie
* wylogowanie z panelu administratora

---
## Technologie

W projekcie wykorzystano:

### Backend

* C#
* ASP.NET Core MVC (.NET 8)
* Entity Framework Core

### Frontend

* HTML5
* CSS3
* JavaScript
* Razor Views — widoki aplikacji w plikach `.cshtml`

### Baza danych

* SQL Server LocalDB

### Biblioteki i pakiety NuGet

* Microsoft.EntityFrameworkCore.SqlServer — integracja Entity Framework Core z SQL Server
* Microsoft.EntityFrameworkCore.Tools — obsługa migracji i komend takich jak `Update-Database`
* Bogus v35.6.5 — generowanie realistycznych danych testowych w seederze

### Narzędzia i kontrola wersji

* Visual Studio 2022
* Git
* GitHub


---

## Wymagania przed uruchomieniem

Przed uruchomieniem aplikacji lokalnie należy mieć zainstalowane:

* Visual Studio 2022
* .NET SDK 8.0 lub nowszy
* SQL Server LocalDB
* Git

Dodatkowo w Visual Studio powinny być dostępne narzędzia Entity Framework Core do obsługi migracji bazy danych.

---

## Uruchomienie aplikacji lokalnie

### 1. Pobranie projektu z repozytorium

Najprostszy sposób pobrania projektu to sklonowanie repozytorium bezpośrednio w Visual Studio.

1. Wejdź na stronę repozytorium projektu na GitHubie.
2. Kliknij zielony przycisk `Code`.
3. W zakładce `HTTPS` skopiuj link do repozytorium:

```text
https://github.com/carolin33/SportSwipe.git
```

4. Otwórz Visual Studio.
5. Na ekranie startowym wybierz opcję `Clone a repository` / `Klonuj repozytorium`.
6. Wklej skopiowany link do repozytorium.
7. Wybierz folder na komputerze, w którym projekt ma zostać zapisany.
8. Kliknij `Clone` / `Klonuj`.

Po zakończeniu pobierania Visual Studio otworzy projekt lub pozwoli wybrać plik rozwiązania.

---

### 2. Otwarcie projektu w Visual Studio

Jeżeli projekt nie otworzy się automatycznie po sklonowaniu repozytorium:

1. Otwórz Visual Studio.
2. Wybierz opcję `Open a project or solution` / `Otwórz projekt lub rozwiązanie`.
3. Przejdź do folderu, do którego został pobrany projekt.
4. Wybierz plik rozwiązania:

```text
SportSwipe.sln
```

5. Kliknij `Open` / `Otwórz`.

Po otwarciu projektu upewnij się, że jako projekt startowy wybrany jest projekt aplikacji `SportSwipe`.

---

### Alternatywna metoda pobrania projektu przez terminal

Projekt można również pobrać z terminala, np. PowerShell, Git Bash albo terminala w Visual Studio.

Terminal w Visual Studio można otworzyć z górnego menu:

```text
Widok → Terminal
```

Po otwarciu terminala wpisz komendę:

```bash
git clone https://github.com/carolin33/SportSwipe.git
```

Następnie przejdź do folderu projektu:

```bash
cd SportSwipe
```

---

### 3. Sprawdzenie aktualnej gałęzi

Po otwarciu projektu sprawdź, czy znajdujesz się na aktualnej gałęzi projektu.

W Visual Studio nazwę aktualnej gałęzi można sprawdzić w dolnym pasku programu lub w panelu Git.

Aktualna wersja projektu znajduje się na gałęzi:

```text
main
```

Jeżeli projekt otworzył się na innej gałęzi, np. `master`, należy przełączyć się na gałąź `main`.

---

### 4. Konfiguracja bazy danych

Projekt korzysta z lokalnej bazy danych `SQL Server LocalDB`.

Przy pierwszym uruchomieniu projektu należy utworzyć bazę danych na podstawie przygotowanych migracji Entity Framework Core.

W Visual Studio otwórz:

```text
Narzędzia → Menedżer pakietów NuGet → Konsola Menedżera Pakietów
```

Następnie w Konsoli Menedżera Pakietów wpisz komendę:

```powershell
Update-Database
```

Po wykonaniu tej komendy zostanie utworzona lokalna baza danych `SportSwipe_WithLogin`.

Jeżeli komenda zakończy się komunikatem `Done`, baza została poprawnie utworzona.

---

### 5. Uruchomienie aplikacji

Po poprawnym utworzeniu bazy danych można uruchomić aplikację.

1. W górnym pasku Visual Studio wybierz profil uruchomieniowy, np. `IIS Express` albo `https`.
2. Kliknij zielony przycisk uruchamiania.
3. Poczekaj, aż projekt się skompiluje i aplikacja otworzy się w przeglądarce.

Po uruchomieniu aplikacja powinna być dostępna pod lokalnym adresem, np.:

```text
https://localhost:xxxx
```

Numer portu może być inny na różnych komputerach.

---

## Panel administracyjny

Aby przejść do panelu administracyjnego:

1. Uruchom aplikację lokalnie.
2. W pasku adresu przeglądarki dopisz na końcu adresu:

```text
/AdminLogin/Login
```

Przykład:

```text
https://localhost:xxxx/AdminLogin/Login
```

3. Naciśnij `Enter`.
4. Wpisz dane logowania administratora.
5. Kliknij przycisk `Zaloguj się`.

Testowe konto administratora jest dodawane automatycznie po utworzeniu lokalnej bazy danych. Dane logowania znajdują się w pliku `DataSeeder` i służą wyłącznie do sprawdzenia działania aplikacji w środowisku lokalnym.

---

## Dokumentacja projektu

Dokumentacja projektu znajduje się w folderze `Docs`.

Dostępne pliki:

* [User Manual](Docs/User_Manual.md) - instrukcja użytkownika aplikacji (dla osób nietechnicznych)
* [Technical Documentation](Docs/Technical_Documentation.md) - dokumentacja techniczna projektu
* `Screenshots/` - zrzuty ekranu wykorzystane w instrukcji użytkownika

---

## Uwagi dotyczące uruchomienia

W przypadku problemów z uruchomieniem aplikacji należy sprawdzić:

1. Czy projekt został pobrany z aktualnej gałęzi `main`.
2. Czy zainstalowano `.NET SDK 8.0`.
3. Czy projekt został otwarty przez plik `SportSwipe.sln`.
4. Czy wykonano komendę `Update-Database`.
5. Czy lokalna baza danych została poprawnie utworzona.
6. Czy projekt uruchamiany jest przez profil `IIS Express`.

### Problem: komenda `Update-Database` nie jest rozpoznawana

Jeżeli w Konsoli Menedżera Pakietów pojawi się błąd, że komenda `Update-Database` nie jest rozpoznawana, należy sprawdzić, czy projekt został otwarty jako rozwiązanie.

Najlepiej uruchamiać projekt przez plik:

```text
SportSwipe.sln
```
Nie należy otwierać wyłącznie pliku:

```text
SportSwipe.csproj
```
Po otwarciu pliku `SportSwipe.sln` należy ponownie uruchomić:
```text
Narzędzia → Menedżer pakietów NuGet → Konsola Menedżera Pakietów
```
Następnie w polu `Projekt domyślny` powinien być widoczny projekt `SportSwipe`.
Dopiero wtedy należy wpisać:
```powershell
Update-Database
```
### Problem: baza danych jest niespójna z migracjami

Jeżeli podczas aktualizacji bazy danych pojawiają się błędy związane z istniejącymi tabelami lub brakującymi kolumnami, lokalną bazę testową można odtworzyć od nowa.
W Konsoli Menedżera Pakietów można wpisać:
```powershell
Drop-Database
```
Po potwierdzeniu usunięcia bazy należy ponownie uruchomić:
```powershell
Update-Database
```

### Przydatne komendy terminala

Jeżeli pojawią się błędy związane z brakującymi pakietami, można uruchomić:

```bash
dotnet restore
```