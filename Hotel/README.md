# Hotel — лабораторная работа № 3 «ORM»

Курс «Разработка корпоративных приложений». REST API для гостиницы на ASP.NET Core и .NET 10. Данные хранятся в PostgreSQL и доступны через Entity Framework Core. Сервер и база данных запускаются оркестратором Aspire.

| Параметр | Значение |
|---|---|
| Автор | Волянюк Максим Игоревич |
| Группа | 6412 |
| Вариант | 36 |
| Предметная область | Гостиница |
| База данных | PostgreSQL |
[Задание курса](https://github.com/itsecd/enterprise-development).

## Состав решения

```text
Hotel/
├── Hotel.slnx
├── src/
│   ├── Hotel.AppHost/
│   │   └── AppHost.cs                  # оркестрация PostgreSQL, базы hotel и API
│   ├── Hotel.ServiceDefaults/
│   │   └── Extensions.cs               # health checks, OpenTelemetry и Service Discovery
│   ├── Hotel.Domain/
│   │   ├── Models/                     # Client, RoomType, Room, Booking
│   │   ├── Enums/RoomCategory.cs       # категории номеров
│   │   ├── Interfaces/                 # интерфейсы репозиториев и RelationshipLock
│   │   └── Data/TestData.cs             # исходные данные для миграции и тестов
│   ├── Hotel.Contracts/
│   │   ├── Dto/                        # DTO запросов и ответов
│   │   ├── Interfaces/                 # интерфейсы сервисов
│   │   └── Exceptions/                 # исключение конфликта ресурсов
│   ├── Hotel.Application/
│   │   └── Services/                   # бизнес-логика, проверки и аналитические запросы
│   ├── Hotel.Infrastructure.EfCore/
│   │   ├── Data/
│   │   │   ├── HotelDbContext.cs
│   │   │   ├── HotelDbContextFactory.cs # контекст для команд EF Core Tools
│   │   │   ├── Configurations/         # конфигурации таблиц, ключей, связей и seed-данных
│   │   │   └── Migrations/             # миграция Initial и ModelSnapshot
│   │   ├── Repositories/               # репозитории на EF Core
│   │   └── RelationshipLock.cs         # синхронизация связанных операций
│   └── Hotel.Api/
│       ├── Controllers/                # HTTP-маршруты
│       ├── Middleware/                 # централизованная обработка исключений
│       ├── Program.cs                  # DI, подключение PostgreSQL и применение миграций
│       └── Hotel.Api.http              # примеры HTTP-запросов
└── tests/
    ├── Hotel.Infrastructure.InMemory/  # InMemory-репозитории для тестов
    └── Hotel.Tests/                    # тесты исходной аналитики и сервисов
```

Контроллеры получают интерфейсы сервисов через конструктор и принимают или возвращают DTO. Сервисы выполняют проверку входных данных, бизнес-правила и аналитические запросы, обращаются к интерфейсам репозиториев и преобразуют доменные объекты в DTO.

Интерфейсы репозиториев находятся в `Hotel.Domain`. Их рабочие реализации находятся в `Hotel.Infrastructure.EfCore` и используют `HotelDbContext`. Реализации `Hotel.Infrastructure.InMemory` перенесены в каталог `tests` и используются тестами; API регистрирует EF Core-репозитории, а не InMemory-репозитории. Поэтому переход со второй лабораторной на третью не потребовал переписывать сервисы и контроллеры: изменился механизм хранения данных.

## База данных

Модель базы описана в `HotelDbContext`. Для каждой доменной сущности создан отдельный класс `IEntityTypeConfiguration`: `ClientConfiguration`, `RoomTypeConfiguration`, `RoomConfiguration` и `BookingConfiguration`.

| Таблица | Первичный ключ | Основные поля и внешние ключи |
|---|---|---|
| `Clients` | `Id` | `PassportNumber`, `FullName`, `BirthDate`, `Citizenship` |
| `RoomTypes` | `Id` | `Category`, `Area`, `BedCount`, `HasBathroom`, `PricePerNight` |
| `Rooms` | `Id` | `RoomNumber`, `Floor`, `HasBalcony`, `TypeId` → `RoomTypes.Id` |
| `Bookings` | `Id` | `CheckInDate`, `Nights`, `ClientId` → `Clients.Id`, `RoomId` → `Rooms.Id` |

Особенности схемы:

- Идентификаторы имеют тип `integer` и генерируются PostgreSQL как `IDENTITY`.
- `Clients.PassportNumber` хранится как `varchar(20)`, `FullName` — `varchar(150)`, `Citizenship` — `varchar(80)`. Для номера паспорта создан уникальный индекс.
- `Rooms.RoomNumber` хранится как `varchar(10)`. Для номера комнаты создан уникальный индекс; для `TypeId` создан обычный индекс.
- `RoomTypes.Category` хранится как целое число — числовое представление `RoomCategory`. `Area` имеет тип `double precision`, `PricePerNight` — `numeric(18,2)`.
- `BirthDate` и `CheckInDate` имеют тип PostgreSQL `date`; время суток в этих полях не хранится.
- В доменных классах используются навигационные свойства. Внешние ключи `ClientId`, `RoomId` и `TypeId` задаются конфигурациями EF Core как отдельные FK-столбцы.
- Для всех трёх связей задан `DeleteBehavior.Restrict`: нельзя удалить клиента или номер, на которые ссылаются бронирования, а также тип номера, который используется комнатами.
- Для внешних ключей `Bookings.ClientId`, `Bookings.RoomId` и `Rooms.TypeId` созданы индексы.

`HotelDbContext` объявляет четыре набора `DbSet`: `Clients`, `RoomTypes`, `Rooms` и `Bookings`. Конфигурации автоматически подключаются через `ApplyConfigurationsFromAssembly`.

### Начальное заполнение и миграции

Начальные записи задаются через `HasData()` в конфигурациях сущностей. Источником данных служит `Hotel.Domain/Data/TestData.cs`. Миграция `20261208000000_Initial` создаёт четыре таблицы, первичные и внешние ключи, индексы и заполняет базу:

- 10 клиентов;
- 10 типов номеров;
- 10 номеров;
- 13 бронирований.

После вставки записей с заранее заданными ID миграция синхронизирует identity-последовательности PostgreSQL, чтобы следующие новые записи получили идентификаторы после максимальных начальных ID.

В режиме `Development` приложение API при запуске вызывает `Database.MigrateAsync()`. Поэтому недостающие миграции применяются автоматически; вручную создавать таблицы не требуется.

`HotelDbContextFactory` используется инструментами EF Core при работе с миграциями вне запуска Aspire. Она получает строку подключения из переменной окружения `ConnectionStrings__hotel`; логин и пароль не зашиты в исходный код.

Для создания следующей миграции из корневой папки `Hotel` сначала задаётся локальная строка подключения к доступному PostgreSQL (адрес, порт и пароль берутся из локальной конфигурации, не коммитятся в репозиторий):

```powershell
$env:ConnectionStrings__hotel = "Host=localhost;Port=<порт PostgreSQL>;Database=hotel;Username=postgres;Password=<пароль>"
dotnet ef migrations add <НазваниеМиграции> --project src/Hotel.Infrastructure.EfCore --startup-project src/Hotel.Api --output-dir Data/Migrations
```

Для обновления схемы вручную используется `dotnet ef database update` с теми же параметрами `--project` и `--startup-project`. При обычном запуске API в Development миграции применяются автоматически.

## Репозитории и загрузка связанных сущностей

EF Core-репозитории реализуют интерфейсы из Domain и выполняют CRUD через `HotelDbContext`. Для чтения бронирования загружаются клиент, номер и тип номера (`Include` и `ThenInclude`); при чтении номера загружается его тип. Это необходимо сервисам для построения DTO и расчёта стоимости проживания. Для запросов списков используется `AsNoTracking`, где изменение полученных сущностей не требуется.

Создание и изменение бронирования проверяет существование клиента и номера, а также отсутствие пересечения периода с другим бронированием того же номера. Интервал проживания считается полуоткрытым: дата заезда включается, дата выезда не включается. Сервисы также проверяют уникальность номера паспорта и номера комнаты и запрещают удаление объектов, на которые ссылаются другие записи. `RelationshipLock` синхронизирует связанные операции внутри одного экземпляра API; окончательную целостность дополнительно обеспечивают ограничения PostgreSQL.

## Оркестрация

`Hotel.AppHost` описывает ресурсы Aspire:

| Ресурс | Назначение |
|---|---|
| `postgres` | Контейнер PostgreSQL. Используется `ContainerLifetime.Persistent` и `WithDataVolume()`, поэтому данные сохраняются в Docker Volume между перезапусками. |
| `hotel` | База данных, созданная внутри ресурса PostgreSQL. |
| `api` | Проект `Hotel.Api`, запускаемый оркестратором. |

API получает строку подключения к базе через `.WithReference(database)`. В приложении она доступна под именем `ConnectionStrings__hotel`. `.WaitFor(database)` задаёт зависимость API от готовности базы данных. Контекст регистрируется через `AddNpgsqlDbContext<HotelDbContext>("hotel")`.

Пароль PostgreSQL передаётся AppHost как секретный параметр `postgres-password` и хранится локально в User Secrets, а не в `AppHost.cs`, `appsettings.json` или репозитории. Для настройки локального секрета используются команды:

```powershell
dotnet user-secrets init --project .\src\Hotel.AppHost\Hotel.AppHost.csproj
dotnet user-secrets set "Parameters:postgres-password" "<пароль>" --project .\src\Hotel.AppHost\Hotel.AppHost.csproj
```

При использовании постоянного Docker Volume пароль должен оставаться постоянным между запусками: изменение параметра контейнера само по себе не меняет пароль уже созданного пользователя PostgreSQL внутри существующего тома.

`Hotel.ServiceDefaults` подключает проверки состояния, Service Discovery, стандартную устойчивость HTTP-клиентов и OpenTelemetry. В режиме Development API публикует `/health` и `/alive`; логи, трассировки и метрики могут передаваться в Aspire Dashboard.

## DTO и проверки данных

| Сущность | Ответ API | Создание и изменение |
|---|---|---|
| Клиент | `ClientDto` | `ClientEditDto` |
| Тип номера | `RoomTypeDto` | `RoomTypeEditDto` |
| Номер | `RoomDto` | `RoomEditDto` |
| Бронирование | `BookingDto` | `BookingEditDto` |

`BookingDto` содержит вложенные DTO клиента и номера, дату выезда и полную стоимость проживания. `RoomDto` содержит `RoomTypeDto`. Доменные сущности напрямую через API не возвращаются.

В DTO используются атрибуты Data Annotations, а сервисы выполняют дополнительные проверки:

- Для клиента обязательны номер паспорта, ФИО и гражданство; дата рождения должна быть задана и не может быть в будущем. В БД номер паспорта ограничен 20 символами, ФИО — 150, гражданство — 80.
- Для типа номера проверяется допустимость `RoomCategory`, положительная площадь, количество кроватей и стоимость. В DTO заданы диапазоны площади 1–1000, количества кроватей 1–20 и стоимости от 0,01 до 100 000 000.
- Для номера проверяются номер комнаты, этаж 1–200 и существование типа номера. В БД номер комнаты ограничен 10 символами и уникален.
- Для бронирования требуются существующие клиент и номер, заданная дата заезда и количество суток от 1 до 3650. Периоды одного номера не должны пересекаться.

Ошибки валидации возвращаются как `400 Bad Request`, отсутствующая запись — `404 Not Found`, конфликт бизнес-правил или ограничений связанных данных — `409 Conflict`. Успешное создание возвращает `201 Created`, изменение и удаление — `204 No Content`. Неожиданные ошибки обрабатываются `ExceptionHandlingMiddleware`: клиент получает общий ответ `500 Internal Server Error`, подробности исключения записываются в журнал.

## REST API

Для четырёх сущностей реализованы базовые CRUD-операции.

| Сущность | Список и создание | Получение, изменение и удаление по ID |
|---|---|---|
| Клиенты | `GET /api/clients`, `POST /api/clients` | `/api/clients/{id}`: `GET`, `PUT`, `DELETE` |
| Типы номеров | `GET /api/room-types`, `POST /api/room-types` | `/api/room-types/{id}`: `GET`, `PUT`, `DELETE` |
| Номера | `GET /api/rooms`, `POST /api/rooms` | `/api/rooms/{id}`: `GET`, `PUT`, `DELETE` |
| Бронирования | `GET /api/bookings`, `POST /api/bookings` | `/api/bookings/{id}`: `GET`, `PUT`, `DELETE` |

Категории номеров в маршрутах и JSON передаются строками: `Economy`, `Standard`, `Luxury`, `Apartment`.

## Аналитические запросы

| Маршрут | Назначение |
|---|---|
| `GET /api/clients/by-room-type/{category}` | Клиенты, проживавшие в номерах указанной категории; дубликаты удаляются, результат сортируется по ФИО. |
| `GET /api/rooms/current-bookings?date=2025-03-10` | Номера, занятые на указанную дату. Если параметр `date` не передан, используется текущая дата сервера. |
| `GET /api/rooms/most-booked` | Топ-5 номеров по числу бронирований; при равенстве сортировка выполняется по номеру комнаты. |
| `GET /api/rooms/booking-counts` | Число бронирований для каждого номера, включая номера с нулём бронирований. |
| `GET /api/clients/top-spenders` | Топ-5 клиентов по суммарной стоимости проживания. |

На исходных данных миграции:

- на 10 марта 2025 года заняты номера `101` и `302`;
- топ бронируемых номеров: `101` — 3 бронирования, `102` — 2, `201` — 2, `202` — 1, `301` — 1;
- топ-5 клиентов по суммарной стоимости проживания: Козлов — 60 000, Егоров — 31 500, Волкова — 12 400, Григорьев — 9 800, Жукова — 9 000.

Суммарная стоимость рассчитывается как количество суток, умноженное на текущую стоимость проживания за сутки из связанного типа номера. Историческая стоимость на дату бронирования отдельно не сохраняется. Начальные даты бронирований относятся к 2025 году, поэтому при запуске в более позднюю дату запрос текущей занятости без параметра `date` может вернуть пустой список; для проверки начальных данных следует передавать `date=2025-03-10`.

## Запуск и проверка

Требуются .NET SDK 10 и Docker Desktop с работающим Docker Engine. Из корневой папки `Hotel` можно запустить оркестратор командой:

```powershell
dotnet run --project .\src\Hotel.AppHost --launch-profile https
```

В Visual Studio нужно открыть `Hotel.slnx`, выбрать `Hotel.AppHost` запускаемым проектом, указать профиль `https` и нажать F5. Aspire запускает PostgreSQL и API. При первом запуске Docker загружает образ PostgreSQL; дождитесь состояния `Running`/`Healthy` у ресурсов `postgres`, `hotel` и `api` в Aspire Dashboard.

Dashboard открывается по адресу, указанному в выводе AppHost (для профиля `https` в текущем `launchSettings.json` — `https://localhost:17115`). Swagger UI доступен по адресу API из Aspire Dashboard с путём `/swagger`; OpenAPI-документ — `/openapi/v1.json`. Для локального запуска API без оркестратора также предусмотрены профили `http` (`http://localhost:3621`) и `https` (`https://localhost:3622`).

Примеры запросов находятся в `src/Hotel.Api/Hotel.Api.http`. В них приведены запросы получения данных, аналитики и создания записей.

Для восстановления пакетов и сборки решения:

```powershell
dotnet restore .\Hotel.slnx
dotnet build .\Hotel.slnx
```

Для запуска тестов:

```powershell
dotnet test .\Hotel.slnx
```

Тесты используют `TestData` и InMemory-репозитории, поэтому для их выполнения не требуется запускать PostgreSQL или Docker. В решении есть пять исходных тестов аналитики и шесть тестов сервисного уровня.