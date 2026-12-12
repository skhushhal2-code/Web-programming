# Custom ADO.NET Data Service

ASP.NET Core 8 Web API + SQL Server + ADO.NET + `IMemoryCache`.

## Run
1. Install .NET 8 SDK and SQL Server/LocalDB.
2. Run `Database/Schema.sql` in SQL Server. If the database already exists, omit `CREATE DATABASE` and `USE` as appropriate.
3. Update `ConnectionStrings:DefaultConnection` in `appsettings.json`.
4. Run `dotnet restore` then `dotnet run`.
5. Test endpoints using any REST client.

## API
- `GET /api/products` - cached product list (SqlDataReader).
- `GET /api/products/{id}` - cached product.
- `GET /api/products/disconnected` - `SqlDataAdapter` + `DataSet`.
- `POST /api/products` - create.
- `PUT /api/products/{id}` - update.
- `DELETE /api/products/{id}` - delete.
- `POST /api/orders` - transactional order header + order lines + stock decrement.

Example product body: `{"name":"Keyboard","price":2499.00,"stockQuantity":10}`

Example order body: `{"items":[{"productId":1,"quantity":2},{"productId":2,"quantity":1}]}`

## Requirements coverage
- CRUD uses `SqlConnection` and `SqlCommand`; request values are supplied as typed parameters.
- Reads use `SqlDataReader` (connected model) and `SqlDataAdapter`/`DataSet` (disconnected model).
- Order creation wraps inserts and stock updates in one SQL transaction; exceptions trigger rollback.
- `IMemoryCache` expiration is configured in `appsettings.json`; product writes invalidate cached product data.

`IMemoryCache` is local to one API process. For multi-instance production deployments, replace it with a distributed cache such as Redis. Add auth, logging, integration tests, and secret-based connection configuration before production use.