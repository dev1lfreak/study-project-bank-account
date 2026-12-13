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

- **BankAccount.Api** — ASP.NET Core Minimal API, Swagger и аутентификация.
- **BankAccount.Application** — бизнес-правила и интерфейсы репозиториев.
- **BankAccount.Infrastructure** — EF Core, Npgsql и PostgreSQL.
- **BankAccount.UnitTests** — тесты xUnit.
