# Mini Helpdesk

Prosta aplikacja ASP.NET Core MVC do obsługi zgłoszeń (tickets), zbudowana na potrzeby ćwiczeń 7 z APBD.

## Jak uruchomić aplikację

Wymagania: .NET SDK 8.0+

```
cd MiniHelpdesk.Web
dotnet run
```

Aplikacja domyślnie uruchamia się pod adresem `https://localhost:5001` (lub `http://localhost:5000`).  
Baza danych SQLite (`helpdesk.db`) jest tworzona automatycznie przy pierwszym uruchomieniu.

## Jak uruchomić testy

```
cd MiniHelpdesk.Tests
dotnet test
```

lub z poziomu katalogu głównego:

```
dotnet test MiniHelpdesk.sln
```

## Baza danych

Projekt używa SQLite przez Entity Framework Core 8.  
Plik bazy: `MiniHelpdesk.Web/helpdesk.db` - tworzony przez `db.Database.EnsureCreated()` przy starcie aplikacji.  
Nie ma potrzeby uruchamiania migracji.

## Gdzie jest middleware

Plik: `MiniHelpdesk.Web/Middleware/RequestTimingMiddleware.cs`


## Gdzie jest transakcja

Plik: `MiniHelpdesk.Web/Services/TicketService.cs`, metoda `CreateTicketWithCommentAsync`


## Gdzie są testy

Plik: `MiniHelpdesk.Tests/TicketServiceTests.cs`

6 testów jednostkowych dla warstwy `TicketService`, korzystających z `FakeTicketRepository` (in-memory, bez EF Core / bazy danych):

## Pytania do README

1. Dlaczego kolejność middleware w `Program.cs` ma znaczenie?

Middleware tworzy pipeline - każde żądanie przechodzi przez kolejne komponenty w kolejności ich rejestracji (i odpowiedź wraca w odwrotnej kolejności). Jeśli `UseRouting` jest przed `UseAuthorization`, autoryzacja wie do której akcji idzie żądanie. Jeśli dodamy middleware logujący po `UseStaticFiles`, requesty do plików statycznych nie będą logowane. Złe ustawienie kolejności może oznaczać np. dostęp do chronionych zasobów bez sprawdzenia autoryzacji.

2. Czym różni się `app.Use` od `app.Run`?

- `app.Use` dodaje middleware, który po zakończeniu swojej pracy wywołuje `next(context)` - przekazuje żądanie dalej w pipeline.
- `app.Run` dodaje middleware terminalny, który nie wywołuje `next` - zatrzymuje pipeline i sam generuje odpowiedź. Wszystkie middleware zarejestrowane po `app.Run` są martwe (nigdy nie zostaną wywołane).

3. Dlaczego kontroler nie powinien zawierać całej logiki aplikacji?

Kontroler odpowiada za obsługę HTTP - parsowanie żądania i wybór widoku/odpowiedzi. Jeśli wepchniemy do niego logikę biznesową, staje się trudny do testowania (wymaga środowiska HTTP), niemożliwy do ponownego użycia (np. z poziomu CLI), i narusza zasadę Single Responsibility. Wydzielenie logiki do Service pozwala testować reguły biznesowe w izolacji, bez uruchamiania serwera.

4. Co daje test jednostkowy warstwy Service?

Test jednostkowy Service sprawdza reguły biznesowe (walidacje, zmiany stanu) niezależnie od bazy danych i HTTP. Używamy `FakeRepository` zamiast prawdziwego EF Core - testy są szybkie (milisekundy) i deterministyczne. Dzięki temu możemy pewnie refaktoryzować infrastrukturę (zmienić bazę z SQLite na SQL Server) bez ryzyka, że zepsujemy logikę biznesową.

5. Co powinno się stać, jeśli zapis zgłoszenia się uda, ale zapis komentarza zakończy się błędem?

Cała operacja powinna zostać wycofana - transakcja gwarantuje atomowość. `RollbackAsync()` w bloku `catch` cofa zapis zgłoszenia, mimo że ten sam `SaveChangesAsync` się powiódł. W bazie nie zostaje ani zgłoszenie, ani komentarz. Użytkownik widzi ogólny komunikat o błędzie (bez stack trace) i może spróbować ponownie.
