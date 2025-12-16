# GryfLib



## Cel aplikacji:

system do zarządzania firmową biblioteczką



## Główne funkcjonalności:
* Responsywne wyświetlanie na przeglądarkach komputerów, telefonów i tabletów. 
* Pełna lista książek z możliwością filtrowania po tytule, autorze, gatunku i dostępności
* Wyświetlanie szczegółów książki (tytuł, autor, gatunek, opis, status, kto ma książkę, rezerwacje)
* Sortowanie listy książek według różnych kryteriów
* Możliwość wypożyczania i zwracania książek przez użytkowników (z ograniczeniem zwrotu do administratora)
* Rejestrowanie kto i kiedy wypożyczył i oddał książkę
* Historia wypożyczeń książek
* Prosty i intuicyjny interfejs webowy (docelowo z możliwością wdrożenia w Dockerze, start lokalna aplikacja desktopowa .NET Avalonia)
* Zarządzanie użytkownikami z podziałem na administratora (pełne uprawnienia) i użytkowników (ograniczone do wypożyczania i przeglądania)
* Rejestracja i logowanie użytkowników oraz możliwość resetowania haseł przez administratora
* Powiadomienia e-mail o dostępności zarezerwowanych książek oraz przypomnienia o terminach zwrotu
* Ciasteczka przechowujące informacje o stanie logowania użytkownika 

## Ekrany UI

* Ekran główny
    * Lista książek sortowana według popularności ( opcjonalnie grid z okłdkami )
        * kliknięcie tytułu/okładki kieruje do szczegółów ksiązki
        * dostpność książki oznaczona kolorem
    * Okno wyszukiwania z przyciskiem "szukaj"
    * Przyciski:
        * Filtruj - drob-down menu z dostępnymi do zaznaczenia filtrami
        * Sortuj - zmiana sposobu sortowania listy książek
        * Zaloguj - przekierowuje do ekranu logowania 
    * Ala Administratora:
        * przycisk "Dodaj"
* Ekran logowania
    * Okno "login"
    * Okno "hasło"
    * Przycisk "Zaloguj"
* Ekran szczegółów książki 
    * informacje:
        * Tytuł
        * Autor
        * Gatunek
        * Krótki opis
        * Status (dostępna/wypożyczona)
        * Kto aktualnie ma książkę (jeśli jest wypożyczona)
        * Historia wypożyczeń
        * Czy jest zarezerwowana
    * przycisk "Rezerwuj"
    * przycisk "Wyporzycz" - dostępny kiedy książka jest dostępna
    * Dla Administratora:
        * przycisk "Edytuj" - zamieniający pola z informacjami w okna edycji
            * przycisk "Zapisz"
            * przysick "Usuń" 
        * przycisk "Zwrócona" - zmiania status ksiązki na dostępną w bibliotece

## User Flow

1. Użytkownik wpisuje url aplikacji 
1. Loguje się 
1. Sortuje, iltruje listę lub wyszukuje interesującą go książkę,
1. Klika w jej rekord
1. Rezerwuje/wyporzycza książkę 
1. Administrator, dodatkowo:
    * dodaje, usuwa, edytuje, zmienia status rekordów 

## Technologie

#### Frontend/UI:
.NET Avalonia
#### Backend:
.NET 
#### Baza danych:
MySQL
#### ORM:
Entity Framework Core 


## Timeline & Milestone 
 
1. Przygotowanie projektu
    * Zebranie wymagań i finalizacja specyfikacji funkcjonalnej
    * Konfiguracja środowiska programistycznego 
    * Zaprojektowanie architektury aplikacji, bazy danych i modeli ORM

2. Implementacja podstawowego MVP
    * Utworzenie bazy danych i modeli Entity Framework Core
    * Implementacja backendu (.NET) obsługującego podstawowe operacje CRUD dla książek i użytkowników
    * Stworzenie UI w Avalonia — lista książek, ekran logowania, szczegóły książki
    * Filtrowanie i sortowanie listy książek
    * Mechanizm wypożyczania i zwrotu książek 
* Obsługa sesji użytkownika (logowanie i ciasteczka)

3. Rozszerzenie funkcjonalności
    * Dodanie rezerwacji książek i historii wypożyczeń
    * Zarządzanie uprawnieniami użytkowników i administratorów
    * Powiadomienia e-mail o dostępności i terminach zwrotu
    * Testy jednostkowe i integracyjne

4. Wdrożenie i finalizacja
    * Testy końcowe i poprawki
    * Przygotowanie wersji produkcyjnej, konfiguracja Docker dla wdrożenia webowej wersji
    * Dokumentacja użytkownika i administratora