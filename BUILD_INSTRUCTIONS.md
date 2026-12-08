# Build Instructions for TPGM API

## Issue
The project cannot build in Git Bash due to missing Windows environment variables (`ProgramData`, `LOCALAPPDATA`) that NuGet requires.

## Solution

### Option 1: Use PowerShell (Recommended)
Open PowerShell in this directory and run:
```powershell
dotnet restore
dotnet build
```

### Option 2: Use Command Prompt
Open CMD in this directory and run:
```cmd
dotnet restore
dotnet build
```

### Option 3: Use Visual Studio
1. Open the solution in Visual Studio 2022
2. Right-click the solution → Restore NuGet Packages
3. Build → Build Solution

## Project Structure

The solution follows a Clean Architecture pattern with:

- **Core**: Domain entities, interfaces, enums
- **Application**: Services, DTOs, mapping profiles
- **Infrastructure**: Data access, external services
- **Api**: Web API controllers and configuration

## Service Patterns

### 1. Simple Services (BaseService)
Used for entities with straightforward CRUD operations:
```csharp
public class SimpleService : BaseService<Entity, Dto, ListDto, int>
```

### 2. CQRS Pattern (BaseReadService + BaseWriteService)
Used for complex entities requiring separation of read and write operations:
```csharp
public class QueryService : BaseReadService<Entity, ListDto, DetailDto, int>
public class CommandService : BaseWriteService<Entity, CreateDto, UpdateDto, ResultDto, int>
```

## DTO Naming Convention

Each entity may have up to 5 DTOs:
- `Dto` - Full detail view
- `ListDto` - List view (lighter)
- `CreateDto` - For creating new entities
- `UpdateDto` - For updating existing entities
- `ActionDto` - For specific actions

## Next Steps After Successful Build

1. Check for compilation errors
2. Review and fix any mapping issues in `Application/Mappings/MappingProfile.cs`
3. Test API endpoints
4. Run database migrations if needed
