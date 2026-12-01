# Guitar Tab Reader & Tuner (.NET MAUI)

Aplikacja mobilna do czytania tabulatur gitarowych z tekstem oraz wbudowanym stroikiem, stworzona w ramach projektu z Programowania Obiektowego (.NET 11 / MAUI).

## Funkcje wersji v0.1.0
- **Model domenowy**: Struktura utworu oparta na kompozycji (`Song`, `SongSection`, `SongLine`) z pełną walidacją i hermetyzacją.
- **Abstrakcja i polimorfizmy**: Interfejs `ITabParser` oraz parser plików tekstowych (`PlainTextTabParser`).
- **Czytnik mobilny**: Ekran odczytu tabulatur z obsługą czcionki o stałej szerokości (monospace).
- **Automatyzacja (CI/CD)**: Pipeline GitHub Actions do testów jednostkowych oraz automatycznego budowania i publikowania plików `.apk` na wersjach (tagach).

## Budowanie i Testowanie
Aby uruchomić testy jednostkowe:
```bash
dotnet test GuitarTabApp.Tests/GuitarTabApp.Tests.csproj