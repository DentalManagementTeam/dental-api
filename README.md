# DentFlow Dental Clinic Management System — Web API (`dms_api`)

Enterprise Clean Architecture RESTful Web API for the DentFlow Dental Clinic Management System, ported from the base architecture of `Hospital_Management_System/hms_api`.

---

## 🏛 Architecture & Solution Layout

Built on **.NET 8 (C# 12)** adhering strictly to Clean Architecture separation of concerns:

```
dms_api/
├── DMS.sln
├── Directory.Build.props
└── src/
    ├── DMS.Domain/                     # Enterprise domain model & core entities
    │   ├── Common/                     # BaseEntity, AuditableEntity, SoftDeletable, RecordStatus
    │   └── Entities/                   # Branch, DentalChair, User, Patient, Appointment, ToothChartRecord,
    │                                   # ClinicalEncounter, TreatmentPlan, Prescription, Invoice, Payment,
    │                                   # InventoryItem, SterilizationCycle, DentalLabCase, Document, Recall, AuditLog
    ├── DMS.Application/                # Business logic, abstractions, MediatR, validators, DTOs
    │   ├── Common/                     # ApiResponse<T>, PagedResult, Exceptions, MediatR Behaviours
    │   ├── Interfaces/                 # IApplicationDbContext, IRepository<T>, IUnitOfWork, IRealtimeNotifier
    │   └── Features/Dental/            # IDentalClinicService, DentalDtos (contracts matching DentFlow frontend)
    ├── DMS.Infrastructure/             # Persistence, EF Core, repositories, seeder, SignalR, services
    │   ├── Persistence/                # ApplicationDbContext, ApplicationDbContextSeeder, Interceptors
    │   ├── Repositories/               # EfRepository<T>, UnitOfWork
    │   ├── Services/                   # DentalClinicService, DateTimeProvider, BcryptPasswordHasher
    │   └── Realtime/                   # NotificationHub, SignalRNotifier
    └── DMS.Api/                        # ASP.NET Core Web API presentation layer
        ├── Controllers/                # REST Controllers matching /api/v1/* contracts
        ├── Middleware/                 # Global ExceptionHandlingMiddleware with ApiResponse envelope
        ├── Services/                   # CurrentUserService (x-operator-name header support)
        ├── Extensions/                 # SwaggerExtensions (OpenAPI v1 specification)
        ├── Program.cs                  # Host bootstrapping, Serilog, CORS, Swagger, Database seeder
        └── appsettings.json            # Configuration (InMemory or SQL Server provider)
```

---

## 🚀 Running the API

### Prerequisites
- [.NET 8 SDK or .NET 9 SDK](https://dotnet.microsoft.com/download)

### Run from Command Line
```powershell
cd C:\Users\indra\Desktop\Dentel_management_system\dms_api
dotnet run --project src/DMS.Api/DMS.Api.csproj --launch-profile http
```

API will start on:
- **Base URL:** `http://localhost:5000`
- **Swagger UI:** `http://localhost:5000/swagger`
- **Health Check:** `http://localhost:5000/health`

---

## 💾 Database Configuration

The application supports both **In-Memory** (instant out-of-the-box development) and **Microsoft SQL Server**.

Configured in `src/DMS.Api/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=DentFlowDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
  },
  "Database": {
    "Provider": "InMemory",   // Change to "SqlServer" for production SQL Server
    "SeedOnStartup": true
  }
}
```

---

## 📡 Complete REST Endpoints Reference

All endpoints return the uniform `ApiResponse<T>` envelope:
`{ "success": true, "data": ..., "message": "...", "timestampUtc": "..." }`

### 1. Branches & Chairs
- `GET /api/v1/branches` — List all clinic branches
- `GET /api/v1/chairs?branchId={id}` — List dental operatories / chairs by branch

### 2. Users & Staff
- `GET /api/v1/users?branchId={id}` — List dentists, hygienists, nurses, and staff
- `GET /api/v1/users/{id}` — Get single staff member

### 3. Patients & Odontogram Tooth Chart
- `GET /api/v1/patients?search={q}&branchId={id}` — Search patients
- `GET /api/v1/patients/{id}` — Get full patient profile (medical/dental history, demographics)
- `POST /api/v1/patients` — Register new patient (auto-generates PT-2026-XXXX)
- `PUT /api/v1/patients/{id}` — Update patient demographics or medical alerts
- `DELETE /api/v1/patients/{id}` — Soft delete patient record
- `GET /api/v1/patients/{id}/chart` — Get interactive FDI/Universal odontogram findings
- `POST /api/v1/patients/{id}/chart/findings` — Record tooth condition & surface findings
- `PUT /api/v1/patients/{id}/chart/periodontal` — Update 6-point periodontal pocket depths

### 4. Appointments & Scheduling
- `GET /api/v1/appointments?date={YYYY-MM-DD}&branchId={id}&dentistId={id}&status={status}`
- `POST /api/v1/appointments` — Book new appointment (auto-generates APT-2026-XXXX)
- `PATCH /api/v1/appointments/{id}/status` — Update appointment status (`Scheduled`, `Checked In`, `In Chair`, `Completed`, `Cancelled`)

### 5. Clinical Encounters
- `GET /api/v1/encounters?patientId={id}` — Get clinical progress notes & visit records
- `POST /api/v1/encounters` — Create clinical encounter note
- `POST /api/v1/encounters/{id}/sign` — Lock and digitally sign clinical note

### 6. Treatment Plans
- `GET /api/v1/treatment-plans?patientId={id}` — List multi-phase treatment plans
- `POST /api/v1/treatment-plans` — Create treatment plan (TX-2026-XXXX)
- `POST /api/v1/treatment-plans/{id}/approve` — Patient digital signature consent & acceptance

### 7. Digital Prescriptions
- `GET /api/v1/prescriptions?patientId={id}` — List electronic dental prescriptions
- `POST /api/v1/prescriptions` — Issue prescription (RX-2026-XXXX)

### 8. Billing & Payments
- `GET /api/v1/invoices?patientId={id}&branchId={id}` — List invoices
- `POST /api/v1/invoices` — Generate itemized invoice (INV-2026-XXXX)
- `GET /api/v1/payments?patientId={id}` — List payment receipts
- `POST /api/v1/payments` — Record payment & update balance (REC-2026-XXXX)

### 9. Inventory & Dental Stock
- `GET /api/v1/inventory` — List dental consumables, anesthetics, and instruments
- `POST /api/v1/inventory/adjust` — Stock intake / wastage adjustment with audit log

### 10. Autoclave & Sterilization
- `GET /api/v1/sterilization?branchId={id}` — Sterilization autoclave cycle logs
- `POST /api/v1/sterilization` — Log sterilization run with chemical/biological indicator validation

### 11. Dental Lab Orders
- `GET /api/v1/lab-cases` — List crowns, bridges, aligners, dentures
- `PATCH /api/v1/lab-cases/{id}/status` — Update fabrication status

### 12. Radiographs & Documents
- `GET /api/v1/documents?patientId={id}` — List periapical, panoramic, bitewing X-rays
- `POST /api/v1/documents` — Attach clinical document / radiograph

### 13. Preventative Recalls
- `GET /api/v1/recalls` — 6-month cleaning and perio maintenance recalls

### 14. Live Metrics & Audit Logs
- `GET /api/v1/metrics?branchId={id}` — Clinic KPI dashboard metrics
- `GET /api/v1/audit-logs` — Immutable audit log of all clinical and administrative actions
