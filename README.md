# Dynamic Item Table - ASP.NET Core MVC

A complete, clean, practical ASP.NET Core MVC application demonstrating a dynamic editable item table with calculations, AJAX persistence, validation, search filtering, and pagination.

## Overview

This project is a practical assignment implementation designed to fulfill requirements for a dynamic item manager page. It demonstrates how to combine the simplicity of ASP.NET Core MVC and Razor Views with the interactive, single-page application experience of jQuery AJAX and JSON file persistence, cleanly isolating concerns using the Repository Pattern and Data Transfer Objects (DTOs).

## Features

* **Dynamic Table Management**: Add and remove table entry rows dynamically client-side without page refreshes.
* **Instant Client-Side Calculations**: Computes Subtotal, GST Total, and Total immediately in the browser when inputs change.
* **Server-Side Recalculations**: Validates input bounds and recalculates all monetary math on the server before saving to prevent client-side data tampering.
* **AJAX-First Architecture**: All loading, saving, search/filtering, and pagination operations run asynchronously via jQuery AJAX. No full-page reloads occur after the initial Razor shell load.
* **Repository Pattern**: Clean database-agnostic interface (`IItemRepository`) separating data access from the controller.
* **JSON File Persistence**: Persists items to `Data/items.json` using async operations. Data survives application restarts.
* **Item Code Search Filter**: Filter saved records by Item Code asynchronously with client-side debouncing.
* **Pagination**: Interactive pagination (10 items per page) powered asynchronously.
* **SweetAlert2 Alerts**: Modern toast notifications for success and error status.

## Tech Stack

* **Backend**: ASP.NET Core MVC, C# (.NET 10.0)
* **Frontend**: Razor Views, jQuery, HTML5, Bootstrap 5, SweetAlert2 (via CDN)
* **Data Interchange**: JSON request/response bodies, System.Text.Json

## Architecture

The workflow follows a strict clean architecture separating concerns:

```text
View (Index.cshtml + item.js)
        ↓
    jQuery AJAX (POST / GET JSON)
        ↓
    DTO (SaveItemsRequestDto / ItemDto / ItemListResponseDto)
        ↓
    Controller (ItemController - validates & recalculates)
        ↓
    Interface (IItemRepository)
        ↓
    Implementation (JsonItemRepository)
        ↓
    Persistence (Data/items.json)
```

## Repository Pattern & DTOs

* **Repository Pattern**: `ItemController` relies purely on `IItemRepository` through constructor dependency injection. The controller has no knowledge of file IO or JSON serialization. If needed, the database back-end can be swapped (e.g. to Entity Framework Core) without touching the controller code.
* **DTO Separation**: The application uses `ItemDto` and `SaveItemsRequestDto` for saving operations. The client only sends input fields it controls (`ItemCode`, `Qty`, `Price`, `Gst`). All calculated values like `Subtotal`, `GstTotal`, and `Total` are excluded from the request and recalculated on the server.

## Calculation Rules

Calculations on both client and server sides utilize standard formulas:

* `Subtotal = Qty * Price`
* `GST Total = (Subtotal * GST) / 100`
* `Total = Subtotal + GST Total`

## How to Run

1. Clone or download the repository contents.
2. Navigate to the project root folder in your terminal:
   ```bash
   cd aspnet-core-dynamic-table
   ```
3. Restore dependencies:
   ```bash
   dotnet restore
   ```
4. Build the application:
   ```bash
   dotnet build
   ```
5. Run the web server:
   ```bash
   dotnet run
   ```
6. Open your browser and navigate to the printed URL (typically `http://localhost:5000` or `https://localhost:5001`).

## Project Structure

```text
aspnet-core-dynamic-table/
│
├── Controllers/
│   └── ItemController.cs             # Router endpoints, performs server validation & math
│
├── Models/
│   └── Item.cs                       # Domain entity stored in json persistence
│
├── DTOs/
│   ├── ItemDto.cs                    # Input fields for individual items
│   ├── SaveItemsRequestDto.cs        # Request wrapper containing input collection
│   └── ItemListResponseDto.cs        # Response wrapper containing paginated collection
│
├── Repositories/
│   ├── IItemRepository.cs            # Data access contract
│   └── JsonItemRepository.cs         # JSON file persistence implementation with lock safeguards
│
├── Data/
│   └── items.json                    # Flat-file database storage initialized with []
│
├── Views/
│   ├── Item/
│   │   └── Index.cshtml              # Main HTML skeleton UI
│   └── Shared/
│       └── _Layout.cshtml            # Global shell containing libraries & layout
│
├── wwwroot/
│   └── js/
│       └── item.js                   # Client side validation, math, and AJAX bindings
│
└── Program.cs                        # Program entry point, registers DI and route handlers
```

## Notes
JSON storage is utilized in this practical assignment as a lightweight, serverless persistence mechanism. In a production environment, this implementation would be swapped for a relational database using Entity Framework Core, which requires only rewriting the `IItemRepository` implementation and registering it in `Program.cs`.