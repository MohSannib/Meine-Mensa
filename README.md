# 🍽️ MeineMensa – School Meal Management System

## 🎯 Project Overview

**MeineMensa** is a multi-layered ASP.NET Core MVC application designed to manage school meals efficiently.
It enables parents, students, and administrators to:

* Top-up student balances and purchase meals online.
* Manage users, schools, meals, and weekly menu plans.
* Track payments and transactions securely using Stripe API.
* Receive notifications and generate detailed reports.

---

## 🏗️ Project Structure

* **DataAccess Layer**: Handles database context, migrations, repositories, and unit-of-work for structured data access.
* **Utilities Layer**: Contains helper services such as `EmailSender`, `StripeData`, and application settings.
* **Entities Layer**: Includes all models, repository interfaces, and ViewModels.
* **Web Layer**: ASP.NET Core MVC application with Areas for different user roles:

  * **Admin** – Manage schools, meals, users, orders, and menus.
  * **Parents (Eltern)** – Manage students, orders, top-ups, barcode records, and blocked items.
  * **Staff (Mitarbeiter)** – Manage staff orders.
  * **Students (Schueler)** – View personal orders.
  * **Identity** – Authentication and user login.
* **Services** – Business logic for orders, payments, and top-ups.

---

## 🛠️ Technologies Used

* ASP.NET Core 8.0
* Entity Framework Core
* SQL Server
* Razor Pages / MVC Views
* Bootstrap / CSS
* Stripe API for secure payments

---

## 🚀 Getting Started

1. Clone the repository:

git clone https://github.com/MohSannib/Meine-Mensa.git

2. Open the solution in Visual Studio.
3. Check database connection settings in `appsettings.Development.json`.
4. Apply database migrations:


update-database
```

5. Run the project:


dotnet run


or press **F5** in Visual Studio.


## 👤 Developer

Developed by **Mohamad Sannib**
