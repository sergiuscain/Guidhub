# ERD v1.1 — Guidhub

## Статус
Final v1.1 — учтены заявки на мероприятие, отзывы, заглушки под backlog.

## Дата
2026-11-05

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
| `Tours` | `Events`, `EventPhotos`, `Reviews`, `ReviewReplies` | `guidhub_tours` |
| `Slots` | `Slots` | `guidhub_slots` |
| `Bookings` | `Bookings`, `BookingChildren` | `guidhub_bookings` |
| `Payments` | `Payments` | `guidhub_payments` |
| `Notifications` | `NotificationLog` | `guidhub_notifications` |
| `Admin` | `AuditLogs` | `guidhub_admin` |

**Терминология:** гид — это **роль** (`Guide`), а не отдельный тип аккаунта. Модуль `Accounts` отвечает за всех пользователей.

**Заглушки под backlog:** поля `Users.CoinBalance`, `Guides.SubscriptionTier` заложены в модель сразу, хотя фичи — пост-MVP. Это дёшево и избавляет от миграций позже.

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
| `Phone` | `string` | Да | Обязателен в профиле. |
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
| `CoinBalance` | `int` | Да | Заглушка под backlog (Guid Coin). Default `0`. |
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
| `PaymentDetails` | `string` | Да | Свободный текст: куда переводить деньги. |
| `SubscriptionTier` | `enum` | Да | Заглушка под backlog. `Free`, `Plus`, `Pro`. Default `Free`. |
| `Status` | `enum` | Да | `Active`, `Suspended`. |
| `SuspendedReason` | `string?` | Нет | |
| `SuspendedAt` | `DateTime?` | Нет | |
| `SuspendedBy` | `Guid?` | Нет | |
| `CreatedAt` | `DateTime` | Да | |
| `UpdatedAt` | `DateTime` | Да | |

**Индексы:** `UserId` (unique), `Status`.

#### `UserChildren`
Шаблон детей в профиле.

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
| `IsActive` | `bool` | Soft-delete. |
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
| `Currency` | `string` | `RUB` в MVP. |
| `DeparturePoint` | `string` | |
| `DurationMinutes` | `int?` | |
| `CoverPhotoUrl` | `string?` | |
| `Status` | `enum` | `Draft` (default), `Published`, `Archived`. Архивные видны публично. |
| `CreatedAt` | `DateTime` | |
| `UpdatedAt` | `DateTime` | |
| `DeletedAt` | `DateTime?` | Soft-delete. |

**Индексы:** `GuideId`, `CityId`, `Status`, `DeletedAt`.

#### `EventPhotos`
До 5 фото на `Event` (проверка в Application). Обложка — в `Events.CoverPhotoUrl`.

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `EventId` | `Guid` (FK → Events, `ON DELETE CASCADE`) | |
| `Url` | `string` | |
| `SortOrder` | `int` | |
| `CreatedAt` | `DateTime` | |

#### `Reviews`
Отзыв на мероприятие. Только участник, только после завершения. Пост-MVP, но модель заложена.

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `EventId` | `Guid` (FK → Events) | |
| `AuthorUserId` | `Guid` | Без FK. |
| `Rating` | `int` | 1–5. |
| `Text` | `string?` | |
| `IsDeleted` | `bool` | Soft-delete отзыва. |
| `DeletedAt` | `DateTime?` | |
| `CreatedAt` | `DateTime` | |
| `UpdatedAt` | `DateTime` | |

**Уникальность:** один отзыв на (`EventId`, `AuthorUserId`) — частичный индекс `WHERE IsDeleted = false`.

**Правила:** оставить отзыв может только участник (`Bookings.AttendedAt IS NOT NULL`) и только если мероприятие завершено. Проверка — в Application через MediatR-запрос в `Bookings`.

#### `ReviewReplies`
Ответ гида на отзыв. Пост-MVP, модель заложена.

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `ReviewId` | `Guid` (FK → Reviews, `ON DELETE CASCADE`) | |
| `AuthorUserId` | `Guid` | Без FK. Гид. |
| `Text` | `string` | |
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
| `BookedCount` | `int` | Денормализация. Обновляется событиями + ежедневная сверка Hangfire (алерт в `AuditLogs`, без автоправки в MVP). |
| `Status` | `enum` | `Active`, `Full`, `Past`, `Cancelled`. |
| `CreatedAt` | `DateTime` | |
| `UpdatedAt` | `DateTime` | |

**Индексы:** `EventId`, `GuideId`, `StartsAt`, `Status`.

### Модуль `Bookings`

#### `Bookings`
Заявка клиента на слот. Статуса оплаты здесь **нет** — он в `Payments`.

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `SlotId` | `Guid` | Без FK. |
| `EventId` | `Guid` | Без FK. |
| `GuideId` | `Guid` | Без FK. |
| `ClientUserId` | `Guid` | Без FK. |
| `AdultsCount` | `int` | |
| `ChildrenCount` | `int` | |
| `Phone` | `string` | Подставляется из профиля, можно изменить для записи. |
| `Comment` | `string?` | |
| `Status` | `enum` | `Requested` (default), `Approved`, `Rejected`, `Cancelled`. |
| `RejectReason` | `string?` | Свободный текст от гида при `Rejected`. |
| `RejectedAt` | `DateTime?` | |
| `RejectedByUserId` | `Guid?` | |
| `IsCancelled` | `bool` | Флаг отмены (клиентом/гидом/админом/слотом). |
| `CancelledAt` | `DateTime?` | |
| `CancelledBy` | `enum?` | `Client`, `Guide`, `SlotCancelled`, `Admin`. |
| `AttendedAt` | `DateTime?` | Проставляется после завершения мероприятия (для отзывов). |
| `CreatedAt` | `DateTime` | |
| `UpdatedAt` | `DateTime` | |

**Индексы:** `SlotId`, `ClientUserId`, `GuideId`, `Status`, `IsCancelled`, `AttendedAt`.

**Правила статусов:**
- `Requested` — клиент подал заявку, гид ещё не рассмотрел.
- `Approved` — гид подтвердил. Только после этого создаётся `Payment` (или `PaidLocally`).
- `Rejected` — гид отказал, причина в `RejectReason`.
- `Cancelled` — отменено после `Approved` (клиентом/гидом/слотом/админом). `IsCancelled = true`.
- `AttendedAt` проставляется фоновой задачей или гидом после `StartsAt` слота (пост-MVP, в MVP — вручную гидом или автоматически при переходе слота в `Past`).

#### `BookingChildren`
Состав поездки — каждый раз заново.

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
| `BookingId` | `Guid` | Без FK. **Unique** — один платёж на запись. |
| `Amount` | `decimal` | |
| `Currency` | `string` | `RUB`. |
| `Status` | `enum` | `PendingPayment`, `Paid`, `Confirmed`, `PaidLocally`, `Cancelled`, `Refunded`. |
| `ClientMarkedPaidAt` | `DateTime?` | |
| `GuideConfirmedAt` | `DateTime?` | |
| `ConfirmedByUserId` | `Guid?` | Гид или админ. |
| `IsCancelled` | `bool` | Флаг отмены платежа. |
| `CancelledAt` | `DateTime?` | |
| `RefundedAt` | `DateTime?` | |
| `RefundedMarkedBy` | `enum?` | `Client`, `Moderator`, `Admin`. |
| `CreatedAt` | `DateTime` | |
| `UpdatedAt` | `DateTime` | |

**Индексы:** `BookingId` (unique), `Status`, `IsCancelled`.

**Правило статусов:**
- `PendingPayment` — ожидает оплаты (создаётся после `Bookings.Status = Approved`, если есть предоплата).
- `Paid` — клиент заявил оплату.
- `Confirmed` — гид подтвердил.
- `PaidLocally` — автоматически при создании `Payment` для мероприятия без предоплаты.
- `Cancelled` — оплата не состоялась и не состоится (отмена до оплаты).
- `Refunded` — клиент заявил, что получил возврат (или модератор/админ по документам).
- При отмене после `Paid`/`Confirmed` — статус **не затирается**, ставится `IsCancelled = true` + `CancelledAt`. Факт оплаты сохраняется.

**История статусов** — пост-MVP.

### Модуль `Notifications`

#### `NotificationLog`
Заглушка в MVP.

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `UserId` | `Guid` | Без FK. |
| `Type` | `string` | `BookingRequested`, `BookingApproved`, `BookingRejected`, `BookingCancelled`, `PaymentMarkedPaid`, ... |
| `Payload` | `jsonb` | |
| `Channel` | `string` | `Log` в MVP. |
| `Status` | `enum` | `Pending`, `Sent`, `Failed`. |
| `CreatedAt` | `DateTime` | |
| `SentAt` | `DateTime?` | |

### Модуль `Admin`

#### `AuditLogs`
Только действия админ/модератора.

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
Events 1—* Reviews
Reviews 1—* ReviewReplies (ON DELETE CASCADE)
Events.GuideId → (no FK) Accounts.Users.Id
Events.CityId → (no FK) Geography.Cities.Id
Events.LocationId → (no FK) Geography.Locations.Id
Reviews.AuthorUserId → (no FK) Accounts.Users.Id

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
| `BookingRequested` | Bookings | Notifications | Уведомить гида о заявке. |
| `BookingApproved` | Bookings | Payments (создать `Payment`), Slots (инкремент `BookedCount`), Notifications | |
| `BookingRejected` | Bookings | Notifications | Уведомить клиента с причиной. |
| `BookingCancelled` | Bookings | Slots (декремент), Payments (`IsCancelled = true`), Notifications | |
| `SlotCancelled` | Slots | Bookings (отмена всех `Approved`/`Requested`), Notifications | |
| `BookingAttended` | Bookings | Tours (разрешить отзыв) | Пост-MVP. |
| `PaymentMarkedPaid` | Payments | Notifications | |
| `PaymentConfirmed` | Payments | Notifications | |
| `PaymentRefunded` | Payments | Notifications | |

> Outbox в MVP **нет**. Риск рассинхрона принимаем. `BookedCount` — ежедневная сверка Hangfire с записью в `AuditLogs` без автоправки.

## Реестр решений (кратко)

| # | Решение |
|---|---|
| 1 | `Guides` → `Accounts`. Гид — роль. |
| 2 | `PaymentDetails` — свободный текст. |
| 3 | `UserChildren` — шаблон, `BookingChildren` — состав поездки. |
| 4 | `Locations` soft-delete через `IsActive`. |
| 5 | `Currency` оставляем, в MVP только `RUB`. |
| 6 | `Bookings` не хранит статус оплаты — только `Payments.Status`. |
| 7 | `BookedCount` денормализуем, сверка Hangfire. |
| 8 | Один `Payment` на `Booking`. |
| 9 | `AuditLogs` — в модуле `Admin`, только админ/модератор. |
| 10 | Outbox — нет в MVP. |
| 11 | `Payments.Status` не затирается при отмене; `IsCancelled` + `CancelledAt`. |
| 12 | `EventPhotos` — `ON DELETE CASCADE`. |
| 13 | `Refunded` — заявление клиента; спор через жалобу. |
| 14 | `PaidLocally` — автоматически без предоплаты. |
| 15 | `Phone` обязателен в профиле, при записи можно изменить. |
| 16 | Запись — заявка (`Requested` → `Approved`/`Rejected`), а не мгновенная. |
| 17 | Отказ гида — с причиной (`RejectReason`). |
| 18 | Отзыв — только участник, только после завершения (`AttendedAt`). Отзыв можно удалить, гид может ответить. |
| 19 | Архивные мероприятия видны публично. |
| 20 | Заглушки под backlog: `Users.CoinBalance`, `Guides.SubscriptionTier`. |
