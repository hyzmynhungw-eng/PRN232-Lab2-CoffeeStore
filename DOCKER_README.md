# Coffee Store API - Docker Setup

This Docker Compose configuration provides a complete setup for the Coffee Store API with SQL Server database.

## Prerequisites

- Docker and Docker Compose installed on your machine
- Git (to clone the repository)

## Services Included

1. **SQL Server Database** (`sqlserver`)
   - Microsoft SQL Server 2022 Express
   - Database: ShopDB
   - Port: 1433
   - SA Password: StrongPassword123!

2. **Coffee Store API** (`coffeestore-api`)
   - .NET 9 Web API
   - Port: 8080
   - Swagger UI available at http://localhost:8080/swagger

## Quick Start

1. **Clone and navigate to the project directory:**
   ```bash
   cd d:\PRN232
   ```

2. **Start the services:**
   ```bash
   docker-compose up -d
   ```

3. **Wait for services to be ready:**
   The API will wait for the database to be healthy before starting. This usually takes 1-2 minutes.

4. **Access the application:**
   - API: http://localhost:8080
   - Swagger UI: http://localhost:8080/swagger

## Database Setup

### Automatic Setup
The database will be created automatically when the containers start.

### Manual Database Initialization (if needed)
If you need to manually run the database scripts:

1. **Connect to SQL Server:**
   ```bash
   docker exec -it coffeestore-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P \"StrongPassword123!\" -C
   ```

2. **Create the database:**
   ```sql
   CREATE DATABASE ShopDB;
   GO
   USE ShopDB;
   GO
   ```

3. **Run the initialization scripts:**
   ```bash
   # Create User table
   docker exec -i coffeestore-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P \"StrongPassword123!\" -C < CreateUserTable.sql
   
   # Add missing users
   docker exec -i coffeestore-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P \"StrongPassword123!\" -C < AddMissingUsers.sql
   
   # Fix foreign keys (if exists)
   docker exec -i coffeestore-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P \"StrongPassword123!\" -C < FixForeignKey.sql
   ```

## Useful Commands

### View running containers:
```bash
docker-compose ps
```

### View logs:
```bash
# All services
docker-compose logs

# Specific service
docker-compose logs coffeestore-api
docker-compose logs sqlserver
```

### Stop services:
```bash
docker-compose down
```

### Stop services and remove volumes (this will delete database data):
```bash
docker-compose down -v
```

### Rebuild and restart:
```bash
docker-compose down
docker-compose up --build -d
```

## Configuration

### Database Connection
The API uses the following connection string when running in Docker:
```
Server=sqlserver,1433;Database=ShopDB;User Id=sa;Password=StrongPassword123!;TrustServerCertificate=True;
```

### Environment Variables
You can modify the following environment variables in `docker-compose.yml`:
- `SA_PASSWORD`: SQL Server SA password
- `ASPNETCORE_ENVIRONMENT`: ASP.NET Core environment (Development/Production)
- `ConnectionStrings__DefaultConnection`: Database connection string

## Troubleshooting

### API won't start
- Check if SQL Server is healthy: `docker-compose logs sqlserver`
- Ensure the database health check is passing
- Check API logs: `docker-compose logs coffeestore-api`

### Database connection issues
- Verify SQL Server is running: `docker-compose ps`
- Check the connection string in the API configuration
- Ensure the database exists and is accessible

### Port conflicts
If ports 1433 or 8080 are already in use, modify the port mappings in `docker-compose.yml`:
```yaml
ports:
  - \"1434:1433\"  # Use port 1434 instead of 1433
  - \"8081:8080\"   # Use port 8081 instead of 8080
```

### Reset everything
To completely reset the setup:
```bash
docker-compose down -v
docker system prune -f
docker-compose up --build -d
```

## Development

### Making changes to the API
1. Make your code changes
2. Rebuild the container:
   ```bash
   docker-compose up --build coffeestore-api
   ```

### Accessing the database directly
```bash
docker exec -it coffeestore-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P \"StrongPassword123!\" -C
```

## Security Notes

- The SA password is set to `StrongPassword123!` for development purposes
- Change this password for production use
- Consider using Docker secrets for sensitive information in production
- The API is configured to accept all origins for CORS in development mode