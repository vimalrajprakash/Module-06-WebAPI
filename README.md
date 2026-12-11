# Module 6 – ASP.NET Core & REST API Development

## Simple Student Directory API

### Project Overview

This project demonstrates REST API development using ASP.NET Core Web API. The application manages student records using an in-memory static collection and provides endpoints for retrieving, adding and deleting students.

### Objectives

- Understand ASP.NET Core Web API architecture.
- Implement controller-based REST API endpoints.
- Understand HTTP methods and status codes.
- Implement in-memory data storage.
- Test API endpoints using Swagger and Postman.
- Understand routing and model binding.

### Technologies Used

- C#
- .NET SDK
- ASP.NET Core Web API
- LINQ
- Swagger
- Postman
- Git
- GitHub

### Student Model

| Property | Data Type |
|---|---|
| Id | int |
| Name | string |
| Department | string |

### API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/students | Retrieve all students |
| GET | /api/students/{id} | Retrieve a student by ID |
| POST | /api/students | Add a new student |
| DELETE | /api/students/{id} | Delete a student |

### HTTP Status Codes

- 200 OK: Successful retrieval or deletion.
- 201 Created: Student added successfully.
- 400 Bad Request: Invalid student details.
- 404 Not Found: Student does not exist.
- 409 Conflict: Duplicate student ID.

### Features

- Retrieve all student records.
- Search students by ID.
- Add new students.
- Delete existing students.
- Validate student details.
- Prevent duplicate student IDs.
- Interactive API testing using Swagger.

### Project Structure

| File | Description |
|---|---|
| Controllers/StudentsController.cs | REST API endpoints |
| Models/Student.cs | Student data model |
| Program.cs | Application configuration |
| StudentAPI.csproj | Project configuration |
| StudentAPI.http | Sample API requests |
| appsettings.json | Application settings |
| README.md | Project documentation |

### Execution Steps

1. Install the .NET SDK.
2. Clone the repository.
3. Open the project folder in Command Prompt.
4. Execute `dotnet restore`.
5. Execute `dotnet build`.
6. Execute `set ASPNETCORE_ENVIRONMENT=Development`.
7. Execute `dotnet run --no-launch-profile --urls http://localhost:5000`.
8. Open http://localhost:5000/swagger.
9. Test the API endpoints.

### Sample POST Request

Endpoint: POST /api/students

Request body:

```json
{
  "id": 4,
  "name": "Divya",
  "department": "Mechanical Engineering"
}
```

Expected response: HTTP 201 Created.

### Data Storage

The application uses a static List of Student objects for in-memory storage. Changes remain available while the application is running. Restarting the application resets the data to its initial state.

No external database is required.

### Limitations

This project is intended for educational purposes. It does not implement persistent database storage, authentication, authorization or concurrent collection synchronization.

### Conclusion

This project demonstrates the fundamentals of REST API development using ASP.NET Core, including controller-based routing, HTTP methods, model binding and HTTP status codes.

### Author

VIMALRAJ P
