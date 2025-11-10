# Dashboard app to display test results

This is a simple dashboard app to display test results. It uses ASP.NET Core Minimal APIs and Entity Framework Core.

## Getting Started


## Database

This app uses PostgreSQL as the database. You can set up a local PostgreSQL instance using Docker or install it directly on your machine.
To set up PostgreSQL using Docker, run the following command:

```bash
docker run --name dashboard-db -e POSTGRES_PASSWORD=yourpassword -p 5432:5432 -d postgres
```
Make sure to replace `yourpassword` with a secure password. The app will connect to the database using the connection string defined in `appsettings.json`.
To apply the database migrations, run the following command in the terminal:

```bash
dotnet ef database update
```
This will create the necessary tables in the PostgreSQL database.

Migrateions are located in the `Migrations` folder. If you need to create a new migration, you can use the following command:

```bash
dotnet ef migrations add MigrationName
```



## Certificates

To run the app locally, you need to set up a self-signed certificate for HTTPS. You can do this using the `dotnet dev-certs` tool.

1. Open a terminal and run the following command to create a self-signed certificate:

   ```bash
   dotnet dev-certs https --trust
   ```
