# Library API Coding Interview Exercise

## Candidate Checklist
- [ ] Run the API locally and diagnose startup/runtime issues.
- [ ] Investigate and fix why `Author` is `null` in `GET /api/books` responses.
- [ ] Implement optional title search for `GET /api/books`.

## Context
This project is a small ASP.NET Core Web API using:
- Controllers
- Service + Repository layers
- EF Core InMemory database
- OpenAPI + Scalar UI

You are given a baseline solution with a couple intentionally introduced bugs.

## What You Need To Do

### 1) Get the API running
A bug is intentionally introduced.

Your goal:
- Find the failure.
- Explain why it happens.
- Fix it so the API starts successfully.

### 2) Fix `/api/books` returning `null` for `Author`
The endpoint returns books, but `Author` is `null`.

Your goal:
- Identify why `Author` is being returned as null.
- Fix mapping so `Author` is returned (expected format: `"First Last"`).

### 3) Implement optional title search
Add support for optional searching by title on `GET /api/books`.

Behavior:
- `GET /api/books` => return all books.
- `GET /api/books?search=dune` => return books whose title matches `dune` (case-insensitive preferred).
- Empty search should behave like no filter.

## Run Instructions
Run via your IDE of choice or command line using the commands below.

Use these commands from the project root (`Library/`):

```bash
dotnet restore
dotnet run
```

Then open Scalar (if launch settings do not auto-open):

```bash
open http://localhost:5041/scalar/v1
```

(If you use the HTTPS profile, use the HTTPS URL shown in startup logs.)
