# Object Oriented Programming 2: C# Coursework (2020)

C# programs from my **Object Oriented Programming 2** university course (2020), built with Visual Studio on .NET Framework 4.7.2.

## What's inside

| Folder | Description |
|---|---|
| `midterm/Projects` | Small C# console projects (individual work), listed below |
| `finalterm/Final Project/Restaurent Management System` | **Restaurant Management System**: a desktop application built as a group project (details below) |

## Midterm projects
`HelloWorld`, `AccountApplication`, `ClassApplication` (a Box class), `CompanyApplication`, `ParamsApplication` and `ParamsApplication1` (the `params` keyword), `ShapeApplication`, `StringApplication`, `StructureApplication`, `TriangleApplication`, and `Lab Task 2` (account, book, and contract applications).

## Final project: Restaurant Management System
A Windows Forms desktop application for managing a restaurant, built by a team. It includes:
- Login page and separate dashboards for **admin**, **chef**, and **waiter**
- Admin screens to manage and add admins, chefs, waiters, and employees, plus a financial view
- Menu management and table management
- Waiter screens to take orders, view the cart, view orders, and generate bills

**Layered design**
| Layer | Role |
|---|---|
| `ApplicationLayer` | Windows Forms screens |
| `EntityLayer` | Data classes (admin, chef, waiter, menu, table, cart, and more) |
| `RepositoryLayer` | Repository classes and interfaces |
| `DataLayer` | Database access (`DataAccess.cs`) |
| `ValidationLayer` | Input validation |

## What I practiced
- Classes, objects, constructors, structs, and strings in C#
- Layered application design with entities, repositories, and interfaces
- Windows Forms user interfaces
- Database access with ADO.NET (SQL Server)

## How to run
1. Install Visual Studio with the **.NET desktop development** workload.
2. Open a `.sln` file (for example `midterm/Projects/HelloWorld/HelloWorld.sln`) and run it.
3. The final project also needs **SQL Server Express** and a database named `rmsdb`. The connection string is in `DataLayer/DataAccess.cs` and uses Windows authentication on `.\SQLEXPRESS`. The database export is **not included**, so the tables would need to be recreated for it to work fully.

## Note
University coursework from 2020, kept here as a record of my learning. The final project was a group project.# Object Oriented Programming 2: C# Coursework (2020)

C# programs from my **Object Oriented Programming 2** university course (2020), built with Visual Studio on .NET Framework 4.7.2.

## What's inside

| Folder | Description |
|---|---|
| `midterm/Projects` | Small C# console projects (individual work), listed below |
| `finalterm/Final Project/Restaurent Management System` | **Restaurant Management System**: a desktop application built as a group project (details below) |

## Midterm projects
`HelloWorld`, `AccountApplication`, `ClassApplication` (a Box class), `CompanyApplication`, `ParamsApplication` and `ParamsApplication1` (the `params` keyword), `ShapeApplication`, `StringApplication`, `StructureApplication`, `TriangleApplication`, and `Lab Task 2` (account, book, and contract applications).

## Final project: Restaurant Management System
A Windows Forms desktop application for managing a restaurant, built by a team. It includes:
- Login page and separate dashboards for **admin**, **chef**, and **waiter**
- Admin screens to manage and add admins, chefs, waiters, and employees, plus a financial view
- Menu management and table management
- Waiter screens to take orders, view the cart, view orders, and generate bills

**Layered design**
| Layer | Role |
|---|---|
| `ApplicationLayer` | Windows Forms screens |
| `EntityLayer` | Data classes (admin, chef, waiter, menu, table, cart, and more) |
| `RepositoryLayer` | Repository classes and interfaces |
| `DataLayer` | Database access (`DataAccess.cs`) |
| `ValidationLayer` | Input validation |

## What I practiced
- Classes, objects, constructors, structs, and strings in C#
- Layered application design with entities, repositories, and interfaces
- Windows Forms user interfaces
- Database access with ADO.NET (SQL Server)

## How to run
1. Install Visual Studio with the **.NET desktop development** workload.
2. Open a `.sln` file (for example `midterm/Projects/HelloWorld/HelloWorld.sln`) and run it.
3. The final project also needs **SQL Server Express** and a database named `rmsdb`. The connection string is in `DataLayer/DataAccess.cs` and uses Windows authentication on `.\SQLEXPRESS`. The database export is **not included**, so the tables would need to be recreated for it to work fully.

## Note
University coursework from 2020, kept here as a record of my learning. The final project was a group project.