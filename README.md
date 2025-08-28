# Ecommerse.App

Ecommerse.App is a web-based e-commerce platform built with ASP.NET Core and Entity Framework. It provides essential features for managing products, categories, users, and shopping carts, making it a solid foundation for online store development or educational purposes.

## Features

- Product and category management
- User authentication and authorization
- Shopping cart functionality
- Razor Pages UI
- Entity Framework Core database integration
- Session management

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server or SQLite (configurable in `appsettings.json`)


### Database

The database is automatically created and seeded with sample data on first run. You can configure the connection string in `appsettings.Development.json`.

## Project Structure

- `Ecommerse.App/` - Main web application
- `Ecommerse.Db/` - Database context and entities
