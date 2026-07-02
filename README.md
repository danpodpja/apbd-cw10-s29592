# Panel użytkownika (auth demo)

## Uruchomienie

1. Connection string w `apbd-cw10/appsettings.json` — baza `ApbdCw10Auth`, tworzona automatycznie.
2. `dotnet run` w folderze `apbd-cw10` (migracje odpalają się same przy starcie, patrz `Program.cs`).
3. Adres z konsoli, np. `http://localhost:5199`.

## Użytkownik testowy / Admin

- Admin seedowany automatycznie przy starcie (`Data/DbSeeder.cs`).
- Login: `admin@example.com`
- Hasło: `Admin@12345` (tylko lokalnie, przykładowe)
- Zwykłego użytkownika zakładacie przez `/Account/Register` — dostaje rolę `User`.

## Gdzie co jest

- Hashowanie haseł: `Services/PasswordHasher.cs` (BCrypt, hash + verify).
- Logowanie / rejestracja / wylogowanie: `Controllers/AccountController.cs`.
- Konfiguracja uwierzytelniania (cookie auth): `Program.cs`, sekcja `AddAuthentication().AddCookie(...)`.
- Model danych: `Models/AppUser.cs`, `Models/UserNote.cs`, kontekst w `Data/AppDbContext.cs`.

## Akcje zabezpieczone przez [Authorize]

- `DashboardController` — cały kontroler `[Authorize]` (notatki tylko dla zalogowanych, filtrowane po `AppUserId`).
- `AdminController` — cały kontroler `[Authorize(Roles = "Admin")]`.
- `AccountController` — bez `[Authorize]`, publiczny (rejestracja/logowanie muszą być dostępne).

## Pytania

**Dlaczego nie wolno przechowywać haseł w postaci jawnej?**
Wyciek bazy = wyciek wszystkich haseł od razu.

**Dlaczego sam SHA-256 nie jest dobrym wyborem do haseł?**
Za szybki, łatwy brute-force / tęczowe tablice. Brak wbudowanej soli.

**Po co używa się soli?**
Żeby to samo hasło u dwóch userów dawało różny hash, blokuje tęczowe tablice.

**Czym różni się sól od pieprzu?**
Sól jest per-user i trzymana w bazie obok hasha. Pieprz jest wspólny dla całej appki i trzymany poza bazą (np. w konfiguracji/user secrets).

**Czym różni się uwierzytelnienie od autoryzacji?**
Uwierzytelnienie = kim jesteś (login). Autoryzacja = co ci wolno (rola/uprawnienia).

**Dlaczego ukrycie linku w widoku nie wystarcza jako zabezpieczenie?**
Link ukryty w UI nie blokuje wejścia na URL bezpośrednio. Zabezpieczenie musi być na kontrolerze/akcji, nie w widoku.

**Dlaczego komunikat „nie ma takiego użytkownika” przy logowaniu może być problemem?**
Pozwala wychwytywać, które maile są zarejestrowane (user enumeration).
