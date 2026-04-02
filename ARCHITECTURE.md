# Architektonické rozhodnutia – Asset Borrowing System

Táto sekcia detailne popisuje technické zámery a zdôvodňuje použitie vybraných architektonických vzorov pre účely tohto mini-doménového výpožičného systému.

## 1. Clean Architecture (Rozdelenie do Vrstiev)

Systém nie je písaný ako "monolitický CRUD", ale je prísne delený podľa miery závislosti na 4 hlavné projekty.

*   **`AssetBorrowingSystem.Domain` (Jadro/Core):** 
    Srdce aplikácie. Nemá absolútne žiadne závislosti na NuGet balíčkoch (okrem fundamentálneho .NET). Entity (napríklad `Asset`, `Loan`) nenesú žiadne `[Table]` alebo `[Column]` atribúty spájané s Entity Frameworkom. Táto vrstva implementuje všetky business obmedzenia priamo do tried. Modifikácia atribútov prebieha *výlučne* formou volania metód, čím si doména chráni svoj povolený stav a nedovoľuje aplikačnej vrstve robiť nelogické kombinácie (napríklad vrátiť zariadenie, ktoré je voľné - vyhadzuje `DomainException`).
*   **`AssetBorrowingSystem.Application`:** 
    Závisí iba nad Doménou. Obsahuje Use-Casy, rozhrania repozitárov a validáciu.
*   **`AssetBorrowingSystem.Infrastructure`:** 
    Implementačná vrstva pre prístup k dátam. Tu leží konnfigurácia pre Repozitár Pattern a "Unit Of Work" používajúc **Entity Framework Core 10** s providerom previazaným na SQL Server.
*   **`AssetBorrowingSystem.Api` (Presentation):** 
    RESTful vrstva obohatená o stiahnutý React (ClientApp) a obsluhu dopytov, ktorá sa stará len o "Entry" a "Exit" bod bez akejkoľvek vedomky o tom, aká databáza funguje v pozadí.

## 2. CQRS pomocou knižnice MediatR

Pre aplikačnú vrstvu som zvolil masívne adoptovaný knižničný vzor (MediatR), čo rieši typický nezdravý jav – `God Classes` (napríklad `AssetService` so 100 metódami a 15 injektovanými repozitármi).

*   **Commands:** Meniace a ukladacie úkony (Vypožičanie, Tvorba)
*   **Queries:** Iba získavanie výstupných dát (Get Active Loans)

Vybraný pattern zabezpečuje extrémne malú zodpovednosť `Controllerov`. Kontrolér iba potvrdzuje `_mediator.Send(Command)` a Handler si vie sám vyriešiť celý tok údajov. Ak kedykoľvek v budúcnosti pristúpi iná prezentačná vrstva (napríklad Worker, gRPC, Console CLI), bude môcť použiť tú istú Logiku iba poslaním "Commandu".

## 3. Validačná Pipeline (FluentValidation)

Zámerom bolo nevyhádzať obyčajné validačné (IF-Else) bloky do každého Handlera. Pomocou implementácie `IPipelineBehavior<TRequest, TResponse>` z knižnice MediatR sa celosystémovo overuje každý požiadavok cez špecifikovania vo **FluentValidation** (`CheckoutAssetCommandValidator`).
Ak nastane chyba v parametri (napríklad zlý Dátum splatnosti), proces zlyhá *ešte predtým* ako naštartuje transakcií na databázu alebo zaťaží logické stredisko, čo prináša vysoký výkon i bezpečnosť (Fail-fast prístup).

## 4. ProblemDetails Štandard (RFC 7807)

Každá chybová hláška (Validácia z FluentValidation alebo vnútorný omyl z `DomainException`) sa zachytí vo vlastne navrhnutom `GlobalExceptionHandler` (nové rozhranie v prostredí .NET 8 / .NET 10).
Systém následne generuje odpoveď s presným ProblemDetails JSON formátom, spĺňajúc štrukturálnu špecifikáciu RFC. Takýto výsledok je pripravený v komerčnej praxi pre akýhokoľvek vonkajšieho FE klienta.

## 5. Automatizované Testovanie domény

`AssetBorrowingSystem.Tests` overuje logiku v izolovanom prostredí prostredníctvom xUnit. Zatiaľčo pri jednoduchých štandardoch zvyknú uchádzači dodávať iba funkčnú zložku s jedným skriptom, pridanie testovacej infraštruktúry (využitím moderného vyjadrovania `FluentAssertions`) potvrdzuje návyky potrebné pre udržateľný Enterprise systém. Pripojenie databázy v týchto testoch zámerne chýba na ilustrovanie presného zmyslu slovného spojenia "Unit Testing" nad DDD zapuzdrením.
