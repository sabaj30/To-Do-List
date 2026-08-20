# ToDo List API

## Overview
A simple RESTful ToDo List API built with ASP.NET Core 9.

## Technologies
- ASP.NET Core Web API
- Entity Framework Core 9
- SQL Server
- Swagger / OpenAPI
- Dependency Injection
- Global Exception Handling
- Result Pattern

## Features
- Create tasks
- Get all tasks
- Get task by id
- Update tasks
- Delete tasks
- Validation and error handling

## Architecture
The project follows a layered architecture:

- Controllers
- Services
- Infrastructure
- Data Access

## Error Handling
The application uses:
- Result Pattern for expected errors
- Global Exception Handler for unexpected exceptions
- Appropriate HTTP status codes:
  - 400 Bad Request
  - 404 Not Found
  - 500 Internal Server Error

Swagger UI:

/swagger
