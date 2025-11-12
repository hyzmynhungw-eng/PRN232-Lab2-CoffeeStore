#!/bin/bash

# Wait for SQL Server to be ready
echo "Waiting for SQL Server to be ready..."
sleep 30

# Create the database first
echo "Creating ShopDB database..."
/opt/mssql-tools18/bin/sqlcmd -S sqlserver -U sa -P "StrongPassword123!" -C -Q "CREATE DATABASE ShopDB;"

# Wait a bit for database to be created
sleep 10

# Run the initialization scripts
echo "Running CreateUserTable.sql..."
/opt/mssql-tools18/bin/sqlcmd -S sqlserver -U sa -P "StrongPassword123!" -C -i /scripts/CreateUserTable.sql

echo "Running AddMissingUsers.sql..."
/opt/mssql-tools18/bin/sqlcmd -S sqlserver -U sa -P "StrongPassword123!" -C -i /scripts/AddMissingUsers.sql

if [ -f "/scripts/FixForeignKey.sql" ]; then
    echo "Running FixForeignKey.sql..."
    /opt/mssql-tools18/bin/sqlcmd -S sqlserver -U sa -P "StrongPassword123!" -C -i /scripts/FixForeignKey.sql
fi

echo "Database initialization completed!"