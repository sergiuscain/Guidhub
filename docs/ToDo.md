# Guidhub — Todo

> Живой статус проекта. Колонки = статус. Порядок карточек сверху вниз = порядок выполнения.
> Контекст проекта — `docs/PROJECT.md`. Схема данных — `docs/schema.dbml`.

## В работе

<!-- Пусто. Перетащи сюда первую задачу, когда начнёшь. -->

## В плане

### 5.1. Валидация профиля (FluentValidation)
  - tags: [accounts, validation]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [ ] UpdateProfileCommandValidator
      - [ ] Подключить в pipeline (ValidationBehavior, если ещё нет)
      - [ ] Проверить 400 на невалидные данные
  - description: Валидаторы для PUT /users/me. Обязательные Phone (формат), FullName (не пустой). Опциональные Email (формат), DateOfBirth (не в будущем). Регистрация валидаторов в Accounts.Application.

### 6.1. Сущности Geography (Country, Region, City, Location) + seed
  - tags: [geography, domain, infra]
  - priority: critical
  - defaultExpanded: false
  - steps:
      - [ ] Country, Region, City, Location, GeographyChangeRequest в Geography.Domain
      - [ ] GeographyDbContext + IEntityTypeConfiguration (индексы из schema.dbml)
      - [ ] Seed данные (Россия -> Крым -> Симферополь -> Парк; США -> Калифорния -> Лос-Анджелес)
      - [ ] GeographyModule в Geography.Api (AddGeographyModule + InitializeGeographyModuleAsync)
      - [ ] Подключить в Program.cs
      - [ ] dotnet build зелёный, коммит
  - description: Первый шаг Этапа 6. Новая иерархия: Страна -> Регион -> Город -> Локация. EnsureDeleted + EnsureCreated при старте.

### 6.2. Публичные эндпоинты Geography
  - tags: [geography, api]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [ ] Queries + Handlers (MediatR) для получения стран и регионов
      - [ ] Endpoints + MapGeographyModule
      - [ ] Проверить через Scalar
  - description: GET /api/v1/countries, GET /api/v1/countries/{id}/regions, GET /api/v1/regions/{id}/cities, GET /api/v1/cities/{id}/locations. Только IsActive = true.

### 6.3. Создание локации гидом
  - tags: [geography, api, guides]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [ ] CreateLocationCommand + Validator
      - [ ] Handler с проверкой дубликата
      - [ ] Endpoint с [Authorize]
      - [ ] Коммит
  - description: POST /api/v1/cities/{id}/locations. Только роль Guide. Проверка на дубликат по NormalizedName.

### 6.4. Заявка на изменение географии (свободный текст)
  - tags: [geography, api]
  - priority: medium
  - defaultExpanded: false
  - steps:
      - [ ] CreateGeographyChangeRequestCommand + Handler
      - [ ] Endpoint POST /api/v1/geography/requests с [Authorize]
      - [ ] Коммит
  - description: POST /api/v1/geography/requests. Гид пишет в свободной форме ("Пхукет, Таиланд"), что ему не хватает для создания мероприятия. Заявка падает в БД со статусом Pending. Ты (Админ) вручную создаешь нужные страны/регионы/города и закрываешь заявку. Админские эндпоинты approve/reject — в Этапе 12.

### 7.1. Сущности Tours (Event, EventPhoto)
  - tags: [tours, domain]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [ ] Event, EventPhoto в Tours.Domain
      - [ ] ToursDbContext + конфигурации
      - [ ] ToursModule + Program.cs
      - [ ] Коммит
  - description: По docs/schema.dbml. EventPhoto ON DELETE CASCADE. Event.Status: Draft/Published/Archived.

### 7.2. CRUD мероприятий для гида
  - tags: [tours, api]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [ ] Create/Update/Publish/Delete команды
      - [ ] Endpoints с [Authorize] (роль Guide)
      - [ ] Коммит
  - description: Гид создаёт/редактирует/публикует свои Event. Soft-delete. Гид видит только свои. Публикация: Draft -> Published.

### 7.3. Публичные эндпоинты Tours
  - tags: [tours, api]
  - priority: medium
  - description: GET /api/v1/guides/{username}/events (Published + Archived), GET /api/v1/events/{id} (публичная карточка). Без авторизации.

### 8.1. Сущности Slots + CRUD
  - tags: [slots, domain, api]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [ ] Slot в Slots.Domain + SlotsDbContext
      - [ ] SlotsModule + Program.cs
      - [ ] Create/Update/Cancel команды + endpoints
      - [ ] Коммит
  - description: По docs/schema.dbml. BookedCount — денормализация. Валидация StartsAt (не в прошлом), Capacity > 0. Создание слотов только для своих Event.

### 8.2. Публичные слоты
  - tags: [slots, api]
  - priority: medium
  - description: GET /api/v1/events/{id}/slots — только Active, StartsAt > now. Без авторизации.

### 9.1. Сущности Bookings
  - tags: [bookings, domain]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [ ] Booking, BookingChild в Bookings.Domain
      - [ ] BookingsDbContext + конфигурации
      - [ ] BookingsModule + Program.cs
      - [ ] Коммит
  - description: По docs/schema.dbml. Статусы: Requested/Approved/Rejected/Cancelled. AttendedAt.

### 9.2. Заявка клиента на слот
  - tags: [bookings, api]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [ ] CreateBookingCommand + Validator
      - [ ] Handler + публикация события BookingRequested
      - [ ] Endpoint
      - [ ] Коммит
  - description: POST /api/v1/slots/{id}/bookings. [Authorize]. AdultsCount, ChildrenCount, Phone, Comment. Status = Requested.

### 9.3. Подтверждение/отказ гида
  - tags: [bookings, api]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [ ] Approve endpoint (только гид-владелец)
      - [ ] Reject endpoint с RejectReason
      - [ ] Публикация BookingApproved / BookingRejected
      - [ ] Коммит
  - description: POST /api/v1/bookings/{id}/approve и /reject. Approve -> Approved + событие (Payments создаст Payment, Slots инкремент). Reject -> Rejected + RejectReason.

### 9.4. Отмена записи
  - tags: [bookings, api]
  - priority: medium
  - description: POST /api/v1/bookings/{id}/cancel. Клиент (только до оплаты) или гид (всегда). IsCancelled = true, CancelledBy = Client/Guide. Событие BookingCancelled.

### 9.5. Обработчики событий Bookings
  - tags: [bookings, events]
  - priority: medium
  - defaultExpanded: false
  - steps:
      - [ ] Обработчик BookingApproved (Slots инкремент, Payments создать Payment)
      - [ ] Обработчик BookingCancelled (Slots декремент, Payments IsCancelled)
      - [ ] Идемпотентность
      - [ ] Коммит
  - description: Подписки на события. Идемпотентные обработчики.

### 10.1. Сущности Payments + создание
  - tags: [payments, domain]
  - priority: medium
  - defaultExpanded: false
  - steps:
      - [ ] Payment в Payments.Domain + PaymentsDbContext
      - [ ] PaymentsModule + Program.cs
      - [ ] Обработчик BookingApproved -> создать Payment
      - [ ] Коммит
  - description: По docs/schema.dbml. Один Payment на Booking. Создаётся по BookingApproved (или PaidLocally, если без предоплаты).

### 10.2. Клиент пометил «Оплатил»
  - tags: [payments, api]
  - priority: medium
  - description: POST /api/v1/payments/{id}/mark-paid. Только клиент-владелец. PendingPayment -> Paid, ClientMarkedPaidAt = now. Событие PaymentMarkedPaid.

### 10.3. Гид подтвердил оплату
  - tags: [payments, api]
  - priority: medium
  - description: POST /api/v1/payments/{id}/confirm. Только гид-владелец (или админ). Paid -> Confirmed. Событие PaymentConfirmed.

### 10.4. Возврат
  - tags: [payments, api]
  - priority: low
  - description: POST /api/v1/payments/{id}/mark-refunded. Клиент помечает «Получил возврат». Status -> Refunded.

### 11.1. NotificationLog + обработчики (заглушка)
  - tags: [notifications, domain]
  - priority: low
  - defaultExpanded: false
  - steps:
      - [ ] NotificationLog в Notifications.Domain + DbContext
      - [ ] Обработчики событий (пишут в БД, Channel = Log)
      - [ ] NotificationsModule + Program.cs
      - [ ] Коммит
  - description: По docs/schema.dbml. Просто пишут в БД. Реальная отправка в TG — пост-MVP.

### 12.1. AuditLogs
  - tags: [admin, domain]
  - priority: low
  - description: По docs/schema.dbml. AuditLogs для действий админ/модератора. AdminDbContext.

### 12.2. Блокировки пользователей/гидов
  - tags: [admin, api]
  - priority: low
  - description: POST /api/v1/admin/users/{id}/block, /unblock, POST /api/v1/admin/guides/{id}/suspend. Только Admin/Moderator. Пишет в AuditLogs.

### 13.1. Настройка Hangfire
  - tags: [infra, hangfire]
  - priority: low
  - description: Подключить Hangfire. Отдельная БД guidhub_hangfire или схема в одной из БД. Dashboard защищён.

### 13.2. Ежедневная очистка DeletedAt
  - tags: [hangfire, accounts]
  - priority: low
  - description: Job раз в сутки: найти Users с DeletedAt <= now - 30 дней, физически удалить.

### 13.3. Сверка BookedCount
  - tags: [hangfire, slots]
  - priority: low
  - description: Job раз в сутки: сверить Slots.BookedCount с COUNT(Bookings WHERE Status = Approved AND IsCancelled = false).

### 14.1. Фронтенд: каркас (React + TS + Vite)
  - tags: [frontend]
  - priority: low
  - description: Отдельный проект вне src/. Каркас, роутинг, API-клиент.

### 14.2. Фронтенд: аутентификация (Telegram Login Widget)
  - tags: [frontend]
  - priority: low
  - description: Кнопка «Войти через Telegram», POST /api/v1/auth/telegram, работа с HttpOnly cookie.

### 15.1. Деплой: подготовка VPS
  - tags: [deploy]
  - priority: low
  - description: Ubuntu, Docker, swap, домен, DNS.

### 15.2. Деплой: запуск (Docker Compose)
  - tags: [deploy]
  - priority: low
  - description: docker-compose с app + postgres + caddy. .env. TLS.

## Выполнено

### Этап 0. Документы
  - tags: [docs]
  - priority: high
  - description: MVP Scope, ERD, Architecture, Site Rules, ADR-0001. Сейчас частично заменено на PROJECT.md + schema.dbml.

### Этап 1. Скелет solution
  - tags: [infra]
  - priority: high
  - description: 33 проекта в src/, Guidhub.slnx, Directory.Build.props, Directory.Packages.props (CPM).

### Этап 2. Пакеты и инфраструктура
  - tags: [infra]
  - priority: high
  - description: MediatR, FluentValidation, EF Core + Npgsql, Hangfire, JwtBearer. Guidhub.Shared.

### Этап 3. Первая вертикаль (Health + EF)
  - tags: [infra, api]
  - priority: high
  - description: AccountsDbContext + EnsureCreated при старте. /health с проверкой БД.

### Этап 4. Аутентификация (Telegram + JWT)
  - tags: [auth, api]
  - priority: critical
  - description: User, Role, UserRole, Guide, UserChild. TelegramAuthService. POST /api/v1/auth/telegram (JWT в куку). JWT middleware в Program.cs. Dev-login для тестов.

### 5.1. Профиль пользователя и удаление
  - tags: [accounts, api]
  - priority: high
  - description: GET /api/v1/users/me, PUT /api/v1/users/me, DELETE /api/v1/users/me (soft-delete). Toggle privacy (PATCH). User.UpdateProfile.

### 5.2. Дети в профиле
  - tags: [accounts, api]
  - priority: high
  - description: GET/POST/DELETE /api/v1/users/me/children. Без поля UserId (берется из токена).

### 5.3. Стать гидом и Публичные профили
  - tags: [accounts, guides, api]
  - priority: high
  - description: POST /api/v1/guides/become. GET /api/v1/public/users/{username} (с учетом IsProfilePublic).