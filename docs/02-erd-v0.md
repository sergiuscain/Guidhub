# ERD v1.0 — Guidhub

## Статус
Final v1.0 — все открытые вопросы закрыты.

## Дата
2026-11-04

## Важное архитектурное следствие: database-per-module

1. **Между модулями нет FK.** Ссылки — только по ID (обычные колонки).
2. **Согласованность** — через MediatR-события (in-process) + идемпотентные обработчики. Транзакций между модулями нет.
3. **Каждый модуль — свой `DbContext` и своя БД.**
4. **Отчёты по нескольким модулям** — через read-model или API-композицию в `Admin` (JOIN по ID в памяти).

## Карта модулей и их сущностей

| Модуль | Сущности | БД |
|---|---|---|
| `Accounts` | `Users`, `Roles`, `UserRoles`, `Guides`, `UserChildren` | `guidhub_accounts` |
| `Geography` | `Countries`, `Cities`, `Locations`, `CityChangeRequests` | `guidhub_geography` |
| `Tours` | `Events`, `EventPhotos` | `guidhub_tours` |
| `Slots` | `Slots` | `guidhub_slots` |
| `Bookings` | `Bookings`, `BookingChildren` | `guidhub_bookings` |
| `Payments` | `Payments` | `guidhub_payments` |
| `Notifications` | `NotificationLog` | `guidhub_notifications` |
| `Admin` | `AuditLogs` | `guidhub_admin` |

**Терминология:** гид — это **роль** (`Guide`), а не отдельный тип аккаунта. Модуль `Accounts` отвечает за всех пользователей.

## Сущности

### Модуль `Accounts`

#### `Users`

| Поле | Тип | Обязательно | Комментарий |
|---|---|---|---|
| `Id` | `Guid` (PK) | Да | |
| `TelegramId` | `long` | Да | Unique. Из Telegram Login Widget. |
| `TelegramUsername` | `string?` | Нет | Может меняться в TG. Не ключ. |
| `Username` | `string` | Да | Unique. По умолчанию = TG username, можно менять. Ссылка `/u/{username}`. |
| `FirstName` | `string` | Да | Из TG. |
| `LastName` | `string?` | Нет | Из TG. |
| `MiddleName` | `string?` | Нет | Вводит пользователь. |
| `FullName` | `string` | Да | Для сверки с паспортом. |
| `Phone` | `string` | Да | Обязателен в профиле (OQ-37). |
| `Email` | `string?` | Нет | Опционально. Не для входа. |
| `PhotoUrl` | `string?` | Нет | |
| `DateOfBirth` | `DateOnly?` | Нет | |
| `BloodType` | `string?` | Нет | |
| `EmergencyContacts` | `jsonb?` | Нет | Контакты родственников. |
| `IsProfilePublic` | `bool` | Да | По умолчанию `true`. |
| `Status` | `enum` | Да | `Active`, `Deactivated`, `PendingDeletion`, `Blocked`. |
| `BlockReason` | `string?` | Нет | |
| `BlockedAt` | `DateTime?` | Нет | |
| `BlockedBy` | `Guid?` | Нет | |
| `CreatedAt` | `DateTime` | Да | |
| `UpdatedAt` | `DateTime` | Да | |
| `DeletedAt` | `DateTime?` | Нет | Soft-delete. |
| `DeletionInitiator` | `enum?` | Нет | `Self`, `Admin`, `Moderator`. |

**Индексы:** `TelegramId` (unique), `Username` (unique), `Status`, `DeletedAt`.

**Правила:** `DeletedAt` → `Status = PendingDeletion`; физическое удаление через 30 дней (Hangfire). Восстановление: `Self` — только сам пользователь; `Admin`/`Moderator` — только админ/модератор.

#### `Roles`
Seed миграцией: `User`, `Guide`, `Moderator`, `Admin`.

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `int` (PK) | |
| `Name` | `string` | Unique. |
| `DisplayName` | `string` | Для UI. |

#### `UserRoles`

| Поле | Тип | Комментарий |
|---|---|---|
| `UserId` | `Guid` (FK → Users) | |
| `RoleId` | `int` (FK → Roles) | |
| `AssignedAt` | `DateTime` | |

**PK:** (`UserId`, `RoleId`).

#### `Guides`
Профиль гида. 1:1 с `Users` (только для пользователей с ролью `Guide`).

| Поле | Тип | Обязательно | Комментарий |
|---|---|---|---|
| `Id` | `Guid` (PK) | Да | Отдельный от `UserId`. |
| `UserId` | `Guid` (FK → Users) | Да | Unique. |
| `Bio` | `string?` | Нет | |
| `PaymentDetails` | `string` | Да | Свободный текст: куда переводить деньги (OQ-22). |
| `Status` | `enum` | Да | `Active`, `Suspended`. |
| `SuspendedReason` | `string?` | Нет | |
| `SuspendedAt` | `DateTime?` | Нет | |
| `SuspendedBy` | `Guid?` | Нет | |
| `CreatedAt` | `DateTime` | Да | |
| `UpdatedAt` | `DateTime` | Да | |

**Индексы:** `UserId` (unique), `Status`.

#### `UserChildren`
Шаблон детей в профиле (OQ-23).

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `UserId` | `Guid` (FK → Users) | |
| `FullName` | `string` | |
| `DateOfBirth` | `DateOnly?` | |
| `CreatedAt` | `DateTime` | |

### Модуль `Geography`

#### `Countries`

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `int` (PK) | |
| `Name` | `string` | |
| `Code` | `string` | ISO 3166-1 alpha-2. Unique. |
| `IsActive` | `bool` | |

Seed миграцией.

#### `Cities`

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `int` (PK) | |
| `CountryId` | `int` (FK → Countries) | |
| `Name` | `string` | |
| `NormalizedName` | `string` | Lowercase, без пробелов. |
| `IsActive` | `bool` | |
| `CreatedAt` | `DateTime` | |

**Уникальный индекс:** (`CountryId`, `NormalizedName`).

#### `Locations`

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `CityId` | `int` (FK → Cities) | |
| `Name` | `string` | |
| `NormalizedName` | `string` | |
| `Description` | `string?` | |
| `CreatedByUserId` | `Guid?` | |
| `IsActive` | `bool` | Soft-delete (OQ-24). |
| `CreatedAt` | `DateTime` | |

**Частичный уникальный индекс:** (`CityId`, `NormalizedName`) `WHERE IsActive = true`.

#### `CityChangeRequests`

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `CountryId` | `int` (FK → Countries) | |
| `RequestedName` | `string` | |
| `NormalizedName` | `string` | |
| `RequestedByUserId` | `Guid` | Без FK. |
| `Status` | `enum` | `Pending`, `Approved`, `Rejected`. |
| `ModeratorComment` | `string?` | |
| `ReviewedByUserId` | `Guid?` | |
| `ReviewedAt` | `DateTime?` | |
| `CreatedAt` | `DateTime` | |

### Модуль `Tours`

#### `Events`

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `GuideId` | `Guid` | Без FK. |
| `CountryId` | `int` | Без FK. |
| `CityId` | `int` | Без FK. |
| `LocationId` | `Guid` | Без FK. |
| `Title` | `string` | |
| `Description` | `string` | |
| `Price` | `decimal` | |
| `Currency` | `string` | `RUB` в MVP (OQ-25). |
| `DeparturePoint` | `string` | |
| `DurationMinutes` | `int?` | |
| `CoverPhotoUrl` | `string?` | |
| `Status` | `enum` | `Draft` (default), `Published`, `Archived`. |
| `CreatedAt` | `DateTime` | |
| `UpdatedAt` | `DateTime` | |
| `DeletedAt` | `DateTime?` | Soft-delete. |

**Индексы:** `GuideId`, `CityId`, `Status`, `DeletedAt`.

#### `EventPhotos`
До 5 фото на `Event` (проверка в Application). Обложка — в `Events.CoverPhotoUrl`.

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `EventId` | `Guid` (FK → Events, `ON DELETE CASCADE`) | OQ-33. |
| `Url` | `string` | |
| `SortOrder` | `int` | |
| `CreatedAt` | `DateTime` | |

### Модуль `Slots`

#### `Slots`

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `EventId` | `Guid` | Без FK. |
| `GuideId` | `Guid` | Денормализация. |
| `StartsAt` | `DateTime` | |
| `Capacity` | `int` | |
| `BookedCount` | `int` | Денормализация (OQ-27). Обновляется событиями + ежедневная сверка Hangfire (алерт в `AuditLogs`, без автоправки в MVP). |
| `Status` | `enum` | `Active`, `Full`, `Past`, `Cancelled`. |
| `CreatedAt` | `DateTime` | |
| `UpdatedAt` | `DateTime` | |

**Индексы:** `EventId`, `GuideId`, `StartsAt`, `Status`.

### Модуль `Bookings`

#### `Bookings`
Запись клиента на слот. Статуса оплаты здесь **нет** — он в `Payments` (OQ-26).

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `SlotId` | `Guid` | Без FK. |
| `EventId` | `Guid` | Без FK. |
| `GuideId` | `Guid` | Без FK. |
| `ClientUserId` | `Guid` | Без FK. |
| `AdultsCount` | `int` | |
| `ChildrenCount` | `int` | |
| `Phone` | `string` | Подставляется из профиля, можно изменить для записи (OQ-37). |
| `Comment` | `string?` | |
| `IsCancelled` | `bool` | Флаг отмены записи. |
| `CancelledAt` | `DateTime?` | |
| `CancelledBy` | `enum?` | `Client`, `Guide`, `SlotCancelled`, `Admin`. |
| `CreatedAt` | `DateTime` | |
| `UpdatedAt` | `DateTime` | |

**Индексы:** `SlotId`, `ClientUserId`, `GuideId`, `IsCancelled`.

**OQ-32 (решение):** `Bookings.IsCancelled` — флаг записи. `Payments` при отмене **не затирает** факт оплаты. Детали — в разделе `Payments`.

#### `BookingChildren`
Состав поездки — каждый раз заново (OQ-19).

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `BookingId` | `Guid` (FK → Bookings, `ON DELETE CASCADE`) | |
| `FullName` | `string` | |
| `DateOfBirth` | `DateOnly?` | |
| `SourceUserChildId` | `Guid?` | Ссылка на `UserChildren` (без FK). Для трассировки. |
| `CreatedAt` | `DateTime` | |

### Модуль `Payments`

#### `Payments`

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `BookingId` | `Guid` | Без FK. **Unique** — один платёж на запись (OQ-28). |
| `Amount` | `decimal` | |
| `Currency` | `string` | `RUB`. |
| `Status` | `enum` | `PendingPayment`, `Paid`, `Confirmed`, `PaidLocally`, `Cancelled`, `Refunded`. |
| `ClientMarkedPaidAt` | `DateTime?` | |
| `GuideConfirmedAt` | `DateTime?` | |
| `ConfirmedByUserId` | `Guid?` | Гид или админ. |
| `IsCancelled` | `bool` | Флаг отмены платежа (OQ-32). |
| `CancelledAt` | `DateTime?` | |
| `RefundedAt` | `DateTime?` | |
| `RefundedMarkedBy` | `enum?` | `Client`, `Moderator`, `Admin` (OQ-16). |
| `CreatedAt` | `DateTime` | |
| `UpdatedAt` | `DateTime` | |

**Индексы:** `BookingId` (unique), `Status`, `IsCancelled`.

**OQ-32 — правило статусов (финальное):**
- `PendingPayment` — ожидает оплаты. Запись отменена до оплаты → `Status = Cancelled`, `IsCancelled = true`.
- `Paid` — клиент заявил оплату. Запись отменена после `Paid` → **статус остаётся `Paid`**, ставится `IsCancelled = true` + `CancelledAt`. Факт заявления об оплате сохранён.
- `Confirmed` — гид подтвердил. Отмена после `Confirmed` → **статус остаётся `Confirmed`**, `IsCancelled = true`, `CancelledAt`. Факт подтверждения сохранён.
- `PaidLocally` — ставится **системой автоматически** при создании `Payment` для мероприятия без предоплаты (OQ-36). Отмена → `IsCancelled = true`.
- `Refunded` — ставит клиент (или модератор/админ по OQ-16). Это **отдельный статус**, не флаг: означает «клиент заявил, что получил возврат». Может ставиться поверх `Confirmed`/`Paid` при `IsCancelled = true`. Если клиент поставил `Refunded`, а гид не согласен — жалоба админу, разбор через `AuditLogs` (OQ-35).

**История статусов** — пост-MVP (`PaymentStatusHistory`).

### Модуль `Notifications`

#### `NotificationLog`
Заглушка в MVP.

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `UserId` | `Guid` | Без FK. |
| `Type` | `string` | `BookingCreated`, `PaymentMarkedPaid`, `BookingCancelled`, ... |
| `Payload` | `jsonb` | |
| `Channel` | `string` | `Log` в MVP. |
| `Status` | `enum` | `Pending`, `Sent`, `Failed`. |
| `CreatedAt` | `DateTime` | |
| `SentAt` | `DateTime?` | |

### Модуль `Admin`

#### `AuditLogs`
Только действия админ/модератора (OQ-34).

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `ActorUserId` | `Guid` | Без FK. |
| `Action` | `string` | `BlockUser`, `UnblockUser`, `ConfirmPayment`, `MarkRefunded`, `SuspendGuide`, `BookingCountMismatch`, ... |
| `EntityType` | `string` | `User`, `Booking`, `Payment`, `Guide`, `Slot`. |
| `EntityId` | `Guid` | |
| `Payload` | `jsonb?` | |
| `CreatedAt` | `DateTime` | |

## Связи (карта)
Accounts (БД accounts)
Users 1—* UserRoles —1 Roles
Users 1—1 Guides
Users 1— UserChildren

Geography (БД geography)
Countries 1—* Cities 1—* Locations
Countries 1—* CityChangeRequests

Tours (БД tours)
Events 1—* EventPhotos (ON DELETE CASCADE)
Events.GuideId → (no FK) Accounts.Users.Id
Events.CityId → (no FK) Geography.Cities.Id
Events.LocationId → (no FK) Geography.Locations.Id

Slots (БД slots)
Slots.EventId → (no FK) Tours.Events.Id
Slots.GuideId → (no FK) Accounts.Users.Id

Bookings (БД bookings)
Bookings.SlotId → (no FK) Slots.Slots.Id
Bookings.EventId → (no FK) Tours.Events.Id
Bookings.GuideId → (no FK) Accounts.Users.Id
Bookings.ClientUserId → (no FK) Accounts.Users.Id
Bookings 1—* BookingChildren (ON DELETE CASCADE)

Payments (БД payments)
Payments.BookingId → (no FK) Bookings.Bookings.Id (unique)

Notifications (БД notifications)
NotificationLog.UserId → (no FK) Accounts.Users.Id

Admin (БД admin)
AuditLogs.ActorUserId → (no FK) Accounts.Users.Id

## События (MediatR) между модулями

| Событие | Публикует | Слушают | Зачем |
|---|---|---|---|
| `UserDeleted` | Accounts | все модули | Пометить/скрыть связанные данные. |
| `SlotCancelled` | Slots | Bookings | `IsCancelled = true`, `CancelledBy = SlotCancelled`. |
| `BookingCreated` | Bookings | Slots (инкремент `BookedCount`), Notifications | |
| `BookingCancelled` | Bookings | Slots (декремент), Payments (`IsCancelled = true`), Notifications | |
| `PaymentMarkedPaid` | Payments | Notifications | |
| `PaymentConfirmed` | Payments | Notifications | |
| `PaymentRefunded` | Payments | Notifications | |

> **OQ-30 (решение):** outbox в MVP **нет**. Риск рассинхрона принимаем. `BookedCount` — ежедневная сверка Hangfire с записью в `AuditLogs` (`Action = BookingCountMismatch`) без автоправки. Полноценный outbox — пост-MVP.

## Реестр решений (OQ)

| OQ | Решение |
|---|---|
| OQ-21 | `Guides` → `Accounts`. Гид — роль. |
| OQ-22 | `PaymentDetails` — свободный текст. |
| OQ-23 | `UserChildren` — шаблон, `BookingChildren` — состав поездки. |
| OQ-24 | `Locations` soft-delete через `IsActive`. |
| OQ-25 | `Currency` оставляем, в MVP только `RUB`. |
| OQ-26 | `Bookings` не хранит статус оплаты. Единственный источник — `Payments.Status`. Отмена записи — флаг `IsCancelled`. |
| OQ-27 | `BookedCount` денормализуем, сверка Hangfire. |
| OQ-28 | Один `Payment` на `Booking`. |
| OQ-29 | `AuditLogs` — да, минимальный. |
| OQ-30 | Outbox — нет в MVP. |
| OQ-31 | `AuditLogs` — в модуле `Admin`. |
| OQ-32 | `Payments.Status` не затирается при отмене; `IsCancelled` + `CancelledAt`. `Cancelled` в статусе — только если оплата не состоялась. |
| OQ-33 | `EventPhotos` — `ON DELETE CASCADE`. |
| OQ-34 | `AuditLogs` — только админ/модератор. |
| OQ-35 | `Refunded` — заявление клиента; спор — через жалобу админу. |
| OQ-36 | `PaidLocally` — автоматически при создании `Payment` без предоплаты. |
| OQ-37 | `Phone` обязателен в профиле; при записи подставляется, можно изменить. |

## Дальнейшие шаги
1. Коммит v1.0.
2. Architecture Plan (`docs/03-architecture.md`) — Шаг 5.
3. API Contract (OpenAPI) — параллельно.