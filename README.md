# DeveloperToolkit

A reusable .NET Class Library that provides common infrastructure for building console and backend applications.

This toolkit helps you avoid rewriting the same foundational code in every project.

---

## Features

- **Generic Repository** with basic CRUD operations
- **JSON Storage** provider
- **Storage Factory & Resolver**
- **Configuration** system (`appsettings.json`)
- **Logging** (Console + File)
- **Result Pattern** (both `Result` and `Result<T>`)
- **Guard Clauses**
- **Extension Methods**
- **Common Interfaces** (`IEntity`)

---

## Project Structure
DeveloperToolkit/
├── Configuration/
├── Extensions/
├── Guards/
├── Interface/
├── Logger/
├── Repository/
├── Results/
└── Storage/
text---

## How to Use

### 1. Add Reference
Add this class library to your project.

### 2. Basic Setup (Composition Root)

```csharp
var config = ConfigurationLoader.Load();
var resolver = new StorageResolver(config);
var factory = new StorageFactory(resolver);

var storage = factory.Create<Patient>();
var repository = new GenericRepository<Patient>(storage);
3. Example Usage
C#// Add
repository.Add(new Patient { Id = 1, Name = "Ahmed" });

// Get by Id
var patient = repository.GetById(1);

// Find
var results = repository.Find(x => x.Name.Contains("Ah"));

// Update
repository.Update(patient);

// Delete
repository.Delete(1);
4. Using Result Pattern
C#public Result AddPatient(Patient patient)
{
    if (string.IsNullOrWhiteSpace(patient.Name))
        return Result.Fail("Name is required");

    _repository.Add(patient);
    return Result.Success();
}
5. Using Guards
C#Guard.AgainstNull(patient, nameof(patient));
Guard.AgainstNullOrEmpty(patient.Name, nameof(patient.Name));
6. Logging
C#ILogger logger = new ConsoleLogger();
logger.Info("Application started");
logger.Error("Something went wrong");

Configuration (appsettings.json)
JSON{
  "Storage": {
    "Type": "Json",
    "DataFolder": "Data"
  },
  "Logging": {
    "Level": "Info",
    "LogToFile": true
  }
}

Requirements
.NET 9.0 (or compatible)


Author
Mohamed Khaled

License
This project is for educational purposes.
