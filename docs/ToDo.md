# Guidhub — Todo

## В работе

## В плане

### 5.1. Валидация профиля (FluentValidation)

  - tags: [accounts, validation]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [ ] UpdateProfileCommandValidator
      - [ ] Подключить в pipeline (ValidationBehavior, если ещё нет)
      - [ ] Проверить 400 на невалидные данные

### 9.2. Заявка клиента на слот

  - tags: [bookings, api]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [ ] CreateBookingCommand + Validator
      - [ ] Handler + публикация события BookingRequested
      - [ ] Endpoint
      - [ ] Коммит

### 9.2.1. Укрепление создания заявки (проверки через MediatR)

  - tags: [bookings, api, validation]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [ ] Добавить в Slots.Application интерфейс IRequest<bool> CheckSlotAvailabilityQuery (проверяет, что слот Active, StartsAt > now и Capacity - BookedCount >= AdultsCount)
      - [ ] Добавить в Tours.Application запрос, проверяющий, что EventId принадлежит GuideId
      - [ ] Внедрить проверки в CreateBookingHandler
      - [ ] Коммит

### 9.2.2. Валидация создания заявки (FluentValidation)

  - tags: [bookings, validation]
  - priority: medium
  - defaultExpanded: false
  - steps:
      - [ ] CreateBookingCommandValidator
      - [ ] Проверка Phone (формат)
      - [ ] Проверка, что AdultsCount + ChildrenCount <= Capacity слота (в связке с 9.2.1)

### 9.3. Подтверждение/отказ гида

  - tags: [bookings, api]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [ ] Approve endpoint (только гид-владелец)
      - [ ] Reject endpoint с RejectReason
      - [ ] Публикация BookingApproved / BookingRejected
      - [ ] Коммит

### 9.4. Отмена записи

  - tags: [bookings, api]
  - priority: medium

### 9.5. Обработчики событий Bookings

  - tags: [bookings, events]
  - priority: medium
  - defaultExpanded: false
  - steps:
      - [ ] Обработчик BookingApproved (Slots инкремент, Payments создать Payment)
      - [ ] Обработчик BookingCancelled (Slots декремент, Payments IsCancelled)
      - [ ] Идемпотентность
      - [ ] Коммит

### 10.1. Сущности Payments + создание

  - tags: [payments, domain]
  - priority: medium
  - defaultExpanded: false
  - steps:
      - [ ] Payment в Payments.Domain + PaymentsDbContext
      - [ ] PaymentsModule + Program.cs
      - [ ] Обработчик BookingApproved -> создать Payment
      - [ ] Коммит

### 10.2. Клиент пометил «Оплатил»

  - tags: [payments, api]
  - priority: medium

### 10.3. Гид подтвердил оплату

  - tags: [payments, api]
  - priority: medium

### 10.4. Возврат

  - tags: [payments, api]
  - priority: low

### 11.1. NotificationLog + обработчики (заглушка)

  - tags: [notifications, domain]
  - priority: low
  - defaultExpanded: false
  - steps:
      - [ ] NotificationLog в Notifications.Domain + DbContext
      - [ ] Обработчики событий (пишут в БД, Channel = Log)
      - [ ] NotificationsModule + Program.cs
      - [ ] Коммит

### 12.1. AuditLogs

  - tags: [admin, domain]
  - priority: low

### 12.2. Блокировки пользователей/гидов

  - tags: [admin, api]
  - priority: low

### 13.1. Настройка Hangfire

  - tags: [infra, hangfire]
  - priority: low

### 13.2. Ежедневная очистка DeletedAt

  - tags: [hangfire, accounts]
  - priority: low

### 13.3. Сверка BookedCount

  - tags: [hangfire, slots]
  - priority: low

### 14.1. Фронтенд: каркас (React + TS + Vite)

  - tags: [frontend]
  - priority: low

### 14.2. Фронтенд: аутентификация (Telegram Login Widget)

  - tags: [frontend]
  - priority: low

### 15.1. Деплой: подготовка VPS

  - tags: [deploy]
  - priority: low

### 15.2. Деплой: запуск (Docker Compose)

  - tags: [deploy]
  - priority: low

## Выполнено

### 9.1. Сущности Bookings

  - tags: [bookings, domain]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [ ] Booking, BookingChild в Bookings.Domain
      - [ ] BookingsDbContext + конфигурации
      - [ ] BookingsModule + Program.cs
      - [ ] Коммит

### 8.2. Публичные слоты

  - tags: [slots, api]
  - priority: medium

### 8.1. Сущности Slots + CRUD

  - tags: [slots, domain, api]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [ ] Slot в Slots.Domain + SlotsDbContext
      - [ ] SlotsModule + Program.cs
      - [ ] Create/Update/Cancel команды + endpoints
      - [ ] Коммит

### 7.3. Публичные эндпоинты Tours

  - tags: [tours, api]
  - priority: medium

### 7.2. CRUD мероприятий для гида

  - tags: [tours, api]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [x] Create/Update/Publish/Delete команды
      - [x] Endpoints с [Authorize] (роль Guide)
      - [x] Коммит

### 7.1. Сущности Tours (Event, EventPhoto)

  - tags: [tours, domain]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [x] Event, EventPhoto в Tours.Domain
      - [x] ToursDbContext + конфигурации
      - [x] ToursModule + Program.cs
      - [x] Коммит

### 6.4. Заявка на изменение географии (свободный текст)

  - tags: [geography, api]
  - priority: medium
  - defaultExpanded: false
  - steps:
      - [x] CreateGeographyChangeRequestCommand + Handler
      - [x] Endpoint POST /api/v1/geography/requests с [Authorize]
      - [x] Коммит

### 6.3. Создание локации гидом

  - tags: [geography, api, guides]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [x] CreateLocationCommand + Validator
      - [x] Handler с проверкой дубликата
      - [x] Endpoint с [Authorize]
      - [x] Коммит

### 6.2. Публичные эндпоинты Geography

  - tags: [geography, api]
  - priority: high
  - defaultExpanded: false
  - steps:
      - [x] Queries + Handlers (MediatR) для получения стран и регионов
      - [x] Endpoints + MapGeographyModule
      - [x] Проверить через Scalar

### 6.1. Сущности Geography (Country, Region, City, Location) + seed

  - tags: [geography, domain, infra]
  - defaultExpanded: false
  - steps:
      - [x] Country, Region, City, Location, GeographyChangeRequest в Geography.Domain
      - [x] GeographyDbContext + IEntityTypeConfiguration (индексы из schema.dbml)
      - [x] Seed данные (Россия -> Крым -> Симферополь -> Парк; США -> Калифорния -> Лос-Анджелес)
      - [x] GeographyModule в Geography.Api (AddGeographyModule + InitializeGeographyModuleAsync)
      - [x] Подключить в Program.cs
      - [x] dotnet build зелёный, коммит

### Этап 0. Документы

  - tags: [docs]
  - priority: high

### Этап 1. Скелет solution

  - tags: [infra]
  - priority: high

### Этап 2. Пакеты и инфраструктура

  - tags: [infra]
  - priority: high

### Этап 3. Первая вертикаль (Health + EF)

  - tags: [infra, api]
  - priority: high

### Этап 4. Аутентификация (Telegram + JWT)

  - tags: [auth, api]

### 5.1. Профиль пользователя и удаление

  - tags: [accounts, api]
  - priority: high

### 5.2. Дети в профиле

  - tags: [accounts, api]
  - priority: high

### 5.3. Стать гидом и Публичные профили

  - tags: [accounts, guides, api]
  - priority: high

