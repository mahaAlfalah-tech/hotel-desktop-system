# Hotel Management Desktop System

A desktop application for hotel operations management built with **C# (WinForms)** and **SQL Server (LocalDB)** to manage rooms, bookings, guests, and maintenance.

## Features
- Role-based login system (`Admin`, `Receptionist`, `Maintenance`)
- Dashboard & room/booking tracking
- Guest management & maintenance requests
- Automated local database setup via `DatabaseHelper.cs`

## Tech Stack
- **Language:** C# (.NET Framework / WinForms)
- **Database:** SQL Server LocalDB (`(localdb)\MSSQLLocalDB`)
- **IDE:** Visual Studio

## Demo Login Credentials
The database (`HotelManagementDB`) is seeded with the following default accounts:

| Role | Username | Password |
| :--- | :--- | :--- |
| **Admin** (مدير النظام العام) | `admin` | `123` |
| **Receptionist** (موظف استقبال) | `recep` | `123` |
| **Maintenance** (مشرف الصيانة) | `maint` | `123` |

## How to Run Locally
1. Clone or download this repository.
2. Open the solution (`.sln`) file in **Visual Studio**.
3. Ensure **SQL Server LocalDB** (`(localdb)\MSSQLLocalDB`) is installed and running.
4. Build and run the project; `DatabaseHelper.cs` will handle the database connection (`HotelManagementDB`) using the default credentials above.
