# SportSwipe

SportSwipe to aplikacja webowa do wyszukiwania wydarzeń sportowych. Projekt umożliwia przeglądanie wydarzeń w formie kart, filtrowanie ich według wybranych kryteriów, zapisywanie interesujących wydarzeń oraz zgłaszanie nowych wydarzeń przez formularz.

Aplikacja posiada również panel administracyjny CMS, który umożliwia zarządzanie wydarzeniami oraz edycję treści widocznych na stronie.

---

## Funkcjonalności

### Część publiczna aplikacji

* strona główna aplikacji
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
* zarządzanie treściami widocznymi na stronie
* wylogowanie z panelu administratora

---

## Technologie

W projekcie wykorzystano:

* ASP.NET Core MVC
* C#
* Entity Framework Core
* SQL Server LocalDB
* HTML5
* CSS3
* JavaScript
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

W tym celu wpisz komendę:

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

Po wykonaniu tej komendy zostanie utworzona lokalna baza danych `SportSwipeDb`.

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
/admin
```

Przykład:

```text
https://localhost:xxxx/admin
```

3. Naciśnij `Enter`.
4. Wpisz dane logowania administratora.
5. Kliknij przycisk `Zaloguj się`.

Dane logowania administratora:

```text
Login: Admin
Hasło: bardzoCiezkieHaslo
```

---

## Instrukcja użytkownika

Instrukcja obsługi aplikacji dla osoby nietechnicznej znajduje się w pliku:

[Otwórz User Manual](Docs/User_Manual.md)

Instrukcja opisuje:

* poruszanie się po stronie publicznej,
* przeglądanie i filtrowanie wydarzeń,
* zapisywanie wydarzeń,
* zgłaszanie nowego wydarzenia,
* logowanie do panelu administracyjnego,
* zarządzanie wydarzeniami w CMS,
* zmianę treści na stronie,
* korzystanie z aplikacji na urządzeniu mobilnym.

---

## Dokumentacja projektu

Dokumentacja projektu znajduje się w folderze `Docs`.

Dostępne pliki:

* User_Manual.md — instrukcja użytkownika aplikacji, 
* Screenshots/ — zrzuty ekranu wykorzystane w instrukcji użytkownika.

Do uzupełnienia w dalszej części projektu:

* dokumentacja techniczna,
* opis struktury bazy danych,
* lista testów aplikacji.

---

## Uwagi dotyczące uruchomienia

W przypadku problemów z uruchomieniem aplikacji należy sprawdzić:

1. Czy projekt został pobrany z aktualnej gałęzi `main`.
2. Czy zainstalowano `.NET SDK 8.0`.
3. Czy wykonano komendę `Update-Database`.
4. Czy baza danych `SportSwipeDb` została utworzona.
5. Czy projekt uruchamiany jest przez profil `IIS Express` albo `https`.

Jeżeli pojawią się błędy związane z brakującymi pakietami, można uruchomić w terminalu:

```bash
dotnet restore
```

Jeżeli trzeba sprawdzić kompilację projektu z poziomu terminala, można użyć:

```bash
dotnet build
```
