# Shopify Integration API

An ASP.NET Core Web API that connects a Shopify store through OAuth, registers order webhooks and forwards paid and fulfilled orders as events to an external automation service.

## Key features

- **OAuth connection per store**: builds the store-specific authorisation link from the shop subdomain and exchanges the authorisation code for an access token.
- **Webhook registration**: on connect, removes previously registered webhooks and subscribes to the `orders/paid` and `orders/fulfilled` topics, with the tenant and location carried in the callback URL.
- **Order backfill**: after connecting, reads the store's existing orders and forwards those already paid or fulfilled.
- **Event forwarding**: maps each order to an `order` event with the customer's name, email and phone, and posts it to an automation API.
- **Multi-tenant storage**: connected stores are kept per tenant and location in PostgreSQL (Marten).
- **JWT-protected endpoints**: account endpoints need a bearer token; the tenant and location are read from the token's claims.

## Technologies

- .NET 6, ASP.NET Core Web API
- ShopifySharp
- Marten document store and Entity Framework Core on PostgreSQL
- JWT bearer authentication
- Swagger (Swashbuckle)

## Project structure

```
ShopifyIntegration.sln
├── ShopifyIntegration.Api/          Web API host: Program.cs, AccountController, WebhookController
└── ShopifyIntegration.Core/         Business logic
    ├── Auth/                        JWT claim helper (tenant, location, user)
    ├── Managers/                    Connect, disconnect, webhook and backfill handling
    ├── Providers/                   Shopify OAuth, webhook and order calls, models
    ├── Repositories/                Account storage
    ├── Services/                    Account, event forwarding, logging and HTTP helpers
    └── Settings/                    Strongly typed settings
```

## Getting started

### Prerequisites

- .NET 6 SDK or later
- PostgreSQL (Marten creates its schema objects on first run)
- A Shopify app with an API key and secret, and a redirect URL pointing to the page of your application that receives the authorisation code
- A public HTTPS address for the webhook callbacks (for local development, a tunnelling tool)

### Configuration

Settings are in `ShopifyIntegration.Api/appsettings.json`. Replace the placeholders. Keep real values out of source control by using `appsettings.Development.json` (ignored by git), user secrets or environment variables.

| Setting | Description |
|---|---|
| `Shopify:ClientId`, `Shopify:ClientSecret` | Shopify app API key and secret |
| `Shopify:CallBackUrl` | Redirect URL registered in the Shopify app |
| `Shopify:WebhookCallBack` | Public base URL of this API's `webhook/` route, used when registering webhooks |
| `Shopify:OauthAuthorize`, `Shopify:OauthTokenUri`, `Shopify:ApiUrl` | Shopify paths appended to the shop subdomain |
| `Shopify:Scope` | Requested access scopes |
| `ConnectionString:*` | PostgreSQL host, port, database, username and password |
| `JWT:ValidAudience`, `JWT:ValidIssuer`, `JWT:Key` | Settings for validating incoming bearer tokens |
| `Settings:AutomationAPI:BaseUrl`, `Settings:AutomationAPI:Authorization` | Event receiver endpoint and its API key |
| `Logger:LogErrorsUrl`, `Logger:LogMessageUrl`, `Logger:Authorization` | Remote logging endpoints and their API key |

### Run

```bash
dotnet restore
dotnet run --project ShopifyIntegration.Api
```

Swagger is available in the Development environment.

## Usage

Account endpoints need `Authorization: Bearer <jwt>`. The token must carry `tenantId` and `locationId` claims.

| Method | Route | Description |
|---|---|---|
| `GET` | `/account/get/connect-link?subdomain={shop}` | Returns the authorisation URL for `{shop}.myshopify.com` |
| `GET` | `/account/is-connected/{locationID}` | Shows whether a store is connected for the tenant and location |
| `POST` | `/account/connect` | Body `{ "locationID": "...", "authCode": "...", "subDomain": "..." }`. Exchanges the code, registers webhooks, stores the store and forwards existing orders |
| `DELETE` | `/account/disconnect/{locationID}` | Removes the stored store and asks the automation API to delete its events |
| `POST` | `/webhook/orders-paid?locationID=&tenantID=` | Webhook receiver called by Shopify for `orders/paid` |
| `POST` | `/webhook/orders-fulfield?locationID=&tenantID=` | Webhook receiver called by Shopify for `orders/fulfilled` |

## Status

This is an early integration sample, not a production-ready product. Known limitations:

- Targets .NET 6, which is out of support. Some referenced package versions have published security advisories. Upgrade the target framework and packages before production use.
- Webhook requests aren't verified with Shopify's `X-Shopify-Hmac-Sha256` signature.
- Webhook registration and the order backfill call the configured `ApiUrl` without the shop subdomain, and the Admin API version (`2023-04`) is fixed in `ShopifyProvider`. Both need to use the connected shop's domain and a supported API version before they work against a live store.
- Disconnecting reads the webhook IDs from the location ID instead of the stored webhook IDs, so the store's webhooks aren't removed.
- In the order backfill, the financial and fulfilment statuses are swapped when the event status is chosen.
- The token refresh and revoke methods aren't used by the connect flow and don't build a valid shop URL.
- Issuer and audience validation of incoming JWTs is turned off in `Program.cs`.
- There are no automated tests.

## Disclaimer

This project is not affiliated with, endorsed by or sponsored by Shopify Inc. Shopify is a trademark of its respective owner. It is used here only to describe the service this code integrates with.
