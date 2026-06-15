# Unit Conversion API

## Overview

Unit Conversion API is a RESTful ASP.NET Core Web API that converts numerical values between different units of measurement.

Currently supported categories:

* Length

  * Meter
  * Foot

* Weight / Mass

  * Kilogram
  * Pound

* Temperature

  * Celsius
  * Fahrenheit

The solution is designed using a layered architecture with Dependency Injection, Validation, Global Exception Handling, Logging, and Swagger documentation.

---

## Technology Stack

* ASP.NET Core 8
* C#
* Swagger / OpenAPI
* FluentValidation
* Serilog
* Dependency Injection
* xUnit

---

## Project Structure

```text
UnitConversionApi.API

├── Controllers
│   └── ConversionController.cs
│
├── DTOs
│   ├── ConversionRequest.cs
│   └── ConversionResponse.cs
│
├── Data
│   └── UnitRepository.cs
│
├── Models
│   ├── UnitCategory.cs
│   └── UnitDefinition.cs
│
├── Services
│   ├── Interfaces
│   │   └── IConversionService.cs
│   │
│   └── ConversionService.cs
│
├── Validators
│   └── ConversionRequestValidator.cs
│
├── Middleware
│   └── ExceptionMiddleware.cs
│
└── Program.cs
```

---

## Features

* Convert values between supported units
* RESTful API design
* Swagger documentation
* FluentValidation request validation
* Global exception handling middleware
* Dependency Injection
* Logging using Serilog
* Unit Testing using xUnit

---

## API Endpoint

### Convert Units

**POST**

```http
/api/conversion
```

### Request

```json
{
  "value": 10,
  "fromUnit": "meter",
  "toUnit": "foot"
}
```

### Response

```json
{
  "originalValue": 10,
  "fromUnit": "meter",
  "toUnit": "foot",
  "convertedValue": 32.8084
}
```

---

## Supported Conversions

### Length

| From  | To    |
| ----- | ----- |
| Meter | Foot  |
| Foot  | Meter |

### Weight

| From     | To       |
| -------- | -------- |
| Kilogram | Pound    |
| Pound    | Kilogram |

### Temperature

| From       | To         |
| ---------- | ---------- |
| Celsius    | Fahrenheit |
| Fahrenheit | Celsius    |

---

## Running the Application

### Prerequisites

* .NET 8 SDK
* Visual Studio 2022

### Clone Repository

```bash
git clone <repository-url>
```

### Restore Packages

```bash
dotnet restore
```

### Build Application

```bash
dotnet build
```

### Run Application

```bash
dotnet run --project UnitConversionApi.API
```

### Swagger

After startup:

```text
https://localhost:<port>/swagger
```

---

## Running Tests

```bash
dotnet test
```

---

## Design Decisions

### Hardcoded Unit Repository

Units and conversion factors are currently stored in memory.

Reason:

* Keeps implementation simple
* Meets assignment requirements
* Easy to replace with database storage later

### Layered Architecture

Business logic is separated from controllers.

Benefits:

* Better maintainability
* Easier testing
* Supports future growth

### Validation

FluentValidation is used for request validation.

Benefits:

* Clean controller code
* Centralized validation rules

### Global Exception Handling

Middleware handles all unhandled exceptions.

Benefits:

* Consistent API responses
* Cleaner controller implementation

---

## Future Improvements

* Database-driven unit management
* Strategy Pattern for conversion categories
* API Versioning
* Authentication & Authorization
* Docker Support
* CI/CD Pipeline
* Distributed Caching
* Audit Logging
* Integration Tests
* Support for hundreds of units and categories

---
