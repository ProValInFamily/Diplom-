# Diplom — АРМ управления заявками и выездными бригадами

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?logo=dotnet&logoColor=white) ![C#](https://img.shields.io/badge/C%23-12.0-239120?logo=csharp&logoColor=white) ![WPF](https://img.shields.io/badge/WPF-Windows-0078D4?logo=windows&logoColor=white) ![SQLite](https://img.shields.io/badge/SQLite-3-003B57?logo=sqlite&logoColor=white) ![EF Core](https://img.shields.io/badge/EF%20Core-3.1-512BD4) ![BCrypt](https://img.shields.io/badge/BCrypt.Net--Next-4.0.3-orange)

> Дипломный проект: настольное приложение (WPF) для автоматизации работы компании, выполняющей выездные работы.
> Ведёт клиентов, сотрудников, бригады, заявки и выезды, считает сопротивление цепи «фаза — ноль» и разграничивает доступ по ролям.

---

## Содержание

- [О проекте](#о-проекте)
- [Возможности](#возможности)
- [Технологический стек](#технологический-стек)
- [Архитектура](#архитектура)
- [Структура проекта](#структура-проекта)
- [Модель данных](#модель-данных)
- [Запуск](#запуск)
- [Известные ограничения](#известные-ограничения)
- [Автор](#автор)

---

## О проекте

**Diplom** — учебный дипломный проект, демонстрирующий разработку настольного приложения на **WPF** с применением паттерна **MVVM**, сервисного слоя и работы с базой данных **SQLite**.

Приложение представляет собой рабочее место сотрудника (АРМ), которое объединяет:

- учёт **заявок** от клиентов;
- учёт **клиентов**, **сотрудников** и **бригад** (до 10 человек в бригаде);
- планирование **выездов** бригад по заявкам;
- список **задач** с датами;
- **инженерный калькулятор** сопротивления цепи «фаза — ноль»;
- **профиль** пользователя;
- разграничение прав (**Admin** / **User**).

---

## Возможности

### Авторизация и роли
- Вход по логину и паролю (`LoginView`).
- Пароли новых пользователей хешируются алгоритмом **BCrypt** (`BCrypt.Net-Next`).
- Роль пользователя хранится в поле `Position` (`Admin` / `User`) и определяет, какое окно откроется после входа.
- Данные вошедшего пользователя кешируются в `CacheManager` (ключ `UserId`).

### Заявки и выезды
| Раздел | Что умеет |
|---|---|
| **Заявки** (`ListOfApplicationsControl`) | CRUD: ФИО, дата, e-mail, телефон, информация о заявке; постраничная навигация |
| **Клиенты** (`ListOfClientsControl`) | CRUD: ФИО, адрес, телефон; постраничная навигация |
| **Сотрудники** (`ListOfEmployeesControl`) | CRUD: ФИО, подразделение, дата найма (календарь), стаж, телефон, зарплата |
| **Бригады** (`ListOfBrigadesControl`) | Формирование бригады: номер и до **10 сотрудников**. Каждого участника можно выбрать из списка сотрудников или ввести вручную; постраничная навигация |
| **Выезды** (`ListOfExitsControl`) | CRUD: бригада, заявка, дата выезда (календарь), адрес, телефон, описание. Бригада и заявка выбираются из справочников |

### Задачи (`AcceptsWindowView`)
- Список задач с датой.
- Добавление, редактирование и удаление записей (SQLite, параметризованные запросы).

### Инженерный расчёт (`CalculateOfCircuitResistancePhaseZeroControl`)
- Расчёт сопротивления цепи «фаза — ноль» по значениям тока короткого замыкания.
- Ввод нескольких значений через пробел, результат — `R = 226 / Iкз`, округление до 2 знаков.
- Очистка полей одной кнопкой.

### Профиль (`ProfileView`)
- Личные данные пользователя: имя, фамилия, e-mail, стаж, подразделение, зарплата, телефон.

### Прочее
- Единый сервис навигации `WindowsService` (singleton): управляет окнами и представлениями, автоматически сопоставляет `UserControl` и `ViewModel` по имени через рефлексию.
- `RelayCommand` и `BaseViewModel` (`INotifyPropertyChanged`) — основа MVVM.
- Тема оформления и шаблоны кнопок в `Themes/Generic.xaml`.

---

## Технологический стек

| Слой | Технологии |
|---|---|
| Язык | C# 12 |
| Платформа | .NET Framework 4.8 (WPF), дополнительный проект `SelectPC` — .NET 8 (консоль) |
| UI | WPF (XAML), `Extended.Wpf.Toolkit` |
| Доступ к данным | **EF Core 3.1** (`Microsoft.EntityFrameworkCore.Sqlite`) + **ADO.NET** (`Microsoft.Data.Sqlite`) |
| БД | SQLite (`DiplomDB.db`) |
| Безопасность | `BCrypt.Net-Next` 4.0.3 |
| Сериализация | `Newtonsoft.Json` |
| Среда | Visual Studio 2022 |

---

## Архитектура

Приложение построено по паттерну **MVVM** с выделенным сервисным слоем:

```mermaid
flowchart TD
    A[App.xaml.cs<br/>OnStartup] --> WS[WindowsService<br/>singleton]
    WS --> LV[LoginView / LoginViewModel]
    LV -->|Admin| AW[AdminWindowView]
    LV -->|User| UW[UserWindowView / UserWindowViewModel]
    UW -->|навигация| CV[CurrentView]
    CV --> P[ProfileView]
    CV --> F[FilesView]
    CV --> AC[AcceptsWindowView]
    CV --> CL[CalculateWindowView]
    CV --> AP[ApplicationsWindowView]

    AP --> LApp[ListOfApplicationsControl]
    AP --> LE[ListOfEmployeesControl]
    AP --> LC[ListOfClientsControl]
    AP --> LX[ListOfExitsControl]
    AP --> LB[ListOfBrigadesControl]
    CL --> Calc[CalculateOfCircuitResistancePhaseZeroControl]

    LV --> DS[DatabaseService / IDatabaseService]
    DS --> EF[ApplicationContext<br/>EF Core DbContext]
    LApp --> SQL[(SQLite<br/>DiplomDB.db)]
    LE --> SQL
    LC --> SQL
    LX --> SQL
    LB --> SQL
    AC --> SQL
    EF --> SQL
```

### Ключевые решения

- **`WindowsService`** — синглтон-навигатор: создаёт окна и `UserControl`-ы, связывает их с `ViewModel`, переключает `CurrentView`. Пары «представление — модель представления» ищутся по соглашению имён (`FooView` ↔ `FooViewModel`).
- **Два способа работы с данными** (демонстрация разных подходов в рамках диплома):
  - `DatabaseService` / `UserService` — через **EF Core** (`ApplicationContext`);
  - элементы списков и `AcceptsWindowViewModel` — через **ADO.NET** (`SqliteConnection`, параметризованные запросы).
- **`CacheManager`** — статический словарь для обмена данными между моделью представления и окнами (например, `UserId` после входа).
- **`RelayCommand`** — реализация `ICommand` для привязки команд к кнопкам.

---

## Структура проекта

```text
Diplom-/
├── Diplom.sln
├── Diplom/                          # основной WPF-проект (.NET Framework 4.8)
│   ├── App.xaml(.cs)                # точка входа, запуск окна авторизации
│   ├── Base/                        # BaseViewModel, RelayCommand, WindowBaseViewModel
│   ├── Controls/                    # UserControl-ы разделов (заявки, клиенты, сотрудники,
│   │                                #   бригады, выезды, расчёт сопротивления)
│   ├── Converters/                  # BoolToVisibilityConverter
│   ├── Infrastructure/              # ApplicationContext (EF Core), BaseModel, обёртки окон
│   ├── Interface/                   # IDatabaseService
│   ├── Models/                      # доменные модели (Application, Brigade, Client, Employee,
│   │                                #   Exit, Accepts, Profile, User, Log, File, Customers)
│   ├── Services/                    # DatabaseService, UserService, CacheManager,
│   │                                #   ConfigurationService, WindowsService
│   ├── ViewModels/                  # Login, UserWindow, Applications, Calculate, Accepts, Profile…
│   ├── Views/                       # LoginView, UserWindowView, AdminWindowView, …
│   ├── Themes/                      # Generic.xaml — стили и шаблоны
│   ├── Images/                      # иконки интерфейса
│   └── Diplom.csproj
├── SelectPC/                        # вспомогательная консоль (.NET 8) — вывод имени ПК
└── README.md
```

---

## Модель данных

Файл базы данных — **`DiplomDB.db`** (SQLite) в рабочей папке приложения.

| Таблица | Назначение | Основные поля |
|---|---|---|
| `Users` | учётные записи | `Id`, `Login`, `Password`, `Position` |
| `Profiles` | профили сотрудников | `Id`, `Name`, `FirstName`, `Email`, `Experience`, `Salary`, `Division`, `NumberPhone`, `UserId`, `DateOfEmployment` |
| `Employees` | сотрудники | `Id`, `FIO`, `Division`, `DateOfEmployment`, `WorkExperience`, `Phone`, `Salary` |
| `Clients` | клиенты | `Id`, `FIO`, `Phone`, `Adress` |
| `Applications` | заявки | `Id`, `FIO`, `Email`, `Date`, `Phone`, `Info` |
| `Brigades` | бригады | `Id`, `FirstFIO`…`TenthFIO`, `IsEmployees1`…`IsEmployees10` |
| `Exits` | выезды | `Id`, `BrigadeId`, `ApplicationId`, `Date`, `Address`, `Phone`, `Description` |
| `Accepts` | задачи | `Id`, `Accepts`, `Date` |
| `Files` | файлы | `Id`, `FileName`, `FilePath` |
| `Logs` | журнал действий | `Id`, `nameAction`, `Des`, `Date`, `User`, `Result` |

> Схема создаётся отдельно (скрипта миграций в репозитории нет) — при первом запуске файл `DiplomDB.db` с указанными таблицами должен уже существовать.

---

## Запуск

### Требования
- Windows 10/11 (x64);
- Visual Studio 2022 с рабочей нагрузкой **«Разработка классических приложений .NET»**;
- .NET Framework 4.8;
- доступ в интернет для восстановления NuGet-пакетов (или локальный кеш).

### Шаги
1. Клонировать репозиторий:
   ```bash
   git clone https://github.com/ProValInFamily/Diplom-.git
   ```
2. Открыть `Diplom.sln` в Visual Studio 2022.
3. Восстановить NuGet-пакеты (`Build → Restore NuGet Packages`).
4. Создать/положить файл `DiplomDB.db` (SQLite) в папку с исполняемым файлом.
5. Выбрать проект **Diplom** запускаемым и нажать **F5**.

### Учётные записи
- Роль задаётся полем `Position`: `Admin` — администратор, `User` — пользователь.
- Пароль при добавлении пользователя хешируется BCrypt.

---

## Известные ограничения

- Разделы **«Файлы»** (`FilesWindowView`) и **«Администратор»** (`AdminWindowView`) — заготовки.
- Часть форм использует прямое чтение/запись SQLite без ORM, часть — EF Core; в перспективе — единый слой доступа к данным.
- Схема БД и тестовые данные в репозиторий не входят.
- Проект учебный, покрытие тестами отсутствует.

---

## Автор

**Валера Проць** (GitHub: [@ProValInFamily](https://github.com/ProValInFamily)) — дипломный проект.
