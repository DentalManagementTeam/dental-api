using System.Text.Json;
using DMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DMS.Infrastructure.Persistence;

public class ApplicationDbContextSeeder
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<ApplicationDbContextSeeder> _logger;
    private readonly DMS.Application.Common.Interfaces.IPasswordHasher _hasher;

    public ApplicationDbContextSeeder(ApplicationDbContext db, ILogger<ApplicationDbContextSeeder> logger, DMS.Application.Common.Interfaces.IPasswordHasher hasher)
    {
        _db = db;
        _logger = logger;
        _hasher = hasher;
    }

    public async Task SeedAsync()
    {
        try
        {
            if (await _db.Branches.AnyAsync())
            {
                var unhashedUsers = await _db.Users.Where(u => string.IsNullOrEmpty(u.PasswordHash)).ToListAsync();
                if (unhashedUsers.Count > 0)
                {
                    var defaultHash = _hasher.Hash("DentalClinic2026!");
                    foreach (var u in unhashedUsers)
                    {
                        u.PasswordHash = defaultHash;
                        u.IsActive = true;
                        u.FailedLoginAttempts = 0;
                        u.LockoutEndUtc = null;
                    }
                    await _db.SaveChangesAsync();
                    _logger.LogInformation("Updated {Count} existing users with default password hash in DentFlowDb", unhashedUsers.Count);
                }
                return;
            }

            _logger.LogInformation("Seeding DentFlow database with clinical domain seed data...");

            // 1. Branches
            var branches = new List<Branch>
            {
                new()
                {
                    Key = "b-central",
                    Name = "Apex Dental Hospital — Central Flagship",
                    Code = "ADH-01",
                    Address = "No. 45, Union Place, Colombo 02",
                    Phone = "+94 11 234 5678",
                    Email = "central@dentflow.clinic",
                    OperatingHours = "Mon - Sat: 08:00 AM - 08:00 PM | Sun: 09:00 AM - 02:00 PM",
                    ChairsCount = 6
                },
                new()
                {
                    Key = "b-westside",
                    Name = "Apex Smiles Clinic — Westside Satellite",
                    Code = "ADH-02",
                    Address = "128 High Level Road, Nugegoda",
                    Phone = "+94 11 456 7890",
                    Email = "westside@dentflow.clinic",
                    OperatingHours = "Mon - Fri: 09:00 AM - 06:00 PM | Sat: 09:00 AM - 01:00 PM",
                    ChairsCount = 3
                }
            };
            await _db.Branches.AddRangeAsync(branches);
            await _db.SaveChangesAsync();

            // 2. Chairs
            var chairs = new List<DentalChair>
            {
                new() { Key = "c-1", BranchId = "b-central", Name = "Operatory 1 (Oral Surgery)", RoomNumber = "Room 101", Status = "In Use" },
                new() { Key = "c-2", BranchId = "b-central", Name = "Operatory 2 (Restorative & Endo)", RoomNumber = "Room 102", Status = "Available" },
                new() { Key = "c-3", BranchId = "b-central", Name = "Operatory 3 (Hygiene & Scaling)", RoomNumber = "Room 103", Status = "Available" },
                new() { Key = "c-4", BranchId = "b-central", Name = "Operatory 4 (Orthodontics)", RoomNumber = "Room 104", Status = "In Use" },
                new() { Key = "c-5", BranchId = "b-westside", Name = "West Chair 1 (General)", RoomNumber = "Suite A", Status = "Available" },
                new() { Key = "c-6", BranchId = "b-westside", Name = "West Chair 2 (Pediatric)", RoomNumber = "Suite B", Status = "Available" }
            };
            await _db.Chairs.AddRangeAsync(chairs);

            // 3. Users
            var users = new List<User>
            {
                new()
                {
                    Key = "u-admin",
                    Name = "Dr. Rohan Wickramasinghe",
                    Email = "rohan.w@dentflow.clinic",
                    Role = "Clinic Owner",
                    BranchId = "b-central",
                    Specialization = "Oral & Maxillofacial Surgeon, Implantologist (BDS, MS, FDSRCPS)",
                    LicenseNumber = "SLMC-DEN-4821",
                    Phone = "+94 77 123 4567"
                },
                new()
                {
                    Key = "u-endo",
                    Name = "Dr. Ananya Sharma",
                    Email = "ananya.s@dentflow.clinic",
                    Role = "Dentist",
                    BranchId = "b-central",
                    Specialization = "Endodontist & Conservative Dentistry (BDS, MDS)",
                    LicenseNumber = "SLMC-DEN-6190",
                    Phone = "+94 77 345 6789"
                },
                new()
                {
                    Key = "u-ortho",
                    Name = "Dr. Sarah Jenkins",
                    Email = "sarah.j@dentflow.clinic",
                    Role = "Dental Surgeon",
                    BranchId = "b-central",
                    Specialization = "Consultant Orthodontist (BDS, MOrth RCS)",
                    LicenseNumber = "SLMC-DEN-5402",
                    Phone = "+94 77 890 1234"
                },
                new()
                {
                    Key = "u-general",
                    Name = "Dr. Marcus Lee",
                    Email = "marcus.l@dentflow.clinic",
                    Role = "Dentist",
                    BranchId = "b-westside",
                    Specialization = "General Dental Practitioner & Cosmetic Dentistry (BDS)",
                    LicenseNumber = "SLMC-DEN-7312",
                    Phone = "+94 71 223 3445"
                },
                new()
                {
                    Key = "u-reception",
                    Name = "Chamari Perera",
                    Email = "chamari.p@dentflow.clinic",
                    Role = "Receptionist",
                    BranchId = "b-central",
                    Phone = "+94 76 555 4321"
                },
                new()
                {
                    Key = "u-cashier",
                    Name = "Dineli Fernando",
                    Email = "dineli.f@dentflow.clinic",
                    Role = "Cashier",
                    BranchId = "b-central",
                    Phone = "+94 70 888 9900"
                },
                new()
                {
                    Key = "u-nurse",
                    Name = "Kasun Silva",
                    Email = "kasun.s@dentflow.clinic",
                    Role = "Dental Nurse",
                    BranchId = "b-central",
                    Phone = "+94 72 334 5566"
                }
            };

            var defaultPasswordHash = _hasher.Hash("DentalClinic2026!");
            foreach (var user in users)
            {
                user.PasswordHash = defaultPasswordHash;
                user.IsActive = true;
                user.FailedLoginAttempts = 0;
            }

            await _db.Users.AddRangeAsync(users);

            // 4. Patients
            var patients = new List<Patient>
            {
                new()
                {
                    Key = "p-1",
                    PatientNumber = "PT-2026-0001",
                    FirstName = "Nuwan",
                    LastName = "Bandara",
                    DateOfBirth = "1988-04-14",
                    Age = 38,
                    Gender = "Male",
                    PhotoUrl = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?auto=format&fit=crop&w=400&q=80",
                    Phone = "+94 77 412 8901",
                    Email = "nuwan.bandara@gmail.com",
                    Address = "42/A, Galle Road, Colombo 03",
                    EmergencyContactName = "Thilini Bandara",
                    EmergencyContactRelationship = "Spouse",
                    EmergencyContactPhone = "+94 77 987 6543",
                    BloodGroup = "O+",
                    MedicalAlertsJson = JsonSerializer.Serialize(new[] { "PENICILLIN ALLERGY", "Hypertension (Controlled)" }),
                    AllergiesJson = JsonSerializer.Serialize(new[] { "Penicillin", "Amoxicillin" }),
                    MedicationsJson = JsonSerializer.Serialize(new[] { "Amlodipine 5mg daily" }),
                    RegistrationDate = "2025-11-10",
                    PreferredBranchId = "b-central",
                    AssignedDentistId = "u-endo",
                    InsuranceProvider = "Ceylinco Dental Care",
                    InsurancePolicyNumber = "CDC-98214",
                    BalanceDue = 18500,
                    Status = "Active"
                },
                new()
                {
                    Key = "p-2",
                    PatientNumber = "PT-2026-0002",
                    FirstName = "Priyanthi",
                    LastName = "Gunasekara",
                    DateOfBirth = "1994-09-22",
                    Age = 32,
                    Gender = "Female",
                    PhotoUrl = "https://images.unsplash.com/photo-1544005313-94ddf0286df2?auto=format&fit=crop&w=400&q=80",
                    Phone = "+94 71 890 2345",
                    Email = "priyanthi.g@sltnet.lk",
                    Address = "15/3, Pagoda Road, Nugegoda",
                    EmergencyContactName = "Sunil Gunasekara",
                    EmergencyContactRelationship = "Father",
                    EmergencyContactPhone = "+94 71 234 5678",
                    BloodGroup = "B+",
                    MedicalAlertsJson = JsonSerializer.Serialize(new[] { "Type 2 Diabetes (HbA1c 6.8%)" }),
                    AllergiesJson = JsonSerializer.Serialize(new string[] { }),
                    MedicationsJson = JsonSerializer.Serialize(new[] { "Metformin 500mg bd" }),
                    RegistrationDate = "2026-01-08",
                    PreferredBranchId = "b-westside",
                    AssignedDentistId = "u-general",
                    InsuranceProvider = "Sri Lanka Insurance Life & Health",
                    InsurancePolicyNumber = "SLIC-MED-7712",
                    BalanceDue = 0,
                    Status = "Active"
                },
                new()
                {
                    Key = "p-3",
                    PatientNumber = "PT-2026-0003",
                    FirstName = "Kavinda",
                    LastName = "Jayawardena",
                    DateOfBirth = "2008-06-12",
                    Age = 18,
                    Gender = "Male",
                    PhotoUrl = "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?auto=format&fit=crop&w=400&q=80",
                    Phone = "+94 76 345 6789",
                    Email = "kavinda.j@gmail.com",
                    Address = "88/2, Kandy Road, Kiribathgoda",
                    EmergencyContactName = "Malini Jayawardena",
                    EmergencyContactRelationship = "Mother",
                    EmergencyContactPhone = "+94 76 999 8877",
                    GuardianName = "Malini Jayawardena",
                    GuardianRelationship = "Mother",
                    GuardianPhone = "+94 76 999 8877",
                    BloodGroup = "A+",
                    MedicalAlertsJson = JsonSerializer.Serialize(new[] { "Mild Asthma (Inhaler user)" }),
                    AllergiesJson = JsonSerializer.Serialize(new[] { "Dust", "Latex (Mild skin reaction)" }),
                    MedicationsJson = JsonSerializer.Serialize(new[] { "Salbutamol Inhaler PRN" }),
                    RegistrationDate = "2026-01-15",
                    PreferredBranchId = "b-central",
                    AssignedDentistId = "u-ortho",
                    BalanceDue = 45000,
                    Status = "Active"
                }
            };
            await _db.Patients.AddRangeAsync(patients);

            // 5. Appointments
            var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
            var appointments = new List<Appointment>
            {
                new()
                {
                    Key = "apt-1",
                    AppointmentNumber = "APT-2026-0001",
                    PatientId = "p-1",
                    PatientName = "Nuwan Bandara",
                    PatientPhone = "+94 77 412 8901",
                    DentistId = "u-endo",
                    DentistName = "Dr. Ananya Sharma",
                    BranchId = "b-central",
                    ChairId = "c-2",
                    Date = today,
                    StartTime = "09:00",
                    EndTime = "09:45",
                    DurationMinutes = 45,
                    Type = "Root Canal Treatment — Obturation",
                    Status = "In Chair",
                    Priority = "Routine"
                },
                new()
                {
                    Key = "apt-2",
                    AppointmentNumber = "APT-2026-0002",
                    PatientId = "p-2",
                    PatientName = "Priyanthi Gunasekara",
                    PatientPhone = "+94 71 890 2345",
                    DentistId = "u-general",
                    DentistName = "Dr. Marcus Lee",
                    BranchId = "b-westside",
                    ChairId = "c-5",
                    Date = today,
                    StartTime = "10:00",
                    EndTime = "10:30",
                    DurationMinutes = 30,
                    Type = "Routine Scaling & Polishing",
                    Status = "Checked In",
                    Priority = "Routine"
                },
                new()
                {
                    Key = "apt-3",
                    AppointmentNumber = "APT-2026-0003",
                    PatientId = "p-3",
                    PatientName = "Kavinda Jayawardena",
                    PatientPhone = "+94 76 345 6789",
                    DentistId = "u-ortho",
                    DentistName = "Dr. Sarah Jenkins",
                    BranchId = "b-central",
                    ChairId = "c-4",
                    Date = today,
                    StartTime = "11:00",
                    EndTime = "11:30",
                    DurationMinutes = 30,
                    Type = "Orthodontic Wire Tightening & Elastics",
                    Status = "Scheduled",
                    Priority = "Routine"
                }
            };
            await _db.Appointments.AddRangeAsync(appointments);

            // 6. Tooth Chart for p-1
            var toothRecords = new List<ToothChartRecord>
            {
                new()
                {
                    PatientId = "p-1",
                    ToothNumber = 16,
                    IsPrimary = false,
                    GeneralCondition = "Composite",
                    SurfacesJson = JsonSerializer.Serialize(new[] { new { surface = "occlusal", condition = "Composite", notes = "Class I Composite Restoration" } }),
                    HistoryJson = "[]"
                },
                new()
                {
                    PatientId = "p-1",
                    ToothNumber = 19,
                    IsPrimary = false,
                    GeneralCondition = "RootCanal",
                    SurfacesJson = JsonSerializer.Serialize(new[] { new { surface = "occlusal", condition = "RootCanal", notes = "Biomechanical prep complete" } }),
                    HistoryJson = "[]"
                },
                new()
                {
                    PatientId = "p-1",
                    ToothNumber = 30,
                    IsPrimary = false,
                    GeneralCondition = "Crown",
                    SurfacesJson = JsonSerializer.Serialize(new[] { new { surface = "occlusal", condition = "Crown", notes = "Full monolithic zirconia crown" } }),
                    HistoryJson = "[]"
                }
            };
            await _db.ToothCharts.AddRangeAsync(toothRecords);

            // 7. Inventory Items
            var inventory = new List<InventoryItem>
            {
                new()
                {
                    Key = "inv-1",
                    Name = "Lignospan Special (Lidocaine 2% + Epi 1:80000)",
                    Category = "Anesthetics",
                    Sku = "ANE-LID-50",
                    CurrentStock = 14,
                    Unit = "Boxes (50 ct)",
                    MinStockLevel = 5,
                    ReorderLevel = 10,
                    CostPrice = 6800,
                    BatchNumber = "LOT-2025-88A",
                    ExpiryDate = "2027-06-30",
                    SupplierName = "Septodont Lanka Ltd"
                },
                new()
                {
                    Key = "inv-2",
                    Name = "Filtek Z250 Universal Composite Syringe (A2)",
                    Category = "Restorative",
                    Sku = "RES-FLT-A2",
                    CurrentStock = 8,
                    Unit = "Syringes (4g)",
                    MinStockLevel = 3,
                    ReorderLevel = 5,
                    CostPrice = 5200,
                    BatchNumber = "LOT-3M-4410",
                    ExpiryDate = "2026-12-15",
                    SupplierName = "3M Healthcare Distributors"
                },
                new()
                {
                    Key = "inv-3",
                    Name = "WaveOne Gold Rotary Endodontic Files (Primary 25mm)",
                    Category = "Endodontics",
                    Sku = "END-WOG-PR",
                    CurrentStock = 6,
                    Unit = "Packs (3 files)",
                    MinStockLevel = 4,
                    ReorderLevel = 8,
                    CostPrice = 7500,
                    BatchNumber = "LOT-DS-9901",
                    ExpiryDate = "2028-01-20",
                    SupplierName = "Dentsply Sirona Ceylon"
                }
            };
            await _db.InventoryItems.AddRangeAsync(inventory);

            // 8. Sterilization Cycles
            var cycles = new List<SterilizationCycle>
            {
                new()
                {
                    Key = "ster-1",
                    CycleNumber = "CYCLE-2026-0129-01",
                    BranchId = "b-central",
                    AutoclaveId = "Melag Vacuklav 40B+ (Unit 1)",
                    Date = today,
                    StartTime = "07:30",
                    EndTime = "08:15",
                    OperatorName = "Kasun Silva",
                    TemperatureCelsius = 134.5m,
                    PressurePsi = 30.5m,
                    ChemicalIndicatorPassed = true,
                    BiologicalIndicatorPassed = true,
                    LoadDescription = "4 Oral Surgery Kits, 6 Examination Pouches, 2 Implant Handpieces",
                    CassettesProcessedCount = 12,
                    Status = "Released (Passed)"
                }
            };
            await _db.SterilizationCycles.AddRangeAsync(cycles);

            // 9. Lab Cases
            var labCases = new List<DentalLabCase>
            {
                new()
                {
                    Key = "lab-1",
                    CaseNumber = "LC-2026-0042",
                    PatientId = "p-1",
                    PatientName = "Nuwan Bandara",
                    DentistId = "u-endo",
                    DentistName = "Dr. Ananya Sharma",
                    LaboratoryName = "Colombo Precision Dental Ceramics",
                    ApplianceType = "Zirconia Crown",
                    ToothNumbersJson = JsonSerializer.Serialize(new[] { 19 }),
                    Shade = "A3",
                    SentDate = "2026-01-22",
                    ExpectedDate = "2026-01-30",
                    Cost = 14500,
                    Status = "Received at Clinic",
                    Notes = "High translucency layered zirconia crown with distal contact"
                }
            };
            await _db.LabCases.AddRangeAsync(labCases);

            // 10. Recalls
            var recalls = new List<RecallRecord>
            {
                new()
                {
                    Key = "rec-1",
                    PatientId = "p-2",
                    PatientName = "Priyanthi Gunasekara",
                    Phone = "+94 71 890 2345",
                    RecallType = "6-Month Cleaning",
                    DueDate = "2026-02-15",
                    Status = "Contacted",
                    LastVisitDate = "2025-08-10"
                }
            };
            await _db.Recalls.AddRangeAsync(recalls);

            // Initial Audit Log
            _db.AuditLogs.Add(new AuditLog
            {
                Key = "audit-init",
                Timestamp = DateTime.UtcNow.ToString("o"),
                UserId = "u-admin",
                UserName = "Dr. Rohan Wickramasinghe",
                UserRole = "Clinic Owner",
                Action = "SYSTEM_BOOTSTRAP",
                EntityType = "System",
                EntityId = "sys-init",
                Details = "DentFlow database initialized with multi-branch configuration and seed registry."
            });

            await _db.SaveChangesAsync();
            _logger.LogInformation("DentFlow database seeded successfully!");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
        }
    }
}
