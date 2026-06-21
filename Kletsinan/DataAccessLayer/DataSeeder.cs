using Kletsinan.Authorize;
using Kletsinan.BuisnessLogic;
using Kletsinan.DataStorage;
using Kletsinan.Domains;
using Kletsinan.EnumModel;
using Kletsinan.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Identity.Client;
using Newtonsoft.Json;
using Newtonsoft.Json.Bson;
using System.ComponentModel;
using System.IO;

namespace Kletsinan.DataAccessLayer
{
    public class DataSeeder
    {
        private readonly DbContextKletsinan _context;
        private readonly FileStorageProvider _fileStorage;

        public DataSeeder(DbContextKletsinan context, FileStorageProvider fileStorage)
        {
            _context = context;
            _fileStorage = fileStorage;
        }

        public void Seed(IServiceProvider container)
        {
            SeedDoctors();
            SeedSchedules();
            SeedPatients();

            SeedDemoAppointments();

            SeedServices();
            SeedUserRolesAsync(container).Wait();
            SeedDiagnosis(container);
            SeedTemplates();
            SeedTestLabs();
        }

        public void SeedServices()
        {
            if (_context.Service.Any()) return;

            var services = new List<Service>
            {
                new Service { Name = "Общий анализ крови" },
                new Service { Name = "Биохимический анализ крови" },
                new Service { Name = "Общий анализ мочи" },
                new Service { Name = "ЭКГ" },
                new Service { Name = "УЗИ брюшной полости" },
                new Service { Name = "УЗИ щитовидной железы" },
                new Service { Name = "Флюорография" },
                new Service { Name = "Рентген грудной клетки" },
                new Service { Name = "МРТ головного мозга" },
                new Service { Name = "КТ органов грудной клетки" },
                new Service { Name = "Гастроскопия" },
                new Service { Name = "Колоноскопия" },
                new Service { Name = "Измерение артериального давления" },
                new Service { Name = "Суточное мониторирование ЭКГ" },
                new Service { Name = "Консультация терапевта" },
                new Service { Name = "Консультация кардиолога" },
                new Service { Name = "Консультация невролога" },
                new Service { Name = "Консультация эндокринолога" },
                new Service { Name = "Внутримышечная инъекция" },
                new Service { Name = "Внутривенная капельница" }
            };

            _context.Service.AddRange(services);
            _context.SaveChanges();
        }

        public void SeedDemoAppointments()
        {
            if (_context.Appointments.Any())
                return;

            var doctor = _context.Doctors.FirstOrDefault();

            if (doctor == null)
                return;

            var patients = _context.Patients.ToList();

            if (!patients.Any())
                return;

            DateTime[] dates =
            {
                new DateTime(DateTime.Now.Year, DateTime.Now.Month, 23),
                new DateTime(DateTime.Now.Year, DateTime.Now.Month, 24)
            };

            foreach (var date in dates)
            {
                var slots = GetSlotsForDoctor(doctor.DoctorsId, date);

                int count = Math.Min(patients.Count, slots.Count);

                for (int i = 0; i < count; i++)
                {
                    _context.Appointments.Add(new Appointments
                    {
                        DoctorId = doctor.DoctorsId,
                        PatientId = patients[i].PatientsId,
                        DataAppointment = slots[i].Start,
                        Status = "Запланирован",
                        Complaint = "Тестовая запись"
                    });
                }
            }

            _context.SaveChanges();
        }
        private List<TimeSlotModel> GetSlotsForDoctor(long doctorId, DateTime date)
        {
            var service = new ScheduleService(_context);

            return service.GetSlots(doctorId, date);
        }

        public void SeedTestLabs()
        {
            if (_context.LabTest.Any())
                return;

            string path = _fileStorage.GetPath();

            string fileTestLab = Path.Combine(path, "labtests.json");

            string jsonLabTest = File.ReadAllText(fileTestLab);

            var listLabTests = JsonConvert
                .DeserializeObject<List<LabTestParseModel>>(jsonLabTest);

            var createdNodes = new List<LabTest>();

            foreach(var item in listLabTests)
    {
                var newLabTest = new LabTest
                {
                    Name = item.Name,
                    Level = item.Level,
                    IsCategory = item.IsCategory
                };
                if (!string.IsNullOrEmpty(item.ParentName))
                {
                    var parent = createdNodes
                        .LastOrDefault(x => x.Name == item.ParentName && x.Level < item.Level);

                    if (parent != null)
                    {
                        newLabTest.Parent = parent; 
                    }
                }
                _context.LabTest.Add(newLabTest);
                createdNodes.Add(newLabTest); 
            }
            _context.SaveChanges();
        }

        public void SeedDiagnosis(IServiceProvider container)
        {
            string path = _fileStorage.GetPath();
            string fileDiagnosis = Path.Combine(path, "mkb-parsed.csv");
            var importer = container.GetService<DiagnosisImport>();
            importer.ImportFromCsv(fileDiagnosis);
        }

        public void SeedTemplates()
        {
            if (_context.MedicalTemplates.Any()) return;

            try
            {
                string path = _fileStorage.GetPath();
                string filePath = Path.Combine(path, "medicaltemplates.json");

                if (!File.Exists(filePath))
                {
                    return;
                }

                string json = File.ReadAllText(filePath);
                var templates = JsonConvert.DeserializeObject<List<MedicalTemplate>>(json);

                if (templates != null && templates.Any())
                {
                    _context.MedicalTemplates.AddRange(templates);
                    _context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сидировании шаблонов: {ex.Message}");
            }
        }

        public async Task SeedUserRolesAsync(IServiceProvider container)
        {
            var rolesManager = container
                .GetRequiredService<RoleManager<IdentityRole>>();

            if (rolesManager.Roles.Count() > 0)
            {
                return;
            }

            string[] roleNames =
            {
                AuthConstants.Roles.Admin,
                "user",
                AuthConstants.Roles.Doctor
            };
            string[] userNames =
            {
                "lol", "vasya", "doctor"
            };

            foreach (string roleName in roleNames)
            {
                var result = await rolesManager
                    .CreateAsync(new IdentityRole(roleName));
                if (result == null || !result.Succeeded) 
                {
                    throw new Exception("Role not created!");
                }
            }
            var userManager = container
                .GetRequiredService<UserManager<AppUser>>();

            for (int i = 0; i < roleNames.Length; i++)
            {
                await AddUserForRoleAsync(userManager, roleNames[i], userNames[i]);
            }
        }

        private async Task AddUserForRoleAsync(UserManager<AppUser> userManager, string roleName, string userName)
        {
            string defaultPassword = "!Qwerty1";
            var user = new AppUser
            {
                UserName = $"{userName}@ya.ru",
                Email = $"{userName}@ya.ru"
            };
            var exists = await userManager.FindByEmailAsync(user.Email);
            IdentityResult result = null;
            if (exists == null)
            {
                result = await userManager.CreateAsync(user, defaultPassword);
                if (result == null || !result.Succeeded)
                {
                    throw new Exception("User not created!");
                }
            }
            if (!await userManager.IsInRoleAsync(user, roleName))
            {
                var roleResult = await userManager.AddToRoleAsync(user, roleName);

                if (!roleResult.Succeeded)
                    throw new Exception("User not added to role!");
            }
            if (result == null || !result.Succeeded)
            {
               throw new Exception("User not Add To Role!");
            }
        }

        public void SeedDoctors()
        {
            if (_context.Doctors.Any())
                return;

            string path = _fileStorage.GetPath();

            string fileDoctors = Path.Combine(path, "Doctors", "doctors.json");
            string jsonDoctors = File.ReadAllText(fileDoctors);
            var listDoctors = JsonConvert
                .DeserializeObject<List<DoctorParseModel>>(jsonDoctors);

            foreach (var item in listDoctors)
            {
                var doctor = new Doctors()
                {
                    FirstNameD = item.FirstNameD,
                    LastNameD = item.LastNameD,
                    MiddleNameD = item.MiddleNameD,
                    Specialization = item.Specialization,
                    ImageUrl = string.IsNullOrEmpty(item.ImageUrl) ? "no-image.jpg" : item.ImageUrl
                };
                _context.Doctors.Add(doctor);
            }
            _context.SaveChanges();

            //var allDoctors = _context.Doctors.ToList();

        }

        public void SeedSchedules()
        {
            if (_context.ScheduleDoctor.Any()) return;

            var doctors = _context.Doctors.ToList();

            var workingDays = new List<DayOfWeek>
            {
                DayOfWeek.Monday,
                DayOfWeek.Tuesday,
                DayOfWeek.Wednesday,
                DayOfWeek.Thursday,
                DayOfWeek.Friday
            };

            foreach (var doctor in doctors)
            {
                foreach (var day in workingDays)
                {
                    var schedule = new ScheduleDoctor
                    {
                        DoctorId = doctor.DoctorsId, 
                        DayOfWeek = day,
                        StartTime = new TimeSpan(9, 0, 0),
                        EndTime = new TimeSpan(17, 0, 0),
                        LunchStart = new TimeSpan(13, 0, 0),
                        LunchEnd = new TimeSpan(14, 0, 0),
                        SlotDurationMinutes = 20
                    };
                    _context.ScheduleDoctor.Add(schedule);
                }
            }
            _context.SaveChanges();
        }

        public void SeedPatients()
        {
            if (_context.Doctors.Any())
                return;

            string path = _fileStorage.GetPath();
            string filePatients = Path.Combine(path, "Patients", "patient.json");
            string jsonPatients = File.ReadAllText(filePatients);
            var listPatients = JsonConvert
                .DeserializeObject<List<PatientParseModel>>(jsonPatients);

            foreach (var item in listPatients)
            {
                var patient = new Patients()
                {
                    FirstNameP = item.FirstNameP,
                    LastNameP = item.LastNameP,
                    MiddleNameP = item?.MiddleNameP,
                    DateBirthP = item.DateBirthP,
                    Gender = item.Gender,
                    PhoneP = item?.PhoneP,
                    EmailP = item.EmailP
                };
                _context.Patients.Add(patient);
            }
            _context.SaveChanges();

            //var allPatients = _context.Patients.ToList();
        }
    }
}
