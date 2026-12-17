# Архитектура решения: Smart Coffee POS

## 1. Структура решения и правило зависимостей

Решение строится по слоистой архитектуре с чётким направлением зависимостей внутрь доменного ядра:

- SmartCoffeePos.slnx
  - src/
    - SmartCoffeePos.Core/        # Доменная модель, сервисы расчёта, контракты и хранилище/отчёты
      - Domain/                 # Заказ, позиции, статусы, акции, промокоды, бонусный счёт, возвраты
      - Services/               # Движок цен/скидок, промокоды, бонусы, возвраты, сводки
      - Storage/                # Интерфейсы и реализация хранения/загрузки данных и отчётов
    - SmartCoffeePos.App/         # Консольный интерфейс кассира, форматирование чека и ввод-вывод
  - tests/
    - SmartCoffeePos.Tests/
      - Unit/                   # Модульные тесты сущностей, правил скидок, округлений и возвратов
      - Scenarios/              # Сквозные и граничные сценарии (TS-01..TS-12)

Правило зависимостей:
- SmartCoffeePos.Core не зависит от SmartCoffeePos.App (никакого Console, UI или ввода-вывода внутри ядра).
- SmartCoffeePos.Core не обращается напрямую к DateTime.Now, DateTime.UtcNow или DateTimeOffset.Now — текущее время передаётся через абстракцию TimeProvider.
- SmartCoffeePos.App зависит от SmartCoffeePos.Core, отвечает за пользовательский диалог, валидацию консольного ввода и вывод чеков/отчётов.
- SmartCoffeePos.Tests зависит от SmartCoffeePos.Core и при необходимости от SmartCoffeePos.App.

## 2. Диаграмма классов (Mermaid)

classDiagram
    class OrderStatus {
        <<enumeration>>
        Draft
        Open
        Paid
        Issued
        Cancelled
    }

    class Order {
        +Guid Id
        +OrderStatus Status
        +IReadOnlyList~OrderItem~ Items
        +AddItem(MenuItem item, int quantity)
        +RemoveItem(Guid itemId)
        +Open()
        +MarkPaid()
        +MarkIssued()
        +Cancel()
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

    class PricingEngine {
        -TimeProvider _timeProvider
        +PricingResult Calculate(Order order, PromoCode? promo, LoyaltyAccount? loyalty, IReadOnlyList~PromotionRule~ rules)
    }

    class RefundService {
        +RefundResult ProcessRefund(Order order, IReadOnlyDictionary~Guid, int~ itemsToReturn, LoyaltyAccount? loyalty)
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
    RefundService ..> Order
    ReportService ..> Order
    ReportService ..> RefundService
    IOrderRepository ..> Order

## 3. Диаграмма последовательности и компонентов (Mermaid)

flowchart LR
    ConsoleApp[SmartCoffeePos.App] --> CoreServices[SmartCoffeePos.Core/Services]
    CoreServices --> CoreDomain[SmartCoffeePos.Core/Domain]
    CoreServices --> Repo[SmartCoffeePos.Core/Storage]
    CoreServices --> Clock[TimeProvider]
    Tests[SmartCoffeePos.Tests] --> CoreDomain
    Tests --> CoreServices
    Tests --> Clock

sequenceDiagram
    autonumber
    actor Cashier as Кассир
    participant App as SmartCoffeePos.App
    participant Order as Order
    participant Pricing as PricingEngine
    participant Clock as TimeProvider

    Cashier->>App: Создать заказ и добавить позиции
    App->>Order: Create / AddItem
    App->>Order: Open
    Cashier->>App: Применить промокод и списать бонусы
    App->>Pricing: Calculate
    Pricing->>Clock: GetUtcNow
    Clock-->>Pricing: Текущее время
    Pricing-->>App: PricingResult
    App-->>Cashier: Вывод чека и подтверждение оплаты
    Cashier->>App: Подтвердить оплату
    App->>Order: MarkPaid
    Order-->>App: Статус Paid

## 4. Обоснование структур данных и паттернов

- decimal для денег и бонусов: двоичные числа с плавающей точкой дают погрешности на десятичных дробях, а decimal обеспечивает точную десятичную арифметику для сумм, скидок, лимитов списания и возвратов.
- Явный MidpointRounding.ToEven: фиксирует банковское округление до копеек и бонусных единиц, исключая скрытые расхождения при дробных скидках и возвратах.
- TimeProvider вместо статических вызовов часов: позволяет использовать TimeProvider.System в приложении и детерминированно подменять время в тестах для проверки активных, досрочных и просроченных промокодов.
- Инкапсуляция жизненного цикла заказа в Order: переходы статусов (Draft -> Open -> Paid -> Issued / Cancelled) и правила редактирования позиций контролируются методами самой сущности.
- Разделение сервисов (PricingEngine, RefundService, ReportService): каждая ответственность вынесена в отдельный класс для упрощения поддержки и тестирования.

## 5. Тестируемость и детерминированность

- Отсутствие скрытого глобального состояния в расчётах: PricingEngine и RefundService принимают входные данные и TimeProvider явно и возвращают детерминированный результат.
- Фиксированный порядок применения скидок: сначала комбо и акция «каждый N-й товар бесплатно», затем промокод с проверкой срока действия через TimeProvider, далее списание бонусов в рамках баланса и лимита, затем начисление новых бонусов на оплаченную деньгами сумму; итог не ниже 0.00m.
- Связь с требованиями (US-01..US-07 и TS-01..TS-12): модульные тесты проверяют отдельные инварианты и граничные случаи, а сценарные тесты — сквозные цепочки действий.
