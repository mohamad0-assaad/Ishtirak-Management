# Ishtirak Angular UI

This separate Angular application lives entirely in `ui/`. It connects to the existing ASP.NET API. It includes sign-in, an overview, and searchable management screens for customers, generators, subscription plans, subscriptions, invoices, and payments. Admin accounts can create, edit, and delete records. Other authenticated accounts can browse. The API remains responsible for authorization.

## Requirements

- Node.js compatible with Angular 21 (Node 22.12+ or Node 24). If your installed npm reports a higher Node requirement, upgrade Node to satisfy that too, or use npm 10 with Node 22.17. See https://angular.dev/reference/versions.
- .NET 10 SDK and SQL Server configured for the existing API.
- An existing account; an Admin account is required for writes.

## Run

From the solution root, in the first terminal:

```powershell
dotnet dev-certs https --trust
dotnet run --project Ishtirak.API --launch-profile https
```

Ensure the API's database connection and JWT configuration are configured and its EF migrations have been applied to your development database. API startup does not apply migrations automatically. The existing development bootstrap in `Program.cs` can create an initial administrator when `BootstrapAdmin:Email` and `BootstrapAdmin:Password` are configured; the database must already contain the Admin role. Do not put credentials in frontend files.

In a second terminal, from the solution root:

```powershell
cd ui
npm.cmd install
npm.cmd start
```

Open http://localhost:4200 and sign in with your backend account. `npm.cmd` avoids PowerShell's script execution policy issue with `npm.ps1`. On macOS/Linux use `npm`.

The development proxy forwards `/api/**` to `https://localhost:7188`, matching the API's HTTPS launch profile. If your API runs on another port, change `proxy.conf.json` and restart Angular. Certificate verification is disabled only for this local development proxy. No CORS change is needed.

## Automated checks

```powershell
cd ui
npm.cmd test
npm.cmd run build
```

Tests check role handling and API payload contracts, especially immutable payment amounts and invoice billing periods. The production build also checks TypeScript and Angular templates. Neither command requires SQL Server or a running API.

## Manual integration test

Use a development database:

1. Sign in as Admin; confirm dashboard totals match API data. Try an invalid password and verify an error appears.
2. Create a customer, a generator, and a plan, then create a subscription using those records. Enter the agreed monthly price and currency explicitly.
3. Create an invoice for that subscription with billing month/year and valid issue/due dates. Confirm the backend-calculated amount and balance appear.
4. Record a partial payment, refresh, and confirm the invoice balance and status change. Add the remaining payment and confirm it becomes Paid.
5. Edit payment metadata and invoice dates. Payment amounts and invoice billing periods cannot be edited, matching the API contracts.
6. Search each table, edit a customer, and test deletion on a disposable record. Confirm Cancel leaves records intact. Some related records cannot be deleted; the UI shows the API error.
7. On management tables, combine search and status filters, sort columns in both directions, and move between pages or change the number of rows per page. Clear filters to restore all records.
8. Sign in with a non-admin account; confirm records are visible and edit actions are hidden. Sign out and confirm the sign-in screen returns.
9. Check at a narrow mobile width; navigation scrolls horizontally and tables remain scrollable. Stop the API and refresh to verify a connection error.

## Deploy

`npm.cmd run build` writes the frontend to `dist/ui/browser`. Serve those files from your web host and reverse-proxy `/api` to the ASP.NET service using trusted HTTPS. The development proxy is not included in the production build. Sessions use sessionStorage and end when the tab session closes or the API rejects an expired token. Never expose JWT signing secrets in the UI.
