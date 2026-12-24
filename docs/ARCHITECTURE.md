# Архитектура: Smart Coffee POS

## 1. Обзор

Smart Coffee POS — консольное приложение для управления заказами в кофейне, расчёта комбо-акций и акций «каждый N-й товар бесплатно», применения промокодов, работы с бонусными баллами, оформления возвратов и формирования сменной сводки. Вся бизнес-логика сосредоточена в `SmartCoffeePos.Core`, а консольное меню и ввод-вывод — в `SmartCoffeePos.App`. Денежные и бонусные расчёты выполняются в `decimal` с банковским округлением (`MidpointRounding.ToEven`), а текущее время передаётся через `TimeProvider`.

## 2. Структура решения

| Проект | Тип | Ответственность | Зависит от |
|---|---|---|---|
| `SmartCoffeePos.Core` | classlib | Доменная модель, жизненный цикл заказа, акции, промокоды, бонусы, возвраты, сводки, контракты | — |
| `SmartCoffeePos.App` | console | Консольное меню кассира, валидация ввода, печать чека и отчётов | `SmartCoffeePos.Core` |
| `SmartCoffeePos.Tests` | xunit / nunit | Модульные и сценарные тесты (`US-01`..`US-07`, `TS-01`..`TS-12`) | `SmartCoffeePos.Core` |

**Правило зависимостей:** `SmartCoffeePos.Core` не зависит от `SmartCoffeePos.App` и не обращается к `Console`, UI, сети или прямым вызовам системных часов (`DateTime.Now`, `DateTime.UtcNow`, `DateTimeOffset.Now`). `SmartCoffeePos.App` и `SmartCoffeePos.Tests` зависят от `SmartCoffeePos.Core`, но не друг от друга.

## 3. Компоненты

```mermaid
flowchart LR
    User(["Кассир"]) --> Menu
    subgraph App["SmartCoffeePos.App — интерфейс"]
        Menu["ConsoleMenu"]
    end
    subgraph Core["SmartCoffeePos.Core — бизнес-логика"]
        Services["PricingEngine / RefundService / ReportService"]
        Domain["Domain: Order, OrderItem, OrderStatus, PromoCode, LoyaltyAccount"]
        Ports["Интерфейсы и абстракции: IOrderRepository, TimeProvider"]
        Storage["Storage: OrderRepository"]
    end
    Tests["SmartCoffeePos.Tests"] --> Services
    Tests --> Domain
    Menu --> Services
    Menu --> Domain
    Services --> Domain
    Services --> Ports
    Storage -. реализует .-> Ports

```

## 4. Модель предметной области

```mermaid
classDiagram
    class OrderStatus {
        <<enumeration>>
        Draft
        Open
        Paid
        Issued
        Cancelled
    }

    class OrderItem {
        +Guid Id
        +string MenuItemId
        +string Name
        +string Category
        +decimal UnitPrice
        +int Quantity
        +decimal LineSubtotal()
    }

    class Order {
        +Guid Id
        +OrderStatus Status
        +IReadOnlyList~OrderItem~ Items
        +AddItem(string menuItemId, string name, string category, decimal unitPrice, int quantity)
        +RemoveItem(Guid itemId)
        +Open()
        +MarkPaid()
        +MarkIssued()
        +Cancel()
    }

    class PromoCode {
        +string Code
        +DateTimeOffset ValidFrom
        +DateTimeOffset ValidTo
        +bool IsActive(DateTimeOffset now)
    }

    class LoyaltyAccount {
        +string CustomerId
        +decimal Balance
        +decimal MaxRedeemRatio
        +decimal EarnRate
    }

    class PricingEngine {
        -TimeProvider _clock
        +PricingResult Calculate(Order order, PromoCode? promo, LoyaltyAccount? loyalty)
    }

    class RefundService {
        +RefundResult Refund(Order order, IReadOnlyDictionary~Guid, int~ quantities, LoyaltyAccount? loyalty)
    }

    class ReportService {
        +ShiftSummary BuildSummary(IReadOnlyList~Order~ orders, IReadOnlyList~RefundResult~ refunds)
    }

    class IOrderRepository {
        <<interface>>
        +SaveAll(IReadOnlyList~Order~ orders)
        +LoadAll() IReadOnlyList~Order~
    }

    Order --> OrderStatus
    Order "1" *-- "0..*" OrderItem
    PricingEngine ..> Order
    PricingEngine ..> PromoCode
    PricingEngine ..> LoyaltyAccount
    RefundService ..> Order
    RefundService ..> LoyaltyAccount
    ReportService ..> Order
    ReportService ..> RefundService
    IOrderRepository ..> Order

```

## 5. Ключевой сценарий
```mermaid
sequenceDiagram
    actor C as Кассир
    participant M as ConsoleMenu
    participant P as PricingEngine
    participant O as Order
    participant T as TimeProvider

    C->>M: Оформить заказ и применить промокод
    M->>O: AddItem / Open
    M->>P: Calculate(order, promo, loyalty)
    P->>T: GetUtcNow()
    T-->>P: текущее время
    alt промокод активен и заказ не пуст
        P-->>M: PricingResult
        M->>O: MarkPaid()
        O-->>M: статус Paid
        M-->>C: Чек и подтверждение оплаты
    else промокод просрочен или заказ пуст
        P-->>M: отказ
        M-->>C: Сообщение об ошибке
    end
```

## 6. Состояния

```mermaid
stateDiagram-v2
    [*] --> Draft
    Draft --> Open: Open()
    Draft --> Cancelled: Cancel()
    Open --> Paid: MarkPaid()
    Open --> Cancelled: Cancel()
    Paid --> Issued: MarkIssued()
    Paid --> Paid: Возврат
    Issued --> Issued: Возврат
```

## 7. Структуры данных и алгоритмы

| Где | Что выбрано | Почему | Сложность |
|---|---|---|---|
| Позиции внутри заказа | `List<OrderItem>` | Сохраняет порядок добавления позиций и удобен для расчёта акций | O(n) |
| Промокоды и справочники | `Dictionary<string, ...>` | Быстрый поиск по коду промокода или идентификатору позиции | O(1) |
| Акция «каждый N-й бесплатно» | Сортировка выбранных позиций по `UnitPrice` по возрастанию | Детерминированно выбирает самые дешёвые позиции в наборе | O(k log k) |

## 8. Паттерны и принципы

| Паттерн | Где | Зачем |
|---|---|---|
| Domain Model / State Guard | `Order` и `OrderStatus` | Запрещает некорректные переходы статусов и изменение позиций после оплаты |
| Policy / Rule Engine | `PricingEngine` | Применяет комбо, акцию «N-й бесплатно», промокоды и бонусы в фиксированном порядке |
| Repository | `IOrderRepository` | Отделяет хранение заказов от бизнес-логики и позволяет подменять хранилище в тестах |

## 9. Ошибки и валидация

| Ситуация | Исключение или результат | Что видит пользователь |
|---|---|---|
| Пустой заказ при открытии/оплате или неверный переход статуса | `InvalidOperationException` / доменная ошибка | Сообщение о недопустимом действии без смены состояния |
| Просроченный или неизвестный промокод | Отказ применения промокода | Сообщение, что промокод не действует или не найден |
| Списание бонусов сверх баланса или лимита | Отказ списания / ошибка валидации | Сообщение о превышении баланса или лимита бонусов |
| Некорректный ввод в консоли | Валидация в `SmartCoffeePos.App` | Повторный запрос ввода без падения программы |

## 10. Тестируемость

| Внешняя зависимость | Абстракция | В тестах |
|---|---|---|
| Время | `TimeProvider` | Подменяемый `TimeProvider` с фиксированной датой |
| Хранилище | `IOrderRepository` | Реализация в памяти (`InMemoryOrderRepository`) |
| Деньги и бонусы | `decimal` + `MidpointRounding.ToEven` | Точные десятичные проверки без погрешностей `double` |

**Что и как тестируем:** модульные тесты проверяют переходы статусов `Order`, расчёт акций/промокодов/бонусов, банковское округление и возвраты; сценарные тесты проверяют сквозные кейсы `TS-01`..`TS-12` в `tests/SmartCoffeePos.Tests/Scenarios/`.

## 11. Решения и компромиссы

| # | Решение | Альтернативы | Почему так |
|---|---|---|---|
| 1 | `decimal` и `MidpointRounding.ToEven` для денег и бонусов | `double`, `MidpointRounding.AwayFromZero` | Исключает ошибки округления на дробных суммах и процентах |
| 2 | `TimeProvider` для проверки срока промокодов | Прямой `DateTime.Now` / `DateTimeOffset.UtcNow` | Делает тесты промокодов воспроизводимыми в любую дату |

## Актуальные компоненты (обновлено под US-05..US-07)

- `SmartCoffeePos.Core.Domain.RefundService` — оформление полных и частичных возвратов, пересчёт бонусов и контроль статуса заказа (`MidpointRounding.ToEven`).
- `SmartCoffeePos.Core.Domain.OrderOperationLedger` — журнал операций (`OrderOperationKind`, `OrderOperationEntry`), расчёт итоговой суммы и формирование отчёта по заказу (`BuildOrderReport`).
- `SmartCoffeePos.App.CashierScenarioRunner` — сценарий кассира (`CashierScenarioRequest`), сборка заказа, расчёт скидки/оплаты, вызов `RefundService` и рендер текстового чека.
