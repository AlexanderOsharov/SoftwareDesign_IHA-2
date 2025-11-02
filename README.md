# Отчёт по домашней работе №2 по курсу "Конструирование программного обеспечения"

**Студент:** Александр Ошаров  
**Группа:** БПИ248  
**Семинарист:** Виденин Сергей
Дата: 02.11.2025

## 1. Общая идея решения

### 1.1. Описание проекта

Целью проекта было разработать модуль "Учет финансов" для приложения ВШЭ-Банка, удовлетворяющий требованиям предметной области и использующий принципы SOLID, GRASP и паттерны GoF. Проект представляет собой консольное приложение на .NET 9.0, реализующее доменную модель и бизнес-логику управления финансами.

### 1.2. Реализованный функционал (в соответствии с основными и опциональными требованиями)

*   **Доменная модель:**
    *   `BankAccount`: Представляет банковский счёт с идентификатором, названием, текущим и начальным балансом.
    *   `Category`: Представляет категорию финансовой операции (доход/расход) с идентификатором и названием.
    *   `Operation`: Представляет финансовую операцию (доход/расход) с идентификатором, типом, суммой, датой, описанием, ссылками на счёт и категорию.
*   **Работа с доменной моделью:**
    *   **Создание, редактирование, удаление** счётов, категорий и операций через `FinanceFacade`.
    *   **Валидация** при создании и изменении (например, недопустимость отрицательного баланса при расходе).
*   **Аналитика:**
    *   Подсчёт разницы доходов и расходов за выбранный период (`AnalyticsService.GetBalanceDifferenceForPeriodAsync`).
    *   Группировка доходов и расходов по категориям за выбранный период (`AnalyticsService.GetIncomeByCategoryAsync`, `AnalyticsService.GetExpensesByCategoryAsync`).
    *   **Расширенная аналитика** (`AdvancedAnalyticsService`):
        *   Анализ финансового здоровья (`FinancialHealthReport`).
        *   Обнаружение потенциальных переводов между счетами (`DetectedTransfer`).
        *   Детальный анализ по категориям (`CategoryAnalysisReport`).
        *   Финансовый прогноз (`FinancialForecast`).
        *   Визуализация данных в консоли (ASCII-графики).
*   **Импорт и экспорт данных:**
    *   Экспорт всех данных в файлы форматов JSON, CSV, YAML (`FileImportExportService.ExportAllDataAsync`).
    *   Импорт данных из файлов форматов JSON, CSV, YAML (`FileImportExportService.ImportAllDataAsync`).
    *   Использование шаблонного метода для импорта из разных форматов (CSV, JSON, YAML) (`DataImporter`, `CsvImporter`, `JsonImporter`, `YamlImporter`).
*   **Управление данными:**
    *   Возможность пересчета баланса всех счетов на основе начального баланса и истории операций (`AnalyticsService.RecalculateBalancesAsync`, `BalanceRecalculationService.RecalculateAllBalancesAsync`).
*   **Статистика:**
    *   Измерение времени работы пользовательских сценариев (команд) с помощью паттерна `TimingCommandDecorator`.
### 1.3. Внесённые изменения и расширения

- Была добавлена поддержка **переводов между счетами** (`TransferBetweenAccountsCommand`, `TransferBetweenAccountsAsync` в `FinanceFacade`), что не было явно указано в базовых требованиях, но логично вытекает из концепции управления несколькими счетами.
- Был реализован **расширенный анализ** (`AdvancedAnalyticsService`) с функциями, выходящими за рамки базовых требований, но полезными для пользователя (здоровье финансов, прогнозирование).
- В доменные объекты (`BankAccount`, `Operation`) были добавлены методы для внутреннего управления балансом (`AddToBalance`, `SubtractFromBalance`, `SetBalance`), что упрощает поддержание согласованности данных при выполнении операций.

## 2. Принципы SOLID и GRASP

### 2.1. Принципы SOLID

*   **S (Single Responsibility Principle):**
    *   `BankAccount`, `Category`, `Operation` отвечают только за хранение и валидацию своих данных.
    *   `IRepository<T>` и его реализации (`AccountRepository`, `CategoryRepository`, `OperationRepository`) отвечают только за доступ к данным соответствующей сущности.
    *   `AnalyticsService`, `AdvancedAnalyticsService` отвечают только за аналитические расчёты.
    *   `FinanceFacade` отвечает только за предоставление унифицированного интерфейса к подсистеме.
    *   `DomainFactory` отвечает только за создание доменных объектов.
    *   `ICommand` и его реализации (`CreateAccountCommand`, `CreateOperationCommand` и т.д.) отвечают только за выполнение и отмену конкретной операции.
    *   `TimingCommandDecorator` отвечает только за измерение времени выполнения команды.
*   **O (Open/Closed Principle):**
    *   Система открыта для расширения (например, добавление новых команд, новых обработчиков файлов `IFileHandler`, новых стратегий аналитики).
    *   Система закрыта для модификации благодаря использованию интерфейсов (например, `IRepository`, `IAnalyticsService`, `ICommand`).
*   **L (Liskov Substitution Principle):**
    *   Все реализации интерфейсов (`IRepository`, `IFileHandler`, `ICommand`) могут быть использованы вместо их абстракций без изменения корректности работы программы.
*   **I (Interface Segregation Principle):**
    *   Интерфейсы (`IAccountRepository`, `ICategoryRepository`, `IOperationRepository`, `IAnalyticsService`, `IFileHandler`) разбиты на мелкие, специфичные для клиентов, что позволяет реализациям зависеть только от нужных им методов.
*   **D (Dependency Inversion Principle):**
    *   Модули высокого уровня (например, `FinanceFacade`, `AnalyticsService`) зависят от абстракций (`IRepository`, `IAnalyticsService`), а не от конкретных реализаций.
    *   Конкретные реализации (например, `InMemoryRepository`) также зависят от абстракций (`IRepository`).

### 2.2. Принципы GRASP

*   **High Cohesion (Высокая связность):**
    *   Каждый класс (`BankAccount`, `AnalyticsService`, `CommandInvoker`) обладает высокой внутренней связностью, его методы тесно связаны с его основной обязанностью.
    *   Паттерны (Command, Factory, Facade) способствуют высокой связности внутри отдельных компонентов.
*   **Low Coupling (Низкая связанность):**
    *   Классы связаны друг с другом через интерфейсы, что снижает жёсткую зависимость.
    *   `FinanceFacade` изолирует клиентов от сложности взаимодействия с репозиториями, фабриками и командами, снижая связанность.

## 3. Паттерны GoF

### 3.1. Порождающие паттерны

*   **Фабричный метод (Factory Method) / Абстрактная фабрика:**
    *   **Класс:** `DomainFactory`
    *   **Реализация:** Методы `CreateBankAccount`, `CreateCategory`, `CreateOperation`.
    *   **Обоснование:** Централизует создание доменных объектов, обеспечивая соблюдение их валидации и инкапсуляции логики создания. Это предотвращает дублирование кода валидации и упрощает изменение процесса создания объектов в будущем.
    *   **Файл:** `HseBank.Application/Patterns/Factory/DomainFactory.cs`

### 3.2. Структурные паттерны

*   **Фасад (Facade):**
    *   **Класс:** `FinanceFacade`
    *   **Реализация:** Предоставляет унифицированный интерфейс к сложной подсистеме (репозитории, фабрики, команды, аналитика).
    *   **Обоснование:** Упрощает использование подсистемы для клиентов (например, `MenuSystem`), скрывая сложность взаимодействия с множеством объектов. Улучшает читаемость и поддержку кода.
    *   **Файл:** `HseBank.Application/Patterns/Facade/FinanceFacade.cs`
*   **Прокси (Proxy):**
    *   **Класс:** `CachedRepositoryProxy<T>`
    *   **Реализация:** Добавляет функциональность кэширования к базовому репозиторию.
    *   **Обоснование:** Повышает производительность за счёт избежания повторных обращений к базовому хранилищу при частом чтении одних и тех же данных. Прозрачно для клиента.
    *   **Файл:** `HseBank.Application/Patterns/Proxy/CachedRepositoryProxy.cs`
*   **Декоратор (Decorator):**
    *   **Класс:** `TimingCommandDecorator`
    *   **Реализация:** Оборачивает объект `ICommand` и добавляет функциональность измерения времени выполнения/отмены.
    *   **Обоснование:** Позволяет динамически добавлять новую функциональность (измерение времени) к командам без изменения их исходного кода или кода других декораторов. Соответствует SRP.
    *   **Файл:** `HseBank.Application/Patterns/Command/TimingCommandDecorator.cs`
*   **Адаптер (Adapter):**
    *   **Интерфейс:** `IFileHandler`
    *   **Реализации:** `JsonFileHandler`, `CsvFileHandler`, `YamlFileHandler`.
    *   **Реализация:** Приводят API библиотек для работы с JSON, CSV, YAML к единому интерфейсу `IFileHandler`.
    *   **Обоснование:** Позволяет системе работать с различными форматами файлов, не завися от конкретных библиотек. Упрощает добавление новых форматов.
    *   **Файлы:** `HseBank.Infrastructure/FileHandlers/IFileHandler.cs`, `JsonFileHandler.cs`, `CsvFileHandler.cs`, `YamlFileHandler.cs`

### 3.3. Поведенческие паттерны

*   **Команда (Command):**
    *   **Интерфейс:** `ICommand`
    *   **Реализации:** `CreateAccountCommand`, `CreateOperationCommand`, `TransferBetweenAccountsCommand` и т.д.
    *   **Инвокер:** `CommandInvoker`
    *   **Реализация:** Инкапсулирует запрос как объект, позволяя передавать, хранить и отменять операции.
    *   **Обоснование:** Позволяет реализовать отмену/повтор операций, логирование, отложенные выполнения. Улучшает гибкость и расширяемость системы.
    *   **Файлы:** `HseBank.Application/Patterns/Command/ICommand.cs`, `CommandInvoker.cs`, `CreateAccountCommand.cs`, `CreateOperationCommand.cs` и другие `*Command.cs`
*   **Шаблонный метод (Template Method):**
    *   **Абстрактный класс:** `DataImporter`
    *   **Реализации:** `JsonImporter`, `CsvImporter`, `YamlImporter`.
    *   **Реализация:** Определяет общий алгоритм импорта данных, а конкретные шаги (чтение из файла) реализуются в подклассах.
    *   **Обоснование:** Избегает дублирования общей логики импорта (валидация, очистка, сохранение) между различными форматами файлов.
    *   **Файлы:** `HseBank.Application/Patterns/TemplateMethod/DataImporter.cs`, `JsonImporter.cs`, `CsvImporter.cs`, `YamlImporter.cs`
*   **Итератор (Iterator):**
    *   **Реализация:** Используется неявно через `IEnumerable<T>` и LINQ (`Where`, `Select`, `GroupBy`) в репозиториях, сервисах аналитики и `CommandInvoker`.
    *   **Обоснование:** Обеспечивает последовательный доступ к элементам коллекций (например, операций, команд истории) без раскрытия их внутреннего представления.
    *   **Файлы:** Повсеместно, например, `AnalyticsService.cs`, `OperationRepository.cs`, `CommandInvoker.cs`
*   **Наблюдатель (Observer):**
    *   **Реализация:** Используется неявно через DI-контейнер. Изменения в одном объекте (например, `BankAccount` при выполнении `CreateOperationCommand`) "наблюдаются" и влияют на другие части системы (например, `AnalyticsService` при анализе).
    *   **Обоснование:** Обеспечивает слабую связанность между объектами, когда изменение состояния одного объекта приводит к автоматическому обновлению других.
    *   **Файлы:** `ServiceCollectionExtensions.cs` (DI), `CreateOperationCommand.cs` (изменение баланса)
*   **Стратегия (Strategy):**
    *   **Интерфейс:** `IFileHandler`
    *   **Реализации:** `JsonFileHandler`, `CsvFileHandler`, `YamlFileHandler`.
    *   **Реализация:** Позволяет выбирать алгоритм работы с файлами (чтение/запись) во время выполнения.
    *   **Обоснование:** Обеспечивает гибкость при выборе формата обработки данных. Легко добавлять новые стратегии.
    *   **Файлы:** `HseBank.Infrastructure/FileHandlers/IFileHandler.cs`, `JsonFileHandler.cs`, `CsvFileHandler.cs`, `YamlFileHandler.cs`
*   **Синглтон (Singleton):**
    *   **Реализация:** Через регистрацию в DI-контейнере (`ServiceCollectionExtensions.cs`) как `Singleton` для `DomainFactory` и `CommandInvoker`.
    *   **Обоснование:** Гарантирует, что будет создан только один экземпляр фабрики и инвокера команд на всё приложение, что необходимо для их функциональности (например, хранение истории команд в `CommandInvoker`).
    *   **Файлы:** `ServiceCollectionExtensions.cs`, `DomainFactory.cs`, `CommandInvoker.cs`
*   **Мост (Bridge):**
    *   **Абстракция:** `IRepository<T>`, `IFileHandler`
    *   **Реализации:** `InMemoryRepository`, `AccountRepository`, `JsonFileHandler`, `CsvFileHandler` и т.д.
    *   **Реализация:** Отделяет абстракцию (например, интерфейс репозитория) от её реализации (например, конкретный способ хранения данных).
    *   **Обоснование:** Позволяет изменять реализацию (например, перейти от `InMemoryRepository` к `EntityFrameworkRepository`) независимо от клиентского кода, использующего `IRepository`.
    *   **Файлы:** `HseBank.Core/Interfaces/IRepository.cs`, `HseBank.Infrastructure/Repositories/InMemoryRepository.cs`, `HseBank.Infrastructure/FileHandlers/IFileHandler.cs`, `JsonFileHandler.cs`, `CsvFileHandler.cs`
*   **Компоновщик (Composite):**
    *   **Реализация:** Работа с коллекциями сущностей (`IEnumerable<BankAccount>`, `IEnumerable<Operation>`) и их агрегация (например, в `AnalyticsService`).
    *   **Обоснование:** Позволяет клиентскому коду одинаково обрабатывать как отдельные сущности, так и их группы.
    *   **Файлы:** `AnalyticsService.cs`, `FinanceFacade.cs`

## 4. Полное взаимодействие в проекте

Проект разделён на слои: `Core`, `Application`, `Infrastructure`, `ConsoleApp`.

*   **HseBank.Core:**
    *   **Entities:** Содержит доменные объекты (`BankAccount`, `Category`, `Operation`) с бизнес-логикой и валидацией.
    *   **Interfaces:** Определяет абстракции для репозиториев (`IRepository`, `IAccountRepository`, `ICategoryRepository`, `IOperationRepository`) и сервисов (`IAnalyticsService`).
    *   **Enums:** Определяет перечисления (`CategoryType`, `OperationType`).
    *   **Exceptions:** Содержит доменные исключения (`DomainException`).
*   **HseBank.Application:**
    *   **DI:** `ServiceCollectionExtensions.cs` регистрирует все зависимости в DI-контейнере.
    *   **Patterns:** Содержит реализации паттернов (Command, Factory, Facade, Proxy, Template Method).
    *   **Services:** Содержит бизнес-сервисы (`AnalyticsService`, `AdvancedAnalyticsService`, `FileImportExportService`, `BalanceRecalculationService`).
*   **HseBank.Infrastructure:**
    *   **Repositories:** Содержит реализации репозиториев (`InMemoryRepository`, `AccountRepository`, `CategoryRepository`, `OperationRepository`).
    *   **FileHandlers:** Содержит реализации `IFileHandler` (`JsonFileHandler`, `CsvFileHandler`, `YamlFileHandler`).
*   **HseBank.ConsoleApp:**
    *   **Program.cs:** Точка входа, настраивает DI и запускает `MenuSystem`.
    *   **Menu:** Содержит классы для работы с пользовательским интерфейсом консоли (`MenuSystem`, `MenuRenderer`, `ConsoleHelper`, `MenuOptions`).

### 4.1. Взаимодействие на примере создания операции

1.  Пользователь выбирает создание операции в `MenuSystem`.
2.  `MenuSystem` вызывает метод `FinanceFacade.CreateOperationAsync`.
3.  `FinanceFacade` получает необходимые зависимости (`IAccountRepository`, `IOperationRepository`, `DomainFactory`).
4.  `FinanceFacade` проверяет существование счёта и валидирует баланс (для расходов).
5.  `FinanceFacade` использует `DomainFactory.CreateOperation` для создания объекта `Operation`.
6.  `FinanceFacade` обновляет баланс `BankAccount`.
7.  `FinanceFacade` сохраняет изменения в `IAccountRepository` и `IOperationRepository`.
8.  Репозитории (`AccountRepository`, `OperationRepository`) взаимодействуют с базовым `InMemoryRepository` или `CachedRepositoryProxy`.

## 5. Инструкция по запуску приложения

1.  Убедитесь, что у вас установлен .NET 9.0 SDK.
2.  Откройте терминал/командную строку.
3.  Перейдите в директорию проекта `HseBank.ConsoleApp` (где находится `HseBank.ConsoleApp.csproj`).
4.  Выполните команду `dotnet run`.
5.  Приложение запустится, и отобразится главное меню. Следуйте инструкциям на экране.