# SplitMate

SplitMate helps flatmates share expenses. Add the rent, bills and groceries, and it shows who owes whom, using the fewest payments that settle everything.

**Built with:** ASP.NET Core 8, EF Core, SQL Server, Angular 17, Angular Material and xUnit

![Balances screen showing who pays whom](docs/screenshots/balances.png)

## Features

- Register and log in with JWT. You only see groups you belong to.
- Create a flat group and invite flatmates by email.
- Add expenses with a title, amount, payer, date and category.
- Split an expense equally or by custom amounts.
- See everyone's balance, with debts simplified to the fewest payments.
- Mark a payment as settled.
- See a monthly summary by category and by person, with a chart.

## Screenshots

| Groups and invitations | Expenses |
|---|---|
| ![List of groups with a pending invitation](docs/screenshots/groups.png) | ![List of expenses with one opened to show the split](docs/screenshots/expenses.png) |

| Add an expense | Monthly summary |
|---|---|
| ![Form for adding an expense with custom amounts](docs/screenshots/add-expense.png) | ![Monthly total, spending by category and by person](docs/screenshots/summary.png) |

<details>
<summary>Phone layout</summary>

<img src="docs/screenshots/phone.png" alt="Balances screen on a phone" width="320">

</details>

<details>
<summary>API in Swagger</summary>

![Swagger page listing all endpoints](docs/screenshots/swagger.png)

</details>

## Setup

The steps are for Windows and use PowerShell.

### What you need

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), version 8.0.400 or newer
- [Node.js](https://nodejs.org) 20.9 or newer
- [SQL Server Express LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb), which can also be installed with Visual Studio

To use another SQL Server, change `DefaultConnection` in `backend/SplitMate.Api/appsettings.Development.json`.

### 1. Get the code

```powershell
git clone https://github.com/AnkurMandal/SplitMate.git
cd SplitMate
```

### 2. Create the key that signs login tokens

```powershell
powershell -ExecutionPolicy Bypass -File scripts/set-jwt-key.ps1
```

This saves a random key in .NET user-secrets on your computer, so it never ends up in Git.

### 3. Create the database

```powershell
dotnet tool restore
dotnet ef database update --project backend/SplitMate.Api
```

### 4. Start the API

```powershell
dotnet run --project backend/SplitMate.Api --launch-profile http
```

Swagger opens at http://localhost:5044/swagger. To try the endpoints, register or log in there, copy the `token` from the response, click **Authorize** and paste it.

### 5. Start the web app

In a second terminal, from the same folder:

```powershell
npm ci --prefix frontend
npm start --prefix frontend
```

Open http://localhost:4201 and create an account.

To try sharing, create a second account in a private window and invite its email from the **Members** tab. No email is sent: the invitation shows up when that person logs in.

## Tests

```powershell
dotnet test backend/SplitMate.sln
```

The tests cover the money calculations, the business rules and API security. They need no database, because the repositories are replaced with in-memory fakes.

## How it works

### Structure

```
backend/
  SplitMate.Api/
    Controllers/    HTTP endpoints
    Services/       Business rules and calculations
    Repositories/   Database queries
    Entities/       Database tables as classes
    Dtos/           Request and response shapes, with validation
    Data/           DbContext and migrations
    Middleware/     Turns errors into clear responses
  SplitMate.Tests/  xUnit tests
frontend/src/app/
  core/             API calls, login state, route guard, interceptor
  pages/            One folder per screen
```

A request goes from controller to service to repository to database.

### Balances

Balances are calculated from the expenses and settled payments each time, so they never get out of step with the data:

> balance = what you paid − your shares + payments you sent − payments you received

A positive balance means you get money back. A negative balance means you owe.

### Simplifying debts

Say Bo owes Al ₹100, Cy owes Al ₹100 and Cy owes Bo ₹100. Bo is owed as much as Bo owes, so one payment settles all three debts: Cy pays Al ₹200.

1. **Split people into as many groups as possible where the balances add up to zero.** A group of 5 needs at most 4 payments, but a 3 and a 2 need at most 3.
2. **In each group, the person who owes the most pays the person who is owed the most.** Repeat until everyone is at zero.

Step 1 checks every combination of people, so it only runs for up to 15 people with open balances. Larger groups are still settled correctly, but maybe not with the very fewest payments.

The code is in [DebtSimplifier.cs](backend/SplitMate.Api/Services/DebtSimplifier.cs).

### Security

- Passwords are stored as hashes, never as plain text.
- Every endpoint needs a token, except register and login.
- Someone outside a group gets the same "not found" answer as for a group that does not exist.

## Possible next steps

- Edit or delete expenses, and undo a settled payment
- Send invitations by email
- Test the database queries against a real SQL Server
