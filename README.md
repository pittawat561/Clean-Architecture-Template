# Clean Architecture WebApi Template

Template เปล่าสำหรับเริ่มโปรเจกต์ .NET WebApi ใหม่ทุกครั้งแบบ Clean Architecture
โครงสร้าง 4 Layer: **Domain → Application → Infrastructure → WebApi**

## โครงสร้างโฟลเดอร์

```
CleanArchitectureTemplate/
├── CleanArchitectureTemplate.sln
├── .gitignore
└── src/
    ├── Domain/                     # ไม่ reference ใครเลย (core ที่สุด)
    │   ├── Common/
    │   │   ├── BaseEntity.cs           # Entity พื้นฐาน (Id, DomainEvents)
    │   │   ├── BaseAuditableEntity.cs  # Entity + Created/Modified
    │   │   └── IAggregateRoot.cs
    │   ├── Entities/                # << เพิ่ม Entity จริงของโปรเจกต์ที่นี่
    │   ├── Enums/
    │   ├── Events/BaseEvent.cs
    │   └── Exceptions/
    │       ├── NotFoundException.cs
    │       └── DomainException.cs
    │
    ├── Application/                # Business logic, ไม่รู้จัก EF/DB จริง
    │   ├── DependencyInjection.cs      # AddApplication()
    │   ├── Features/                # << เพิ่ม Command/Query (CQRS) ที่นี่
    │   └── Common/
    │       ├── Interfaces/              # IApplicationDbContext, IRepository, ICurrentUserService, IDateTime
    │       ├── Models/                  # Result.cs, PaginatedList.cs
    │       ├── Behaviours/               # Validation/Logging/UnhandledException (MediatR pipeline)
    │       ├── Mappings/IMapFrom.cs
    │       └── Exceptions/ValidationException.cs
    │
    ├── Infrastructure/             # EF Core, External services
    │   ├── DependencyInjection.cs      # AddInfrastructure()
    │   ├── Persistence/
    │   │   ├── ApplicationDbContext.cs
    │   │   ├── Configurations/       # << IEntityTypeConfiguration ของ Entity ใหม่
    │   │   └── Repositories/BaseRepository.cs
    │   └── Services/
    │       ├── DateTimeService.cs
    │       └── CurrentUserService.cs
    │
    └── WebApi/                     # จุดเข้า (Presentation layer)
        ├── Program.cs
        ├── appsettings.json
        ├── Controllers/BaseApiController.cs
        ├── Middlewares/ExceptionHandlingMiddleware.cs
        └── Extensions/ServiceCollectionExtensions.cs
```

## วิธีใช้ Template (ทุกครั้งที่เริ่มโปรเจกต์ใหม่)

1. **Clone repo template นี้** แล้วเปลี่ยนชื่อโฟลเดอร์ตามชื่อโปรเจกต์ใหม่
   ```bash
   git clone <template-repo-url> MyNewApi
   cd MyNewApi
   rm -rf .git
   git init
   ```

2. **Rename namespace / project name** จาก `CleanArchitectureTemplate` เป็นชื่อโปรเจกต์ของคุณ
   - เปลี่ยนชื่อไฟล์ `.sln`, `.csproj`
   - Find & Replace คำว่า `CleanArchitectureTemplate` → `MyNewApi` ทุกไฟล์ `.cs`

3. **แก้ Connection String** ใน `src/WebApi/appsettings.json`

4. **Restore & Build**
   ```bash
   dotnet restore
   dotnet build
   ```

5. **สร้าง Entity ใหม่**
   - เพิ่มคลาสใน `Domain/Entities/` โดย inherit จาก `BaseEntity` หรือ `BaseAuditableEntity`
   - เพิ่ม `DbSet<TEntity>` ใน `ApplicationDbContext`
   - เพิ่ม `IEntityTypeConfiguration<TEntity>` ใน `Infrastructure/Persistence/Configurations/`
   - รัน migration
     ```bash
     dotnet ef migrations add InitCreate -p src/Infrastructure -s src/WebApi
     dotnet ef database update -p src/Infrastructure -s src/WebApi
     ```

6. **สร้าง Feature ใหม่ (CQRS)**
   - เพิ่มโฟลเดอร์ใน `Application/Features/<FeatureName>/`
   - เขียน `Command`/`Query` + `Handler` + `Validator` (FluentValidation) ตาม pattern ของ MediatR
   - สร้าง Controller ใหม่ที่ `WebApi/Controllers/` โดย inherit จาก `BaseApiController` แล้วยิงผ่าน `Mediator.Send(...)`

7. **Push ขึ้น Git repo ใหม่ของโปรเจกต์**
   ```bash
   git add .
   git commit -m "init from clean architecture template"
   git remote add origin <new-repo-url>
   git push -u origin main
   ```

## แนวคิดของแต่ละ Layer

| Layer | Reference ได้ | หน้าที่ |
|---|---|---|
| Domain | - (ไม่ reference ใคร) | Entity, Business Rule, Domain Event |
| Application | Domain | Use case, Command/Query, Interface (abstraction) |
| Infrastructure | Application, Domain | Implement DB, External API, Email, File storage |
| WebApi | Application, Infrastructure | Controller, Middleware, DI wiring, Program.cs |

กฎสำคัญ: **Dependency ต้องชี้เข้าด้านใน** (WebApi/Infrastructure → Application → Domain)
ห้ามให้ Domain หรือ Application รู้จัก EF Core / ASP.NET Core โดยตรง — ต้องผ่าน Interface เท่านั้น

## Package หลักที่ใช้ในเทมเพลต
- MediatR (CQRS)
- FluentValidation
- AutoMapper
- EF Core (SQL Server, เปลี่ยนเป็น provider อื่นได้)
- Serilog
- Swashbuckle (Swagger)

เปลี่ยน/เพิ่ม/ลด package ได้ตามที่โปรเจกต์จริงต้องการ ไฟล์นี้เป็นแค่จุดตั้งต้นกลาง (base) เท่านั้น
