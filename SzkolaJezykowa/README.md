# System zarządzania szkołą językową

## Opis projektu

Aplikacja desktopowa stworzona w języku C# z wykorzystaniem technologii Windows Forms. System służy do zarządzania szkołą językową i umożliwia przechowywanie oraz obsługę podstawowych informacji związanych z działalnością szkoły.

## Technologie

- C#
- .NET 10.0
- Windows Forms
- Entity Framework Core
- SQLite
- Visual Studio
- Git i GitHub

## Funkcjonalności

Aplikacja umożliwia:

- zarządzanie kursantami (dodawanie, edycja, usuwanie i wyszukiwanie),
- zarządzanie lektorami,
- zarządzanie kursami językowymi,
- zarządzanie grupami zajęciowymi,
- zarządzanie zapisami kursantów do grup,
- zarządzanie płatnościami,
- wyświetlanie podstawowych statystyk na stronie głównej.

## Struktura projektu

- **Models** – klasy reprezentujące dane systemu.
- **Data** – konfiguracja bazy danych oraz dane początkowe.
- **Forms** – formularze interfejsu użytkownika.
- **Form1.cs** – główne okno aplikacji.
- **Program.cs** – punkt wejścia aplikacji.

## Baza danych

System wykorzystuje bazę danych SQLite. Dostęp do danych realizowany jest za pomocą Entity Framework Core.

Baza danych przechowuje informacje o kursantach, lektorach, kursach, semestrach, grupach, zapisach oraz płatnościach.

## Programowanie obiektowe

W projekcie zastosowano podstawowe zasady programowania obiektowego:

- enkapsulację,
- dziedziczenie,
- abstrakcję,
- polimorfizm.

## Uruchomienie projektu

1. Otworzyć projekt `SzkolaJezykowa.sln` lub plik `SzkolaJezykowa.csproj` w Visual Studio.
2. Przywrócić wymagane pakiety NuGet.
3. Uruchomić aplikację za pomocą klawisza F5.

## Autor

Ihnatsi Niakrasau nr. albumu: 73823