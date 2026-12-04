# Origin Fruit Shop

A small fruit sales calculator: it prices orders of fruit sold by weight or by item, applies rule-based discounts, and handles prices that change over time, whether planned (a cherry season) or sudden (a storm that sends bananas to $8.99 per kg).

All prices are in Australian dollars.

## Build, run and test

You need the **.NET 10 SDK** (10.0.200 or later; `global.json` rolls forward to newer 10.0 feature bands).

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/Origin.FruitShop.ConsoleApp
```

Coverage:

```bash
dotnet test --collect:"XPlat Code Coverage"
```

The shop time zone defaults to `Australia/Sydney` and can be overridden, for example:

```bash
dotnet run --project src/Origin.FruitShop.ConsoleApp -- --Shop:TimeZoneId=Australia/Perth
```

An unknown time zone stops the application at start-up.

### Seed data

| Fruit               | Base price | Pricing method | Discount                              |
|---------------------|-----------:|----------------|---------------------------------------|
| Apple               |      $2.00 | Per kg         | None                                  |
| Banana              |      $0.30 | Per item       | None                                  |
| Orange              |      $4.99 | Per kg         | 9% off when weight is more than 3kg   |
| Cherry              |      $5.00 | Per kg         | 10% off when weight is 2kg or more    |
| Strawberry (punnet) |      $4.00 | Per item       | Multi-buy: every 2 punnets for $7.00  |

All seed prices are open ended from 1 January 2026.

## Sample session

The menu:

```text
=== Fruit Shop ===
1. New order
2. Change a fruit price
3. View price history
4. Add a new fruit
5. Quit
Choose an option: 1

1. Apple, $2.00 per kg
2. Banana, $0.30 per item
3. Cherry, $5.00 per kg
4. Orange, $4.99 per kg
5. Strawberry (punnet), $4.00 per item
Fruit number, 'done' to finish or 'cancel': 1
Weight in kg: 1.5
Added 1.5 kg of Apple.
...
Fruit number, 'done' to finish or 'cancel': done
```

The receipt for 1.5kg of apples, 6 bananas and 2.5kg of cherries:

```text
--- Receipt ---
Pricing date: Thursday 3 December 2026

Apple
  1.5 kg @ $2.00 per kg                               $3.00
  Line total                                          $3.00
Banana
  6 item(s) @ $0.30 per item                          $1.80
  Line total                                          $1.80
Cherry
  2.5 kg @ $5.00 per kg                              $12.50
  10% off for quantities of 2 or more                -$1.25
  Line total                                         $11.25

TOTAL                                                $16.05
```

At any prompt `cancel` abandons the current order, price change or new fruit.

### Adding a fruit

Menu option 4 asks for:

```text
Choose an option: 4
Name of the new fruit (or 'cancel'): Mango
Price in AUD: 2.50
1. per kg
2. per item
Pricing method number: 2
Effective from (d/m/yyyy, Enter for today 03/12/2026):
Add a discount? (y/n): y
1. Percentage off
2. Multi-buy
Discount type number: 1
Discount applies from this quantity (kg or items, inclusive): 3
Percentage off: 10
Mango: $2.50 per item from 03/12/2026, 10% off for quantities of 3 or more
Save this fruit? (y/n): y
Mango added.
```

A multi-buy is offered only for a fruit priced per item (and not free). It asks for the number of items in a bundle and the bundle price, which must be less than buying them singly:

```text
Discount type number: 2
Number of items in a bundle: 2
Price for the bundle in AUD: 4.00
Mango: $2.50 per item from 03/12/2026, 2 for $4.00
```

For other fruit the discount type is not asked, and the percentage questions follow directly.

A name that is already sold is reported straight away and asked again. A fruit with a future start date appears in the price menus at once, but can only be ordered from that date.

## Worked example: cherry season and banana storm

Both are entered through menu option 2 as data. No code changes and no deployment.

> The menu only accepts start dates of **today or later**, so the dates below work when run before they arrive. Run later, substitute future dates. The exact 2026 dates are covered by automated tests using a fake clock.

### Banana storm

| Prompt              | Monday change | Wednesday change |
|---------------------|---------------|------------------|
| Fruit               | 2 (Banana)    | 2 (Banana)       |
| New price           | 3.99          | 8.99             |
| Pricing method      | 1 (per kg)    | 1 (per kg)       |
| Effective from      | 7/12/2026     | 9/12/2026        |
| Ends on             | *(Enter)*     | *(Enter)*        |
| Reason              | Market price  | Storm shortage   |
| Confirm             | y             | y                |

View price history (option 3) then shows:

```text
Price history for Banana
  From        Until       Price             Reason
* 01/01/2026  open        $0.30 per item    Baseline price
  07/12/2026  open        $3.99 per kg      Market price
  09/12/2026  open        $8.99 per kg      Storm shortage
* in effect today (03/12/2026). 'Until' dates are exclusive.
```

| Pricing date            | Banana price   | 1.5kg                    |
|-------------------------|----------------|--------------------------|
| Sunday 6 December       | $0.30 per item | rejected (whole items only) |
| Monday 7, Tuesday 8     | $3.99 per kg   | $5.985, rounded to $5.99 |
| Wednesday 9 onwards     | $8.99 per kg   | $13.485, rounded to $13.49 |

### Cherry season

Record $9.00 per kg, effective from 1/12/2026, **ends on 11/12/2026**, reason "Cherry season launch".

| Pricing date          | Cherry price | 2kg after the 10% discount |
|-----------------------|-------------:|---------------------------:|
| 30 November           |        $5.00 |                      $9.00 |
| 1 to 10 December      |        $9.00 |                     $16.20 |
| 11 December onwards   |        $5.00 |                      $9.00 |

The end date is exclusive, so "10 days from 1 December" ends *on* 11 December. When it passes, the open-ended $5.00 baseline applies again with nothing to undo.

## Code style

`.editorconfig` is enforced by the build, and warnings are errors. File-scoped namespaces, `using` directives outside the namespace, braces on every block, the naming conventions and `var` for initialised locals all fail the build if broken.

## Architecture

Three source projects. Dependencies point inwards only.

```text
Origin.FruitShop.ConsoleApp  ──►  Origin.FruitShop.Infrastructure  ──►  Origin.FruitShop.Core
            └──────────────────────────────────────────────────────────────────►┘
```

- **Core**: domain model, pricing rules, application services and the repository interfaces. References only three small `Microsoft.Extensions.*` packages (dependency injection abstractions, options and logging abstractions).
- **Infrastructure**: implements the repository interfaces in memory and holds the seed data.
- **ConsoleApp**: the only composition root. Menu commands, console IO and formatting.

| Namespace (`Origin.FruitShop.`)        | Contents |
|----------------------------------------|----------|
| `Core.Common`                          | `Money`, `FruitShopException` and derived exceptions |
| `Core.Catalogue`                       | `FruitDefinition`, `DiscountRuleDefinition`, `FruitName`, `IFruitRepository`, `IFruitWriter` |
| `Core.Pricing`                         | `IPricingStrategy`, strategies, providers, `PricingStrategyFactory` |
| `Core.Pricing.Discounts`               | `PricingStrategyDecorator`, `QuantityThresholdDiscountDecorator`, `MultiBuyDiscountDecorator` |
| `Core.Pricing.Schedules`               | `FruitPrice`, `PriceSchedule`, price reader/writer, `PricingCalendar`, `ShopOptions` |
| `Core.Orders`                          | `Order`, `OrderBuilder`, `OrderPricingService` |
| `Core.Administration`                  | `PriceAdministrationService`, `FruitAdministrationService` |
| `Core.DependencyInjection`             | `AddFruitShopCore` |
| `Infrastructure.Persistence.InMemory`  | `InMemoryFruitRepository`, `InMemoryFruitPriceStore`, `SeedData` |
| `Infrastructure.DependencyInjection`   | `AddFruitShopInMemoryPersistence` |
| `ConsoleApp.Commands`                  | `IMenuCommand`, `MainMenu` and one class per option |
| `ConsoleApp.IO`                        | `IConsoleIo`, prompting and parsing |
| `ConsoleApp.Formatting`                | Receipt and price history formatters |

### How an order is priced

1. `OrderPricingService` resolves the pricing date **once** for the whole order.
2. It batch-loads the fruit and their `PriceSchedule`s.
3. Each schedule returns the `FruitPrice` in effect on that date.
4. `PricingStrategyFactory` builds the base strategy for that price's method and wraps it in a decorator for each of the fruit's discount rules.
5. The line total is rounded with `Money.RoundToCents()`; the grand total is the sum of the rounded lines.

## Class diagram

```mermaid
classDiagram
    class IPricingStrategy {
        <<interface>>
        +Calculate(quantity) PriceResult
    }
    class PerKgPricingStrategy
    class PerItemPricingStrategy
    class PricingStrategyDecorator {
        <<abstract>>
        #Inner IPricingStrategy
    }
    class QuantityThresholdDiscountDecorator
    class MultiBuyDiscountDecorator

    IPricingStrategy <|.. PerKgPricingStrategy
    IPricingStrategy <|.. PerItemPricingStrategy
    IPricingStrategy <|.. PricingStrategyDecorator
    PricingStrategyDecorator o-- IPricingStrategy : wraps
    PricingStrategyDecorator <|-- QuantityThresholdDiscountDecorator
    PricingStrategyDecorator <|-- MultiBuyDiscountDecorator

    class IPricingStrategyFactory {
        <<interface>>
        +Create(fruit, price) IPricingStrategy
    }
    class PricingStrategyFactory
    class IBasePricingStrategyProvider {
        <<interface>>
    }
    class IDiscountDecoratorProvider {
        <<interface>>
    }
    IPricingStrategyFactory <|.. PricingStrategyFactory
    PricingStrategyFactory o-- IBasePricingStrategyProvider
    PricingStrategyFactory o-- IDiscountDecoratorProvider

    class OrderPricingService
    class IFruitRepository {
        <<interface>>
    }
    class IFruitPriceReader {
        <<interface>>
    }
    class IFruitPriceWriter {
        <<interface>>
    }
    class IPricingCalendar {
        <<interface>>
    }
    OrderPricingService --> IFruitRepository
    OrderPricingService --> IFruitPriceReader
    OrderPricingService --> IPricingStrategyFactory
    OrderPricingService --> IPricingCalendar

    class PriceAdministrationService
    PriceAdministrationService --> IFruitRepository
    PriceAdministrationService --> IFruitPriceWriter
    PriceAdministrationService --> IPricingCalendar

    class PriceSchedule {
        +GetEffectivePrice(date) FruitPrice
        +Add(entry) PriceSchedule
    }
    class FruitPrice
    class FruitDefinition
    class DiscountRuleDefinition
    PriceSchedule o-- FruitPrice
    FruitDefinition o-- DiscountRuleDefinition
    IFruitPriceReader ..> PriceSchedule

    class FruitAdministrationService
    class IFruitWriter {
        <<interface>>
    }
    FruitAdministrationService --> IFruitRepository
    FruitAdministrationService --> IFruitWriter
    FruitAdministrationService --> IFruitPriceWriter
    FruitAdministrationService --> IPricingCalendar

    class InMemoryFruitPriceStore
    class InMemoryFruitRepository
    IFruitPriceReader <|.. InMemoryFruitPriceStore
    IFruitPriceWriter <|.. InMemoryFruitPriceStore
    IFruitRepository <|.. InMemoryFruitRepository
    IFruitWriter <|.. InMemoryFruitRepository
```

## Design decisions

**Money and rounding.** `Money` is a `readonly record struct` over `decimal`. The rounding policy (two places, midpoints away from zero) is defined only in `Money.RoundToCents()`. Prices and subtotals stay unrounded during calculation; each order line is rounded once, and the grand total is the sum of rounded lines so the receipt always adds up. For example, two lines of $5.985 total $11.98, not $11.97. Discount amounts are also rounded with the same method, so the discount printed on the receipt is exactly the discount taken.

**The discount threshold is inclusive.** The brief says cherries are discounted for "more than 2kg". I have deliberately read this as "2kg or more". The threshold, percentage and `Inclusive` flag are all seed data, so switching to a strict "more than" is a one-value change.

**Prices are effective-dated data.** A fruit has no price property. Each `FruitPrice` has an `EffectiveFrom` (inclusive), an optional `EffectiveTo` (exclusive), a base price, a pricing method and a reason. Because the method travels with the price, bananas can move from per item to per kg on a given day.

**The resolution rule lives in `PriceSchedule`.** Of the entries covering a date, the latest `EffectiveFrom` wins. This one rule handles a temporary premium over a baseline and a permanent change that supersedes it, and no repository implementation has to repeat it.

**History is append only.** Nothing is edited or deleted, so a past order can be re-priced and audited. A fruit cannot have two entries with the same start date. The trade-off is that a mistake saved today cannot be corrected with another entry starting today (see future improvements).

**The pricing date is resolved once per order**, so an order placed around midnight cannot mix two days' prices. The console fixes the date when the order starts, so the receipt matches the price list the customer saw.

**The business day is Sydney's.** `PricingCalendar` takes the current instant (UTC) from `TimeProvider` and converts it to a `DateOnly` in the shop time zone, including daylight saving. 13:30 UTC on 8 December 2026 is already 9 December in Sydney. Nothing reads `DateTime.Now`.

**Prices and totals are zero or more.** A unit price must be $0.00 or greater and in whole cents, so negative prices and values such as 3.999 are rejected, and the displayed price always matches the charged price. A discount is capped at the running total, so no line or order total can go below $0.00. A total can be exactly $0.00: a free fruit, an empty order, a 100% discount, or a weight so small it rounds to nothing (there is no minimum sale weight).

**Very large numbers fail safely.** Amounts and quantities are `decimal`, whose limit (about 7.9 × 10^28) is far below that of `double` but exact for money.

| What the user types | What happens |
|---------------------|--------------|
| A number beyond the `decimal` limit (including one too big for a `double`), `Infinity`, `NaN` or `1e309` | Not accepted; the prompt is repeated |
| A menu or list number too big for an integer | Reported as not an option; the prompt is repeated |
| A quantity or price that fits but overflows when multiplied or added | `AmountTooLargeException`; a friendly message and back to the menu |
| Two quantities for one fruit that overflow when merged | `InvalidQuantityException`; a friendly message and back to the menu |

`Money` translates arithmetic overflow into the domain exception in one place. No business maximum for price or quantity is imposed, because the brief does not define one (see future improvements).

**Duplicate fruit names.** `FruitName` holds the one definition of "the same fruit": names are compared ignoring case and extra spaces, and a regular plural (`s`, `es` after o, s, x, z, ch or sh, and `y` to `ies`) counts as a duplicate. The console checks as soon as the name is typed, the service checks again, and the repository repeats the check inside its lock so two additions at once cannot both succeed.

**Adding a fruit is two writes.** Everything is validated first, then the fruit is saved, then its first price. The second write ignores cancellation so the two are not separated. With a database they would share one transaction.

**Past dates.** An order may carry an explicit past pricing date (for audit re-pricing). A price change may not start in the past.

**Empty orders** price to a zero total rather than throwing: a total of nothing is a valid answer, and the caller decides whether an empty order makes sense.

**Async and batch repository methods.** The interfaces are async and accept a `CancellationToken` so a database can be dropped in without changing callers. `GetByNamesAsync` and `GetSchedulesAsync` avoid one query per order line.

**DI lifetimes.** Everything is a singleton. Services, providers, formatters and commands are stateless; the in-memory stores must be singletons because they *are* the data, and each store instance serves both its reading and writing interfaces. `MenuSession` holds the single exit flag for the one console session. With a real database the repositories and the services that use them would become scoped. The container is built with `ValidateOnBuild` and `ValidateScopes`.

**Error handling.** Invalid user input is checked and re-prompted in the console without exceptions. Domain exceptions (all derived from `FruitShopException`) signal broken rules, and `MainMenu` turns them into friendly messages at the command boundary. Anything unexpected is logged and reported without ending the session.

**In-memory storage.** It keeps the test focused on design. `PriceSchedule` is immutable and the store validates and appends inside one lock. To move to EF Core and SQL Server:

- implement the same four interfaces in `Infrastructure`, loading rows and building `PriceSchedule` from them;
- enforce the duplicate-start rule with a unique index on `(FruitId, EffectiveFrom)`, since an in-process lock does not span instances;
- keep `FruitPrice` as the business-time history (when a price applies). SQL Server temporal tables record system time (when a row changed), which complements it for audit but does not replace it.

## Patterns

| Pattern | Classes | Why, and the trade-off |
|---------|---------|------------------------|
| **Strategy** | `IPricingStrategy`, `PerKgPricingStrategy`, `PerItemPricingStrategy` | Each pricing model owns its calculation and quantity rules. More types than a `switch`, but a new model does not disturb existing ones. |
| **Decorator** | `PricingStrategyDecorator`, `QuantityThresholdDiscountDecorator`, `MultiBuyDiscountDecorator` | Discounts wrap any strategy and stack. Order matters: each discount applies to the running total. |
| **Factory** | `PricingStrategyFactory`, `IBasePricingStrategyProvider`, `IDiscountDecoratorProvider` | One place assembles the chain. Providers are indexed once and duplicates fail fast. |
| **Repository** | `IFruitRepository`, `IFruitWriter`, `IFruitPriceReader`, `IFruitPriceWriter`, in-memory implementations | Core does not know where data lives. |
| **Command** | `IMenuCommand`, `NewOrderCommand`, `ChangePriceCommand`, `ViewPriceHistoryCommand`, `AddFruitCommand`, `QuitCommand`, `MainMenu` | A new menu option is a new class; the menu is unchanged. |
| **Effectivity (temporal property)** | `FruitPrice`, `PriceSchedule`, `PricingCalendar` | Martin Fowler's pattern: a value that is true for a period. History is explicit and queryable. |
| **Dependency Injection** | `AddFruitShopCore`, `AddFruitShopInMemoryPersistence`, `FruitShopHost` | Wiring in one place; everything is substitutable in tests. |

**Why are discounts decorators rather than more strategies?** A discount is not an alternative way to price; it modifies whatever price applies. Making `DiscountedPerKg`, `DiscountedPerItem` and so on multiplies classes with every new combination. A decorator works over all of them, including a price that changed unit yesterday.

**Why are seasonal and market prices data rather than decorators?** A storm does not wait for a release. A shortage price must be enterable by the shop, kept in history and auditable. Decorators are for *rules* (which need code); a new price is just a new *value*.

**The honest limit of Open/Closed here.** Adding a pricing method or discount type still means adding a value to the `PricingMethod` or `DiscountType` enum, and a new method needs its console wording in `PricingMethodText`. Enums give compile-time safety and readable data, and these are one-line edits. If types had to be added by plug-in without recompiling Core, I would replace the enums with string keys.

## SOLID

| Principle | Where |
|-----------|-------|
| **Single Responsibility** | `Money` owns rounding; `PriceSchedule` owns date resolution; `PricingCalendar` owns time zones; `OrderPricingService` only orchestrates; formatters format and `IConsoleIo` does IO; `OrderBuilder` owns line merging. |
| **Open/Closed** | The factory takes providers by injection; `MainMenu` takes commands by injection. |
| **Liskov Substitution** | Decorated strategies reject the same quantities, never go negative and never discount more than the subtotal. `PricingStrategyContractTests` runs the same assertions against all three. |
| **Interface Segregation** | Reading and writing are separate interfaces for both fruit and prices; order pricing cannot write either. |
| **Dependency Inversion** | Core defines the interfaces; Infrastructure implements them; services depend on `TimeProvider`, not the system clock. |

## Extension guide

### Add a new fruit (no code change)

Use menu option 4. No code change or rebuild is needed. Because the store is in memory, a fruit added this way is lost when the application exits.

To make a fruit part of the starting catalogue, add a `FruitDefinition` row to `SeedData.Fruit` and a `FruitPrice` entry to `SeedData.Prices`, then rebuild. `InMemoryFruitRepositoryTests` asserts the exact seed list, so update it too.

### Change a price for a season or a shortage (data only)

Use menu option 2. Give an end date for a temporary price (a season launch); leave it blank for a price that stays until superseded (a market change).

### Add a per-fruit discount, for example a bulk discount

Say "$5 off every 10kg".

1. Add `BulkAmountOff` to `DiscountType`, and extend `DiscountRuleDefinition` if the rule needs a new parameter (an amount off).
2. Write `BulkAmountOffDecorator : PricingStrategyDecorator`. Call `Inner.Calculate(quantity)` first (which validates), cap the discount at `result.Total`, and return `result.WithDiscount(...)`.
3. Write `BulkAmountOffDecoratorProvider : IDiscountDecoratorProvider`.
4. Register it in `AddFruitShopCore`:
   `services.TryAddEnumerable(ServiceDescriptor.Singleton<IDiscountDecoratorProvider, BulkAmountOffDecoratorProvider>());`
5. Attach a rule to the fruit in `SeedData`.
6. Add tests, including a subclass of `PricingStrategyContractTests`.

The factory is not edited.

### Add a time-boxed promotion, for example 20% off cherries this weekend

This is a *discount* with a date window, not a new price: the base price is unchanged, the receipt shows the saving, and it follows the shelf price if that moves mid-promotion. A seasonal price replaces the base price and shows no saving.

1. Add `DatedPromotion` to `DiscountType`, and `StartsOn` / `EndsOn` to the rule.
2. The decorator needs the order's pricing date. Pass it in: change `IDiscountDecoratorProvider.Decorate` to accept it, and have the factory pass a date from `Create(fruit, price, pricingDate)`. This is a deliberate, one-off signature change. Do **not** read the clock inside the decorator, or re-pricing a past order would give a different answer.
3. Write `DatedPromotionDecorator` that applies the percentage only when the pricing date is inside the window.
4. Add its provider and registration, plus tests at both window edges.

If promotions had to be created without a release, store them as effective-dated data behind their own repository, in the same way as prices.

### Add a pricing model, for example per bunch

1. Add `PerBunch` to `PricingMethod`.
2. Write `PerBunchPricingStrategy` (whole numbers only) and `PerBunchPricingStrategyProvider`.
3. Register the provider in `AddFruitShopCore`.
4. Add its wording to `PricingMethodText` in the console.
5. Add strategy tests and a contract test subclass.
6. Move a fruit to per bunch through menu option 2.

### Add loyalty pricing

Loyalty is about **who is buying** and the **whole order**, so it should not be a per-fruit decorator: fruit strategies know nothing about customers, and "5% off orders over $50" cannot be decided one line at a time. Sketch:

```csharp
public interface IOrderDiscount
{
    AppliedDiscount? Evaluate(OrderPriceResult priced, Customer customer);
}
```

1. Add an optional customer reference to `Order`.
2. After line pricing, `OrderPricingService` runs an ordered pipeline of `IOrderDiscount` services, each seeing the running total.
3. `OrderPriceResult` gains order-level discounts, and `Total` subtracts them (never below zero).
4. `ReceiptFormatter` prints them above the total.
5. Register each discount in DI, and decide explicitly whether it stacks with per-fruit discounts.

### Add a menu option

1. Write a class implementing `IMenuCommand` with an unused `Key`.
2. Register it in `FruitShopHost.AddFruitShopConsole`:
   `services.TryAddEnumerable(ServiceDescriptor.Singleton<IMenuCommand, StockTakeCommand>());`

`MainMenu` is not edited. (`QuitCommand` uses key 5; renumber it if you want Quit to stay last.)

## Testing

xUnit with its built-in `Assert`, NSubstitute for fakes and `FakeTimeProvider` for time. Tests use Arrange, Act, Assert and are named `MethodName_Scenario_ExpectedResult`.

- **Unit tests** for `Money`, each strategy, the decorator (including 1.99kg, exactly 2kg, 2.5kg, exclusive rules and stacking), the factory, `PriceSchedule`, `PricingCalendar`, `OrderBuilder`, `FruitName` and the application services.
- **Contract tests**: `PricingStrategyContractTests` is run against per kg, per item and a decorated strategy.
- **Scenario tests** for the cherry season and banana storm, dated exactly as described above.
- **Boundary and safety tests**: prices at, below and just above zero (free is allowed, negative is not); totals never negative; numbers beyond the `double` and `decimal` limits typed into the running console; and overflow in `Money`, strategies, discounts, order merging and grand totals.
- **Decimal test data** is supplied through `TheoryData<...>` with `[MemberData]`, since `decimal` cannot be used in `[InlineData]`.
- **Deterministic time**: nothing depends on the real clock, so the Sydney midnight boundary is tested precisely.
- **Repository tests** include concurrent writes.
- **Console tests** drive the real services with a scripted `IConsoleIo`.
- **A composition test** builds the real host with container validation on and resolves the main services.

## Assumptions

### Locale, currency and time

- **Australian English culture (`en-AU`)** is used to format and read numbers, money and dates. It is fixed and does not follow the machine's regional settings.
- **Australian dollars only.** There is no currency conversion or choice of currency.
- **Effectivity dates use an Australian time zone**, `Australia/Sydney` by default, including daylight saving. It can be overridden (for example `Australia/Perth`); the application accepts any time zone the machine recognises and does not check that it is Australian.
- **Prices change by whole days.** There are no time-of-day price changes. The start date is inclusive and the end date is exclusive.
- Dates are typed as `d/m/yyyy` or `yyyy-MM-dd`. Numbers are typed with a decimal point and no thousands separators; a price may start with `$`.

### Messages

- **Messages are hard coded** in the classes that use them, in English. They are not loaded from a database, resource file or other central file, so changing or translating one means a code change.

### Prices

- **Prices are never negative**: $0.00 (free) or greater.
- **Prices have at most two decimal places.** A fraction of a cent is rejected rather than rounded.
- No maximum price is enforced.
- No tax is calculated: the price entered is the price charged.
- A price change starts today or later. Where entries overlap, the one with the latest start date applies.
- Price history is only added to, never edited or deleted, and a fruit cannot have two entries with the same start date. A mistake saved to start today, including an accidental $0.00, cannot be replaced by another entry starting today.

### Quantities and discounts

- Quantities must be greater than zero. Items are sold in whole numbers; weights are in kilograms and may be fractional. There is no minimum or maximum.
- **The quantity-based bulk discount includes its limit**: cherries get 10% off at exactly 2kg or more. The brief's "more than 2kg" is read this way. The exception is the orange discount in the seed data, which applies only above 3kg.
- **Strawberry punnets are a multi-buy**: every complete pair costs $7.00 and a left-over punnet costs the unit price, so 1 is $4.00, 2 are $7.00, 3 are $11.00 and 4 are $14.00. The pair price stays at $7.00 if the punnet price changes, the offer never charges more than the unit price would, and it applies only while strawberries are priced per item.
- The threshold is compared with the quantity in whatever unit is in effect. If cherries were changed to per item pricing, 2 items or more would qualify.
- Repeated entries for the same fruit in one order are combined first, so the threshold applies to the combined quantity.
- Where a fruit has several discounts, each applies to the total left after the one before it.
- Money is rounded to the nearest cent, with halves rounded away from zero. Each discount and each line is rounded, and the order total is the sum of the rounded lines.

### Orders and operation

- One order is priced on one date. The console prices orders as at today.
- Every fruit list in the console is sorted by name in ascending alphabetical order, ignoring case, however the fruit was added. A fruit's menu number can therefore change when another fruit is added. Receipt lines stay in the order the fruit were ordered.
- Fruit names are unique, ignoring case, extra spaces and regular plurals, and a new name must contain at least 2 letters (digits, spaces and punctuation are allowed but do not count).
- A new fruit is added with one open-ended price (recorded with the reason "New fruit added") and at most one discount: either a percentage off or a multi-buy.
- A percentage discount's limit is inclusive. Its quantity and percentage have at most two decimal places, and the percentage is no more than 100.
- A multi-buy added from the console is only for fruit priced per item, holds at least 2 items, and must cost less than buying them singly at the first price. The rule is checked only when the fruit is added: after a later price change the offer applies only while it still saves money.
- A single shop and a single user at one console, with no login or permissions.
- Stock levels, payments and customers are not tracked.
- Data is held in memory and is lost when the application exits.

## Limitations

- The only discounts are quantity thresholds (cherries and oranges) and the strawberry multi-buy. Other bulk offers (for example "$5 off every 10kg") and loyalty pricing are intentionally not implemented; see the extension guide.
- Discounts can only be set when a fruit is added: the console cannot add one to an existing fruit or change a bundle price.
- Selecting a fruit by number is a deliberately simple design. It suits a short list, but will become cumbersome when there is a large selection to choose from.
- The plural check is a simple English rule. It misses irregular plurals ("Leaf" and "Leaves") and does not catch spelling variations or synonyms.
- A fruit cannot be renamed or removed.

## Possible future improvements

- Corrections to price history: add a recorded-at timestamp so a later entry for the same start date supersedes the earlier one (bitemporal history).
- Record which user made each change, and add an approval step for price changes.
- Persistence with EF Core and SQL Server.
- An HTTP API over the same Core services.
- Quoting an order for a chosen future date from the console.
- Business limits on price and quantity (and a minimum sale weight), to catch typing errors before they are saved.
- Multi-currency.
- Renaming and retiring fruit, and changing discounts after a fruit is added.
- Easier fruit selection for a large range, for example searching by name, grouping by category or paging the list.
