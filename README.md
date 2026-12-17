# WWI.WebAPI

## About WWI-API

WWI.WebAPI is a .NET Core Web API built on Microsoft's Wide World Importers (WWI) sample database for COMP268 (Enterprise Application Development 2) at Saskatchewan Polytechnic. The project simulates a real-world DevOps lifecycle using a layered architecture (Controllers, Services, Repositories, DTOs, and EF Core Models) alongside GitHub Actions for automated restore, build, formatting checks, and publishing.

## The Development Team

**Team Name:** The Powerpuff Girls

| Member & Role                                      | Core Responsibilities                                                                                | Key Deliverables                                  |
| -------------------------------------------------- | ---------------------------------------------------------------------------------------------------- | ------------------------------------------------- |
| **Min Gao** (Developer & DevOps)                   | Implement Order Search & Delivery APIs (3-tier); configure GitHub Actions workflow & manage PRs      | Orders API Endpoints, GitHub Actions YAML         |
| **Vatcharaporn Saksripaisan** (Developer)          | Implement Customer Profile GET & PUT APIs (3-tier); handle DTO mapping, validation & Swagger testing | Customer Profile APIs, Feature Branch & PR        |
| **Leanne-Khryze Salvador** (Operations Specialist) | Lead Planning & Task Breakdown & Part 3 Q&A; maintain `README.md`, Postman QA & Retrospective        | Task List & Retro Docs, `README.md` & Test Report |

## Project Vision

Our vision is to create an easy-to-use online portal that allows customers to search and track their orders anytime. Customers can check delivery status and quickly reorder items without contacting customer service. This portal will save customers time, improve convenience, and provide a better shopping experience.

## Current Features

In this iteration, our team implemented the following two user stories:

- **Search Orders**
  - `GET /api/orders/search` — Search orders by optional `orderId`, `purchaseOrderNumber`, `startDate`, and `endDate`. Returns matching order summaries (`OrderId`, `PurchaseOrderNumber`, `OrderDate`, `EstimatedDeliveryDate`, `Status`, `Description`) or an empty list `[]` when no records match.
- **Manage Account & Delivery Address**
  - `GET /api/customers/{customerId}/profile` — View a customer's current delivery address and contact information.
  - `PUT /api/customers/{customerId}/profile` — Partially update delivery address and contact fields (updates only non-null fields provided in the request body while preserving omitted fields).

## Branching Convention

Branches are named by team member using the `<Name>-Part` convention:

- **Min Gao:** `Laken-Part`
- **Vatcharaporn Saksripaisan:** `Saksripaisan-Part`
- **Leanne-Khryze Salvador:** `Leanne-Part`

All changes are developed on individual branches and merged back into `main` via Pull Requests (e.g., through Visual Studio / GitHub), with team review and merge conflict resolution prior to merging.

---

### Architecture Overview

- **`Controllers/`**: Handles HTTP routing, request binding, basic input validation, and status codes (`200`, `400`, `404`, `500`).
- **`Services/`**: Contains business rules, status mapping, validation checks, and Entity-to-DTO transformations.
- **`Repositories/`**: Encapsulates Entity Framework Core queries (`IQueryable` with deferred execution) and persistence operations against `WideWorldContext`.
- **`Data/DTOs/`**: Defines request and response contracts decoupled from EF Core entity models.
- **`Models/`**: Scaffolded entity classes mapped to the `WideWorldImporters` database schema (`Sales`, `Application`, etc.).

### Database Connection

In **`appsettings.json`**, there is a connection string to a _localhost database_. If your local environment does not use localhost, be sure to update your connection string!

**If you do not have a local copy of WWI DB**, you can download a `.bak` from the link below and restore the database on your localhost:
[Wide World Importers v1.0 Release](https://github.com/Microsoft/sql-server-samples/releases/tag/wide-world-importers-v1.0)

### How To Run This Project

Clone the repository and open the project in Visual Studio (VS).

Run the project using VS and navigate to `/swagger` on your local HTTPS URL to test endpoints via Swagger UI. The starter project also includes a `/dbtest` endpoint in `Program.cs` that returns `"Connected"` when the database connection succeeds.

### CI/CD

GitHub Actions (`.github/workflows/main.yml`) is configured to checkout code, set up .NET, restore dependencies, build the solution, verify formatting (`dotnet format`), and publish artifacts.
