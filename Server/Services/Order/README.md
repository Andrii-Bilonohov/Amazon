# Order service

The .NET 10 API is split into `Domain`, `Application`, `Infrastructure`, and `Presentation` projects. The domain aggregate raises local domain events; Infrastructure maps those events to EventBus integration events and publishes them through the transactional outbox.

## Run with Docker Compose

The `Server/compose.yaml` stack loads `Server/.env` and includes Order with its own PostgreSQL database. From the `Server` directory, start it with:

```powershell
docker compose up --build order-api
```

Or, from the repository root, use the root stack and its explicit env file:

```powershell
docker compose --env-file Server/.env up --build order
```

Both stacks start Order after PostgreSQL and RabbitMQ are healthy, apply the checked-in EF Core migrations, and bind the API to localhost (port `5272` in the Server stack, `8080` in the root stack by default). Override `ORDER_PORT` to change the host port.

Running the `Project` launch profile in Visual Studio does not load Compose environment variables or `.env`; start the Compose stack (or configure `ConnectionStrings__OrdersDb`, RabbitMQ, and JWT settings in the launch profile) when running the API outside Docker.

## Configuration

For running outside Compose, configure `ConnectionStrings__OrdersDb`, `RabbitMq__HostName`, `RabbitMq__Port`, `RabbitMq__UserName`, `RabbitMq__Password`, `RabbitMq__VirtualHost`, and `Jwt__SigningKey`. The signing key must contain at least 32 UTF-8 bytes. `Jwt__Issuer` and `Jwt__Audience` are optional; when set, they are validated. Compose maps the existing `JWT__SECRET`, `JWT__ISSUER`, `JWT__AUDIENCE`, `POSTGRES_*`, and `RABBITMQ_*` values to the Order service settings.

In Development, open `http://localhost:5272/swagger` when using the Server Compose stack, or `http://localhost:8080/swagger` with the root stack. Use Swagger's **Authorize** button with a valid JWT access token (paste only the token; the Bearer prefix is added automatically). The API root remains a JSON health response.

The caller's JWT must have a GUID `sub` (or `NameIdentifier`) claim for checkout and order-history requests. The admin status endpoint additionally requires the `amazon-admin` role.

## Run locally

From the repository root, after configuring PostgreSQL and RabbitMQ:

```powershell
dotnet run --project Server\Services\Order\Presentation\Presentation.csproj
```

The service applies its EF Core migrations at startup.

## HTTP endpoints

- `POST /api/orders` — authenticated checkout; body includes `customerId`, address fields (`city`, `street`, `postOffice`), and item snapshots (`productId`, `productName`, `quantity`, `unitPrice`). The supplied customer ID must match the token subject.
- `GET /api/customers/{customerId}/orders` — authenticated customer purchase history; customer ID must match the token subject.
- `PUT /api/admin/orders/{orderId}/status` — requires role `amazon-admin`; body is `{"status":"Paid"}`, `{"status":"Shipped"}`, or `{"status":"Cancelled"}`. Valid aggregate transitions are enforced.

Successful single-item and collection responses use the shared `ItemResponse<T>` and `ListResponse<T>` envelopes; validation errors retain the standard validation-problem response.

## Integration events

After the order row and items are committed, `OrderPlacedIntegrationEvent` is published through the transactional outbox to the durable fanout exchange `order.events`. Cart, Payment, and Notification must each bind their own durable queue to that exchange to receive an independent copy. The event includes the order/customer identifiers, timestamp, total, shipping address, and item snapshots.

The Order payment listener declares a durable topic exchange `payment.events` and queue `order-payment-events`, bound to `payment.succeeded` and `payment.failed`. Those messages contain an `orderId` GUID; a successful payment moves Pending to Paid, and a failed payment cancels a Pending order.
