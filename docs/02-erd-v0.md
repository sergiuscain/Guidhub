# ERD v0.2 — Guidhub

## Статус
Draft v0.2 — учтены ответы на OQ-21…OQ-31.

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
| `Accounts` (бывш. Guides) | `Users`, `Roles`, `UserRoles`, `Guides`, `UserChildren` | `guidhub_accounts` |
| `Geography` | `Countries`, `Cities`, `Locations`, `CityChangeRequests` | `guidhub_geography` |
| `Tours` | `Events`, `EventPhotos` | `guidhub_tours` |
| `Slots` | `Slots` | `guidhub_slots` |
| `Bookings` | `Bookings`, `BookingChildren` | `guidhub_bookings` |
| `Payments` | `Payments` | `guidhub_payments` |
| `Notifications` | `NotificationLog` (заглушка в MVP) | `guidhub_notifications` |
| `Admin` | `AuditLogs` | `guidhub_admin` |

**Терминология:** гид — это **роль** (`Guide`), а не отдельный тип аккаунта. Модуль `Accounts` отвечает за всех пользователей.

## Сущности

### Модуль `Accounts`

#### `Users`
Пользователь системы. Один аккаунт на человека.

| Поле | Тип (черновик) | Обязательно | Комментарий |
|---|---|---|---|
| `Id` | `Guid` (PK) | Да | |
| `TelegramId` | `long` | Да | Уникальный. Из Telegram Login Widget. |
| `TelegramUsername` | `string?` | Нет | Может меняться в TG. Не ключ. |
| `Username` | `string` | Да | Уникальный. По умолчанию = TG username, можно менять. Ссылка `/u/{username}`. |
| `FirstName` | `string` | Да | Из TG. |
| `LastName` | `string?` | Нет | Из TG. |
| `MiddleName` | `string?` | Нет | Вводит пользователь. |
| `FullName` | `string` | Да | Для сверки с паспортом. |
| `Phone` | `string` | Да | Обязателен. |
| `Email` | `string?` | Нет | Опционально. Не для входа. |
| `PhotoUrl` | `string?` | Нет | |
| `DateOfBirth` | `DateOnly?` | Нет | |
| `BloodType` | `string?` | Нет | Группа крови. |
| `EmergencyContacts` | `jsonb?` | Нет | Контакты родственников (имя, телефон, кем является). |
| `IsProfilePublic` | `bool` | Да | По умолчанию `true`. |
| `Status` | `enum` | Да | `Active`, `Deactivated`, `PendingDeletion`, `Blocked`. |
| `BlockReason` | `string?` | Нет | |
| `BlockedAt` | `DateTime?` | Нет | |
| `BlockedBy` | `Guid?` | Нет | ID админа/модератора. |
| `CreatedAt` | `DateTime` | Да | |
| `UpdatedAt` | `DateTime` | Да | |
| `DeletedAt` | `DateTime?` | Нет | Soft-delete. |
| `DeletionInitiator` | `enum?` | Нет | `Self`, `Admin`, `Moderator`. Влияет на право восстановления (OQ-20). |

**Индексы:** `TelegramId` (unique), `Username` (unique), `Status`, `DeletedAt`.

**Правила:**
- `DeletedAt` установлен → `Status = PendingDeletion`. Hangfire удаляет физически через 30 дней.
- Восстановление: `DeletionInitiator = Self` — только сам пользователь; `Admin`/`Moderator` — только админ/модератор.

#### `Roles`
Справочник ролей. Seed миграцией.

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `int` (PK) | |
| `Name` | `string` | `User`, `Guide`, `Moderator`, `Admin`. Unique. |
| `DisplayName` | `string` | Для UI. |

#### `UserRoles`
Many-to-many. Пользователь может быть и `User`, и `Guide`.

| Поле | Тип | Комментарий |
|---|---|---|
| `UserId` | `Guid` (FK → Users) | |
| `RoleId` | `int` (FK → Roles) | |
| `AssignedAt` | `DateTime` | |

**PK:** составной (`UserId`, `RoleId`).

#### `Guides`
Профиль гида. 1:1 с `Users` (только для пользователей с ролью `Guide`).

| Поле | Тип | Обязательно | Комментарий |
|---|---|---|---|
| `Id` | `Guid` (PK) | Да | Отдельный от `UserId`. |
| `UserId` | `Guid` (FK → Users) | Да | Unique. |
| `Bio` | `string?` | Нет | Описание гида. |
| `PaymentDetails` | `string` | Да | Свободный текст: куда переводить деньги (СБП/карта/реквизиты). |
| `Status` | `enum` | Да | `Active`, `Suspended`. |
| `SuspendedReason` | `string?` | Нет | |
| `SuspendedAt` | `DateTime?` | Нет | |
| `SuspendedBy` | `Guid?` | Нет | |
| `CreatedAt` | `DateTime` | Да | |
| `UpdatedAt` | `DateTime` | Да | |

**Индексы:** `UserId` (unique), `Status`.

#### `UserChildren`
Дети в профиле — **шаблон** для переиспользования при записи.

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
| `Name` | `string` | «Россия». |
| `Code` | `string` | ISO 3166-1 alpha-2. Unique. |
| `IsActive` | `bool` | |

Seed миграцией. Гиды не создают страны.

#### `Cities`

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `int` (PK) | |
| `CountryId` | `int` (FK → Countries) | |
| `Name` | `string` | «Москва». |
| `NormalizedName` | `string` | Lowercase, без пробелов. |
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
| `IsActive` | `bool` | Soft-delete. |
| `CreatedAt` | `DateTime` | |

**Уникальный индекс:** (`CityId`, `NormalizedName`) `WHERE IsActive = true` — частичный индекс, чтобы можно было «удалить» (деактивировать) и создать заново.

#### `CityChangeRequests`
Заявки на новые города.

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

#### `Events` (мероприятия)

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
| `Currency` | `string` | `RUB` в MVP. Поле на будущее. |
| `DeparturePoint` | `string` | Место отбытия (текст). |
| `DurationMinutes` | `int?` | |
| `CoverPhotoUrl` | `string?` | Обложка. |
| `Status` | `enum` | `Draft` (по умолчанию), `Published`, `Archived`. |
| `CreatedAt` | `DateTime` | |
| `UpdatedAt` | `DateTime` | |
| `DeletedAt` | `DateTime?` | Soft-delete. |

**Индексы:** `GuideId`, `CityId`, `Status`, `DeletedAt`.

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
| `EventId` | `Guid` | Без FK. |
| `GuideId` | `Guid` | Денормализация. |
| `StartsAt` | `DateTime` | |
| `Capacity` | `int` | |
| `BookedCount` | `int` | Денормализация. Обновляется событиями из Bookings + ежедневная сверка Hangfire. |
| `Status` | `enum` | `Active`, `Full`, `Past`, `Cancelled`. |
| `CreatedAt` | `DateTime` | |
| `UpdatedAt` | `DateTime` | |

**Индексы:** `EventId`, `GuideId`, `StartsAt`, `Status`.

> **Решение по OQ-27:** `BookedCount` денормализуем (быстро для UI). Обновляется через MediatR-события `BookingCreated` / `BookingCancelled`. Раз в сутки Hangfire пересчитывает по `Bookings` и логирует расхождения (не правит автоматически в MVP — только алерт в лог/`AuditLogs`).

### Модуль `Bookings`

#### `Bookings`
Запись клиента на слот. **Статуса оплаты здесь нет** — он в `Payments`. Здесь только состояние записи.

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `SlotId` | `Guid` | Без FK. |
| `EventId` | `Guid` | Без FK. |
| `GuideId` | `Guid` | Без FK. |
| `ClientUserId` | `Guid` | Без FK. |
| `AdultsCount` | `int` | |
| `ChildrenCount` | `int` | |
| `Phone` | `string` | Контакт на момент записи. |
| `Comment` | `string?` | |
| `IsCancelled` | `bool` | `true` — запись отменена (гидом или клиентом). |
| `CancelledAt` | `DateTime?` | |
| `CancelledBy` | `enum?` | `Client`, `Guide`, `SlotCancelled`, `Admin`. |
| `CreatedAt` | `DateTime` | |
| `UpdatedAt` | `DateTime` | |

**Индексы:** `SlotId`, `ClientUserId`, `GuideId`, `IsCancelled`.

> **Решение по OQ-26 (без дублирования):**
> - `Bookings` **не хранит** `Status` оплаты. Единственный источник — `Payments.Status`.
> - «Запись отменена» — это `Bookings.IsCancelled = true` (флаг, не статус). Причина — `CancelledBy`.
> - «Живая запись» — `IsCancelled = false`. Статус оплаты (ожидает / оплачено / подтверждено / возврат / оплата на месте) UI берёт из `Payments`.
> - Чтобы UI не делал два запроса — `Bookings` API может возвращать композитный DTO, куда `Payments`-данные подмешиваются через MediatR-запрос (in-process). Или фронт делает два запроса — решаем в API Contract.
> - **Почему так:** нет дублирования статусов, нет рассинхрона. Минус — композиция в API. Плюс — единственный источник истины.

#### `BookingChildren`
Состав поездки — **каждый раз заново** при записи (по OQ-19).

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `BookingId` | `Guid` (FK → Bookings) | Внутри модуля — FK можно. |
| `FullName` | `string` | |
| `DateOfBirth` | `DateOnly?` | |
| `SourceUserChildId` | `Guid?` | Если добавлен из профиля — ссылка на `UserChildren` (без FK, другой модуль). Для трассировки, не для JOIN. |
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
| `ClientMarkedPaidAt` | `DateTime?` | Когда клиент нажал «Оплатил». |
| `GuideConfirmedAt` | `DateTime?` | Когда гид подтвердил. |
| `ConfirmedByUserId` | `Guid?` | Кто подтвердил (гид или админ). |
| `RefundedAt` | `DateTime?` | |
| `RefundedMarkedBy` | `enum?` | `Client`, `Moderator`, `Admin` (по OQ-16). |
| `CreatedAt` | `DateTime` | |
| `UpdatedAt` | `DateTime` | |

**Индексы:** `BookingId` (unique), `Status`.

> **История статусов** — пост-MVP (`PaymentStatusHistory`). В MVP — один `Payment`, статус меняется, кто/когда — в полях выше. Полная история — в `AuditLogs` (если действие совершил админ/модератор).

### Модуль `Notifications`

#### `NotificationLog`
Заглушка в MVP (реальные TG-уведомления — пост-MVP).

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `UserId` | `Guid` | Кому. |
| `Type` | `string` | `BookingCreated`, `PaymentMarkedPaid`, `BookingCancelled`, ... |
| `Payload` | `jsonb` | |
| `Channel` | `string` | `Log` в MVP. |
| `Status` | `enum` | `Pending`, `Sent`, `Failed`. |
| `CreatedAt` | `DateTime` | |
| `SentAt` | `DateTime?` | |

### Модуль `Admin`

#### `AuditLogs`
Минимальный аудит (OQ-29 — да, в MVP).

| Поле | Тип | Комментарий |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `ActorUserId` | `Guid` | Кто. |
| `Action` | `string` | `BlockUser`, `UnblockUser`, `ConfirmPayment`, `MarkRefunded`, `SuspendGuide`, ... |
| `EntityType` | `string` | `User`, `Booking`, `Payment`, `Guide`, ... |
| `EntityId` | `Guid` | |
| `Payload` | `jsonb?` | Детали. |
| `CreatedAt` | `DateTime` | |

## Связи (карта)
