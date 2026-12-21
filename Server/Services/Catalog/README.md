# Catalog Service

Каталог маркетплейсу: головні розділи, товари, загальний пошук, облік залишків, публікація подій про товари.
.NET 10, Clean Architecture у стилі решти сервісів (`Domain / Application / Infrastructure / Presentation`),
MediatR + FluentValidation, EF Core + PostgreSQL, RabbitMQ (MassTransit + transactional outbox).

## 1. Роль сервісу

Каталог працює на загальному рівні. Пошук за параметрами підкатегорії (наприклад, «навушники») виконує окремий сервіс **SubCatalog**.

| Модуль | Взаємодія з Catalog |
|---|---|
| Header | `GET /api/categories` — головні розділи |
| Home | `GET /api/products/popular` |
| SubCatalog | події `ProductCreated/Updated/Deleted` + `GET /api/products/by-ids` |
| Order | Catalog слухає `OrderPlaced` з exchange `order.events` і списує залишки |

**Каталог не показує те, чого немає.** Публічні запити повертають лише доступні товари (`IsActive`, не видалені, `Stock > 0`).
Категорія без доступних товарів не потрапляє в Header. Адміністратор бачить усе.

## 2. Архітектура (за правилами команди)

| Правило | Як зроблено |
|---|---|
| Entities успадковують `AggregateRoot` | `Product : AggregateRoot`, `Category : AggregateRoot` (`SharedKernel.Domain`) |
| Domain events — `DomainEvent`, живуть у Domain сервісу, назовні не йдуть | `Domain/Events/ProductCreated`, `ProductUpdated`, `ProductDeleted` |
| Integration events — `IntegrationEvent`, у `EventBus` у власній папці | `BuildingBlocks/EventBus/ProductsEvents/*Integration`, `OrdersEvents/OrderPlacedIntegration` |
| Мапінг Domain → Integration (шаблон Authentification) | `Infrastructure/Messaging/IntegrationEventMapper : IIntegrationEventMapper` (switch; `null` = подія внутрішня) |
| DbContext успадковує `EventPublishingDbContext` | `CatalogContext : EventPublishingDbContext` (публікація, outbox/inbox та `Ignore(DomainEvents)` — у базовому класі) |
| `SharedKernel` → Domain | `Domain.csproj` |
| `EventBus` → Domain | `Domain.csproj` |
| `Persistence` → Infrastructure | `Infrastructure.csproj` |
| Шаблони відповідей у сервісах | `ItemResponse<T>`, `ListResponse<T>`, `InfoResponse` (SharedKernel.Responses); для пошуку `PagedResponse<T>` у тому ж стилі |
| UnitOfWork як в інших сервісах | `IUnitOfWork` (репозиторії + `CommitAsync`) у `Domain/Abstractions`; `UnitOfWork` ліниво створює репозиторії |
| Репозиторії | `BaseRepository<T> : Persistence.IBaseRepository<T>` (Request: Limit/Offset); `ProductRepository`, `CategoryRepository`, `InventoryRepository` |

Логіка йде через **MediatR** (вимога тім ліда). Замість try/catch у кожному обробнику — два pipeline-behavior:
`ExceptionHandlingBehavior` (ArgumentException/нестача товару → `Failure(message)`, решта → лог + загальна помилка)
і `ValidationBehavior` (помилки FluentValidation → `Failure(...)`).

Інтерфейси репозиторіїв у Domain **не** успадковують `Persistence.IBaseRepository`, бо `Persistence` підключено лише до Infrastructure
(Domain не повинен залежати від EF Core/MassTransit). `BaseRepository` в Infrastructure реалізує обидва.

### Потік події про товар
```
Command (MediatR) → Product.Create/Update/SetStock/MarkDeleted → AggregateRoot.Raise(ProductCreated|Updated|Deleted)
   → CatalogContext.SaveChangesAsync (EventPublishingDbContext)
   → IIntegrationEventMapper.Map → ProductCreatedIntegration | ProductUpdatedIntegration | ProductDeletedIntegration
   → IPublishEndpoint → MassTransit EF outbox (таблиця OutboxMessage, та сама транзакція)
   → фоновий сервіс доставляє з outbox у RabbitMQ
```

## 3. Запити та команди

| MediatR | Ендпоінт | Доступ |
|---|---|---|
| `GetCategoriesQuery` | `GET /api/categories` (лише розділи з доступними товарами; `?includeEmpty=true` — тільки Administrator) | публічно |
| `GetCategoryByIdQuery` | `GET /api/categories/{id}` | публічно |
| `GetProductByIdQuery` | `GET /api/products/{id}` (недоступний → «Product not found»; Administrator бачить усе) | публічно |
| `SearchProductsQuery` | `GET /api/products?q=&categoryId=&page=&pageSize=` | публічно |
| `GetPopularProductsQuery` | `GET /api/products/popular?take=12&categoryId=` | публічно |
| `GetProductsByIdsQuery` | `GET /api/products/by-ids?ids=..&ids=..` | публічно |
| `CreateCategoryCommand` | `POST /api/categories` | Administrator |
| `UpdateCategoryCommand` / `DeleteCategoryCommand` | `PUT` / `DELETE /api/categories/{id}` | Administrator |
| `CreateProductCommand` | `POST /api/products` → `ProductCreatedIntegration` | Administrator |
| `UpdateProductCommand` | `PUT /api/products/{id}` → `ProductUpdatedIntegration` | Administrator |
| `UpdateProductStockCommand` | `PATCH /api/products/{id}/stock` → `ProductUpdatedIntegration` | Administrator |
| `DeleteProductCommand` | `DELETE /api/products/{id}` (м'яке) → `ProductDeletedIntegration` | Administrator |
| `ProcessOrderPlacedCommand` | consumer `OrderPlaced` → `ProductUpdatedIntegration` для кожного товару | — |

## 4. Події

Вихідні (`EventBus.ProductsEvents`):

| Подія | Коли |
|---|---|
| `ProductCreatedIntegration(ProductData Product)` | створення товару |
| `ProductUpdatedIntegration(ProductData Product)` | редагування, зміна залишку адміном, списання залишку за замовленням |
| `ProductDeletedIntegration(Guid ProductId)` | м'яке видалення |

`ProductData`: `ProductId, Name, Slug, Description, Keywords, Price, Currency, Stock, IsActive, CategoryId, SubcategoryId, ImageUrls`.
Усі події мають `EventId` і `OccurredOn`. RabbitMQ: exchange на тип — `EventBus.ProductsEvents:ProductCreatedIntegration` тощо.
Якщо жодна черга не прив'язана (SubCatalog ще не запущений), брокер відкидає повідомлення.
Споживачам: доставка at-least-once, порядок не гарантований — дедуплікуйте за `EventId`, порівнюйте `OccurredOn`.

Вхідна: `OrderPlaced` від сервісу Order. **Order зараз публікує її не через MassTransit**, а сирим `RabbitMQ.Client`:
fanout-exchange `order.events` (durable), звичайний JSON (PascalCase), `content_type: application/json`,
поля: `OrderId, CustomerId, CreatedAt, TotalAmount, City, Street, PostOffice, Items[ProductId, ProductName, Quantity, UnitPrice]`.
Тому Catalog створює чергу `catalog.order-placed`, прив'язує її до `order.events` і читає raw JSON (`UseRawJsonDeserializer`);
з усього JSON береться лише `OrderId` та `Items[ProductId, Quantity]` (контракт `EventBus.OrdersEvents.OrderPlacedIntegration`).
Списання: ідемпотентно (таблиця `ProcessedOrders`, ключ `OrderId`), атомарно (`UPDATE ... WHERE Stock >= qty` в одній транзакції на все замовлення),
5 повторів з наростаючою затримкою, далі черга `catalog.order-placed_error`.
Якщо Order перейде на MassTransit/EventBus, у `DependencyInjection.cs` прибрати `ConfigureConsumeTopology/Bind/UseRawJsonDeserializer`.

## 5. Інтеграція в репозиторій

Архів містить `BuildingBlocks` зі стану гілки **`additionalBlock`** (там нова структура `SharedKernel.Domain`, `Persistence`, `EventPublishingDbContext`).
Це дозволяє зібрати сервіс окремо. Під час перенесення в спільний репозиторій копіюйте тільки нове:

1. `BuildingBlocks/EventBus/ProductsEvents/*` і `OrdersEvents/*` — нові файли.
2. `Services/Catalog/*` — сервіс (видаліть `Services/Catalog/.gitkeep`).
3. `compose.yaml` — **злийте** зміни: додано `catalog-db` (postgres:17, порт 5433) і том `catalog_postgres_data`.
4. Змінні з `catalog.env.example` додайте у `Server/.env`.
Решту `BuildingBlocks` не перезаписуйте — у репозиторії вони можуть бути новішими.

## 6. Запуск (Windows PowerShell)

Потрібно: .NET 10 SDK, Docker Desktop.

```powershell
cd Server
docker compose up -d catalog-db rabbitmq
docker compose ps
```
`docker compose` запускайте з папки `Server` (де лежить `compose.yaml` і `.env`).

Перша міграція (для Catalog її ще немає; Program застосовує міграції при старті, як в Authentification):
```powershell
cd Services\Catalog
dotnet tool install --global dotnet-ef      # або: dotnet tool update --global dotnet-ef
dotnet restore Catalog.slnx
dotnet build Catalog.slnx
dotnet ef migrations add Init -p Infrastructure -s Presentation
dotnet run --project Presentation
```
API: http://localhost:5210, Swagger: http://localhost:5210/swagger (профіль `http` = Development).

### Токен адміністратора
Або залогіньтесь в Authentification під користувачем з роллю `Administrator`, або згенеруйте тестовий токен
(значення з `JWT__*` вашого `.env`):
```powershell
function New-AdminJwt {
  param([string]$Secret, [string]$Issuer, [string]$Audience)
  function B64Url([byte[]]$b) { [Convert]::ToBase64String($b).TrimEnd('=').Replace('+','-').Replace('/','_') }
  $enc = [Text.Encoding]::UTF8
  $header = B64Url ($enc.GetBytes('{"alg":"HS256","typ":"JWT"}'))
  $exp = [DateTimeOffset]::UtcNow.AddHours(2).ToUnixTimeSeconds()
  $json = '{"sub":"' + [guid]::NewGuid() + '","role":"Administrator","iss":"' + $Issuer + '","aud":"' + $Audience + '","exp":' + $exp + '}'
  $payload = B64Url ($enc.GetBytes($json))
  $hmac = New-Object System.Security.Cryptography.HMACSHA256 -ArgumentList (,$enc.GetBytes($Secret))
  $sig = B64Url ($hmac.ComputeHash($enc.GetBytes("$header.$payload")))
  "$header.$payload.$sig"
}
$token = New-AdminJwt -Secret "<JWT__SECRET>" -Issuer "<JWT__ISSUER>" -Audience "<JWT__AUDIENCE>"
```

### Допоміжна функція для запитів
```powershell
$api = "http://localhost:5210"
function Api($method, $path, $body = $null, [switch]$Auth) {
  $p = @{ Method = $method; Uri = "$api$path"; ContentType = "application/json; charset=utf-8" }
  if ($Auth) { $p.Headers = @{ Authorization = "Bearer $token" } }
  if ($body) { $p.Body = [Text.Encoding]::UTF8.GetBytes(($body | ConvertTo-Json -Depth 5)) }
  try { Invoke-RestMethod @p } catch { if ($_.ErrorDetails.Message) { $_.ErrorDetails.Message | ConvertFrom-Json } else { throw } }
}
```
Відповіді мають вигляд `{ data, error, isSuccess }`; помилки приходять як 400 з `error`.

## 7. Перевірка

### 7.1 Каталог і правило наявності
```powershell
(Api GET "/api/categories").data                                   # порожньо

$cat = (Api POST "/api/categories" @{ name = "Електроніка"; sortOrder = 1 } -Auth).data
$p = (Api POST "/api/products" @{
  name = "Навушники Sony WH-1000"; description = "Бездротові"; keywords = "навушники headphones"
  price = 8999.00; currency = "UAH"; stock = 10; categoryId = $cat.id
  imageUrls = @("https://example.com/1.jpg") } -Auth).data

$q = [uri]::EscapeDataString("навушники")
(Api GET "/api/categories").data
(Api GET "/api/products?q=$q&page=1").data
(Api GET "/api/products/popular").data
(Api GET "/api/products/by-ids?ids=$($p.id)").data
(Api GET "/api/products/$($p.id)").data
```
Залишок 0 — усе зникає з публічних запитів:
```powershell
Api PATCH "/api/products/$($p.id)/stock" @{ stock = 0 } -Auth
(Api GET "/api/categories").data                 # порожньо
(Api GET "/api/products?q=$q").data              # порожньо
Api GET "/api/products/$($p.id)"                 # error: Product not found
(Api GET "/api/categories?includeEmpty=true" -Auth).data      # адміністратор бачить усе
(Api GET "/api/products/$($p.id)" -Auth).data
Api PATCH "/api/products/$($p.id)/stock" @{ stock = 10 } -Auth
```
Захист і валідація:
```powershell
Api POST "/api/categories" @{ name = "Test" }                 # без токена → 401 (в PowerShell виняток)
Api POST "/api/categories" @{ name = "A" } -Auth              # error: довжина Name
```

### 7.2 Публікація подій
Exchange створюється при першій публікації, тому:
1. Створіть будь-який товар (7.1).
2. http://localhost:15672 (логін/пароль з `RABBITMQ_USER`/`RABBITMQ_PASSWORD`) → **Queues** → створіть чергу `test-product-events`.
3. **Exchanges** → `EventBus.ProductsEvents:ProductCreatedIntegration` / `...ProductUpdatedIntegration` / `...ProductDeletedIntegration` → **Bindings** → прив'яжіть `test-product-events`.
4. Виконайте дії й дивіться **Queues → test-product-events → Get messages** (Ack mode: *Nack message requeue true*):

| Дія | Очікувана подія |
|---|---|
| створити новий товар | `ProductCreatedIntegration` зі знімком |
| `PUT /api/products/{id}` | `ProductUpdatedIntegration` з новими даними |
| `PATCH /api/products/{id}/stock` | `ProductUpdatedIntegration` з новим `stock` |
| `DELETE /api/products/{id}` | `ProductDeletedIntegration` з `productId` |

```powershell
$body = @{ name = "Навушники Sony WH-1000XM"; description = "Бездротові"; keywords = "навушники"; price = 9499.00
           currency = "UAH"; stock = 10; categoryId = $cat.id; imageUrls = @("https://example.com/1.jpg") }
Api PUT "/api/products/$($p.id)" $body -Auth
Api DELETE "/api/products/$($p.id)" -Auth
```
Outbox у БД (після доставки `SentTime` заповнений):
```powershell
docker compose exec catalog-db psql -U catalog -d catalog -P pager=off -c "select * from \"OutboxMessage\" order by \"SequenceNumber\" desc limit 5;"
```
Якщо PowerShell ламає лапки — відкрийте `psql` інтерактивно: `docker compose exec catalog-db psql -U catalog -d catalog`.

Атомарність: `docker compose stop rabbitmq` → створіть товар (відповідь успішна, запис у `OutboxMessage` лишається недоставленим) → `docker compose start rabbitmq` → подія доставляється сама.

### 7.3 Списання залишку за замовленням
Після старту Catalog у RabbitMQ є exchange `order.events` (fanout) та черга `catalog.order-placed`.
UI → **Exchanges** → `order.events` → **Publish message**, Properties: `content_type = application/json`, Payload (PascalCase, як у Order):
```json
{
  "OrderId": "22222222-2222-2222-2222-222222222222",
  "CustomerId": "33333333-3333-3333-3333-333333333333",
  "Items": [{ "ProductId": "<ID_ТОВАРУ>", "ProductName": "x", "Quantity": 2, "UnitPrice": 8999 }]
}
```
| Дія | Результат |
|---|---|
| Опублікувати | `stock` 10 → 8, `SalesCount` = 2, у `test-product-events` з'являється `ProductUpdatedIntegration` |
| Те саме ще раз | нічого не змінюється (лог `already processed`) |
| Новий `OrderId`, кількість більша за залишок | 5 повторів, повідомлення в `catalog.order-placed_error`, залишок не змінюється |
| Кількість = залишку | `stock` = 0, товар і категорія зникають з публічних запитів |

Перевірка зі справжнім Order: створіть замовлення через API Order, у якому `ProductId` — id товару з каталогу.

## 8. Налаштування `.env` (див. `catalog.env.example`)
`ConnectionString__Catalog`, `JWT__ISSUER`, `JWT__AUDIENCE`, `JWT__SECRET` (як у Authentification), `RABBITMQ_USER`, `RABBITMQ_PASSWORD`,
`CATALOG_POSTGRES_*`; за потреби `RABBITMQ_HOST`, `RabbitMq__OrderExchange` (за замовчуванням `order.events`).

## 9. Вирішення проблем

| Симптом | Що робити |
|---|---|
| `no configuration file provided` | `docker compose` запускайте з папки `Server` |
| Таблиць немає після запуску | не створено міграцію: `dotnet ef migrations add Init -p Infrastructure -s Presentation` |
| Збірка: не знайдено `Microsoft.EntityFrameworkCore.dll` у `Persistence` | `BuildingBlocks/Persistence/Persistence.csproj` посилається на EF Core через `HintPath` у `~/.nuget` (залежить від глибини папок). Виконайте `dotnet restore` ще раз або замініть `<Reference ...>` на `<PackageReference Include="Microsoft.EntityFrameworkCore" Version="10.0.0" />` (це файл команди — узгодьте) |
| 401 на POST/PUT/PATCH/DELETE | немає токена або `JWT__*` не збігаються з тими, якими підписано токен |
| 403 | роль у токені має бути саме `Administrator` (claim `role`) |
| Помилка ключа підпису при старті | не задано `JWT__SECRET` у `.env` |
| Події не з'являються в тестовій черзі | черга не прив'язана до exchange; exchange створюється після першої публікації |
| Подія в `OutboxMessage` без `SentTime` | RabbitMQ недоступний або невірні `RABBITMQ_*`; доставка продовжиться автоматично |
| `PRECONDITION_FAILED` для `order.events` | Order оголосив exchange з іншими параметрами; потрібен fanout + durable (як у `RabbitMqEventBus`) |
| Замовлення не списує залишок, у `catalog.order-placed_error` повідомлення | перегляньте текст помилки: невірний `ProductId`, нестача товару або поля JSON не збігаються з контрактом |
| Категорія є, а `/api/categories` порожній | у ній немає товару з `stock > 0` і `isActive` — перевірте через `?includeEmpty=true` |

## 10. Що треба узгодити
1. **Order → Catalog**: зараз сирий JSON в `order.events`. Чи переходить Order на MassTransit/EventBus (тоді спростимо consumer)? Чи публікує Order в `order.events` інші події (consumer очікує лише OrderPlaced)?
2. Чи достатньо знімка товару в подіях для SubCatalog.
3. Нестача товару при замовленні: зараз виняток → retry → error-черга. Чи потрібна компенсуюча подія для Order?
4. Скасування замовлення: потрібна зворотна подія для повернення залишків (не реалізовано).
5. Коди відповідей: за прийнятою схемою будь-яка помилка → 400 з `error`. Для 404 потрібні зміни у відповідях SharedKernel.
6. `Persistence.csproj`: `HintPath` у `.nuget` — замінити на `PackageReference`.
