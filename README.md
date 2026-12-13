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

2. Запустите PostgreSQL:

```bash
docker compose -f src/BankAccount.Infrastructure/docker/docker-compose.yaml up -d
```

3. Восстановите и запустите API:

```bash
dotnet restore BankAccount.sln
dotnet run --project src/BankAccount.Api/BankAccount.Api.csproj
```

API будет доступен по адресу `http://localhost:5129`. Swagger UI открывается по адресу `http://localhost:5129/swagger`.

Строка подключения находится в `src/BankAccount.Api/appsettings.json`. При запуске приложение автоматически применяет EF Core migrations.

### Схема базы данных

При первом запуске на пустой базе миграция `InitialCreate` создаёт таблицы
`bank_accounts` и `transactions`. Приложение хеширует пароль перед сохранением.

## Main endpoints

- `POST /api/accounts` — создать аккаунт.
- `POST /api/accounts/login` — войти.
- `GET /api/accounts/{id}/balance` — получить баланс.
- `POST /api/accounts/take` — снять деньги.
- `POST /api/accounts/replenish` — пополнить баланс.
- `GET /api/accounts/{id}/history` — получить историю операций.
