# Smart Coffee POS — консольная касса кофейни

Учебная практика по C# · Тема № 7 · Парин Максим, группа 3П3 · [parinmaksim-rgb](https://github.com/parinmaksim-rgb)

## О продукте

Smart Coffee POS — консольное приложение для управления заказами в кофейне, расчёта комбо-акций и акций «каждый N-й товар бесплатно», применения промокодов, работы с бонусными баллами, оформления возвратов и формирования отчётов по заказам. Вся бизнес-логика вынесена в `SmartCoffeePos.Core`, а консольное меню, сценарий кассира и ввод-вывод — в `SmartCoffeePos.App`. Денежные и бонусные расчёты выполняются в `decimal` с банковским округлением (`MidpointRounding.ToEven`), а текущее время передаётся через `TimeProvider`.

## Запуск

Нужен .NET 10 SDK. Откройте терминал в корне репозитория и выполните команды по очереди:

```bash
dotnet build -c Release
dotnet run -c Release --no-build --project src/SmartCoffeePos.App

```

В консольном сценарии кассира (`CashierScenarioRunner`) можно собрать заказ, применить скидку, промокод или бонусы, провести оплату, оформить частичный или полный возврат и вывести текстовый чек.

| Сценарий / модуль | Что можно проверить |
| --- | --- |
| `US-01` .. `US-04` | Жизненный цикл заказа (`Draft` → `Open` → `Paid` / `Issued` / `Cancelled`), комбо-акции, «каждый N-й бесплатно», промокоды по `TimeProvider` и бонусы |
| `US-05` .. `US-06` | Возвраты с пересчётом чека/бонусов и консольный сценарий кассира с печатью чека |
| `US-07` | Журнал операций (`OrderOperationLedger`), расчёт итоговой суммы и отчёт по заказу (`BuildOrderReport`) |

## Примеры работы

Сценарий кассира через `CashierScenarioRunner` (`CashierScenarioRequest`) объединяет сборку позиций, расчёт итогов, оплату, возврат и рендер чека:

```text
Заказ #104 · Статус: Paid
- Капучино (x2) — 540.00
- Круассан (x1) — 180.00
Скидки / промокод / бонусы: применено
Итого к оплате: 720.00 (MidpointRounding.ToEven)

```

Журнал операций и отчёт по заказу (`OrderOperationLedger`, `BuildOrderReport`) фиксируют историю событий и граничные случаи расчётов:

```text
1. AddItem / Open -> Open
2. CalculateAndPay -> Paid
3. Refund (partial) -> Paid (пересчёт бонусов и остатка)
4. BuildOrderReport -> итоговая сводка по операциям

```

## Тесты

В репозитории собраны модульные и сценарные тесты (`US-01`..`US-07`, `TS-01`..`TS-12`), включая `RefundServiceTests`, `Ts03To06CashierAndRefundTests` и `OrderOperationLedgerTests`. Цель по покрытию строк `SmartCoffeePos.Core` — не ниже 70 %.

```bash
dotnet test -c Release --no-build

```

Актуальные статусы сборок и прогонов `build-and-test` доступны в [GitHub Actions](https://www.google.com/search?q=https://github.com/parinmaksim-rgb/csharp-practice-parin/actions).

## Архитектура

* `SmartCoffeePos.Core` — доменная модель (`Order`, `OrderItem`, `OrderStatus`, `PromoCode`, `LoyaltyAccount`), `PricingEngine`, `RefundService`, `OrderOperationLedger` (`BuildOrderReport`) и контракты (`IOrderRepository`, `TimeProvider`).
* `SmartCoffeePos.App` — консольное меню, валидация ввода, `CashierScenarioRunner`, печать чека и отчётов.
* `SmartCoffeePos.Tests` — проверка доменной логики, расчётов и сквозных сценариев с подменяемым `TimeProvider` и хранилищем в памяти.

Подробные диаграммы компонентов, классов, состояний и таблица решений находятся в [ARCHITECTURE.md](https://www.google.com/search?q=docs/ARCHITECTURE.md).

## Истории

Реализованы пользовательские истории `US-01`..`US-07` и матрица трассировки к автотестам в [STORIES.md](https://www.google.com/search?q=docs/STORIES.md). Сроки, статус code freeze (24.12.2026, 23:59) и чекбоксы этапов зафиксированы в [плане практики (PLAN.md)](https://www.google.com/search?q=docs/PLAN.md), а история слияний доступна во вкладке [Pull requests](https://www.google.com/search?q=https://github.com/parinmaksim-rgb/csharp-practice-parin/pulls).

## Команда и роли

| Участник | Зона ответственности |
| --- | --- |
| Парин Максим, 3П3 · [parinmaksim-rgb](https://www.google.com/url?sa=E&source=gmail&q=https://github.com/parinmaksim-rgb) | Соло. Архитектура, доменная логика, консольный сценарий, тесты и документация |

## Как мы использовали ИИ

С помощью ИИ готовились черновики документации, сверка [ARCHITECTURE.md](https://www.google.com/search?q=docs/ARCHITECTURE.md) и [STORIES.md](https://www.google.com/search?q=docs/STORIES.md) с кодом, разбор сценариев PR и чеклистов. Проверка включала сборку и прогон тестов в CI (`build-and-test`), сверку матриц трассировки и контроль отсутствия открытых PR перед code freeze.

## Исходное задание и шаблон проекта

* Репозиторий проекта: [parinmaksim-rgb/csharp-practice-parin](https://www.google.com/search?q=https://github.com/parinmaksim-rgb/csharp-practice-parin)
* Бронь темы: [ithub-csharp-2026-autumn/practice-hub#7](https://www.google.com/search?q=https://github.com/ithub-csharp-2026-autumn/practice-hub/issues/7)
* Общее задание: [sa-teach/csharp-practice-lab](https://www.google.com/search?q=https://github.com/sa-teach/csharp-practice-lab)

```
