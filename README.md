# Coffee Store Management System - Lab 2 PRN232

## Overview

This is a comprehensive ASP.NET Core REST API implementation for a Coffee Store management system, built following multi-layered architecture principles with clean abstraction at each layer. The system demonstrates advanced REST API features including JWT authentication, content negotiation, advanced querying capabilities, and comprehensive testing.

## 🏗️ Architecture

The solution follows a 3-tier architecture pattern:

- **PRN232.Lab2.CoffeeStore.API** - Web API layer
- **PRN232.Lab2.CoffeeStore.Services** - Business logic layer  
- **PRN232.Lab2.CoffeeStore.Repositories** - Data access layer

### Key Design Patterns
- Repository Pattern with Generic Repository
- Unit of Work Pattern
- Dependency Injection
- AutoMapper for object mapping
- JWT Bearer Authentication

## 🚀 Features

### Authentication & Authorization
- ✅ JWT-based authentication with access tokens
- ✅ Refresh token support
- ✅ Role-based authorization
- ✅ Secure endpoints protection

### Advanced API Capabilities
- ✅ **Pagination**: `page` and `pageSize` parameters
- ✅ **Search**: Keyword filtering across multiple fields
- ✅ **Sorting**: Multiple field sorting with ascending/descending options
- ✅ **Field Selection**: Client-specified response field filtering
- ✅ **Content Negotiation**: JSON and XML response support

### Entity Management
- ✅ Categories (CRUD operations)
- ✅ Products (CRUD operations)
- ✅ Orders (CRUD operations)
- ✅ Order Details (CRUD operations)
- ✅ Payments (CRUD operations)
- ✅ Users (Authentication support)

## 🗄️ Database Schema

### Tables
- **Category**: CategoryId, Name, Description, CreatedDate
- **Product**: ProductId, Name, Description, Price, CategoryId, IsActive
- **Order**: OrderId, UserId, OrderDate, Status, PaymentId
- **OrderDetail**: OrderDetailId, OrderId, ProductId, Quantity, UnitPrice
- **Payment**: PaymentId, OrderId, Amount, PaymentDate, PaymentMethod
- **User**: UserId, Username, Email, PasswordHash, FirstName, LastName, CreatedDate, IsActive, Role

## 🔧 Setup Instructions

### Prerequisites
- .NET 9.0 SDK
- SQL Server with existing ShopDB database
- Visual Studio or VS Code

### Database Configuration
The application uses database-first approach with the following connection string:
```
Server=LAPTOP-EJP0CJV4\MSSQLSERVER01;Database=ShopDB;user id=sa;password=12345;TrustServerCertificate=True;
```

**Important**: The User table has been created and populated with sample data to support the authentication functionality. The following sample users are available:
- Username: `admin`, Password: `password` (Role: Admin)
- Username: `user1` to `user20` (Role: User)

All existing Order records have been linked to appropriate User accounts.

### Running the Application
1. Clone/download the project
2. Navigate to the solution directory
3. Restore packages: `dotnet restore`
4. Build solution: `dotnet build`
5. Run the API: `dotnet run --project PRN232.Lab2.CoffeeStore.API`

The API will be available at: `http://localhost:5252`

## 📚 API Documentation

### Authentication Endpoints
```
POST /api/auth/login      - User login
POST /api/auth/register   - User registration
POST /api/auth/refresh    - Refresh access token
POST /api/auth/logout     - User logout
```

### Category Endpoints
```
GET    /api/categories              - Get categories with advanced querying
GET    /api/categories/{id}         - Get category by ID
POST   /api/categories              - Create new category
PUT    /api/categories/{id}         - Update category
DELETE /api/categories/{id}         - Delete category
```

### Product Endpoints
```
GET    /api/products                - Get products with advanced querying
GET    /api/products/{id}           - Get product by ID
POST   /api/products                - Create new product
PUT    /api/products/{id}           - Update product
DELETE /api/products/{id}           - Delete product
GET    /api/products/category/{id}  - Get products by category
```

### Advanced Query Parameters
All GET endpoints support the following query parameters:

- `search` - Keyword search across relevant fields
- `sortBy` - Field name for sorting
- `sortDesc` - Sort direction (true/false)
- `page` - Page number (default: 1)
- `pageSize` - Items per page (default: 10, max: 100)
- `select` - Comma-separated list of fields to return

### Examples

#### Basic Pagination
```
GET /api/categories?page=2&pageSize=5
```

#### Search with Sorting
```
GET /api/products?search=coffee&sortBy=price&sortDesc=false
```

#### Field Selection
```
GET /api/categories?select=CategoryId,Name
```

#### Content Negotiation
```
# For JSON response
Accept: application/json

# For XML response  
Accept: application/xml
```

## 🧪 Testing

### Postman Collection
A comprehensive Postman collection is included: `CoffeeStore-API-Tests.postman_collection.json`

The collection covers:
- ✅ Authentication scenarios (valid/invalid credentials)
- ✅ CRUD operations for all entities
- ✅ Advanced querying (pagination, search, sorting, field selection)
- ✅ Content negotiation (JSON/XML)
- ✅ Error scenarios (unauthorized, not found, bad request)
- ✅ Response schema validation
- ✅ Automated token management

### Test Categories
1. **Authentication Tests** - Login, register, token management
2. **Category Tests** - Full CRUD with advanced features
3. **Product Tests** - Full CRUD with relationships
4. **Content Negotiation Tests** - JSON/XML response validation
5. **Error Scenario Tests** - Error handling validation

### Running Tests
1. Import the Postman collection
2. Ensure the API is running on `http://localhost:5252`
3. Run the collection with the included test scripts
4. View detailed test results and assertions

## 🔐 Security Features

- JWT Bearer token authentication
- Role-based authorization
- CORS configuration
- Secure password handling (in production implementation)
- SQL injection protection via Entity Framework

## 📝 Sample Requests

### Authentication
```json
POST /api/auth/login
{
    \"username\": \"admin\",
    \"password\": \"password\"
}
```

### Create Category
```json
POST /api/categories
Authorization: Bearer {token}
{
    \"name\": \"Beverages\",
    \"description\": \"Hot and cold beverages\"
}
```

### Advanced Product Query
```json
GET /api/products?search=coffee&sortBy=price&page=1&pageSize=10&select=ProductId,Name,Price
Authorization: Bearer {token}
```

## 🎯 Implementation Highlights

1. **Multi-layered Architecture**: Clear separation of concerns with Entity, Business, and Request/Response models
2. **Generic Repository Pattern**: Reusable data access layer with advanced querying capabilities
3. **AutoMapper Integration**: Seamless mapping between different model types
4. **Advanced Query Builder**: Dynamic LINQ expressions for search, filter, and sort operations
5. **Field Selection**: Runtime field filtering for optimized responses
6. **Content Negotiation**: Automatic JSON/XML serialization based on Accept headers
7. **Comprehensive Testing**: Extensive Postman collection with automated validations

## 🔮 Future Enhancements

- Real JWT token generation and validation
- Password hashing and validation
- Logging and monitoring
- Rate limiting
- Caching strategies
- API versioning
- Health checks

## 📞 Support

For questions or issues, please refer to the comprehensive Postman collection and test scenarios included with this project.