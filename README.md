# Hospital Management System

A Hospital Management System built with **SQL Server** (SSMS) and **C# Windows Forms** (.NET / Visual Studio), including database schema, stored procedures, triggers, user-defined functions, and Windows Forms UI components (such as Bill Management).

## Repository Contents
- `script.sql` — SQL Server database script containing tables, constraints, stored procedures, triggers, and functions for the `Hospital` database.
- Project Source Files — C# Windows Forms files (`.cs`, `.Designer.cs`, `.resx`, `.csproj`, `.sln`, `App.config`) for the desktop application.

## Setup Instructions
1. Open **SQL Server Management Studio (SSMS)** and execute `script.sql` to set up the `Hospital` database objects.
2. Open the solution/project in **Visual Studio** and verify the connection string in `App.config` / code points to your SQL Server instance and the `Hospital` database.
3. Build and run the Windows Forms application (`F5` / `Ctrl + F5`).
