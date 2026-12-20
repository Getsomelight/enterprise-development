# Hotel — лабораторные работы № 4–5 «gRPC и клиентское приложение»

Курс «Разработка корпоративных приложений». REST API гостиницы на ASP.NET Core и .NET 10. Данные хранятся в PostgreSQL через Entity Framework Core. Отдельное приложение генерирует бронирования и передаёт их серверу потоковым методом gRPC. Клиентское приложение на Blazor WebAssembly обращается к REST API. PostgreSQL, API, генератор и клиент запускаются оркестратором Aspire.

| Параметр | Значение |
|---|---|
| Автор | Волянюк Максим Игоревич |
| Группа | 6412 |
| Вариант | 36 |
| Предметная область | Гостиница |
| База данных | PostgreSQL |
| Шина обмена | gRPC (client streaming) |
| Клиент | Blazor WebAssembly |
[Задание курса](https://github.com/itsecd/enterprise-development).

## Состав решения

```text
Hotel/
├── Hotel.slnx
├── src/
│   ├── Hotel.AppHost/                 # Aspire: PostgreSQL, API, генератор и клиент
│   ├── Hotel.ServiceDefaults/         # health checks и OpenTelemetry для API
│   ├── Hotel.Domain.Shared/           # общие перечисления, доступные Contracts
│   ├── Hotel.Domain/                  # сущности и интерфейсы репозиториев
│   ├── Hotel.Contracts/
│   │   ├── Dto/                       # DTO REST API
│   │   ├── Interfaces/                # интерфейсы сервисов
│   │   ├── Exceptions/               # бизнес-исключения
│   │   └── Protos/hotel-booking.proto # protobuf-контракт gRPC
│   ├── Hotel.Application/             # бизнес-логика и аналитика
│   ├── Hotel.Infrastructure.EfCore/   # DbContext, EF Core, миграции, PostgreSQL-репозитории
│   ├── Hotel.Client/                  # Blazor WebAssembly: интерфейс гостиницы
│   │   ├── Pages/                     # обзор, клиенты, типы номеров, номера, бронирования и аналитика
│   │   ├── Services/                  # HTTP-клиент REST API и обработка ошибок
│   │   └── wwwroot/appsettings.json   # адрес API, доступный браузеру
│   ├── Hotel.Api/
│   │   ├── Controllers/               # REST API
│   │   ├── Grpc/BookingImportGrpcService.cs # приём потока бронирований
│   │   └── Program.cs                 # DI, миграции и gRPC endpoint
│   └── Hotel.Generator/
│       ├── Generation/                # правила генерации бронирований с помощью Bogus
│       ├── Options/                   # настройки генератора и повторных подключений
│       ├── Services/                  # фоновая отправка gRPC-потока
│       └── Program.cs
└── tests/
    ├── Hotel.Tests/                   # аналитические и сервисные тесты
    └── Hotel.Infrastructure.InMemory/ # InMemory-репозитории для тестов
```

`Hotel.Generator` — отдельное приложение. В его `.csproj` единственная ссылка на проект решения — `Hotel.Contracts`. Генератор не ссылается на Domain, Application, Api, EF Core или ServiceDefaults. Перечисление `RoomCategory` вынесено в `Hotel.Domain.Shared`, на который ссылается контрактная библиотека; поэтому зависимость генератора от Contracts не приводит к ссылке на серверный Domain.

## Как работает обмен через gRPC

1. `Hotel.Generator` использует библиотеку **Bogus** (`Faker<BookingContract>` и `RuleFor`) для создания контрактов бронирований. Каждый контракт содержит идентификатор клиента, идентификатор номера, дату заезда и количество суток. Идентификаторы выбираются из диапазона начальных данных гостиницы.
2. `BookingGeneratorService` проверяет доступность gRPC endpoint сервера. При временной недоступности выполняются повторные попытки с экспоненциально увеличивающейся задержкой.
3. Генератор открывает один gRPC-вызов `ImportBookings` и передаёт отдельные сообщения `BookingContract` через `RequestStream.WriteAsync`. После отправки всех сообщений клиент вызывает `CompleteAsync`.
4. `BookingImportGrpcService` на стороне API читает поток через `IAsyncStreamReader<BookingContract>`. Каждое сообщение преобразуется в `BookingEditDto` и передаётся существующему `IBookingService.AddAsync`.
5. Сервис бронирований выполняет те же проверки, что и при REST-запросе: существование клиента и номера, корректность периода проживания и отсутствие пересечения с другими бронированиями. Репозиторий EF Core сохраняет запись в PostgreSQL.
6. После завершения потока сервер возвращает сводку: количество полученных, сохранённых и отклонённых бронирований, а также сообщения о причинах отказа.

Используется **client streaming**: один запрос gRPC содержит поток сообщений от генератора к серверу и завершается одним итоговым ответом. Это не Kafka и не брокер сообщений, поэтому отдельный брокер и политика подтверждения сообщений не нужны. Повторные попытки предусмотрены для начального подключения к gRPC endpoint. Поток после начала передачи автоматически целиком не переотправляется: часть бронирований уже может быть сохранена, поэтому повторная отправка всего потока могла бы создать дубликаты.

## Настройки генератора

Параметры находятся в `Hotel.Generator/appsettings.json`:

| Параметр | Значение по умолчанию | Назначение |
|---|---:|---|
| `Generator:TotalBookings` | 30 | Общее количество бронирований за один запуск |
| `Generator:BatchSize` | 5 | Количество сообщений между паузами в потоке |
| `Generator:DelayBetweenBatchesSeconds` | 2 | Пауза между группами сообщений |
| `Generator:MaxConnectionAttempts` | 10 | Максимум попыток дождаться API |
| `Generator:InitialRetryDelaySeconds` | 1 | Начальная задержка перед повторной проверкой API; далее удваивается до 30 секунд |
| `Grpc:ServerAddress` | задаёт Aspire | HTTPS endpoint API для gRPC |

Для генерации используется Bogus 35.6.5. Правила `Faker<BookingContract>` задают случайный `ClientId` от 1 до 10 и количество ночей от 1 до 5. `RoomId` выбирается циклически из диапазона 1–10, а даты заезда распределяются с шагом в 7 дней; поэтому бронирования одного номера внутри одного запуска разделены интервалом не менее 70 дней и не пересекаются. Базовая дата выбирается в будущем. Результат `Faker.Generate(count)` затем по одному контракту передаётся через gRPC client stream.

## Серверная обработка

В API зарегистрирован gRPC-сервис `BookingImportGrpcService`. Он не содержит собственной логики сохранения: каждое входящее сообщение проходит через `IBookingService`, поэтому gRPC-импорт использует те же проверки и PostgreSQL-репозитории, что и REST API. Некорректные или конфликтующие бронирования учитываются как отклонённые, остальные сообщения продолжают обрабатываться.

Существующие контроллеры, сервисы, DTO, EF Core-модели, миграции и аналитические запросы Lab2/Lab3 сохранены. REST API продолжает работать параллельно с gRPC endpoint.

## Клиентское приложение (Lab5)

`Hotel.Client` — отдельное приложение Blazor WebAssembly. Оно не содержит серверной бизнес-логики и обращается к существующему REST API через `HttpClient`. Проект ссылается на `Hotel.Contracts`, чтобы использовать те же DTO и перечисление `RoomCategory`.

В клиенте доступны разделы:

- обзор с количеством клиентов, номеров, типов номеров и бронирований;
- CRUD для клиентов, типов номеров, номеров и бронирований;
- аналитика: текущая занятость на выбранную дату, топ-5 бронируемых номеров, количество бронирований по каждому номеру, клиенты по категории номера и топ-5 клиентов по суммарной стоимости проживания.

Blazor WebAssembly работает в браузере и не может получить переменные окружения Aspire. Поэтому адрес API хранится в `src/Hotel.Client/wwwroot/appsettings.json` (`ApiBaseUrl`). Он соответствует фиксированному HTTPS-порту API из `Hotel.Api/Properties/launchSettings.json`. Если порт API меняется, нужно обновить и `ApiBaseUrl`.

Браузерный клиент и API имеют разные origin, поэтому API включает CORS только для HTTPS-origin клиента. AppHost передаёт этот origin через `Client__Origin`; разрешение не открывается для произвольных сайтов. Клиент запускается по HTTPS, чтобы браузер мог обращаться к HTTPS API без смешанного содержимого. Для локальной разработки должен быть доверен сертификат ASP.NET Core (`dotnet dev-certs https --trust`).

### Aspire

![Панель Aspire Dashboard](Hotel/screenshots/Aspire.png)

### Клиентское приложение

![Главная страница Hotel](Hotel/screenshots/Hotel_main_page.png)

![Страница клиентов](Hotel/screenshots/Hotel_clients_page.png)

![Страница типов номеров](Hotel/screenshots/Hotel_room-types_page.png)

![Страница номеров](Hotel/screenshots/Hotel_rooms_page.png)

![Страница бронирований](Hotel/screenshots/Hotel_booking_page.png)

### Аналитика

![Аналитика — часть 1](Hotel/screenshots/Hotel_analytics_page1.png)

![Аналитика — часть 2](Hotel/screenshots/Hotel_analytics_page2.png)

## Оркестрация Aspire

`Hotel.AppHost` описывает следующие основные ресурсы:

| Ресурс | Назначение |
|---|---|
| `postgres` / `hotel` | PostgreSQL-контейнер и база гостиницы; данные хранятся в Docker Volume |
| `api` | ASP.NET Core REST API и gRPC endpoint |
| `generator` | Отдельный процесс, генерирующий и передающий бронирования |
| `client` | Blazor WebAssembly — пользовательский интерфейс гостиницы |

Aspire передаёт API строку подключения PostgreSQL через `WithReference(database)` и ожидает готовности базы через `WaitFor(database)`. Генератор получает HTTPS endpoint API через конфигурацию `Grpc:ServerAddress` и запускается после готовности API. HTTPS endpoint API выведен напрямую, без прокси Aspire, чтобы использовать HTTP/2 для gRPC.

Пароль PostgreSQL задаётся секретным параметром `postgres-password` и хранится в User Secrets AppHost. Не помещайте пароль в `appsettings.json` или исходный код. Для существующего PostgreSQL Docker Volume пароль должен оставаться постоянным между запусками.

## Запуск и проверка

Требуются .NET SDK 10, Visual Studio 2026 и Docker Desktop с работающим Docker Engine.

1. Откройте `Hotel.slnx` в Visual Studio.
2. Убедитесь, что Docker Desktop запущен.
3. Выберите `Hotel.AppHost` как Startup Project.
4. Выберите профиль `https` и нажмите F5.
5. В Aspire Dashboard дождитесь готовности `postgres`, `hotel` и `api`. После этого запускаются `generator` и `client`.

Клиентское приложение доступно по HTTPS endpoint ресурса `client` (в локальном профиле — `https://localhost:3624`). Swagger REST API доступен по HTTPS endpoint ресурса `api` с путём `/swagger`. gRPC не отображается как REST endpoint в Swagger; он описан в `Protos/hotel-booking.proto`.

В интерфейсе ресурса `client` доступны операции с данными гостиницы и аналитические отчёты. В логах ресурса `generator` ожидаются сообщения о готовности gRPC-сервера, отправке заданного количества бронирований и итоговой сводке. В логах `api` отображаются полученные, сохранённые и отклонённые бронирования.

Для ручной проверки REST API используйте `src/Hotel.Api/Hotel.Api.http` или Swagger. Для проверки результата генератора выполните `GET /api/bookings` либо запросите количество строк в PostgreSQL:

```sql
SELECT COUNT(*) FROM "Bookings";
```

При первом запуске база содержит 13 начальных бронирований; после успешной работы генератора к ним добавляются новые записи (по умолчанию ещё 30, если все прошли проверки).

## Сборка и тесты

Из корневого каталога `Hotel`:

```powershell
dotnet restore .\Hotel.slnx
dotnet build .\Hotel.slnx
dotnet test .\Hotel.slnx
```

Юнит-тесты используют InMemory-репозитории и не требуют запущенных PostgreSQL и Aspire. Для проверки полного сценария генерации необходимо запускать `Hotel.AppHost`, поскольку генератор передаёт данные серверу по gRPC, а сервер сохраняет их в PostgreSQL.
