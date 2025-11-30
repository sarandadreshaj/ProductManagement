# Product Management API

A RESTful API built with .NET 9.0 for managing products. Includes JWT authentication, filtering, sorting, and paging.

## Requirements

- .NET 9.0 SDK
- MySQL 8.0+
- A MySQL database

## Quick Start

Clone the repo and restore packages:

```bash
git clone <your-repo-url>
cd ProductManagement
dotnet restore
```

## Database Setup

Set your connection string first. I'm using User Secrets for this (keeps passwords out of the code):

```bash
cd API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=productmanagement;User=root;Password=YOUR_PASSWORD;"
```

You'll also need a JWT secret key (make it at least 32 characters):

```bash
dotnet user-secrets set "JwtSettings:SecretKey" "YourSecretKeyHereAtLeast32CharactersLong"
```

Now run the migrations. This will create the database automatically (if your MySQL user has permissions) and all the tables:

```bash
cd Infrastructure
dotnet ef database update --startup-project ../API
```

This creates the database (if it doesn't exist) plus the Products table and all the Identity tables for user management.

**Note:** If you get a permission error, you might need to create the database manually first:
```sql
CREATE DATABASE productmanagement;
```

## Running the Project

From the API folder:

```bash
cd API
dotnet run
```

The API will start on `https://localhost:5001` (or similar, check the console output).

Swagger UI is available at `https://localhost:5001/swagger` - super handy for testing.

## API Endpoints

### Authentication

**Register:**
```
POST /api/Auth/register
{
  "username": "testuser",
  "email": "test@example.com",
  "password": "Password123"
}
```

Returns a JWT token. Save this - you'll need it for product endpoints.

**Login:**
```
POST /api/Auth/login
{
  "username": "testuser",
  "password": "Password123"
}
```

Also returns a JWT token.

### Products

All product endpoints require authentication. Add this header:
```
Authorization: Bearer <your-token>
```

**Get All Products:**
```
GET /api/Products
```

Supports lots of query parameters:
- `category` - filter by category
- `minPrice` / `maxPrice` - price range
- `name` - search by name (partial match)
- `minStock` - minimum stock quantity
- `inStockOnly` - true/false for in-stock only
- `createdAfter` / `createdBefore` - date filters
- `sortBy` - name, category, price, stockQuantity, createdAt, id
- `sortOrder` - asc or desc
- `page` - page number (default 1)
- `pageSize` - items per page (default 10)

Example:
```
GET /api/Products?category=Electronics&minPrice=100&sortBy=price&sortOrder=asc&page=1&pageSize=10
```

Returns paginated results with metadata:
```json
{
  "items": [...],
  "totalCount": 50,
  "page": 1,
  "pageSize": 10,
  "totalPages": 5,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

**Get Product by ID:**
```
GET /api/Products/{id}
```

**Create Product:**
```
POST /api/Products
{
  "name": "Laptop",
  "category": "Electronics",
  "price": 999.99,
  "stockQuantity": 10
}
```

Validation:
- Name: required, max 200 chars
- Category: required, max 100 chars
- Price: required, must be > 0

**Update Product:**
```
PUT /api/Products/{id}
{
  "name": "Updated Laptop",
  "category": "Electronics",
  "price": 1099.99,
  "stockQuantity": 15
}
```

**Delete Product:**
```
DELETE /api/Products/{id}
```

## Testing

Easiest way is through Swagger. After starting the app:

1. Go to `/swagger`
2. Click "Authorize" button
3. Get a token from `/api/Auth/login` first
4. Enter just the token (Swagger adds "Bearer " automatically)
5. Click "Authorize"
6. Now you can test all endpoints

**Note:** If you're using curl, Postman, or making requests from code, you need to include "Bearer " prefix:
```
Authorization: Bearer <your-token>
```

## Project Structure

Pretty standard layered architecture:

- **API** - Controllers, middleware, startup config
- **Application** - Business logic, DTOs, services, validators
- **Domain** - Entities (Product, User)
- **Infrastructure** - DbContext, repositories, migrations

## Features

- JWT authentication
- Global exception handling
- FluentValidation for DTOs
- Paging, sorting, filtering
- Repository pattern
- EF Core with MySQL

## Notes

- Passwords are hashed using ASP.NET Core Identity
- JWT tokens expire after 1 hour (configurable)
- All validation errors return detailed messages
- The `InStock` field in responses is calculated (true if stockQuantity > 0)

That's it! Should be good to go.
