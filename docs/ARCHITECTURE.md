# Архитектура: <Название проекта>

<!--
  КАК ЗАПОЛНЯТЬ
  1. Коротко: 1–2 страницы текста плюс диаграммы. Каждый раздел — несколько предложений или таблица.
  2. Диаграммы Mermaid: соло ≥ 2, пара ≥ 3. Они должны соответствовать РЕАЛЬНОМУ коду:
     изменили классы — обновите диаграмму в том же PR.
  3. Ниже диаграммы нарисованы для учебной темы «Библиотека». Замените их своими.
     Проверить синтаксис можно на https://mermaid.live.
  4. На защите вы объясняете каждый класс и каждую стрелку. ИИ помогает, но отвечаете вы.
-->

## 1. Обзор

<!-- 2–4 предложения: что делает приложение и как устроено в целом. -->

<описание>

## 2. Структура решения

| Проект | Тип | Ответственность | Зависит от |
|---|---|---|---|
| `<Project>.Core` | classlib | Бизнес-логика: модели, правила, сервисы, интерфейсы | — |
| `<Project>.App` | console / wpf / … | Ввод-вывод, меню, вызов сервисов Core | `Core` |
| `<Project>.Tests` | xunit / nunit | Модульные и сценарные тесты | `Core` |

**Правило зависимостей:** `Core` ни от чего не зависит и не использует `Console`, UI и сеть. `App` и `Tests` зависят от `Core`, а не друг от друга.

## 3. Компоненты

```mermaid
flowchart LR
    User(["Пользователь"]) --> Menu
    subgraph App["Library.App — интерфейс"]
        Menu["ConsoleMenu"]
    end
    subgraph Core["Library.Core — бизнес-логика"]
        Service["LoanService"]
        Domain["Domain: Book, Reader, Loan"]
        Ports["Интерфейсы: ILoanRepository, TimeProvider"]
        Storage["Storage: JsonLoanRepository"]
    end
    Tests["Library.Tests"] --> Service
    Menu --> Service
    Service --> Domain
    Service --> Ports
    Storage -. реализует .-> Ports
```

## 4. Модель предметной области

```mermaid
classDiagram
    class Book {
        +string Isbn
        +string Title
        +int CopiesAvailable
    }
    class Reader {
        +string Id
        +string Name
    }
    class Loan {
        <<record>>
        +Guid Id
        +string Isbn
        +string ReaderId
        +DateTimeOffset DueAt
        +IsOverdue(DateTimeOffset now) bool
    }
    class ILoanRepository {
        <<interface>>
        +Add(Loan loan)
        +FindByReader(string readerId) IReadOnlyList~Loan~
    }
    class LoanService {
        -ILoanRepository repository
        -TimeProvider clock
        +Issue(string isbn, string readerId) Loan
        +Overdue() IEnumerable~Loan~
    }
    class LoanLimitExceededException
    LoanService --> ILoanRepository : хранит выдачи
    LoanService ..> Loan : создаёт
    LoanService ..> LoanLimitExceededException : бросает
    Reader "1" --> "0..3" Loan
    Book "1" --> "*" Loan
```

## 5. Ключевой сценарий

<!-- Диаграмма последовательности для самой важной истории. Покажите и «счастливый путь», и ошибку. -->

```mermaid
sequenceDiagram
    actor U as Читатель
    participant M as ConsoleMenu
    participant S as LoanService
    participant R as ILoanRepository
    U->>M: «Взять книгу»
    M->>S: Issue(isbn, readerId)
    S->>R: FindByReader(readerId)
    R-->>S: активные выдачи
    alt меньше 3 книг
        S->>R: Add(loan)
        S-->>M: Loan
        M-->>U: «Вернуть до 15.09»
    else лимит исчерпан
        S-->>M: LoanLimitExceededException
        M-->>U: «Лимит — 3 книги»
    end
```

## 6. Состояния

<!-- Для тем с состояниями (игры, автоматы, заказы, лифты) — диаграмма состояний ключевой сущности.
     Если состояний нет, раздел можно удалить. -->

```mermaid
stateDiagram-v2
    [*] --> Available
    Available --> Loaned: Issue
    Available --> Reserved: Reserve
    Reserved --> Loaned: Issue
    Loaned --> Available: Return
    Loaned --> Overdue: срок истёк
    Overdue --> Available: Return + штраф
```

## 7. Структуры данных и алгоритмы

| Где | Что выбрано | Почему | Сложность |
|---|---|---|---|
| <Поиск выдач по читателю> | `Dictionary<string, List<Loan>>` | <быстрый доступ по ключу> | O(1) |
| <Очередь резерва> | `Queue<string>` | <первым пришёл — первым получил> | O(1) |
| | | | |

## 8. Паттерны и принципы

| Паттерн | Где | Зачем |
|---|---|---|
| Repository | `ILoanRepository` | Подменить хранилище в тестах реализацией в памяти |
| Strategy | <`IFinePolicy`> | <Разные правила расчёта штрафа без `if` по типу> |
| Observer (`event`) | <`LoanService.LoanIssued`> | <UI узнаёт о событиях, а Core не зависит от UI> |
| | | |

## 9. Ошибки и валидация

<!-- Какие собственные исключения есть, где проверяются входные данные, как App показывает ошибки. -->

| Ситуация | Исключение или результат | Что видит пользователь |
|---|---|---|
| <Превышен лимит> | `<LoanLimitExceededException>` | <«Лимит — 3 книги»> |
| | | |

## 10. Тестируемость

| Внешняя зависимость | Абстракция | В тестах |
|---|---|---|
| Время | `TimeProvider` | `FakeTimeProvider` |
| Случайность | <`Random` с seed через конструктор> | <фиксированный seed> |
| Файлы | <`ILoanRepository`> | <`InMemoryLoanRepository`> |

**Что и как тестируем:** модульные тесты — правила и расчёты в <...>; сценарные тесты — Test Stories на уровне сервисов (`tests/<Project>.Tests/Scenarios/`).

## 11. Решения и компромиссы

| # | Решение | Альтернативы | Почему так |
|---|---|---|---|
| 1 | <Храним состояние в JSON> | <SQLite, CSV> | <Без внешних зависимостей, легко читать глазами> |
| 2 | | | |

## 12. Кто за что отвечает

<!-- Для пары: какие модули и классы чьи. Соло: удалите раздел. -->

| Модуль или класс | Ответственный |
|---|---|
| | @<логин> |
