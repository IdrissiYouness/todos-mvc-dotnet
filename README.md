# Todo MVC - ASP.NET Core

A lightweight todo management application built with ASP.NET Core MVC, demonstrating SOLID principles, custom middleware, and session-based storage.

## Features

- **CRUD Operations**: Create, Read, Update, and Delete todos
- **Authentication**: Custom authentication filter and middleware
- **Theme Support**: Light/Dark theme toggle with session persistence
- **Action Logging**: Logging controller actions filter
- **SOLID Architecture**: ViewModels, Mappers, and Service-based design
- **Session Storage**: In-memory session management (no database required)

## Project Structure

## Technologies

- **Framework**: ASP.NET Core MVC (.NET 9+)
- **Frontend**: Bootstrap 5, Razor Views
- **Storage**: Session-based (in-memory)
- **Patterns**: SOLID, Dependency Injection, ...

## Getting Started

### Prerequisites

- .NET 9.0 SDK or later
- JetBrains Rider, Visual Studio, or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd todos-mvc-dotnet

2. **Restore dependencies**
   ```bash
   dotnet restore
    ```
3. **Run the application**
4. ```bash
   dotnet run
   ```

## Architecture Overview
- **Controllers**: Handle HTTP requests and responses
- **Services**: Business logic : session management, logging, authentication, ...
- **ViewModels**: Data transfer objects for views
- **Mappers**: Convert between domain models and ViewModels
- **Filters**: Custom authentication and logging filters
- **Middleware**: Custom middleware (dependency injection example)
- **Views**: Razor views with Bootstrap styling
- **wwwroot**: Static files (CSS, JS)


## Dev Notes and future improvements
- apply HttpContextAccessor via DI in services instead of passing HttpContext
- modify mappers to use generics for better reusability
- Implement id based todo management instead of index-based
- fix edit form populating empty data when trying to edit a todo
- provide better theme UX and UI placement
- pretty UI is needed 
- more /feats might forgot about ...


## Contributing
Contributions are welcome! 
- fork the repository 
- Use feature branches for new features or bug fixes
- Commit messages should be descriptive
- Create pull requests for code reviews before merging to main

## License
 This project is for educational purposes and does not have a specific license.