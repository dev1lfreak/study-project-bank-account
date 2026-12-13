# Bank Account API

Учебный REST API на C# и .NET 8 для работы с банковским счётом. Клиент создаёт счёт,
входит по его номеру и паролю, пополняет баланс, снимает деньги и просматривает историю.
PostgreSQL хранит баланс и операции. Каждое изменение баланса и соответствующая
запись в истории сохраняются в одной транзакции.

## Быстрый запуск

Понадобится Docker с поддержкой Linux-контейнеров и Docker Compose v2 с опцией `--wait`.
Все команды выполняются из корня репозитория.

1. Скопируйте [`.env.example`](.env.example) в `.env`. В PowerShell используйте
   `Copy-Item .env.example .env`, в Bash — `cp .env.example .env`.
   Если файл уже есть, сохраните свои настройки.
2. Замените значение `POSTGRES_PASSWORD` в `.env` на локальный пароль для PostgreSQL.
3. Запустите оба сервиса.

```sh
docker compose up --build --wait
```

Откройте [Swagger UI](http://localhost:5129/swagger). Первый запуск создаёт
таблицы `bank_accounts` и `transactions` через миграцию EF Core `InitialCreate`.
В таблице счетов хранится хеш пароля, который вычисляет ASP.NET Core Identity.

Команда `docker compose ps` показывает состояние сервисов. Если запуск не удался,
посмотрите `docker compose logs api postgres`. Запрос [GET /health/live](http://localhost:5129/health/live)
проверяет доступность процесса API. Состояние PostgreSQL проверяет сам Compose.

Остановите сервисы командой `docker compose down`. Счета и история сохранятся
в томе `postgres-data`. Переменные инициализации PostgreSQL действуют при создании
пустой базы. Изменение пароля в `.env` не меняет пароль в существующей базе.

## Первый сценарий в Swagger

1. Создайте счёт через `POST /api/accounts`. Передайте, например, `{"id": 42, "password": "demo-pass-42"}`.
2. Вызовите `POST /api/accounts/login` с тем же JSON. Скопируйте значение `accessToken` в **Authorize**.
3. Пополните счёт на 100,50 через `POST /api/accounts/replenish` с телом `{"amount": 100.50}`.
4. Снимите 20,25 через `POST /api/accounts/take` с телом `{"amount": 20.25}`.
5. Для нового счёта `GET /api/accounts/me/balance` вернёт `{"amount": 80.25}`, а
   `GET /api/accounts/me/history` покажет две операции.

Вне Swagger передавайте заголовок `Authorization: Bearer <accessToken>`.
API определяет счёт по токену. Непрозрачный токен ASP.NET Core действует 30 минут.
Для получения нового токена войдите повторно. Маршрута для `refreshToken` нет.

## Конфигурация и запуск через .NET SDK

[Compose](compose.yaml) публикует порты только на `127.0.0.1` и включает Swagger
в окружении Development. Это настройки для локальной разработки.

| Переменная | Назначение | По умолчанию |
| --- | --- | --- |
| `POSTGRES_PASSWORD` | Пароль пользователя PostgreSQL | Задайте в `.env` |
| `POSTGRES_USER` | Пользователь PostgreSQL | `postgres` |
| `POSTGRES_DB` | Имя базы | `postgres` |
| `POSTGRES_PORT` | Порт БД на компьютере | `6432` |
| `API_PORT` | Порт API на компьютере при запуске в Docker | `5129` |

Чтобы отлаживать API с .NET 8 SDK, остановите запущенный в Compose API
и поднимите только PostgreSQL.

```sh
docker compose up --wait postgres
```

Compose читает `.env` автоматически. Для `dotnet` задайте в окружении терминала
такой же `POSTGRES_PASSWORD` и остальные изменённые настройки PostgreSQL.
Например, в PowerShell используйте `$env:POSTGRES_PASSWORD = 'ваш-локальный-пароль'`.
Затем запустите API.

```sh
dotnet run --project src/BankAccount.Api
```

При локальном запуске API подключается к `localhost:6432`, внутри Compose — к
`postgres:5432`. Хост можно изменить через `POSTGRES_HOST`. Переменная
`ConnectionStrings__BankDatabase` задаёт полную строку подключения для локального API
и инструментов EF Core и имеет приоритет над `POSTGRES_*`.

## Архитектура

Стрелки показывают ссылки между проектами приложения. Пунктиром отмечено
подключение к внешней базе данных во время работы.

```mermaid
flowchart LR
    API["BankAccount.Api"] --> APP["BankAccount.Application"]
    API --> INF["BankAccount.Infrastructure"]
    INF --> APP
    INF -.-> DB[("PostgreSQL 16")]
```

| Проект | Ответственность |
| --- | --- |
| [Api](src/BankAccount.Api) | Маршруты Minimal API, проверка DTO, аутентификация, HTTP-ответы и Swagger |
| [Application](src/BankAccount.Application) | Создание счёта, вход, денежные операции, тип `Money` и интерфейсы репозиториев |
| [Infrastructure](src/BankAccount.Infrastructure) | Реализации репозиториев, контекст EF Core, миграции и подключение к PostgreSQL через Npgsql |

[Program.cs](src/BankAccount.Api/Program.cs) связывает проекты при запуске.
[AddInfrastructure](src/BankAccount.Infrastructure/DependencyInjection.cs) регистрирует
контекст и репозитории на время запроса. Для применения миграций при старте
приложение создаёт отдельную область видимости.

### Как проходит запрос на снятие

1. [HTTP-обработчик](src/BankAccount.Api/Endpoints/AccountEndpoints.cs) получает
   идентификатор счёта из аутентифицированного пользователя и проверяет тело запроса.
2. [TransactionService](src/BankAccount.Application/Services/Application/TransactionService.cs)
   создаёт значение `Money` и вызывает [IBankAccountRepository](src/BankAccount.Application/Repositories/IBankAccountRepository.cs).
3. Контейнер зависимостей подставляет [BankAccountRepository](src/BankAccount.Infrastructure/Repositories/BankAccountRepository.cs).
   Репозиторий выполняет операцию в PostgreSQL и возвращает `TransactionResult`.
4. Обработчик преобразует результат в HTTP-ответ. Например, при недостатке
   средств клиент получает `400 Bad Request` с описанием причины.

Интерфейс репозитория объявлен в Application. Благодаря этому тот же сервис
можно проверять с тестовой реализацией без подключения к PostgreSQL.

## Баланс, история и одновременные операции

[Money](src/BankAccount.Application/Domain/ValueObjects/Money.cs) хранит сумму как
`decimal`. Снять или внести можно от 0,01 до 1 000 000 включительно. Значения
с долями копейки отклоняются до обращения к базе. Баланс может быть нулевым
или превышать лимит одной операции. В PostgreSQL обе суммы имеют тип `numeric(18,2)`.

### Почему два списания не расходуют одни и те же деньги

При снятии [репозиторий](src/BankAccount.Infrastructure/Repositories/BankAccountRepository.cs)
вызывает `ExecuteUpdateAsync`. Условие достаточности средств и изменение баланса
входят в один запрос. Ниже приведён упрощённый SQL.

```sql
UPDATE bank_accounts
SET balance = balance - @amount
WHERE id = @accountId AND balance >= @amount;
```

Пусть на счёте 1 000 и одновременно поступили два запроса на снятие по 800.
При стандартном для PostgreSQL уровне изоляции `READ COMMITTED` второй запрос
ждёт завершения обновления той же строки. Если первый запрос зафиксирован,
PostgreSQL повторно проверяет условие для остатка 200. Второй запрос изменит
ноль строк. В истории останется одно успешное снятие.

Когда обновлено ноль строк, репозиторий отдельно проверяет существование счёта,
чтобы различить `AccountNotFound` и `InsufficientFunds`. При успешном списании
предварительного чтения баланса нет.

### Когда операция попадает в историю

Пополнение и снятие выполняются в явной транзакции EF Core. После изменения
баланса репозиторий добавляет запись в `transactions`, вызывает `SaveChangesAsync`
и затем `CommitAsync`. Если запись истории завершится ошибкой, транзакция
откатится вместе с изменением баланса.

Повторный HTTP-запрос считается новой операцией. Если клиент не получил ответ
после успешной фиксации, повтор может изменить баланс ещё раз. Поддержки
ключей идемпотентности пока нет.

## Тестирование

Для [BankAccount.UnitTests](tests/BankAccount.UnitTests) достаточно .NET 8 SDK.
Docker, запущенное API и настройки базы данных не требуются.
Из корня репозитория выполните те же шаги, что и [GitHub Actions](.github/workflows/dotnet.yaml).

```sh
dotnet restore BankAccount.sln
dotnet build BankAccount.sln --no-restore
dotnet test BankAccount.sln --no-build --verbosity normal
```

Для запуска только тестов денежных операций используйте фильтр xUnit через `dotnet test`.

```sh
dotnet test tests/BankAccount.UnitTests --filter "FullyQualifiedName~TransactionServiceTests"
```

| Область | Что проверяют тесты |
| --- | --- |
| [Денежные операции](tests/BankAccount.UnitTests/TransactionServiceTests.cs) и [Money](tests/BankAccount.UnitTests/MoneyTests.cs) | Границы сумм, копейки, недостаток средств и отсутствие отдельного чтения баланса перед списанием |
| [Создание счёта](tests/BankAccount.UnitTests/AccountServiceTests.cs), [вход](tests/BankAccount.UnitTests/LoginServiceTests.cs) и [хеширование](tests/BankAccount.UnitTests/PasswordHasherTests.cs) | Отклонение некорректных данных, передача хеша в репозиторий и проверка пароля |
| [Аутентификация](tests/BankAccount.UnitTests/AuthenticationTests.cs) и [ошибки API](tests/BankAccount.UnitTests/ApiExceptionHandlerTests.cs) | Требования авторизации маршрутов счетов, сохранение идентификатора в токене и формат ошибок валидации |
| [Миграции](tests/BankAccount.UnitTests/MigrationTests.cs) | Описание таблицы счетов и SQL начальной миграции, сгенерированный EF Core |

Сервисы работают с тестовыми реализациями репозиториев. Тесты миграций
генерируют SQL без его выполнения. Для ручной проверки всего пути от HTTP
до базы используйте [сценарий в Swagger](#первый-сценарий-в-swagger).
Конкурентные списания и откат при ошибке записи истории пока требуют
отдельных интеграционных тестов с PostgreSQL.
