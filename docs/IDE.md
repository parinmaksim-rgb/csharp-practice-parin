# Работа в Visual Studio 2026 и Rider

Как пройти весь цикл практики из IDE: клонирование, ветки, коммиты с `Co-authored-by`, слияние `main`, конфликты, тесты и покрытие.

- Основная IDE на курсе — **Visual Studio 2026** (любая редакция, включая Community).
- **Rider** — краткие соответствия в [разделе 10](#10-rider-коротко).
- Нужен **.NET 10 SDK**: в терминале `dotnet --list-sdks` должна быть строка `10.0.…`.

> 💡 Названия пунктов меню ниже даны для английского интерфейса. Если у вас русский интерфейс, ориентируйтесь на значки и горячие клавиши. Английский интерфейс удобнее: сообщения об ошибках проще искать в интернете.

---

## Содержание

1. [Терминал внутри IDE](#1-терминал-внутри-ide)
2. [Клонирование репозитория](#2-клонирование-репозитория)
3. [Скелет решения](#3-скелет-решения)
4. [Новая ветка от свежей main](#4-новая-ветка-от-свежей-main)
5. [Коммит с Co-authored-by и push](#5-коммит-с-co-authored-by-и-push)
6. [Pull Request](#6-pull-request)
7. [Подтянуть main в свою ветку и разрешить конфликт](#7-подтянуть-main-в-свою-ветку-и-разрешить-конфликт)
8. [Тесты и покрытие](#8-тесты-и-покрытие)
9. [История веток](#9-история-веток)
10. [Rider коротко](#10-rider-коротко)
11. [Частые проблемы на Windows](#11-частые-проблемы-на-windows)

---

## 1. Терминал внутри IDE

Все команды `git` и `dotnet` из README выполняются во встроенном терминале:

- **Visual Studio:** **View** → **Terminal** (`` Ctrl+` ``). Открывается Developer PowerShell в папке решения.
- **Rider:** **View** → **Tool Windows** → **Terminal** (`Alt+F12`).

Команды из README одинаково работают в PowerShell, Git Bash и терминале Rider. Проверьте, что вы в корне репозитория: там лежат `README.md` и папка `docs`.

---

## 2. Клонирование репозитория

**Visual Studio:** стартовое окно → **Clone a repository** (или **Git** → **Clone Repository**) → вставьте URL репозитория → **Clone**.

До PR со скелетом решения в репозитории нет `.slnx`, поэтому Visual Studio откроет папку (**Folder View** в Solution Explorer). Это нормально.

---

## 3. Скелет решения

Создавайте скелет **командами из README** (раздел 8.1) во встроенном терминале, а не мастером **Add → New Project**. Команды точно кладут проекты в `src/` и `tests/` и одинаково работают у всех.

После команд откройте решение: **File** → **Open** → **Project/Solution** → `<Project>.slnx`. Visual Studio 2026 и актуальный Rider открывают формат `.slnx`.

Проверьте:

- **Build** → **Build Solution** (`Ctrl+Shift+B`): в окне **Error List** 0 ошибок и 0 предупреждений;
- **Test** → **Run All Tests**: все тесты зелёные.

---

## 4. Новая ветка от свежей main

1. Переключитесь на `main`: список веток в **правом нижнем углу** строки состояния → `main`.
2. **Git** → **Pull** — подтянуть свежую `main`.
3. **Git** → **New Branch…**:
   - **Branch name** — по правилам, например `feature/us-03-fefo-picking`;
   - **Based on** — `main`;
   - ✅ **Checkout branch**.
4. **Create**. Текущая ветка видна в правом нижнем углу.

> ⚠️ Всегда смотрите на правый нижний угол перед коммитом. Коммит в `main` ruleset всё равно не пропустит на GitHub, но переносить его потом неудобно.

---

## 5. Коммит с Co-authored-by и push

Окно **Git Changes**: **View** → **Git Changes** (`Ctrl+0, Ctrl+G`).

1. Проверьте список изменённых файлов. Папок `bin/`, `obj/`, `.vs/` там быть не должно: их скрывает `.gitignore`.
2. Нажмите **+** у нужных файлов (**Stage**) или сразу используйте **Commit All**.
3. В поле сообщения: заголовок, **пустая строка**, трейлер:

   ```text
   feat(core): подбор партий по правилу FEFO

   Co-authored-by: Andrei Shpatovich <shpatovichad@ithub.ru>
   ```

   Это пример для соло. Пара указывает напарника: `Co-authored-by: Имя Фамилия <ID+логин@users.noreply.github.com>`.

4. **Commit Staged** или **Commit All**.
5. **Push** — стрелка ↑ в окне **Git Changes** или **Git** → **Push**. Для новой ветки Visual Studio сама создаст её на GitHub.

Забыли трейлер в последнем коммите, который ещё **не отправлен**? Отметьте **Amend** в **Git Changes**, допишите трейлер и закоммитьте снова. Отправленные коммиты не переписывайте: добавьте трейлер в следующий коммит этого PR.

---

## 6. Pull Request

PR создавайте **на сайте GitHub**: там подставляется шаблон описания с чеклистом, удобно назначить ревьюера и видно результат CI.

1. После push откройте репозиторий на GitHub — появится жёлтая плашка с кнопкой **Compare & pull request**.
2. Проверьте направление: **base: `main`** ← **compare: ваша ветка**.
3. Заполните описание по шаблону, справа **Reviewers** — напарник (для плана — `sa-teach`).
4. **Create pull request** или **Create draft pull request**.

---

## 7. Подтянуть main в свою ветку и разрешить конфликт

Пока вы работали, напарник мог влить свой PR. Подтяните `main` в свою ветку перед открытием PR и если GitHub пишет *This branch has conflicts*.

**Слияние:**

1. **Git** → **Fetch**.
2. **Git** → **Manage Branches** (окно **Git Repository**, `Ctrl+0, Ctrl+R`).
3. В списке веток раскройте **remotes/origin**, правой кнопкой по `main` → **Merge 'origin/main' into '<ваша ветка>'**.

То же самое в терминале: `git fetch origin`, затем `git merge origin/main`.

**Если конфликт:**

1. В **Git Changes** появится раздел **Unmerged Changes** со списком файлов.
2. Двойной щелчок по файлу открывает редактор слияния: слева **Incoming** (из `main`), справа **Current** (ваша версия), внизу **Result** — итог.
3. Флажками выберите нужные части для каждого конфликта или поправьте **Result** вручную. Часто правильный итог — обе части, например две отмеченные строки в `PLAN.md`.
4. **Accept Merge**.
5. Соберите решение и прогоните тесты.
6. Закоммитьте слияние (сообщение подставится, допишите трейлер) и сделайте **Push**.

Правила те же, что в [TEAMWORK.md, раздел 7](TEAMWORK.md#7-конфликты-слияния): код напарника «чтобы собралось» не удаляем, force-push не делаем.

---

## 8. Тесты и покрытие

**Test Explorer:** **Test** → **Test Explorer** (`Ctrl+E, T`).

- **Run All Tests** — запустить все тесты.
- Тесты одной истории: кнопка группировки → **Traits**. Тесты с `[Trait("Story", "US-01")]` окажутся в группе `Story [US-01]`.
- Двойной щелчок по упавшему тесту открывает его код, внизу — сообщение об ошибке.

**Покрытие** для практики считается **командами из README** (раздел 3.5) — одинаково в любой IDE и в CI:

```bash
dotnet test --collect:"XPlat Code Coverage" --results-directory TestResults
```

```bash
dotnet tool restore
```

```bash
dotnet reportgenerator -reports:"TestResults/**/coverage.cobertura.xml" -targetdir:"TestResults/coverage-report" -reporttypes:"TextSummary;Html"
```

Откройте `TestResults/coverage-report/index.html` в браузере: красным подсвечены строки `Core`, которые не выполнил ни один тест. Встроенный анализ покрытия Visual Studio есть не во всех редакциях, а цифры инструментов немного различаются — для оценки используется отчёт ReportGenerator.

Перед повторным подсчётом удалите старую папку `TestResults`, иначе отчёт сложит старые и новые результаты.

---

## 9. История веток

**Git** → **View Branch History** или окно **Git Repository** (`Ctrl+0, Ctrl+R`): граф коммитов, слияния PR и ветки.

Перед защитой убедитесь на GitHub: вкладка **Branches** → **All** показывает все ветки, а в `main` видны merge-коммиты ваших PR.

---

## 10. Rider коротко

| Действие | Rider |
|---|---|
| Терминал | **View** → **Tool Windows** → **Terminal** (`Alt+F12`) |
| Клонировать | **File** → **Open** → **Get from Version Control** |
| Подтянуть `main` | **Git** → **Update Project** (`Ctrl+T`) |
| Новая ветка | виджет веток в заголовке окна → **New Branch** |
| Коммит | **Git** → **Commit** (`Ctrl+K`): заголовок, пустая строка, трейлер `Co-authored-by` |
| Push | **Git** → **Push** (`Ctrl+Shift+K`) |
| Слить `main` в ветку | виджет веток → `origin/main` → **Merge 'origin/main' into '<ваша ветка>'** |
| Конфликт | окно **Conflicts** → **Merge…**: слева ваша версия, справа входящая, в центре итог → **Apply** |
| Тесты | окно **Unit Tests**, группировка по категориям — там видны `Trait` |
| Покрытие | команды из README, как в [разделе 8](#8-тесты-и-покрытие) |

---

## 11. Частые проблемы на Windows

<details>
<summary><b>Русский текст в <code>git log</code> выглядит как «кракозябры»</b></summary>

Коммиты сохранены правильно (проверьте на GitHub), неверно только отображение в Windows PowerShell. Выполните в терминале один раз за сеанс:

```powershell
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
```

Или смотрите историю в окне **Git Repository** Visual Studio.

</details>

<details>
<summary><b>Visual Studio не видит .NET 10 или не открывает <code>.slnx</code></b></summary>

Обновите Visual Studio через **Visual Studio Installer** и установите .NET 10 SDK: <https://dotnet.microsoft.com/download/dotnet/10.0>. Проверка в терминале: `dotnet --list-sdks`.

</details>

<details>
<summary><b>В Git Changes сотни файлов из <code>bin/</code> и <code>obj/</code></b></summary>

Файл `.gitignore` удалён или лежит не в корне репозитория. Верните его из шаблона в корень и ничего из `bin/` и `obj/` не коммитьте.

</details>

<details>
<summary><b>Тест в Test Explorer зелёный, а в CI красный</b></summary>

CI собирает **Release** на чистой машине. Повторите локально: `dotnet build -c Release`, затем `dotnet test -c Release`. Частые причины: тест зависит от текущей даты, локальных файлов или порядка запуска других тестов.

</details>
