# Gym Management System (Three-Layer Solution)

## Solution structure

```
G-Net-40-MVC02-master/
├── GymManagementSystem.sln
├── GymManagementSystem.DAL/          Data Access Layer
├── GymManagementSystem.BLL/          Business Logic Layer
└── GymManagementSystem.PL/           Presentation Layer (ASP.NET Core MVC)
```

### Project references

- **BLL** → **DAL**
- **PL** → **BLL** and **DAL** (DAL reference is for Identity, Razor entity models, and EF tooling)

### Layer responsibilities

| Layer | Contains |
|-------|----------|
| **DAL** | Entities, `ApplicationDbContext`, Repository + Unit of Work, EF migrations |
| **BLL** | Service interfaces/implementations, business rules, DTOs, AutoMapper profiles |
| **PL** | MVC controllers, Razor views, ViewModels, Identity login, UI mapping |

## Run

From the solution folder:

```powershell
cd GymManagementSystem.PL
dotnet ef database update --project ..\GymManagementSystem.DAL
dotnet run
```

Or use the local SDK path from the original README if `dotnet` is not on PATH.

Default login: `admin@gym.com` / `Admin@123`

## Note on the old folder

`G-Net-40-MVC02-master/G-Net-40-MVC02-master/` is the previous single-project version. Use the new solution above for submission.
