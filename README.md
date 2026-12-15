# WWI.WebAPI

### Project Description

This project serves as a _starting point_ for the COMP268 - Enterprise Application Development 2 final project. It is created by the faculty of Business Information Systems at Saskatchewan Polytechnic.

### Data Context

WWI.WebAPI uses the sample database of Wide World Importers (WWI) created by Microsoft.

In COMP267 and COMP268 WWI is used to learn about RESTful APIs, enterprise patterns, DevOps, and agile methodologies.

### Architecture Overview

- **`Controllers/`**: Handles HTTP routing, request binding, basic input validation, and status codes (`200`, `400`, `404`, `500`).
- **`Services/`**: Contains business rules, status mapping, validation checks, and Entity-to-DTO transformations.
- **`Repositories/`**: Encapsulates Entity Framework Core queries (`IQueryable` with deferred execution) and persistence operations against `WideWorldContext`.
- **`Data/DTOs/`**: Defines request and response contracts decoupled from EF Core entity models.
- **`Models/`**: Scaffolded entity classes mapped to the `WideWorldImporters` database schema (`Sales`, `Application`, etc.).

### Database Connection

In **appsettings.json**, there is a connection string to a _localhost database_. If your local environment does not use localhost, be sure to update your connection string!

**If you do not have a local copy of WWI DB**, you can download a .bak from the link below and restore the database on your localhost.
[https://github.com/Microsoft/sql-server-samples/releases/tag/wide-world-importers-v1.0](url)

### API Endpoint Testing

The API is configured with Swagger UI. To navigate to the Swagger page, run the project locally, and append **/swagger** to your https URL.

The starter project comes with a **_/dbtest_** endpoint to confirm the database connection works. This test is written directly in Program.cs for simplicity.

### How To Run This Project

Clone the repository and open the project in Visual Studio (VS).

Run the project using VS and navigate to the /swagger URL. There is a single /dbtest endpoint you can attempt. If the database can successfully connect, a "Connected" message appears as a response.

### API Endpoint Testing & Implemented Endpoints

#### Orders

- **`GET /api/orders/search`** — Search orders by optional `orderId`, `purchaseOrderNumber`, `startDate`, and `endDate`. Returns matching order summaries (`OrderId`, `PurchaseOrderNumber`, `OrderDate`, `EstimatedDeliveryDate`, `Status`, `Description`) or an empty list `[]` when no records match.

#### Customers

- **`GET /api/customers/{customerId}/profile`** — View a customer's current delivery address and contact information.
- **`PUT /api/customers/{customerId}/profile`** — Partially update delivery address and contact fields (updates only non-null fields provided in the request body while preserving omitted fields).

### CI/CD

GitHub Actions (`.github/workflows/main.yml`) is configured to restore dependencies, build the solution, verify formatting (`dotnet format`), and publish artifacts.
