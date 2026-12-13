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
docker compose -f src/BankAccount.Infrastructure/ConnectDataBase/docker/docker-compose.yaml up -d
```

3. Восстановите и запустите API:

```bash
dotnet restore BankAccount.sln
dotnet run --project src/BankAccount.Api/BankAccount.Api.csproj
```

API будет доступен по адресу `http://localhost:5129`. Swagger UI открывается по адресу `http://localhost:5129/swagger`.

Строка подключения находится в `src/BankAccount.Api/appsettings.json`. При запуске приложение автоматически применяет EF Core migrations.

### Обновление существующей базы

Для новой базы подготовка не нужна. Перед обновлением старой базы сделайте резервную копию.
Если применена только `InitialCreate` и уже есть счета, миграция `PasswordHash` остановится
до удаления старого столбца. Подготовьте в `bank_accounts` столбец `password_hash varchar(512)`,
заполните его для каждого счёта через совместимую с ASP.NET Core Identity процедуру переноса
или сброса паролей и проверьте результат перед повторным запуском. Миграция проверяет
только наличие непустых значений. Для отката заполненной базы восстановите резервную копию.

Если старая версия `PasswordHash` уже применена, новая миграция уберёт пустое значение
по умолчанию. Утраченные пароли она не восстановит. Для счетов с пустым хешем
нужен сброс пароля или восстановление из резервной копии.

## Main endpoints

- `POST /api/accounts` — создать аккаунт.
- `POST /api/accounts/login` — войти.
- `GET /api/accounts/{id}/balance` — получить баланс.
- `POST /api/accounts/take` — снять деньги.
- `POST /api/accounts/replenish` — пополнить баланс.
- `GET /api/accounts/{id}/history` — получить историю операций.
