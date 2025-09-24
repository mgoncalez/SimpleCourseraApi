# Simple Coursera API

A simple REST API built with ASP.NET Core that demonstrates middleware pipeline usage including logging, authentication, and validation.

## Features

- **CRUD Operations**: Complete Create, Read, Update, Delete operations for users
- **Middleware Pipeline**:
  - Request Logging: Logs all incoming requests and responses with timing
  - Authentication: Simple API key authentication
  - Exception Handling: Global exception handling with structured error responses
- **Validation**: Input validation using Data Annotations with custom validation attributes
- **In-Memory Storage**: No database required, uses in-memory collections

## Getting Started

### Prerequisites
- .NET 8.0 SDK or later

### Running the Application

1. Restore dependencies:
```bash
dotnet restore
```

2. Run the application:
```bash
dotnet run
```

The API will be available at `http://localhost:8080` (or check the console output for the exact URL).

### API Documentation

Once running, visit `http://localhost:8080/swagger` to view the interactive API documentation.

## Authentication

All API endpoints (except Swagger) require an API key. Include the following header in your requests:

```
X-API-Key: simple-api-key-123
```

## API Endpoints

### GET /api/users
Get all users

**Example Request:**
```bash
curl -X GET "http://localhost:8080/api/users" -H "X-API-Key: simple-api-key-123"
```

### GET /api/users/{id}
Get a specific user by ID

**Example Request:**
```bash
curl -X GET "http://localhost:8080/api/users/1" -H "X-API-Key: simple-api-key-123"
```

### POST /api/users
Create a new user

**Example Request:**
```bash
curl -X POST "http://localhost:8080/api/users" \
  -H "Content-Type: application/json" \
  -H "X-API-Key: simple-api-key-123" \
  -d '{
    "name": "Alice Johnson",
    "email": "alice.johnson@example.com",
    "age": 28
  }'
```

### PUT /api/users/{id}
Update an existing user

**Example Request:**
```bash
curl -X POST "http://localhost:8080/api/users/1" \
  -H "Content-Type: application/json" \
  -H "X-API-Key: simple-api-key-123" \
  -d '{
    "name": "John Updated",
    "email": "john.updated@example.com",
    "age": 31
  }'
```

### DELETE /api/users/{id}
Delete a user

**Example Request:**
```bash
curl -X DELETE "http://localhost:8080/api/users/1" -H "X-API-Key: simple-api-key-123"
```

## Validation Rules

User data must meet the following criteria:
- **Name**: Required, 2-50 characters
- **Email**: Required, valid email format, unique
- **Age**: Required, 1-119 years

## Middleware Pipeline

The application uses the following middleware in order:

1. **RequestLoggingMiddleware**: Logs request details and response times
2. **AuthenticationMiddleware**: Validates API key
3. **ExceptionHandlingMiddleware**: Handles exceptions and formats error responses

## Sample Data

The application starts with two sample users:
- John Doe (john.doe@example.com, age 30)
- Jane Smith (jane.smith@example.com, age 25)

## Error Handling

The API returns structured error responses:

```json
{
  "error": {
    "message": "An error occurred while processing your request",
    "details": "Specific error details",
    "timestamp": "2025-09-23T10:30:00Z"
  }
}
```

Common HTTP status codes:
- 200: Success
- 201: Created
- 204: No Content (for successful DELETE)
- 400: Bad Request (validation errors)
- 401: Unauthorized (missing or invalid API key)
- 404: Not Found
- 500: Internal Server Error