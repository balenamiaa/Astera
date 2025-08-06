# Astera

## Running the Web Frontend

### Development Mode

**Terminal 1: Tailwind CSS Watch (from Astera.Web directory)**

If you haven't already: 
```
npm install
```

```bash
cd Astera.Web
npm run css:watch
```

**Terminal 2: Blazor WebAssembly App (from solution root)**
```bash
dotnet watch --project Astera.Web
```

### Production Build

```bash
# Builds optimized, minified CSS and publishes the app
dotnet publish Astera.Web --configuration Release
```

## Running the API with HTTPS

If this is your first time running .NET on your machine, or if you plan to use the HTTPS launch profile, you must trust the development HTTPS certificate:

```bash
dotnet dev-certs https --trust
```

This only needs to be done once per machine (or if you reinstall .NET).

To run the API with the HTTPS profile:

```bash
dotnet run --project Astera.Api --launch-profile https
```

## Project Structure

- **Astera.Api** - Backend API
- **Astera.Web** - Blazor WebAssembly frontend
- **Astera.Client** - Shared client library
- **Astera.Tests.Integration** - Integration tests
- **Astera.Tests.Unit** - Unit tests

## CSS/Styling

The project uses Tailwind CSS + DaisyUI with the following setup:
- Input file: `Astera.Web/wwwroot/css/app.input.css`
- Output file: `Astera.Web/wwwroot/css/app.output.css`

## Configuration & Secrets

For environment-specific configuration, see the example files:
- `env.Development.example` for development
- `env.Production.example` for production

Copy the relevant file to the corresponding environment-specific file:
- For development: `.env.Development`
- For production: `.env.Production`
- For testing: `.env.Testing`

Then fill in your secrets before running the application.

> **Note:**
> - Values in `.env.*` files override those in `appsettings.json` and `appsettings.{Environment}.json`.
> - `.env.*` files should only be used for secrets and sensitive configuration, and **must not be checked into git**. Only example files (like `env.Development.example`) should be committed.

| Setting                | Environment variable         | Description                        |
|------------------------|-----------------------------|------------------------------------|
| Auth0 Authority URL    | `Auth0__AuthorityUrl`       | URL of your Auth0 tenant           |
| Auth0 Audience         | `Auth0__Audience`           | API identifier configured in Auth0 |
| Auth0 Client Id        | `Auth0__ClientId`           | Auth0 client id                    |
| Auth0 Client Secret    | `Auth0__ClientSecret`       | Auth0 secret                       |
| Redis connection       | `Redis__ConnectionString`   | Redis connection string            |
| Database connection    | `Database__ConnectionString`| PostgreSQL connection string       |
