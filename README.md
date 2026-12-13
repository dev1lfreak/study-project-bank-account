# Bank API

Учебный банковский backend на C# и .NET 8. API позволяет создавать аккаунты, входить в них, просматривать баланс, проводить операции с деньгами и получать историю транзакций.

## Архитектура

```text
BankAccount.Api -> BankAccount.Application
BankAccount.Api -> BankAccount.Infrastructure -> BankAccount.Application
```

- **BankAccount.Api** — HTTP endpoints, DTO, Swagger, DI и обработка ошибок.
- **BankAccount.Application** — бизнес-сервисы, entities, интерфейсы и хэширование паролей.
- **BankAccount.Infrastructure** — EF Core, PostgreSQL, migrations и repository implementations.

## Технологии

- C# / .NET 8
- ASP.NET Core Minimal API
- Entity Framework Core
- PostgreSQL / Npgsql
- Microsoft Identity PasswordHasher
- Swagger / Swashbuckle
- xUnit
- Docker Compose

## Запуск

1. Установите .NET 8 SDK и Docker.

2. Скопируйте `.env.example` в `.env` в корне проекта, задайте `POSTGRES_PASSWORD` и запустите PostgreSQL:

```bash
docker compose up --build --wait
```

Для запуска API через .NET SDK поднимите только БД командой `docker compose up -d postgres`.
Задайте в окружении API тот же `POSTGRES_PASSWORD` и остальные изменённые переменные PostgreSQL из `.env`. Затем выполните:

```bash
dotnet restore BankAccount.sln
dotnet run --project src/BankAccount.Api/BankAccount.Api.csproj
```

API будет доступен по адресу `http://localhost:5129`. Swagger UI открывается по адресу `http://localhost:5129/swagger`.

API и инструменты EF Core используют общие настройки PostgreSQL. Полная строка подключения
`ConnectionStrings__BankDatabase` имеет приоритет над переменными `POSTGRES_*`.
При запуске приложение автоматически применяет миграции EF Core.

### Схема базы данных

При первом запуске на пустой базе миграция `InitialCreate` создаёт таблицы
`bank_accounts` и `transactions`. Приложение хеширует пароль перед сохранением.

## Вход и операции по счёту

При создании счёта и входе передайте JSON с полями `id` и `password`.
В ответ на вход API выдаёт непрозрачный Bearer-токен ASP.NET Core на 30 минут.
Для операций по счёту укажите `Authorization: Bearer <accessToken>` или вставьте
значение `accessToken` в **Authorize** в Swagger. После истечения срока войдите
повторно. Обновление через `refreshToken` в этом проекте не реализовано.

Счёт определяется по токену. Для снятия и пополнения передайте только сумму,
например `{"amount": 125.50}`.

- `POST /api/accounts` — создать аккаунт.
- `POST /api/accounts/login` — войти.
- `GET /api/accounts/me/balance` — получить баланс.
- `POST /api/accounts/take` — снять деньги.
- `POST /api/accounts/replenish` — пополнить баланс.
- `GET /api/accounts/me/history` — получить историю операций.
