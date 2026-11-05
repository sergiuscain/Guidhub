# Development Plan — Guidhub

## Статус
Живой документ. Обновляется по мере прохождения шагов.

## Как пользоваться
- Каждый шаг = отдельный коммит.
- После каждого шага — `dotnet build` зелёный.
- Если шаг большой — он разбит на подшаги (`8.1`, `8.2`, ...).
- Не перескакивать. Не делать два шага за раз.
- Если контекст в чате потерян — начинать с первого незакрытого шага.

## Прогресс

| Этап | Статус |
|---|---|
| 0. Документы | ✅ Готово |
| 1. Скелет solution | ✅ Готово |
| 2. Пакеты и инфраструктура | ⬜ В работе |
| 3. Первая вертикаль (Health + EF + Docker) | ⬜ Не начат |
| 4. Аутентификация (Telegram + JWT) | ⬜ Не начат |
| 5. Модуль Accounts (профиль) | ⬜ Не начат |
| 6. Модуль Geography | ⬜ Не начат |
| 7. Модуль Tours | ⬜ Не начат |
| 8. Модуль Slots | ⬜ Не начат |
| 9. Модуль Bookings (заявки) | ⬜ Не начат |
| 10. Модуль Payments | ⬜ Не начат |
| 11. Модуль Notifications (заглушка) | ⬜ Не начат |
| 12. Модуль Admin (аудит, блокировки) | ⬜ Не начат |
| 13. Hangfire (очистка DeletedAt, сверка BookedCount) | ⬜ Не начат |
| 14. Фронтенд (отдельный проект) | ⬜ Не начат |
| 15. Деплой на VPS | ⬜ Не начат |

---

## Этап 0. Документы ✅

- `docs/01-mvp-scope.md` — v0.3
- `docs/02-erd-v0.md` — v1.1
- `docs/03-architecture.md` — v1.0
- `docs/04-site-rules.md` — скелет
- `docs/05-backlog.md` — финал
- `docs/adr/0001-naming.md` — Guidhub

---

## Этап 1. Скелет solution ✅

- 33 проекта в `src/` (8 модулей × 4 слоя + `Shared` + `Api`)
- 9 тестовых проектов в `tests/` (пустые)
- Все внутримодульные ссылки
- Все межмодульные ссылки (по матрице)
- `Guidhub.Api` + ссылки на все `*.Api`
- `Directory.Build.props`, `Directory.Packages.props` (CPM), `global.json`
- `dotnet build` зелёный

---

## Этап 2. Пакеты и инфраструктура (в работе)

### 2.1. MediatR + FluentValidation
**Куда:** `Directory.Packages.props` — версии; `*.Application` всех модулей — `<PackageReference>` без версии; `Guidhub.Api` — регистрация MediatR.
**Шаги:**
1. Добавить `MediatR`, `FluentValidation`, `FluentValidation.DependencyInjectionExtensions` в `Directory.Packages.props`.
2. В каждый `Guidhub.Modules.{X}.Application` добавить `<PackageReference Include="MediatR" />` и `<PackageReference Include="FluentValidation" />`.
3. В `Guidhub.Api` добавить `<PackageReference Include="MediatR" />` и `<PackageReference Include="FluentValidation.DependencyInjectionExtensions" />`.
4. Rebuild — зелёный.
5. Коммит.

### 2.2. EF Core + Npgsql
**Куда:** `*.Infrastructure` всех модулей.
**Шаги:**
1. Добавить `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.Design`, `Npgsql.EntityFrameworkCore.PostgreSQL` в `Directory.Packages.props`.
2. В каждый `Guidhub.Modules.{X}.Infrastructure` добавить `<PackageReference Include="Microsoft.EntityFrameworkCore" />`, `<PackageReference Include="Microsoft.EntityFrameworkCore.Design" />` (с `PrivateAssets="all"`), `<PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" />`.
3. Rebuild — зелёный.
4. Коммит.

### 2.3. Hangfire
**Куда:** `Guidhub.Api`, `Guidhub.Modules.Admin.Infrastructure`.
**Шаги:**
1. Добавить `Hangfire.AspNetCore`, `Hangfire.PostgreSql` в `Directory.Packages.props`.
2. В `Guidhub.Api` — `<PackageReference Include="Hangfire.AspNetCore" />`.
3. В `Guidhub.Modules.Admin.Infrastructure` — `<PackageReference Include="Hangfire.PostgreSql" />` (хранилище) и `Hangfire.Core`.
4. Rebuild — зелёный.
5. Коммит.

### 2.4. JWT
**Куда:** `Guidhub.Api`.
**Шаги:**
1. Добавить `Microsoft.AspNetCore.Authentication.JwtBearer` в `Directory.Packages.props`.
2. В `Guidhub.Api` — `<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" />`.
3. Rebuild — зелёный.
4. Коммит.

### 2.5. Тестовые пакеты (пока не нужны, но заложить)
**Куда:** `tests/*`.
**Шаги:**
1. Добавить `xunit`, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk`, `FluentAssertions`, `NSubstitute`, `NetArchTest.Rules`, `Testcontainers.PostgreSql`, `Microsoft.AspNetCore.Mvc.Testing` в `Directory.Packages.props`.
2. В каждый тестовый проект — соответствующие `<PackageReference>`.
3. Rebuild — зелёный.
4. Коммит.

### 2.6. Общие примитивы в `Guidhub.Shared`
**Шаги:**
1. Создать `Entity.cs`, `AggregateRoot.cs`, `ValueObject.cs`, `Result.cs`, `Error.cs`, `EntityId.cs`, `IEvent.cs`.
2. Rebuild — зелёный.
3. Коммит.

---

## Этап 3. Первая вертикаль (Health + EF + Docker)

### 3.1. DbContext для Accounts (первый)
**Шаги:**
1. В `Guidhub.Modules.Accounts.Infrastructure` создать `AccountsDbContext : DbContext`.
2. Создать `UsersConfiguration : IEntityTypeConfiguration<User>` (пока пустую или с базовыми полями).
3. Создать `AccountsDbContextFactory : IDesignTimeDbContextFactory<AccountsDbContext>` (для миграций).
4. Rebuild — зелёный.
5. Коммит.

### 3.2. Первая миграция
**Шаги:**
1. В `Guidhub.Modules.Accounts.Infrastructure` выполнить `dotnet ef migrations add InitialCreate -s ../../Guidhub.Api`.
2. Проверить сгенерированные файлы.
3. Rebuild — зелёный.
4. Коммит.

### 3.3. Docker + Postgres + Health
**Шаги:**
1. Создать `deploy/Dockerfile` (multi-stage: build + runtime, .NET 10).
2. Создать `deploy/docker-compose.yml` (app + db + caddy).
3. Создать `deploy/caddy/Caddyfile`.
4. Создать `.env.example`.
5. В `Guidhub.Api` добавить `/health` эндпоинт с проверкой `AccountsDbContext`.
6. В `Program.cs` добавить регистрацию `AccountsDbContext` со строкой подключения из конфига.
7. `docker compose up` — app отвечает на `/health` → `Healthy`.
8. Коммит.

---

## Этап 4. Аутентификация (Telegram + JWT)

### 4.1. Сущности Accounts
**Шаги:**
1. В `Accounts.Domain` создать `User`, `Role`, `UserRole`, `Guide`, `UserChild` (по ERD v1.1).
2. В `Accounts.Infrastructure` — конфигурации EF, миграция.
3. Коммит.

### 4.2. Telegram Login Widget + проверка hash
**Шаги:**
1. В `Accounts.Application` — `ITelegramAuthService` (интерфейс), `AuthenticateWithTelegramCommand`, `AuthenticateWithTelegramHandler`.
2. В `Accounts.Infrastructure` — `TelegramAuthService` (проверка hash).
3. Эндпоинт `POST /api/v1/auth/telegram` в `Accounts.Api`.
4. Коммит.

### 4.3. JWT выдача + middleware
**Шаги:**
1. В `Guidhub.Api` — настройка `JwtBearer`, `JwtOptions` (секрет, issuer, audience, срок 30 дней).
2. В `AuthenticateWithTelegramHandler` — выдача JWT в HttpOnly cookie.
3. Middleware `[Authorize]` на защищённых эндпоинтах.
4. Коммит.

### 4.4. Регистрация/логин через Telegram (фронт-заглушка)
**Шаги:**
1. Тестовый HTML с Telegram Login Widget (временный, для проверки).
2. Проверить полный флоу: виджет → эндпоинт → JWT в cookie → защищённый эндпоинт возвращает профиль.
3. Коммит.

---

## Этап 5. Модуль Accounts (профиль)

### 5.1. Профиль пользователя (CRUD)
- `GET /api/v1/users/me`, `PUT /api/v1/users/me`, `DELETE /api/v1/users/me` (soft-delete).
- Поля: `Username`, `FullName`, `Phone`, `Email`, `BloodType`, `EmergencyContacts`, `IsProfilePublic`.
- Валидация (FluentValidation).
- Коммит.

### 5.2. Дети в профиле
- `GET/POST/PUT/DELETE /api/v1/users/me/children`.
- Коммит.

### 5.3. Стать гидом
- `POST /api/v1/guides/me` — создать `Guide`-профиль (роль `Guide`, `Bio`, `PaymentDetails`).
- `PUT /api/v1/guides/me`.
- Коммит.

### 5.4. Публичный профиль
- `GET /api/v1/users/{username}` — публичный профиль (если `IsProfilePublic`).
- `GET /api/v1/guides/{username}` — публичный профиль гида.
- Коммит.

---

## Этап 6. Модуль Geography

### 6.1. Сущности + seed
- `Country`, `City`, `Location`, `CityChangeRequest`.
- Seed стран (Россия, Турция, Египет, ...) и городов (Москва, СПб, ...).
- Коммит.

### 6.2. Публичные эндпоинты
- `GET /api/v1/countries`, `GET /api/v1/countries/{id}/cities`, `GET /api/v1/cities/{id}/locations`.
- Коммит.

### 6.3. Создание локации гид ом
- `POST /api/v1/cities/{id}/locations` — создать локацию (с подсветкой дублей).
- Коммит.

### 6.4. Заявка на новый город
- `POST /api/v1/city-change-requests`.
- `GET /api/v1/admin/city-change-requests` (админ).
- `POST /api/v1/admin/city-change-requests/{id}/approve` / `/reject`.
- Коммит.

---

## Этап 7. Модуль Tours

### 7.1. Сущности Events + EventPhotos
- `Event`, `EventPhoto` (по ERD v1.1).
- Конфигурации EF, миграция.
- Коммит.

### 7.2. CRUD мероприятий (гид)
- `POST /api/v1/events` (Draft), `PUT`, `DELETE` (soft), `POST /{id}/publish`, `POST /{id}/archive`.
- Загрузка обложки + до 5 фото.
- Коммит.

### 7.3. Публичные эндпоинты
- `GET /api/v1/events/{id}`, `GET /api/v1/guides/{username}/events` (активные + архивные).
- Коммит.

---

## Этап 8. Модуль Slots

### 8.1. Сущности + CRUD
- `Slot`.
- `POST /api/v1/events/{id}/slots`, `PUT`, `DELETE`, `POST /{id}/cancel`.
- Коммит.

### 8.2. Публичные слоты
- `GET /api/v1/events/{id}/slots` (только активные).
- Коммит.

---

## Этап 9. Модуль Bookings (заявки)

### 9.1. Сущности
- `Booking`, `BookingChild` (по ERD v1.1).
- Коммит.

### 9.2. Заявка клиента
- `POST /api/v1/slots/{id}/bookings` → `Requested`.
- `GET /api/v1/bookings/me` — мои заявки.
- Коммит.

### 9.3. Подтверждение/отказ гида
- `POST /api/v1/bookings/{id}/approve` → `Approved` (публикует `BookingApproved`).
- `POST /api/v1/bookings/{id}/reject` с `RejectReason` → `Rejected`.
- `GET /api/v1/guides/me/bookings` — все заявки на мои мероприятия.
- Коммит.

### 9.4. Отмена
- `POST /api/v1/bookings/{id}/cancel` (клиент — до оплаты; гид — всегда).
- Публикует `BookingCancelled`.
- Коммит.

### 9.5. Обработчики событий
- `BookingApproved` → `Slots` (инкремент `BookedCount`), `Payments` (создать `Payment`).
- `BookingCancelled` → `Slots` (декремент), `Payments` (`IsCancelled = true`).
- `SlotCancelled` → `Bookings` (отмена всех).
- Коммит.

---

## Этап 10. Модуль Payments

### 10.1. Сущности + создание платежа
- `Payment` (по ERD v1.1).
- Обработчик `BookingApproved` → создать `Payment` (`PendingPayment` или `PaidLocally`).
- Коммит.

### 10.2. Клиент пометил «Оплатил»
- `POST /api/v1/payments/{id}/mark-paid` → `Paid`.
- Публикует `PaymentMarkedPaid`.
- Коммит.

### 10.3. Гид подтвердил
- `POST /api/v1/payments/{id}/confirm` → `Confirmed` (или сразу из `PendingPayment`).
- Публикует `PaymentConfirmed`.
- Коммит.

### 10.4. Возврат
- `POST /api/v1/payments/{id}/refund` (клиент/модератор/админ) → `Refunded`.
- Публикует `PaymentRefunded`.
- Коммит.

---

## Этап 11. Модуль Notifications (заглушка)

### 11.1. `NotificationLog` + обработчики
- `NotificationLog`.
- Обработчики всех событий (`BookingRequested`, `BookingApproved`, `PaymentMarkedPaid`, ...) — пишут в лог.
- Коммит.

### 11.2. Реальные TG-уведомления (пост-MVP, но можно в MVP)
- `ITelegramBotService`, отправка через Bot API.
- Коммит.

---

## Этап 12. Модуль Admin (аудит, блокировки)

### 12.1. `AuditLogs`
- `AuditLog`.
- Запись в аудит при действиях админа/модератора.
- Коммит.

### 12.2. Блокировки
- `POST /api/v1/admin/users/{id}/block` (с причиной), `POST /unblock`.
- `POST /api/v1/admin/guides/{id}/suspend`, `/unsuspend`.
- Коммит.

### 12.3. Админ-панель (минимальная)
- `GET /api/v1/admin/users`, `GET /api/v1/admin/guides`, `GET /api/v1/admin/audit-logs`.
- Коммит.

---

## Этап 13. Hangfire (фоновые задачи)

### 13.1. Настройка
- `Hangfire` в `Guidhub.Api`, хранилище в `guidhub_admin`.
- Dashboard `/hangfire` только для `Admin`.
- Коммит.

### 13.2. Ежедневная очистка `DeletedAt`
- Job: удалить `Users`/`Guides`/`Events`/`Slots` с `DeletedAt <= today`.
- Коммит.

### 13.3. Сверка `BookedCount`
- Job: пересчитать `Slots.BookedCount` по `Bookings`, при расхождении — `AuditLogs`.
- Коммит.

---

## Этап 14. Фронтенд (отдельный проект)

**Стек:** решить (React / Vue / Blazor / Razor Pages + htmx). Мой вариант — **React + TypeScript + Vite**, отдельный репозиторий или папка `frontend/`. API-first.

### 14.1. Каркас
- Vite + React + TS + роутинг + API-клиент.
- Коммит.

### 14.2. Аутентификация
- Telegram Login Widget.
- Хранение JWT (HttpOnly cookie).
- Коммит.

### 14.3. Кабинет гида
- Профиль, мероприятия, слоты, заявки, платежи.
- Коммит.

### 14.4. Публичные страницы
- `/g/{username}`, `/events/{id}`, запись.
- Коммит.

### 14.5. Кабинет клиента
- Мои заявки, платежи.
- Коммит.

### 14.6. Админ-панель
- Пользователи, гиды, заявки на города, аудит.
- Коммит.

---

## Этап 15. Деплой на VPS

### 15.1. Подготовка VPS
- Ubuntu 24.04, Docker, Docker Compose, swap 2 GB, firewall (ufw).
- Домен `guidhub.ru` → A-запись на IP.
- Коммит (скрипты в `deploy/`).

### 15.2. Запуск
- `docker compose up -d`, Caddy получает TLS.
- Миграции применяются.
- `/health` — Healthy.
- Коммит.

### 15.3. Бэкапы
- `deploy/backup.sh` — `pg_dump` каждой базы, cron, ротация 7 дней.
- Коммит.

### 15.4. Мониторинг (минимум)
- `docker stats`, `docker logs`, health-check.
- Коммит.

---

## Правила работы

1. Один шаг = один коммит.
2. После шага — `dotnet build` зелёный.
3. Если шаг ломается — не идти дальше, чинить.
4. Если появляется вопрос — записывать в `docs/05-backlog.md` (если пост-MVP) или решать сразу (если блокер).
5. Раз в неделю — просматривать `docs/06-development-plan.md`, обновлять статусы.
6. При переходе в новый чат — скидывать этот файл + `02-erd-v0.md` + `03-architecture.md`.

## Что дальше (после MVP)

См. `docs/05-backlog.md`. Волна 1: отзывы, TG-уведомления, SEO, жалобы, онбординг, массовые слоты, статистика.
