# UserService Microservice (C# / ASP.NET Core Minimal API)

This project is a simple example of a microservice built with ASP.NET Core Minimal API.
It demonstrates how a standalone service can expose a REST API for managing users while remaining small, independent, and easy to deploy.

The service includes basic CRUD operations and uses an in‑memory data store for simplicity.
## Features

- Independent microservice application
- REST API built with Minimal API
- CRUD operations for user management
- In‑memory data storage (no external database required)

## Requirements

- .NET 7 or later
-  Any REST client (curl, Postman, Insomnia, browser, etc.)

How to Run

- Clone or download the project
- Navigate to the project folder

Run the service:

    Code

      dotnet run

The API will start on:

    Code

     http://localhost:5000

(or whatever port your environment assigns)

## API Endpoints

## GET /users

Returns a list of all users.

Response example:

      json

    [
      { "id": 1, "name": "Alice", "email": "alice@example.com" },
      { "id": 2, "name": "Bob", "email": "bob@example.com" }
    ]

## GET /users/{id}

Returns a single user by ID.

## POST /users

Creates a new user.

Request body:

    json
    
    {
      "id": 3,
      "name": "Charlie",
      "email": "charlie@example.com"
    }

## PUT /users/{id}

Updates an existing user.

## DELETE /users/{id}

Deletes a user by ID.

## Project Structure

    Code
    
    UserService/
    │
    ├── Program.cs     # Main microservice code (API + logic)
    └── README.md      # Documentation
