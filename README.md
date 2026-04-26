# 🚀 MyAPI - Clean Architecture ASP.NET Core Web API

This project is a **.NET 10 Web API** built using **Clean Architecture**, implementing **CQRS with MediatR**, **Entity Framework Core**. 
It demonstrates scalable backend design with proper separation of concerns.

---

# 🏗️ Architecture Overview

The solution follows **Clean Architecture principles**:

```

MyAPI.API (Presentation Layer)
↓
MyAPI.Application (Business Logic Layer)
↓
MyAPI.Domain (Core Layer)
↓
MyAPI.Infrastructure (Data Access Layer)

```

---

## 🔹 1. Domain Layer (Core)

Contains the **core business models** and rules.

### 📦 Includes:
- Entities (Employee, User, etc.)
- DTOs (Data Transfer Objects)
- Options (Configuration Models)

### ❗ Rules:
- No dependency on other layers
- No EF Core, no services, no framework code

---

## 🔹 2. Application Layer

Contains **business logic and CQRS implementation**.

### 📦 Includes:
- Commands (Write operations)
- Queries (Read operations)
- MediatR Handlers
- Interfaces (Repository contracts)

### 🔥 Technologies:
- MediatR (CQRS Pattern)
- IRequest / IRequestHandler

### Example Flow:
```

Controller → MediatR → Handler → Repository Interface

```

---

## 🔹 3. Infrastructure Layer

Handles **database and external services**.

### 📦 Includes:
- EF Core DbContext
- Repository Implementations
- Database Migrations
- Connection String Configuration

### 🔥 Responsibilities:
- SQL Server communication
- Data persistence
- Implementation of Application interfaces

---

## 🔹 4. API Layer (Presentation)

Entry point of the application.

### 📦 Includes:
- Controllers
- Program.cs
- Dependency Injection setup
- OpenAPI / Swagger

---

# ⚙️ Technologies Used

- ASP.NET Core 10 Web API
- Entity Framework Core
- SQL Server
- MediatR (CQRS Pattern)
- Dependency Injection
- Clean Architecture
- Postman (API Testing)

---

# 📡 API Endpoints

## 👨‍💼 Employee Controller

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/employee/employees` | Get all employees |
| GET | `/api/employee/search/{id}` | Get employee by ID |
| POST | `/api/employee/create` | Create employee |
| PUT | `/api/employee/update` | Update employee |
| DELETE | `/api/employee/delete/{id}` | Delete employee |

---

# 🧪 API Testing (Postman)

All APIs were tested using **Postman**.

---

## 🔄 Employee API Testing

After authentication:

- GET all employees
- GET employee by ID
- CREATE employee
- UPDATE employee
- DELETE employee

---

# 🧠 Key Concepts Learned

## ✔ Clean Architecture
- Separation of concerns
- Dependency flows inward

## ✔ CQRS Pattern
- Commands → Write operations
- Queries → Read operations

## ✔ MediatR
- Decouples controllers from business logic
- Central request dispatcher

## ✔ Dependency Injection
- Service registration via extension methods
- Layer-wise DI separation

## ✔ Options Pattern
- Strongly typed configuration mapping
- Connection string handling via IOptions

## ✔ EF Core
- Code-first approach
- Migrations and DbContext

## ✔ Repository Pattern
- Abstraction over data access
- Interface-based design
