# ERD v0 — Guidhub

## Статус
Draft v0.1 — на вычитку.

## Дата
2026-11-04

## Важное архитектурное следствие: database-per-module

Мы выбрали database-per-module. Это значит:

1. **Между модулями нет FK.** `Bookings` не может иметь `FOREIGN KEY` на `Users` или `Slots`, потому что они в других БД.
2. **Ссылки между модулями — только по ID** (обычные колонки, без FK).
3. **Согласованность** — через MediatR-события (in-process) + идемпотентные обработчики. Транзакций между модулями нет.
4. **Каждый модуль — свой `DbContext` и своя БД.**
5. **Отчёты, которым нужны данные из нескольких модулей**, — либо через read-model (проекция), либо через API-композицию в `Admin`. В MVP — минимально, через запросы в `Admin`-модуле с JOIN по ID (в памяти, не в SQL).

Это дороже в разработке, чем один DbContext, но соответствует выбранной архитектуре.

## Карта модулей и их сущностей

| Модуль | Сущности | БД |
|---|---|---|
| `Guides` (Accounts) | `Users`, `UserRoles`, `Roles`, `Guides`, `UserChildren`, `RefreshTokens` (не нужен, JWT без refresh — убрать) | `guidhub_accounts` |
| `Geography` | `Countries`, `Cities`, `Locations`, `CityChangeRequests` | `guidhub_geography` |
| `Tours` | `Events` (мероприятия), `EventPhotos` | `guidhub_tours` |
| `Slots` | `Slots` | `guidhub_slots` |
| `Bookings` | `Bookings`, `BookingChildren` | `guidhub_bookings` |
| `Payments` | `Payments` | `guidhub_payments` |
| `Notifications` | `NotificationLog` (заглушка в MVP) | `guidhub_notifications` |
| `Admin` | нет своих таблиц, читает через API других модулей | — |

> **Вопрос:** модуль `Guides` отвечает и за пользователей, и за гидов. Переименовать в `Accounts`? Мой вариант: **да**, `Accounts` точнее отражает суть (там `Users`, `Roles`, `Guides` — профиль гида как расширение пользователя). Но в исходном документе был `Guides`. Это меняет имена проектов. Решай.

## Сущности

### Модуль `Guides` (или `Accounts`)

#### `Users`
Пользователь системы. Один аккаунт на человека.

| Поле | Тип (черновик) | Обязательно | Комментарий |
|---|---|---|---|
| `Id` | `Guid` (PK) | Да | |
| `TelegramId` | `long` | Да | Уникальный. Из Telegram Login Widget. |
| `TelegramUsername` | `string?` | Нет | Может меняться в TG. Не использовать как ключ. |
| `Username` | `string` | Да | Уникальный. По умолчанию = TG username, можно менять. Ссылка `/u/{username}`. |
| `FirstName` | `string` | Да | Из TG. |
| `LastName` | `string?` | Нет | Из TG. |
| `MiddleName` | `string?` | Нет | Отчество — вводит пользователь. |
| `FullName` | `string` | Да | Вычисляется/вводится. Для сверки с паспортом. |
| `Phone` | `string` | Да | Обязателен. |
| `Email` | `string?` | Нет | Опционально. Не для входа. |
| `PhotoUrl` | `string?` | Нет | |
| `DateOfBirth` | `DateOnly?` | Нет | |
| `BloodType` | `string?` | Нет | Группа крови. |
| `EmergencyContacts` | `jsonb?` | Нет | Контакты родственников (имя, телефон, кем является). JSON, потому что их может быть несколько и структура гибкая. |
| `IsProfilePublic` | `bool` | Да | По умолчанию `true`. |
| `Status` | `enum` | Да | `Active`, `Deactivated`, `PendingDeletion`, `Blocked`. |
| `BlockReason` | `string?` | Нет | Заполняется при `Blocked`. |
| `BlockedAt` | `DateTime?` | Нет | |
| `BlockedBy` | `Guid?` | Нет | ID админа/модератора. |
| `CreatedAt` | `DateTime` | Да | |
| `UpdatedAt` | `DateTime` | Да | |
| `DeletedAt` | `DateTime?` | Нет | Soft-delete. |
| `DeletionInitiator` | `enum?` | Нет | `Self`, `Admin`, `Moderator`. Влияет на право восстановления (OQ-20). |

**Индексы:** `TelegramId` (unique), `Username` (unique), `Status`, `DeletedAt`.

**Правила:**
- `DeletedAt` установлен → `Status = PendingDeletion`. Hangfire удаляет физически через 30 дней.
- Восстановление: если `DeletionInitiator = Self` — только сам пользователь. Если `Admin`/`Moderator` — только админ/модератор.

#### `Roles`
Справочник ролей. Заполняется миграцией (seed).

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `int` (PK) | |
| `Name` | `string` | `User`, `Guide`, `Moderator`, `Admin`. Unique. |
| `DisplayName` | `string` | Для UI. |

#### `UserRoles`
Many-to-many. Пользователь может быть и `User`, и `Guide`.

| Поле | Тип | Комментарий |
|---|---|---|
| `UserId` | `Guid` (FK) | |
| `RoleId` | `int` (FK) | |
| `AssignedAt` | `DateTime` | |

**PK:** составной (`UserId`, `RoleId`).

#### `Guides`
Профиль гида. 1:1 с `Users` (только для пользователей с ролью `Guide`).

| Поле | Тип | Обязательно | Комментарий |
|---|---|---|---|
| `Id` | `Guid` (PK) | Да | Может совпадать с `UserId` или быть отдельным. Мой вариант: отдельный `Id`, плюс `UserId` (FK внутри модуля — можно, это одна БД). |
| `UserId` | `Guid` (FK → Users) | Да | Unique. |
| `Bio` | `string?` | Нет | Описание гида. |
| `PaymentDetails` | `string` | Да | Реквизиты для оплаты (СБП/карта) — свободный текст. |
| `Status` | `enum` | Да | `Active`, `Suspended`. |
| `SuspendedReason` | `string?` | Нет | |
| `SuspendedAt` | `DateTime?` | Нет | |
| `SuspendedBy` | `Guid?` | Нет | |
| `CreatedAt` | `DateTime` | Да | |
| `UpdatedAt` | `DateTime` | Да | |

**Индексы:** `UserId` (unique), `Status`.

> **Вопрос:** `PaymentDetails` — свободный текст или структура (тип: СБП/карта, номер, банк)? Мой вариант: **свободный текст** в MVP, структуру — пост-MVP.

#### `UserChildren`
Дети в профиле (для переиспользования). Отдельно от состава поездки.

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `UserId` | `Guid` (FK → Users) | |
| `FullName` | `string` | |
| `DateOfBirth` | `DateOnly?` | |
| `CreatedAt` | `DateTime` | |

> **Вопрос:** `UserChildren` — это шаблон для автозаполнения при записи, или единственный источник? По OQ-19: «можно сохранить в профиль, но при каждой записи указывать заново». Значит, `UserChildren` — шаблон, а `BookingChildren` — состав поездки. Подтверди.

### Модуль `Geography`

#### `Countries`

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `int` (PK) | |
| `Name` | `string` | «Россия». |
| `Code` | `string` | ISO 3166-1 alpha-2. Unique. |
| `IsActive` | `bool` | |

Заполняется миграцией (seed). Гиды не создают страны.

#### `Cities`

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `int` (PK) | |
| `CountryId` | `int` (FK → Countries) | |
| `Name` | `string` | «Москва». |
| `NormalizedName` | `string` | Lowercase, без пробелов, для антидублей. |
| `IsActive` | `bool` | |
| `CreatedAt` | `DateTime` | |

**Уникальный индекс:** (`CountryId`, `NormalizedName`).

#### `Locations`

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `CityId` | `int` (FK → Cities) | |
| `Name` | `string` | «Язык Тролля». |
| `NormalizedName` | `string` | Для подсветки дублей. |
| `Description` | `string?` | |
| `CreatedByUserId` | `Guid?` | Кто создал (гид). |
| `CreatedAt` | `DateTime` | |

**Уникальный индекс:** (`CityId`, `NormalizedName`) — но с `WHERE IsActive = true`, чтобы можно было «удалить» и создать заново. Или soft-delete. **Вопрос:** локации soft-delete? Мой вариант: да, `IsActive` вместо физического удаления.

#### `CityChangeRequests`
Заявки на новые города.

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `CountryId` | `int` (FK → Countries) | |
| `RequestedName` | `string` | |
| `NormalizedName` | `string` | |
| `RequestedByUserId` | `Guid` | Без FK (другой модуль). |
| `Status` | `enum` | `Pending`, `Approved`, `Rejected`. |
| `ModeratorComment` | `string?` | |
| `ReviewedByUserId` | `Guid?` | |
| `ReviewedAt` | `DateTime?` | |
| `CreatedAt` | `DateTime` | |

### Модуль `Tours`

#### `Events` (мероприятия)

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `GuideId` | `Guid` | Без FK (модуль Guides). |
| `CountryId` | `int` | Без FK (модуль Geography). |
| `CityId` | `int` | Без FK. |
| `LocationId` | `Guid` | Без FK. |
| `Title` | `string` | |
| `Description` | `string` | |
| `Price` | `decimal` | |
| `Currency` | `string` | `RUB` в MVP. |
| `DeparturePoint` | `string` | Место отбытия (текст). |
| `DurationMinutes` | `int?` | |
| `CoverPhotoUrl` | `string?` | Обложка. |
| `Status` | `enum` | `Draft`, `Published`, `Archived`. |
| `CreatedAt` | `DateTime` | |
| `UpdatedAt` | `DateTime` | |
| `DeletedAt` | `DateTime?` | Soft-delete. |

**Индексы:** `GuideId`, `CityId`, `Status`, `DeletedAt`.

> **Вопрос:** `Currency` — фиксируем `RUB` или оставляем поле на будущее? Мой вариант: оставить поле, но в MVP только `RUB`.

#### `EventPhotos`
Галерея (до 5 фото). Обложка — отдельное поле в `Events`.

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `EventId` | `Guid` (FK → Events) | |
| `Url` | `string` | |
| `SortOrder` | `int` | |
| `CreatedAt` | `DateTime` | |

**Ограничение:** не больше 5 на `EventId` (проверка в Application).

### Модуль `Slots`

#### `Slots`

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `EventId` | `Guid` | Без FK (модуль Tours). |
| `GuideId` | `Guid` | Денормализация, чтобы не ходить в Tours за гидом. |
| `StartsAt` | `DateTime` | Дата+время. |
| `Capacity` | `int` | Вместимость. |
| `BookedCount` | `int` | Денормализация (сколько занято). Обновляется событиями из Bookings. |
| `Status` | `enum` | `Active`, `Full`, `Past`, `Cancelled`. |
| `CreatedAt` | `DateTime` | |
| `UpdatedAt` | `DateTime` | |

**Индексы:** `EventId`, `GuideId`, `StartsAt`, `Status`.

> **Вопрос:** `BookedCount` — денормализация или считать через `Bookings`? Мой вариант: денормализация (быстрее для UI), обновляется через MediatR-события из `Bookings`. Но это риск рассинхрона — нужна идемпотентность и, возможно, периодическая сверка.

### Модуль `Bookings`

#### `Bookings`

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `SlotId` | `Guid` | Без FK (модуль Slots). |
| `EventId` | `Guid` | Без FK (модуль Tours). |
| `GuideId` | `Guid` | Без FK. |
| `ClientUserId` | `Guid` | Без FK (модуль Guides). |
| `AdultsCount` | `int` | Количество взрослых. |
| `ChildrenCount` | `int` | Количество детей. |
| `Phone` | `string` | Контакт на момент записи. |
| `Comment` | `string?` | |
| `Status` | `enum` | `PendingPayment`, `PaidLocally`, `Paid`, `Confirmed`, `Cancelled`. |
| `CreatedAt` | `DateTime` | |
| `UpdatedAt` | `DateTime` | |

**Индексы:** `SlotId`, `ClientUserId`, `GuideId`, `Status`.

> **Вопрос:** `Status` в `Bookings` дублирует `Payment.Status`? Мой вариант: **нет**, `Booking.Status` — это статус записи (живая/отменённая/оплаченная), а `Payment.Status` — статус платежа. Они могут расходиться (например, `Booking.Status = Confirmed`, а `Payment.Status = Refunded`). Но чтобы UI не собирал это из двух БД, возможно, нужна денормализация `PaymentStatus` в `Bookings`. **Вопрос открыт.**

#### `BookingChildren`
Состав поездки (каждый раз заново, по OQ-19).

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `BookingId` | `Guid` (FK → Bookings) | Внутри модуля — можно FK. |
| `FullName` | `string` | |
| `DateOfBirth` | `DateOnly?` | |
| `SourceUserChildId` | `Guid?` | Если добавлен из профиля — ссылка на `UserChildren` (без FK, другой модуль). |
| `CreatedAt` | `DateTime` | |

### Модуль `Payments`

#### `Payments`

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `BookingId` | `Guid` | Без FK (модуль Bookings). |
| `Amount` | `decimal` | Сумма. |
| `Currency` | `string` | `RUB`. |
| `Status` | `enum` | `PendingPayment`, `Paid`, `Confirmed`, `PaidLocally`, `Cancelled`, `Refunded`. |
| `ClientMarkedPaidAt` | `DateTime?` | Когда клиент нажал «Оплатил». |
| `GuideConfirmedAt` | `DateTime?` | Когда гид подтвердил. |
| `ConfirmedByGuideId` | `Guid?` | Кто подтвердил (гид или админ). |
| `RefundedAt` | `DateTime?` | Когда помечен возврат. |
| `RefundedMarkedBy` | `enum?` | `Client`, `Moderator`, `Admin` (по OQ-16). |
| `CreatedAt` | `DateTime` | |
| `UpdatedAt` | `DateTime` | |

**Индексы:** `BookingId` (unique — один платёж на запись), `Status`.

> **Вопрос:** один `Payment` на `Booking` или несколько (история)? Мой вариант: **один**, статус меняется. История статусов — отдельная таблица `PaymentStatusHistory` (пост-MVP) или лог в `NotificationLog`. Для MVP — один `Payment` без истории.

### Модуль `Notifications`

#### `NotificationLog`
Заглушка в MVP (реальные TG-уведомления — пост-MVP).

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `UserId` | `Guid` | Кому. |
| `Type` | `string` | `BookingCreated`, `PaymentMarkedPaid`, `BookingCancelled`, ... |
| `Payload` | `jsonb` | Данные. |
| `Channel` | `string` | `Log` в MVP. |
| `Status` | `enum` | `Pending`, `Sent`, `Failed`. |
| `CreatedAt` | `DateTime` | |
| `SentAt` | `DateTime?` | |

### Модуль `Admin`
Своих таблиц нет. Читает через API других модулей. Логи действий админа — **вопрос:** нужен ли `AuditLog` в MVP? Мой вариант: **да, минимальный** (кто, что, когда) — для разбора споров и блокировок. Таблица `AuditLogs` в модуле `Admin`.

#### `AuditLogs` (если решим — да)

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `ActorUserId` | `Guid` | Кто. |
| `Action` | `string` | `BlockUser`, `UnblockUser`, `ConfirmPayment`, `MarkRefunded`, ... |
| `EntityType` | `string` | `User`, `Booking`, `Payment`, ... |
| `EntityId` | `Guid` | |
| `Payload` | `jsonb?` | Детали. |
| `CreatedAt` | `DateTime` | |

## Связи (карта)
