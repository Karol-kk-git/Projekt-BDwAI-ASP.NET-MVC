# Wypożyczalnia gier planszowych

Instalacja i Konfiguracja
Wymagania:
---

-SDK .NET Core 6.0 lub nowszy.

-Baza danych SQLite.

-Entity Framework Core CLI.



Kroki i instalacje

-Pobierz repozytorium na dysk.

-Wykonaj migracje bazy danych, aby utworzyć tabele używając basha.

dotnet ef database update

dotnet run



Użytkownicy
-Administrator - email:"test2@o2.pl" hasło: "Qweasdzxc123!"

-Uzytkownik - email:"test3@o2.pl" hasło: "Qweasdzxc123!"



Punkt widzenia użytkownika:

-Katalog gier: Przeglądanie dostępnych tytułów wraz z informacją o gatunku i liczbie graczy.

-System wypożyczeń: Możliwość wypożyczenia gry na określoną liczbę dni, bezpośrednio z listy gier.

-Informacja zwrotna: Po wypożyczeniu użytkownik widzi zielony status informujący o czasie trwania wypożyczenia.



Punkt widzenia administratora:

-Zarządzanie (CRUD): Dodawanie nowych gier, edytowanie ich parametrów (w tym zmiana kategorii) oraz usuwanie pozycji z katalogu.

\-Autoryzacja: Akcje krytyczne (Edytuj/Usuń/Dodaj) są zabezpieczone i widoczne wyłącznie dla osób z rolą Admina.



Struktura Bazy Danych

Aplikacja wykorzystuje 4 powiązane encje

-Games: Przechowuje dane o grach planszowych.

-Genres: Służy jako słownik gatunków.

\-Rentals: Rejestruje historię wypożyczeń.

-AspNetUsers: Tabela systemowa Identity zarządzająca użytkownikami.

