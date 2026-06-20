# Order Management System API

The Order Management System API is a secure, asynchronous, and robust enterprise solution designed to manage lifecycle ordering workflows, dynamic products, and unified user configurations. Built using the modern .NET 8 Web API framework, this system establishes high-performance data operations optimized for cloud readiness. The solution rigorously implements the Separation of Concerns (SoC) principle by segregating its database models, internal orchestrations, and external endpoints into specialized architectural layers. By incorporating industry-standard safety primitives, the API guarantees absolute integrity for business operations while scaling effortlessly under heavy transactional loads.

---

## 🚀 Key Architectural Features

- **Decoupled Architecture**: Layered software boundaries (API, BLL, DAL) protecting business rules from external cross-cutting concerns.
- **Identity Framework Integration**: Secure registration, login pipelines, and identity assertions backed by Microsoft's official membership subsystem.
- **Type-Safe Data Abstraction**: Generic Repository Pattern ensuring structured, predictable, and fully asynchronous data persistence queries (`async/await`).
- **Data Transfer Encapsulation**: DTO layer mapping using specialized record types to control visibility and isolate raw domain objects from incoming requests.
- **Multi-Tier Input Validation**: Declarative metadata constraints combined with conditional validation patterns guarding API request gateways against invalid formats.

---

## 🛠️ Technology Stack & System Components

- **Core Runtime**: .NET 8 (ASP.NET Core Web API)
- **Object-Relational Mapper**: Entity Framework Core (EF Core) 
- **Database Engine Compatibility**: Microsoft SQL Server / PostgreSQL
- **Security & Authorization**: ASP.NET Core Identity Core
- **Auto-Object Mapping Module**: AutoMapper Configuration Extensions
- **Change Tracking & Schema Provisioning**: EF Core Migrations Engine
- **Source Control Management**: Git

---

## 🏗️ Project Structure & Topology

The codebases are meticulously structurally bounded to enforce absolute separation of logical domains:

```text
OrderManagmentSys/
│
├── OrderManagmentSys.API/          # Presentation Layer (API Controllers, Routing, Dependency Injection Setup)
├── OrderManagmentSys.BLL/          # Business Logic Layer (DTO Records, Validation Logic, Mapping Profiles, Processing Services)
└── OrderManagmentSys.DAL/          # Data Access Layer (EF Core AppDbContext, Generic Repositories, Database Entities, Migration Contexts)
```
---

Domain Data Layout Model
All core computational identifiers across entities have been refactored from native integers (int) to Globallly Unique Identifiers (Guid) to handle multi-tenant shard uniqueness and security obfuscation.

The Order tracking state lifecycle is managed cleanly inside the database through specialized integer-backed type Enums (OrderStatus).

🔒 Security, Validation, and DTO Strategies
To secure operational boundaries, individual user transactions do not interact with raw relational entities. Instead, operations pass through tailored DTO structures:

UserRegisterDto: Manages incoming sign-up payloads, validating password length and unique email constraints.

UserLoginDto: Encapsulates inbound authentication tokens.

UserDto: Serves as a safe outbound model projecting entity IDs (Guid), usernames, and emails while entirely stripping away internal system secrets like PasswordHash and SecurityStamp.
---
## Standard Installation Protocol
Clone the operational source directory:
git clone https://github.com/seljanzeynalovacode/OrderManagementSys_API.git
Establish Environment Parameters:
Navigate into OrderManagmentSys.API/appsettings.json and adjust the target relational database source connection parameters matching your local machine profile.

Deploy Database Schema Migrations:
Execute the migration pipeline to provision system schemas, relational constraints, and Core Identity tables using the Package Manager Console or your preferred CLI:

Bash
dotnet ef database update --project OrderManagmentSys.DAL --startup-project OrderManagmentSys.API
Initialize Host Server Assembly:

Bash
dotnet run --project OrderManagmentSys.API
Once initialization completes, target the designated execution endpoint (e.g., https://localhost:7001/swagger) to verify active system health using the built-in interactive Swagger UI Dashboard.
