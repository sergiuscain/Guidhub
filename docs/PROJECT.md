# Guidhub — Project Context

> Компактный контекст для нейросетей и нового чата.

## Что это
Платформа для гидов и клиентов: гид создаёт мероприятия и слоты, клиент записывается, оплата учитывается вручную (без платёжной интеграции). Вход только через Telegram. MVP на русском рынке.

## Стек
- **.NET 10** (SDK `10.0.100`, `rollForward: latestFeature`), C# 14.
- **ASP.NET Core** (Minimal APIs + контроллеры), **MediatR** (in-process события и CQRS), **FluentValidation**.
- **PostgreSQL 16**, EF Core (Code-First, `EnsureDeleted` + `EnsureCreated` при старте в dev).
- **JWT в HttpOnly cookie** (30 дней, без refresh). Telegram Login Widget.
- **Hangfire** (только для ежедневной очистки `DeletedAt`).
- **Scalar** для OpenAPI.

## Структура репозитория
- docs/ # PROJECT.md, todo.md, schema.dbml, ADR
- deploy/ # пока пусто (Docker, compose, .env — позже)
- src/
    - Guidhub.Api/ # точка входа: Program.cs, JWT middleware, Scalar
    - Guidhub.Shared/ # общие примитивы (Result, базовые классы, константы)
    - Accounts/ # 4 проекта: Api, Application, Domain, Infrastructure
    - Geography/ # 4 проекта
    - Tours/ # 4 проекта
    - Slots/ # 4 проекта
    - Bookings/ # 4 проекта
    - Payments/ # 4 проекта
    - Notifications/ # 4 проекта
- tests/ # пока пусто (тесты — в конце MVP)
- Корневые файлы: `.editorconfig`, `.gitignore`, `Directory.Build.props` (общие настройки: `net10.0`, `Nullable`, `ImplicitUsings`, `LangVersion: latest`), `Directory.Packages.props` (Central Package Management — все версии пакетов здесь), `global.json`, `Guidhub.slnx` (новый XML-формат solution, 33 проекта), `README.md`.

## Архитектура
- **Модульный монолит.** Каждый модуль — папка с 4 проектами: `Domain` / `Application` / `Infrastructure` / `Api`.
- **Clean Architecture внутри модуля.** `Domain` не зависит от EF/ASP.NET. `Application` — интерфейсы, DTO, хендлеры MediatR. `Infrastructure` — EF, конфигурации, внешние клиенты. `Api` — контроллеры, DI, маппинг эндпоинтов.
- **Database-per-module.** У каждого модуля свой `DbContext` и своя БД в одном контейнере Postgres (разные имена баз). **Между модулями нет FK** — связи только по ID.
- **Согласованность** — через MediatR-события (in-process). Outbox в MVP нет, риск рассинхрона принимаем.
- **Регистрация модуля:** `AddXModule` в `*.Api`, маппинг — `MapXModule`. В `Program.cs` вызываются оба.

## Ключевые решения (не пересматривать без причины)
1. **Гид — это роль**, а не отдельный тип аккаунта. Одна таблица `Users`, роли через `UserRoles`.
2. **Запись — это заявка** (`Requested` → `Approved`/`Rejected`), а не мгновенная запись.
3. **`Payments.Status` не затирается** при отмене: ставится `IsCancelled = true` + `CancelledAt`.
4. **`Locations` soft-delete** через `IsActive`, частичный уникальный индекс (`CityId`, `NormalizedName`) `WHERE IsActive = true`.
5. **Заглушки под backlog уже в модели:** `Users.CoinBalance`, `Guides.SubscriptionTier` — чтобы не делать миграции позже.
6. **Тесты не пишем до конца MVP** — сначала зелёный `dotnet build` после каждого шага.
