# Relaydesk: coding standards

## 1. Project

Relaydesk is a customer communications hub. Staff create message templates, get them approved, send them by email or SMS, and track delivery.

**Core scope:** login and roles (Author, Approver), templates, approval, email sending, customer opt-outs, delivery tracking, AI drafting and wording checks.

## 2. Stack

| Area | Choice |
|---|---|
| Backend | ASP.NET Core Web API and .NET Worker Service on .NET 10 |
| Frontend | Angular (current stable), Angular Material, TypeScript |
| Data | SQL Server, Azure SQL, ADO.NET (Microsoft.Data.SqlClient), no ORM |
| Sign-in | Microsoft Entra ID with OpenID Connect and OAuth 2.0, MSAL for Angular |
| Messaging | Azure Service Bus |
| Testing | xUnit, Angular's default test runner, Playwright, Postman CLI |
| Delivery | Docker, GitHub Actions, Azure |

## 3. Architecture

```
          AZURE                                   "ON-PREMISES" (local Docker)

Angular --> API --> Azure SQL
             |
             +--> AI model
             |
             +--> Service Bus queue <---- Worker --> SQL Server (customer data)
                                             |
                                             +--> email / SMS sandbox
```

Rules that must not be broken:

- Customer names and contact details stay in the on-premises database. The cloud stores customer IDs only.
- The on-premises side makes outbound connections only. Status updates return through the queue.
- Nothing is sent without approval, and nothing is sent to an opted-out customer.
- A message delivered twice by the queue must not send twice.

### Clean Architecture

```
src/
  Relaydesk.Domain          entities and business rules, no dependencies
  Relaydesk.Application     use cases and interfaces, depends on Domain
  Relaydesk.Infrastructure  SQL data access, queue, AI, email; implements the interfaces
  Relaydesk.Api             controllers, authentication, setup
  Relaydesk.Worker          queue consumer and sender
web/                        Angular app
tests/
docs/                       user stories, decisions, diagrams
```

Dependencies point inward. Controllers stay thin. Database row objects are never returned from the API; map them to response records.

## 4. Code

Follow the Microsoft C# coding conventions and the Angular style guide. Formatters and linters run in CI, and warnings fail the build.

### C#

- Nullable reference types on
- `PascalCase` for types and public members, `camelCase` for locals and parameters, `_camelCase` for private fields
- `async`/`await` for all I/O, pass `CancellationToken`, never block with `.Result` or `.Wait()`
- Constructor dependency injection
- Records for request and response objects
- Comments explain why, not what
- One `return` per method and lambda, at the end. No early returns.
- Always put braces around `if` bodies, on separate lines
- Write lambdas across multiple lines
- In ternaries, put `?` and `:` each on a new line
- Declare real types. Use `var` or `dynamic` only when the type can't be written or isn't known until runtime.
- When changing an existing method, convert the whole method to these rules. Leave untouched code alone.

### Logging and error handling

- Add logging to everything new
- Use `try/catch` only where something can really fail, such as storage, network, file or parsing work. A central handler covers the rest.
- Never log personal data, such as user or customer ids, emails or tokens

### TypeScript

- One `return` per function, method and arrow function, at the end. No early returns.
- Always put braces around `if` bodies, on separate lines
- Write arrow functions across multiple lines
- In ternaries, put `?` and `:` each on a new line
- Write explicit types on variables, parameters and return values
- When changing an existing function, convert the whole function to these rules. Leave untouched code alone.

### Angular

- Separate `.html` and `.scss` files for every component
- Keep logic in TypeScript, not in templates
- Style with the Angular Material theme; put long element attributes one per line
- Standalone components, signals and built-in control flow (`@if`, `@for`)
- TypeScript strict mode, no `any`
- Organize by feature; HTTP calls live in services, not components
- Typed reactive forms
- Keyboard accessible, labelled form fields

### API

- REST with plural nouns, correct status codes, errors as Problem Details
- Validate every input on the server
- Paginate list endpoints
- OpenAPI documentation

### SQL

- Keywords in capitals, one column per line
- `PascalCase` table and column names
- No `SELECT *`
- Schema changes only through numbered SQL scripts in the repo (such as `001-create-users.sql`), applied in order by a small migration runner
- Parameterized queries only
- Never build SQL by joining strings; pass every value as a parameter
- Write data access with ADO.NET inside the Infrastructure project, behind interfaces defined in Application
- Store times in UTC
- Index what is queried; explain any hand-written query

### AI features

- AI output is a suggestion that a person reviews; it never sends or approves anything
- Never put customer personal data in a prompt
- Treat model output as untrusted input
- The app still works when the AI service is unavailable

## 5. Security and data

- No secrets in code or Git. Use .NET user secrets locally and Azure Key Vault in the cloud.
- Use only made-up customer data and email/SMS sandboxes.
- Validate the access token and check the user's role on the server for every protected action.
- No personal data in logs.

## 6. Testing

Each feature ships with its tests:

- Unit tests for business rules
- Integration tests for API endpoints and data access
- A Playwright test for each main user flow
- Every bug fix gets a test that fails without the fix

## 7. Git

- `main` always builds and is protected
- One branch per feature: `feature/...`, `fix/...`, `chore/...`
- Commit messages follow Conventional Commits (`feat:`, `fix:`, `test:`, `docs:`, `chore:`)
- Every change goes through a pull request that is approved after CI passes

## 8. Definition of done

- [ ] Meets the user story's acceptance criteria
- [ ] Tests written and passing
- [ ] Build and linters clean
- [ ] No secrets or personal data exposed
- [ ] Docs updated if behavior or design changed
