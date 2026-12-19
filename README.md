# Employee Management API (ASP.NET Core 8 + EF Core + SQL Server)

## Run
1. Install .NET 8 SDK and SQL Server / LocalDB. Edit the connection string in `EmployeeApi/appsettings.json` if needed.
2. Create the database (from the solution folder):
   ```
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add InitialCreate --project EmployeeApi
   dotnet ef database update --project EmployeeApi
   ```
3. `dotnet run --project EmployeeApi` and open `/swagger`.
4. `POST /api/auth/register`, then `POST /api/auth/login` -> copy the token -> click **Authorize** in Swagger.

## Test
`dotnet test`

## Endpoints
| Method | Route | Auth |
|---|---|---|
| POST | /api/auth/register | no |
| POST | /api/auth/login | no |
| GET | /api/employees | JWT |
| GET | /api/employees/{id} | JWT |
| POST | /api/employees | JWT |
| PUT | /api/employees/{id} | JWT |
| DELETE | /api/employees/{id} | JWT |

Status codes: 200/201/204 success, 400 validation, 401 unauthorized, 404 not found, 409 duplicate, 500 unexpected (logged).
