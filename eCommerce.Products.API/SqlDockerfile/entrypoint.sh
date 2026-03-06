#!/bin/bash
set -e

echo "Starting SQL Server..."
/opt/mssql/bin/sqlservr &

echo "Waiting for SQL Server to be ready..."
for i in {1..30}; do
  /opt/mssql-tools18/bin/sqlcmd \
    -S localhost \
    -U sa \
    -P "$SA_PASSWORD" \
    -Q "SELECT 1" \
    -C -N && break

  echo "SQL Server not ready yet..."
  sleep 2
done

echo "Running init.sql..."
/opt/mssql-tools18/bin/sqlcmd \
  -S localhost \
  -U sa \
  -P "$SA_PASSWORD" \
  -C -N \
  -i /usr/src/app/init.sql

echo "✅ SQL Server initialized successfully."
wait
