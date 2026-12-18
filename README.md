# Purchase Request & Approval System

An internal purchasing workflow built with **ASP.NET Core, Blazor, EF Core,
SQLite, and ASP.NET Core Identity**. Employees create and submit purchase
requests. The assigned approver approves or rejects them, and both can inspect
the workflow history.

## What the app does

- **Requester** — Create a draft, submit it for approval, and track its status.
- **Approver** — Open assigned requests from the pending inbox, approve them,
  or reject them with a reason.
- **Workflow history** — See who acted, when they acted, and how the status changed.
- **Concurrent decisions** — A decision made from a stale copy cannot overwrite
  a saved decision or add a conflicting history entry.

## Project structure

| Project | Responsibility |
|---|---|
| `PurchaseApproval.Domain` | Purchase request entity, status transitions, and history |
| `PurchaseApproval.Application` | Commands, queries, handlers, and repository interface |
| `PurchaseApproval.Infrastructure` | EF Core, Identity storage, repositories, and migrations |
| `PurchaseApproval` | Blazor pages, sign-in and sign-out, and dependency registration |

## Run in GitHub Codespaces

Use the **.NET 10 SDK**. From the repository root, restore the EF Core CLI and
apply the migrations:

```bash
dotnet tool restore

dotnet ef database update \
  --project src/PurchaseApproval.Infrastructure \
  --startup-project src/PurchaseApproval
```

In the Codespaces Bash terminal, set two different demo passwords. Each password
should include uppercase and lowercase letters, a digit, and a symbol.

```bash
read -rsp 'Employee password: ' employee_password
printf '\n'
dotnet user-secrets set 'DemoAccounts:EmployeePassword' "$employee_password" \
  --project src/PurchaseApproval
unset employee_password

read -rsp 'Manager password: ' manager_password
printf '\n'
dotnet user-secrets set 'DemoAccounts:ManagerPassword' "$manager_password" \
  --project src/PurchaseApproval
unset manager_password
```

Start the app in Development:

```bash
dotnet run --project src/PurchaseApproval --no-launch-profile -- \
  --environment Development --urls http://0.0.0.0:5083
```

Open port **5083** from the Codespaces **Ports** tab. The app creates two
development accounts on first startup. New demo requests are assigned to
`manager`.

## Demo walkthrough

1. Sign in as `employee`. Create a purchase request and save it as a draft.
2. Open the draft and select **Submit for approval**.
3. Sign out, then sign in as `manager`. Open **Pending approvals**.
4. Approve the request, or reject it and enter a reason.
5. Return to the request as `employee` and check its final status and workflow
   history.

## Tests

Run all tests from the repository root:

```bash
dotnet test
```

The **Reqnroll domain tests** cover approval by the assigned manager, a refused
approval by another manager, and rejection with a reason. The **SQLite
integration test** uses two contexts to check that a stale rejection cannot
overwrite an approval or leave an extra audit entry.