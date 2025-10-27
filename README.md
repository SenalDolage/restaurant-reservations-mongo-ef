## TableBook (restaurant-reservations-mongodb-ef)

Lightweight ASP.NET Core sample demonstrating how to use MongoDB.EntityFrameworkCore to work with MongoDB using familiar Entity Framework-style patterns. The project contains models (Restaurant and Reservations), API endpoints and sample data/seeding to experiment with EF-like access on a document database.

## Purpose / Motivation
This repo was created to try out MongoDB.EntityFrameworkCore and explore how Entity Framework patterns (DbContext, LINQ, Data Annotations) map to MongoDB usage in an ASP.NET Core Web API project.

## Features
- Example domain model: Restaurant (see Models/Restaurant.cs)
- Uses MongoDB.EntityFrameworkCore for EF-style access to MongoDB
- REST API endpoints for basic CRUD (start with restaurants, extend for reservations/tables/customers)
- Local development instructions for running with a local MongoDB or Docker

## Prerequisites
- .NET SDK (6.0, 7.0 or newer — use the version targeted by the project)
- MongoDB server (local or Docker)
  - macOS (Homebrew): brew tap mongodb/brew && brew install mongodb-community
  - Docker: docker run -d -p 27017:27017 --name mongo mongo:6.0

## Quick start

1. Restore and build
   - Open a terminal at the repository root (Mac):
     - dotnet restore
     - dotnet build

2. Configure MongoDB connection
   - Edit the project's appsettings.json (or provide environment variables). Example snippet:
     `{
       "MongoDBSettings": {
            "AtlasURI": "....",
            "DatabaseName": "sample_restaurants"
        }
     }`
   - If the project uses a different key name, update it accordingly in Program.cs / Startup.cs.

3. Run the API
   - dotnet run --project RestaurantReservations
   - By default the API will listen on the configured ASP.NET URLs (see console output).

4. Example requests
   - List restaurants
     - curl http://localhost:5000/api/restaurants
   - Create a restaurant
     - curl -X POST http://localhost:5000/api/restaurants -H "Content-Type: application/json" -d '{"name":"Northside Diner","cuisine":"American","borough":"Brooklyn"}'

Adjust host/port to match the app's launch settings.

## Example model (from this repo)
Restaurant model highlights:
- Uses MongoDB.Bson.ObjectId for Id
- Uses Data Annotations for validation and maxlength attributes
- Decorated with [Collection("restaurants")] for MongoDB collection mapping

See: RestaurantReservations/Models/Restaurant.cs

## Notes on MongoDB.EntityFrameworkCore
- Provides EF-style DbContext and LINQ querying against MongoDB.
- Not all EF Core relational features apply (joins, relational migrations); expect document-model semantics.
- Use seeding or scripts to populate initial data; database migrations (SQL-style) are not applicable.

## Testing
- If tests exist in the repo, run them with:
  - dotnet test

## Project structure (high level)
- RestaurantReservations/            - ASP.NET Core Web API project
  - Models/                           - Domain models (Restaurant, Reservation, etc.)
  - Controllers/                      - API controllers (e.g. RestaurantsController)
  - Program.cs / Startup.cs           - App configuration and DI (DbContext registration)
- README.md

