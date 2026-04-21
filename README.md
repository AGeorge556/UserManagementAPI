# UserManagementAPI

An ASP.NET Core Minimal Web API for managing user records, built for TechHive Solutions.

## Features

- **CRUD endpoints** for users: GET, POST, PUT, DELETE
- **Input validation**: blocks empty names and invalid emails
- **Middleware pipeline**:
  - `ErrorHandlingMiddleware` — catches unhandled exceptions, returns JSON 500
  - `AuthenticationMiddleware` — validates `Authorization: Bearer valid-token` header, returns 401 on failure
  - `RequestLoggingMiddleware` — logs HTTP method, path, and response status code
- **Repository pattern** (`UserRepository`) — separates data logic from endpoint handlers
- In-memory data store (suitable for learning/prototyping)

## How to Run

```bash
dotnet run
```

The API starts on `https://localhost:5001` (or the port shown in the terminal).

## Endpoints

| Method | Route           | Description          |
|--------|-----------------|----------------------|
| GET    | /users          | Retrieve all users   |
| GET    | /users/{id}     | Retrieve user by ID  |
| POST   | /users          | Create a new user    |
| PUT    | /users/{id}     | Update a user        |
| DELETE | /users/{id}     | Delete a user        |

## Authentication

All requests require the header:

```
Authorization: Bearer valid-token
```

## Postman Test Cases

**Create user**
```
POST /users
{ "name": "John Doe", "email": "john@test.com" }
```

**Get all users**
```
GET /users
```

**Get by ID**
```
GET /users/1
```

**Update user**
```
PUT /users/1
{ "name": "John Updated", "email": "john@new.com" }
```

**Delete user**
```
DELETE /users/1
```

**Edge cases**
- POST with empty name → 400 Bad Request
- POST with invalid email → 400 Bad Request
- GET/PUT/DELETE with unknown ID → 404 Not Found
- Request without valid token → 401 Unauthorized

## How Microsoft Copilot Helped

| Activity | Copilot Contribution |
|----------|----------------------|
| Activity 1 | Generated ASP.NET Core boilerplate, scaffolded CRUD endpoint patterns (MapGet/MapPost/MapPut/MapDelete), suggested in-memory data store, maintained REST conventions |
| Activity 2 | Flagged missing input validation on POST/PUT, identified unsafe null dereference in GET/DELETE, proposed repository pattern to isolate data logic, suggested structured error responses |
| Activity 3 | Generated middleware class templates, identified correct pipeline ordering (error → auth → logging), standardized JSON error responses, simplified token validation logic |
