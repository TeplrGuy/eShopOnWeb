# Catalog Seed Data (PublicApi)

Seeded automatically at application startup by `CatalogContextSeed.SeedAsync` (runs against whichever
`CatalogContext` provider is configured — SQL Server or EF Core InMemory — identically). Referenced by
`Id`/`Name` from test cases instead of being duplicated inline.

## CatalogBrands (Id assigned by insertion order, 1-based)

| Id | Name |
|---|---|
| 1 | Azure |
| 2 | .NET |
| 3 | Visual Studio |
| 4 | SQL Server |
| 5 | Other |

## CatalogTypes (Id assigned by insertion order, 1-based)

| Id | Name |
|---|---|
| 1 | Mug |
| 2 | T-Shirt |
| 3 | Sheet |
| 4 | USB Memory Stick |

## CatalogItems (Id assigned by insertion order, 1-based; columns: CatalogTypeId, CatalogBrandId, Name, Price)

| Id | CatalogTypeId | CatalogBrandId | Name | Price |
|---|---|---|---|---|
| 1 | 2 | 2 | .NET Bot Black Sweatshirt | 19.50 |
| 2 | 1 | 2 | .NET Black & White Mug | 8.50 |
| 3 | 2 | 5 | Prism White T-Shirt | 12.00 |
| 4 | 2 | 2 | .NET Foundation Sweatshirt | 12.00 |
| 5 | 3 | 5 | Roslyn Red Sheet | 8.50 |
| 6 | 2 | 2 | .NET Blue Sweatshirt | 12.00 |
| 7 | 2 | 5 | Roslyn Red T-Shirt | 12.00 |
| 8 | 2 | 5 | Kudu Purple Sweatshirt | 8.50 |
| 9 | 1 | 5 | Cup\<T\> White Mug | 12.00 |
| 10 | 3 | 2 | .NET Foundation Sheet | 12.00 |
| 11 | 3 | 2 | Cup\<T\> Sheet | 8.50 |
| 12 | 2 | 5 | Prism White TShirt | 12.00 |

Total seeded catalog items: 12.

## Identity users (seeded by `AppIdentityDbContextSeed.SeedAsync`)

| Username / Email | Password | Role |
|---|---|---|
| demouser@microsoft.com | Pass@word1 (`AuthorizationConstants.DEFAULT_PASSWORD`) | (none) |
| admin@microsoft.com | Pass@word1 (`AuthorizationConstants.DEFAULT_PASSWORD`) | Administrators |
