# Construction Materials eCommerce Platform
Full-stack B2B/B2C construction materials marketplace scaffold using Angular 20, ASP.NET Core 8 Web API, Entity Framework Core Code First, SQL Server, JWT authentication, role authorization, Swagger, FluentValidation, Serilog, local image storage, Docker, clean layers, repository/unit-of-work patterns, soft delete, and audit fields.
## Solution Layout
- ackend/src/ConstructionCommerce.Api - Controllers, middleware, Swagger, JWT, DI, API host
- ackend/src/ConstructionCommerce.Application - DTOs, validators, service contracts and implementations
- ackend/src/ConstructionCommerce.Domain - Entity models, enums, shared base classes
- ackend/src/ConstructionCommerce.Infrastructure - EF Core DbContext, repositories, unit of work, seed data
- rontend - Angular 20 standalone app with lazy feature routes and responsive commerce/admin pages
## Quick Start
### Backend
`powershell
cd backend
dotnet restore
dotnet ef database update --project src/ConstructionCommerce.Infrastructure --startup-project src/ConstructionCommerce.Api
dotnet run --project src/ConstructionCommerce.Api
`
Swagger: https://localhost:7044/swagger
Default admin:
- Email: dmin@buildmart.local
- Password: Admin@12345
### Frontend
`powershell
cd frontend
npm install
npm start
`
App: http://localhost:4200
### Docker
`powershell
docker compose up --build
`
This starts SQL Server, API, and Angular nginx container. Update connection strings/secrets before production.
## Key Features Included
- JWT access tokens and refresh tokens
- Admin/Customer role support
- Password hashing via ASP.NET Core Identity hasher
- Products, categories, cart, orders, addresses, wishlist, reviews, coupons, notifications
- Admin dashboard, catalog, customer, order, review, coupon, report API structure
- EF Code First entities, migrations-ready DbContext, seed roles/admin/sample catalog
- Soft delete and audit columns on domain entities
- Generic repository and unit of work
- Global exception middleware
- API rate limiting
- FluentValidation validators
- Serilog request logging
- Local image storage abstraction ready for Azure Blob implementation
- Angular responsive storefront, cart, checkout, dashboards, admin pages
## Production Notes
- Move JWT signing key to Key Vault or environment secrets.
- Replace local image storage with Azure Blob by implementing IFileStorageService.
- Add real payment gateway integration when COD/on-account are no longer enough.
- Add email provider credentials for order notifications.
- Run dotnet ef migrations add InitialCreate after adjusting the SQL Server connection string.
