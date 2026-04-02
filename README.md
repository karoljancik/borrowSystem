# Asset Borrowing System (Mini-Doména)

Jednoduché jadro výpožičného systému pre interné firemné zariadenia (laptopy, slúchadlá a pod.), postavené s dôrazom na **modernú architektúru, oddelenie zodpovedností a kvalitu kódu**.

Tento repozitár bol vypracovaný ako odpoveď na zadanie pre pozíciu **.NET Application Developer (Medior)** s cieľom demonštrovať schopnosť nielen splniť zadanie, ale doručiť "Production-Ready" kód pokrývajúci širšie softvérové štandardy.

## 🚀 Technologický Stack

- **Platforma**: .NET 10
- **Databáza**: MS SQL Server (Entity Framework Core)
- **Architektúra**: Clean Architecture, Domain-Driven Design (DDD), CQRS
- **Knižnice**: MediatR, FluentValidation, FluentAssertions, xUnit
- **UI (Bonus)**: React & Vite, servírované natívne cez hosťujúce API.
- **Orchestrácia**: Docker & Docker Compose

## 💡 Hlavné funkcie a "Medior" Vylepšenia

Nad rámec základného zadania projekt obsahuje aj prvky pre komerčnú produkciu:
1. **Zabezpečená Doména (DDD):** Zamedzenie stavu `Anemic Domain Model`. Stavy Assetov (voľný, požičaný) a rezervácií sa neriešia priamo, ale výlučne prostredníctvom zapuzdrených doménových metód (napr. `asset.Borrow()`).
2. **MediatR Pipeline Behaviors:** Vstupy z HTTP požiadaviek sú validované robustnou `FluentValidation` štruktúrou ešte predtým, než zaťažia aplikáciu a Command Handler.
3. **Štandardizovaný Error Handling:** API využíva nový .NET `IExceptionHandler` a implementuje štandard **ProblemDetails (RFC-7807)**. Výnimky sú spracované do uceleného formátu priamo pre frontend aplikácie.
4. **Unit testy:** Jadro aplikácie a business pravidlá sú overené prostredníctvom `xUnit` a testovacej knižnice `FluentAssertions`.
5. **Jednotný Docker Kontajner:** Hoci zadanie UI nevyžadovalo, pridal som jednoduchý React UI klient pre okamžitú demonštráciu (`Glassmorphism` štýl). UI sa počas buildu v Dockeri skompiluje a servíruje priamo z ASP.NET Core zložky `wwwroot` – čím odpadá starosť nasadzovať a spravovať viacero kontajnerov.

---

## 🏎️ Ako aplikáciu spustiť (Odporúčané: Docker)

Pre okamžité prezeranie funkčnosti bez zdĺhavého nastavovania lokálnej inštancie SQL Servera:

**Prerekvizity**: Docker Desktop
```bash
# Sledovanie zostavenia kontajnera s databázou a API (z buildu .NET + Reactu)
docker-compose up --build
```
> Po štarte sa aplikácia automaticky pripojí k MS SQL, vykoná EF Core Migráciu a vloží 5 testovacích assetov (tzv. "Seedování" dát pre uľahčenie počiatočného testovania).

### Prístup do aplikácií:
- **Používateľské (React) UI:** 👉 `http://localhost:8088` (Housnuté priamo z API `wwwroot`)
- **API Swagger rozhranie:** 👉 `http://localhost:8088/swagger`

## 🧪 Ako spustiť automatizované testy
Lokálna validácia doménovej vrstvy (bez závislosti na databáze):
```bash
dotnet test AssetBorrowingSystem.Tests/AssetBorrowingSystem.Tests.csproj
```

## 📖 Viac o systéme
Pre hlbšie vysvetlenie voľby jednotlivých návrhových vzorov (CQRS by MediatR, Domain-Driven princípy), prosím, pozrite si priložený súbor **[`ARCHITECTURE.md`](ARCHITECTURE.md)**.
