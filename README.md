# SpendWise – Employee Expense and Budget Management System

SpendWise is an Employee Expense Management System developed using ASP.NET Core Web API, C#, Entity Framework Core, SQL Server, and C# Console Application. It helps organizations manage employee expenses, monitor monthly budgets, and handle expense approvals through a centralized system.

## Technologies Used

- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- C# Console Application
- HttpClient
- LINQ

## Features

### Category Management
- Add new expense categories with monthly budgets
- View all categories
- Update category details
- Delete categories

### Employee Management
- Add employees
- View employee details
- Update employee information
- Delete employees

### Expense Management
- Submit expenses by selecting an employee and category
- View all submitted expenses
- Update and delete expenses
- Approve or reject expenses using Expense ID
- Track expense status (Pending, Approved, Rejected)

### Search and Reports
- Search expenses by date range, employee, category, and status
- View total expenses
- View approved expenses by category
- Check remaining category budgets
- Identify categories where approved expenses exceed monthly budgets

## Database Design

The application uses SQL Server with three main tables:

- **Category:** Stores expense category details and monthly budgets.
- **Employee:** Stores employee information.
- **Expense:** Stores expense details, employee and category references, amount, date, and approval status.

Foreign key relationships connect the Expense table with the Category and Employee tables.

## Application Architecture

The project follows a client-server architecture:

1. **Console Application:** Provides the user interface and sends HTTP requests.
2. **ASP.NET Core Web API:** Handles business operations and processes API requests.
3. **Entity Framework Core:** Manages database operations.
4. **SQL Server:** Stores employee, category, and expense information.

## How to Run

1. Clone this repository.
2. Open the solution in Visual Studio.
3. Configure the SQL Server connection string in the API project.
4. Create the database using Entity Framework Core migrations or the configured database setup.
5. Run the ASP.NET Core Web API.
6. Update the API BaseAddress in the Console Application to match the API URL.
7. Run the Console Application.

## Project Purpose

This project was developed to gain practical experience in ASP.NET Core Web API development, RESTful API operations, Entity Framework Core, database relationships, and communication between applications using HttpClient.
