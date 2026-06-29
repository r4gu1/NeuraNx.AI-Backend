# Task Tracker — Backend

ASP.NET Core Web API (.NET 8) + EF Core + SQLite.

## Setup & run

```bash
cd backend/TaskTracker.Api
dotnet restore
dotnet tool install --global dotnet-ef   
dotnet ef migrations add InitialCreate
dotnet ef database update                
dotnet run
```


> If your installed SDK isn't .NET 8, change `<TargetFramework>` in both
> `.csproj` files to match (`dotnet --list-sdks` to check).

## Run tests


## API endpoints

| Method | Route                      | Description                                  |
|--------|-----------------------------|-----------------------------------------------|
| GET    | `/api/projects`             | List all projects                              |
| GET    | `/api/projects/{id}`        | Get one project                                |
| POST   | `/api/projects`             | Create a project                               |
| DELETE | `/api/projects/{id}`        | Delete a project (cascades to its tasks)       |
| GET    | `/api/tasks`                | List tasks — filter/sort/paginate (see below)  |
| GET    | `/api/tasks/{id}`           | Get one task                                   |
| POST   | `/api/tasks`                | Create a task                                  |
| PUT    | `/api/tasks/{id}`           | Full update of a task                          |
| PATCH  | `/api/tasks/{id}/status`    | Change just the status (used by "Complete")    |
| DELETE | `/api/tasks/{id}`           | Delete a task                                  |


### Status codes

- `400` — request body failed model validation (missing/oversized fields, bad enum string)
- `404` — task/project id doesn't exist
- `422` — request was well-formed but semantically invalid (e.g. `projectId` doesn't reference a real project)
- `201` — created, with `Location` header pointing at the new resource
- `204` — deleted, no body

