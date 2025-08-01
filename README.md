# 📘 TaskHub – C# REST API Assignment

## 🎯 Objective

TaskHub is a RESTful API developed using **ASP.NET Core (6.0+)** for managing tasks assigned to users. It supports creating, retrieving, updating, and deleting users and tasks, with filtering, sorting, validation, and clean architecture practices.

---

## 🚀 Tech Stack

- ASP.NET Core Web API (.NET 6+)
- Entity Framework Core
- C#
- Swagger UI
- Dependency Injection
- In-Memory or SQL Server DB

---

## 📦 Features

- ✅ CRUD for Users and Tasks
- ✅ Task Filtering by:
  - Status (`Pending`, `InProgress`, `Completed`)
  - Priority (`Low`, `Medium`, `High`)
  - Due Date Range
- ✅ Task Sorting:
  - Due Date
  - Priority
- ✅ Input Validations:
  - Due date must be in the future
- ✅ Enforced status transitions:
  - `Pending → InProgress → Completed`
- ✅ DTOs & AutoMapper
- ✅ Repository & Service Pattern
- ✅ Swagger documentation
- ✅ Pagination
- ✅ Static user authentication via header (optional)
- ✅ Export tasks to JSON or CSV (optional)

---

## 🛠️ Setup Instructions

1. **Clone or extract the project**
   ```bash
   git clone https://github.com/your-username/taskhub-api.git
   cd taskhub-api
dotnet restore
dotnet build
dotnet run
http://localhost:5000/swagger -Access Swagger UI
