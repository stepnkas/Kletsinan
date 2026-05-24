using Kletsinan.Abstract;
using Kletsinan.Authorize;
using Kletsinan.DataAccessLayer;
using Kletsinan.Domains;
using Kletsinan.EnumModel;
using Kletsinan.Models;
using MapsterMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Kletsinan.BuisnessLogic
{
    public class DoctorService
    {
        private readonly DbContextKletsinan _context;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;
        private readonly IRepository<Diagnosis, long> _repoDiagnosis;
        private readonly IRepository<LabTest, long> _repoLabTest;
        private readonly RoleManager<IdentityRole> _roleManager;
        public DoctorService(DbContextKletsinan context, IMapper mapper, UserManager<AppUser> userManager, IRepository<Diagnosis, long> repoDiagnosis, IRepository<LabTest, long> repoLabTest, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _mapper = mapper;
            _roleManager = roleManager;
            _repoDiagnosis = repoDiagnosis;
            _repoLabTest = repoLabTest;
            _userManager = userManager;
        }
        public MedicalRecord GetFullRecord(long appointmentId)
        {
            return _context.MedicalRecord
                .Include(r => r.Details)
                .Include(r => r.Diagnoses).ThenInclude(d => d.Diagnosis)
                .Include(r => r.Doctor)
                .Include(r => r.MedCard).ThenInclude(m => m.Patients)
                .FirstOrDefault(x => x.AppointmentId == appointmentId);
        }

        public MedicalRecord GetRecord(long appoId)
        {
            var medRec = _context.MedicalRecord
                .FirstOrDefault(x => x.AppointmentId == appoId);

            return medRec;
        }

        public Dictionary<RecordType, string> GetInfoForDetails(long medicalRecordId)
        {
            return _context.MedicalRecordDetails
                .Where(x => x.MedicalRecordId == medicalRecordId)
                .ToDictionary(
                    x => (RecordType)x.Type,
                    x => x.Content
                );
        }

        public List<PrescriptionModel> GetPrescriptions(long medicalRecordId)
        {
            return _context.Prescription.Include(x => x.Medication)
                .Where(x => x.MedicalRecordId == medicalRecordId)
                .Select(x => new PrescriptionModel
                {
                    PrescriptionId = x.PrescriptionId,
                    MedicationName = x.Medication.Name,
                    Dosage = x.Dosage,
                    Frequency = x.Frequency,
                    Duration = x.Duration,
                    Comment = x.Comment
                })
                .ToList();
        }

        public List<Diagnosis> GetDiagnosesForRecord(long medicalRecordId)
        {
            return _context.MedicalRecordDiagnosis
                .Where(x => x.MedicalRecordId == medicalRecordId)
                .Select(x => x.Diagnosis)
                .ToList();
        }

        public List<AppointmentSimpleModel> GetTodayAppointments(string userId)
        {
            var doctor = _context.Doctors
                .FirstOrDefault(d => d.AppUserId == userId);

            if (doctor == null)
                return new();

            var data = _context.Appointments
                .Where(a =>
                    a.DoctorId == doctor.DoctorsId &&
                    a.DataAppointment.Date == DateTime.Today) // DateTime.Today пока настройка только на сегодняшний день
                .Include(a => a.Patients)
                .OrderBy(a => a.DataAppointment)
                .ToList();

            return data.Select(a => new AppointmentSimpleModel
            {
                AppointmentId = a.AppointmentsId,
                DataAppointment = a.DataAppointment,
                PatientName = a.Patients.LastNameP + " " + a.Patients.FirstNameP,
                Status = a.Status,

            }).ToList();
        }

        public List<AppointmentSimpleModel> GetAppointmentsByDate(string userId, DateTime date)
        {
            var doctor = _context.Doctors
                .FirstOrDefault(d => d.AppUserId == userId);

            if (doctor == null) return new();

            var data = _context.Appointments
                .Where(a => a.DoctorId == doctor.DoctorsId &&
                            a.DataAppointment.Date == date.Date)
                .Include(a => a.Patients)
                .OrderBy(a => a.DataAppointment)
                .ToList();

            return data.Select(a => new AppointmentSimpleModel
            {
                AppointmentId = a.AppointmentsId,
                DataAppointment = a.DataAppointment,
                PatientName = a.Patients.LastNameP + " " + a.Patients.FirstNameP,
                Status = a.Status,
            }).ToList();
        }

        public List<DateTime> GetAvailableDates(string userId)
        {
            var doctor = _context.Doctors
                .FirstOrDefault(d => d.AppUserId == userId);

            if (doctor == null) return new();

            return _context.Appointments
                .Where(a => a.DoctorId == doctor.DoctorsId)
                .Select(a => a.DataAppointment.Date)
                .Distinct()
                .OrderBy(d => d)
                .ToList();
        }

        public AppointmentsModel GetAppointment(long id)
        {
            var appointment = _context.Appointments
                .Include(a => a.Patients)
                .Include(a => a.Doctors)
                .FirstOrDefault(a => a.AppointmentsId == id);

            if (appointment == null)
                throw new Exception("Appointment not found");

            var entity = _context.Appointments
                .Include(x => x.Patients)
                .Include(x => x.Doctors)
                .Include(x => x.Service)
                .FirstOrDefault(x => x.AppointmentsId == id);

            var model = new AppointmentsModel
            {
                AppointmentsId = appointment.AppointmentsId,
                DataAppointment = appointment.DataAppointment,
                Complaint = appointment.Complaint,
                FullNameP = appointment.Patients.LastNameP + " " + appointment.Patients.FirstNameP,
                FullNameD = appointment.Doctors.LastNameD,
                Status = appointment.Status,
                ServiceId = entity.ServiceId,
                ServiceName = entity.Service?.Name
            };

            model.Tests = GetPatientTests(appointment.PatientId);

            var record = _context.MedicalRecord.FirstOrDefault(x => x.AppointmentId == appointment.AppointmentsId);

            model.MedicalRecordId = record?.MedicalRecordId ?? 0;

            return model;
        }

        public void StartAppointment(long id)
        {
            var appointment = _context.Appointments.Find(id);

            if (appointment == null)
                throw new Exception("Appointment not found");

            if (appointment.Status == "Запланирован")
            {
                appointment.Status = "В процессе";
            }

            var medCard = _context.MedCards
                .FirstOrDefault(x => x.PatientId == appointment.PatientId);

            if (medCard == null)
            {
                medCard = new MedCards { PatientId = appointment.PatientId };
                _context.MedCards.Add(medCard);
                _context.SaveChanges();
            }

            var record = _context.MedicalRecord
                .FirstOrDefault(x => x.AppointmentId == appointment.AppointmentsId);

            if (record == null)
            {
                record = new MedicalRecord
                {
                    AppointmentId = appointment.AppointmentsId,
                    DoctorId = appointment.DoctorId,
                    MedCardId = medCard.MedCardsId,
                    CreatedAt = DateTime.Now,
                    Complaints = appointment.Complaint
                };

                _context.MedicalRecord.Add(record);
                _context.SaveChanges();
            }

            _context.SaveChanges();
        }

        public void UpdateAppointment(AppointmentsModel model)
        {
            var entity = _context
                .Appointments
                .FirstOrDefault(p => p.AppointmentsId == model.AppointmentsId);

            if (entity == null)
                throw new Exception("Appointment not found");

            FillAppointmetnsProperties(entity, model);
        }

        private void FillAppointmetnsProperties(Appointments entity, AppointmentsModel model)
        {
            _context.Entry(entity).CurrentValues.SetValues(model);

            _context.SaveChanges();
        }

        public List<MedicalTemplate> SearchMedicalTemplate(string Text)
        {
            var lastWord = Text.Split(' ').Last();

            return _context.MedicalTemplates
                .Include(t => t.Items)
                .Where(t => t.Shortcut.Contains(lastWord))
                .Take(5)
                .ToList();
        }

        public List<Diagnosis> SearchDiagnosis(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return new List<Diagnosis>();

            term = term.ToLower();

            return _context.Diagnosis
                .Where(d =>
                    d.Code.ToLower().Contains(term) ||
                    d.Name.ToLower().Contains(term))
                .OrderBy(d => d.Code)
                .Take(10)
                .ToList();
        }


        private const RecordType ServiceConclusionType = (RecordType)100;
        public void FinishAppointment(AppointmentsModel model, List<long> diagnosisIds, string serviceConclusion = null, string serviceFinalStatus = null)
        {
            var appointment = _context.Appointments
                .Include(a => a.Patients)
                .FirstOrDefault(a => a.AppointmentsId == model.AppointmentsId);
            if (appointment == null)
                throw new Exception("Appointment not found");

            var medCard = _context.MedCards.FirstOrDefault(x => x.PatientId == appointment.PatientId);

            if (medCard == null)
            {
                medCard = new MedCards
                {
                    PatientId = appointment.PatientId
                };
                _context.MedCards.Add(medCard);
                _context.SaveChanges();
            }

            var record = _context.MedicalRecord
                .FirstOrDefault(x => x.AppointmentId == appointment.AppointmentsId);

            if (record == null)
            {
                record = new MedicalRecord
                {
                    AppointmentId = appointment.AppointmentsId,
                    DoctorId = appointment.DoctorId,
                    MedCardId = medCard.MedCardsId,
                    CreatedAt = DateTime.Now,
                };

                _context.MedicalRecord.Add(record);
            }
            else
            {
                // не создаётся новые айди (т.к. редоктирование)
            }

            //var template = _context.MedicalTemplates.Include(t => t.Items).First(x => x.MedTempId == templateId);

            record.Complaints = appointment.Complaint;

            /*
            var oldDetails = _context.MedicalRecordDetails
                .Where(x => x.MedicalRecordId == record.MedicalRecordId);

            _context.MedicalRecordDetails.RemoveRange(oldDetails);
            _context.SaveChanges(); */

            foreach (var item in model.Details)
            {
                if (string.IsNullOrWhiteSpace(item.Content))
                    continue;

                var existing = _context.MedicalRecordDetails
                    .FirstOrDefault(x =>
                        x.MedicalRecordId == record.MedicalRecordId &&
                        x.Type == item.Type);

                if (existing != null)
                {
                    existing.Content = item.Content;
                    existing.TemplateId = item.TemplateId;
                }
                else
                {
                    _context.MedicalRecordDetails.Add(new MedicalRecordDetails
                    {
                        MedicalRecordId = record.MedicalRecordId,
                        Type = item.Type,
                        Content = item.Content,
                        TemplateId = item.TemplateId
                    });
                }
            }

            _context.SaveChanges();

            var old = _context.MedicalRecordDiagnosis
                    .Where(x => x.MedicalRecordId == record.MedicalRecordId);

            _context.MedicalRecordDiagnosis.RemoveRange(old);

            if (diagnosisIds != null)
            {
                foreach (var diagId in diagnosisIds)
                {
                    _context.MedicalRecordDiagnosis.Add(new MedicalRecordDiagnosis
                    {
                        MedicalRecordId = record.MedicalRecordId,
                        DiagnosisId = diagId
                    });
                }
            }

            if (model.NeedTest && !string.IsNullOrEmpty(model.TestName))
            {
                bool exists = _context.TestResults.Any(t => t.TestName == model.TestName);

                if (!exists)
                {
                    _context.TestResults.Add(new TestResults
                    {
                        TestName = model.TestName,
                        PatientId = appointment.PatientId,
                        MedCardId = medCard.MedCardsId,
                        Status = "Назначен",
                        CreatedAt = DateTime.Now
                    });
                }
            }
            if (model.ServiceId.HasValue && !string.IsNullOrWhiteSpace(serviceConclusion))
            {
                var serviceDetail = new MedicalRecordDetails
                {
                    MedicalRecordId = record.MedicalRecordId,
                    Type = ServiceConclusionType,
                    Content = $"[ЗАКЛЮЧЕНИЕ ПО УСЛУГЕ]. Статус: {serviceFinalStatus}. Протокол: {serviceConclusion}"
                };
                _context.MedicalRecordDetails.Add(serviceDetail);
            }
            appointment.Status = "Завершён";

            if (model.Prescriptions != null)
            {
                foreach (var p in model.Prescriptions)
                {
                    if (string.IsNullOrWhiteSpace(p.MedicationName))
                        continue;

                    var medication = _context.Medications
                        .FirstOrDefault(x => x.Name == p.MedicationName);

                    if (medication == null)
                    {
                        medication = new Medications
                        {
                            Name = p.MedicationName
                        };

                        _context.Medications.Add(medication);

                        _context.SaveChanges();
                    }

                    _context.Prescription.Add(new Prescription
                    {
                        MedicalRecordId = record.MedicalRecordId,
                        MedicationId = medication.MedicationId,

                        Dosage = p.Dosage,
                        Frequency = p.Frequency,
                        Duration = p.Duration,
                        Comment = p.Comment
                    });
                }
            }

            _context.SaveChanges();
        }
        public List<TestResultsModel> GetPatientTests(long patientId)
        {
            return _context.TestResults
                .Where(t => t.PatientId == patientId)
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new TestResultsModel
                {
                    TestResultsId = t.TestResultsId,
                    TestName = t.TestName,
                    ResultValue = t.ResultValue,
                    DateResult = t.DateResult,
                    Status = t.Status
                })
                .ToList();
        }
        public void FillTestResult(TestResultsModel model)
        {
            var entity = _context.TestResults
                .FirstOrDefault(x => x.TestResultsId == model.TestResultsId);

            if (entity == null)
                throw new Exception("TestLab not found");

            entity.ResultValue = model.ResultValue;
            entity.DateResult = model.DateResult;
            entity.Status = "Готово";

            _context.SaveChanges();
        }

        public void CreateTestLab(TestResultsModel model)
        {
            var entity = new TestResults();
            _context.TestResults.Add(entity);
            FillTestLabProperties(entity, model);
        }
        public void UpdateTestLab(TestResultsModel model)
        {
            var entity = _context
                .TestResults
                .FirstOrDefault(p => p.TestResultsId == model.TestResultsId);

            if (entity == null)
                throw new Exception("TestLab not found");

            FillTestLabProperties(entity, model);
        }
        private void FillTestLabProperties(TestResults entity, TestResultsModel model)
        {
            _context.Entry(entity).CurrentValues.SetValues(model);
            _context.SaveChanges();
        }

        public string GetPatientName(long testLabId)
        {
            var appo = _context.LabTest.Include(a => a.Patient).First(x => x.LabTestId == testLabId);

            string namep = appo.Patient.FirstNameP + "_" + appo.Patient.LastNameP;

            return namep;
        }

        public List<Diagnosis> GetAllDiagnosis()
        {
            var x = _repoDiagnosis.GetAll().ToList();

            return x;
        }

        public List<LabTest> GetAllLabTests()
        {
            var x = _repoLabTest.GetAll().ToList();

            return x;
        }

        public void AddLabTest(long? SelectedLabId, long? MedicalRecordId, string? labTestName)
        {
            var record = _context.MedicalRecord
                .Include(x => x.MedCard)
                .FirstOrDefault(x => x.MedicalRecordId == MedicalRecordId);

            var patientId = record.MedCard.PatientId;

            if (record == null) return;

            _context.TestResults.Add(new TestResults
            {
                LabTestId = SelectedLabId,
                MedicalRecordId = MedicalRecordId,
                PatientId = patientId,
                TestName = labTestName,
                MedCardId = record.MedCardId,
                Status = "Назначен",
                CreatedAt = DateTime.Now
            });
            _context.SaveChanges();
        }

        public List<LabTest> SearchLab(string term)
        {
            return _context.LabTest
                .Where(x => x.Name.Contains(term))
                .Take(5)
                .ToList();
        }

        /*------это вариант записи отельной сущности НЕ приёма---------*/
        /*
        public void CreateServiceAppointment(long serviceId, long? targetDoctorId, long scheduleId, long patientId, long medicalRecordId, DateTime start, DateTime end)
        {
            var record = _context.MedicalRecord
                .FirstOrDefault(x => x.MedicalRecordId == medicalRecordId);

            if (record == null)
                throw new Exception("MedicalRecord not found");

            var conflict = _context.Appointments.Any(x =>
                x.DoctorId == targetDoctorId.Value &&
                x.Status != "Отменен" &&
                x.DataAppointment >= start &&
                x.DataAppointment < end);

            if (conflict)
                throw new Exception("Выбранное время у этого специалиста уже занято");

            var serviceName = _context.Service
                .Where(s => s.ServiceId == serviceId)
                .Select(s => s.Name)
                .FirstOrDefault() ?? "Направление на ";

            _context.ServiceAppointment.Add(new ServiceAppointment
            {
                ServiceId = serviceId,
                PatientId = patientId,
                DoctorId = record.DoctorId,
                TargetDoctorId = targetDoctorId,
                StartDate = start,
                EndDate = end,
                Status = "Назначено",
                MedicalRecordId = medicalRecordId
            });

            _context.SaveChanges();
        }
        
        */

        public void CreateServiceAppointment(long serviceId, long? targetDoctorId, long scheduleId, long patientId, long medicalRecordId, DateTime start, DateTime end)
        {
            var record = _context.MedicalRecord
                .FirstOrDefault(x => x.MedicalRecordId == medicalRecordId);

            if (record == null)
                throw new Exception("MedicalRecord not found");

            long actualPatientId = patientId;
            if (actualPatientId == 0)
            {
                actualPatientId = _context.Appointments
                    .Where(a => a.AppointmentsId == record.AppointmentId)
                    .Select(a => a.PatientId)
                    .FirstOrDefault();

                if (actualPatientId == 0)
                {
                    actualPatientId = _context.MedCards
                        .Where(m => m.MedCardsId == record.MedCardId)
                        .Select(m => m.PatientId)
                        .FirstOrDefault();
                }
            }
            if (actualPatientId == 0)
                throw new Exception("Критическая ошибка: Не удалось определить ID пациента.");

            var conflict = _context.Appointments.Any(x =>
                x.DoctorId == targetDoctorId.Value &&
                x.Status != "Отменен" &&
                x.DataAppointment >= start &&
                x.DataAppointment < end);

            if (conflict)
                throw new Exception("Выбранное время у этого специалиста уже занято");

            var serviceName = _context.Service
                .Where(s => s.ServiceId == serviceId)
                .Select(s => s.Name)
                .FirstOrDefault() ?? "Направление на ";

            var newAppointment = new Appointments
            {
                DataAppointment = start,
                Status = "Запланирован",
                Complaint = $"Направление на услугу: {serviceName}.",
                PatientId = actualPatientId,
                DoctorId = targetDoctorId.Value,
                ServiceId = serviceId,
                SourceMedicalRecordId = medicalRecordId
            };
            _context.Appointments.Add(newAppointment);
            _context.SaveChanges();
        }

        public List<TimeSlotModel> GetSlots(long doctorId, DateTime date)
        {
            var schedule = _context.ScheduleDoctor
                .FirstOrDefault(x =>
                    x.DoctorId == doctorId &&
                    x.DayOfWeek == date.DayOfWeek);

            if (schedule == null)
                return new List<TimeSlotModel>();

            var result = new List<TimeSlotModel>();

            var start = date.Date + schedule.StartTime;
            var end = date.Date + schedule.EndTime;

            var slots = _context.ServiceAppointment
                .Where(x => x.DoctorId == doctorId && x.StartDate.Date == date.Date)
                .ToList();

            while (start < end)
            {
                var slotEnd = start.AddMinutes(schedule.SlotDurationMinutes);

                var isBooked = slots.Any(x =>
                    x.StartDate < slotEnd &&
                    x.EndDate > start);

                result.Add(new TimeSlotModel
                {
                    ScheduleId = schedule.ScheduleId,
                    DoctorId = doctorId,
                    Start = start,
                    End = slotEnd,
                    isBooked = isBooked
                });

                start = slotEnd;
            }

            return result;
        }

        public List<Service> SearchService(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return new List<Service>();

            return _context.Service
                .Where(x => x.Name.Contains(term))
                .Take(10)
                .ToList();
        }

        public List<Doctors> GetDoctors()
        {
            return _context.Doctors.ToList();
        }

        public List<TestResults> GetTestsByRecordId(long medicalRecordId)
        {
            return _context.TestResults
                .Where(x => x.MedicalRecordId == medicalRecordId)
                .ToList();
        }

        public List<PatientSimpleModel> SearchPatients(string search)
        {
            return _context.Patients
                .Where(x =>
                    x.LastNameP.Contains(search) ||
                    x.FirstNameP.Contains(search) ||
                    (x.MiddleNameP != null &&
                     x.MiddleNameP.Contains(search)))
                .Select(x => new PatientSimpleModel
                {
                    PatientId = x.PatientsId,

                    LastNameP = x.LastNameP,

                    FirstNameP = x.FirstNameP,

                    EmailP = x.EmailP,

                    Age =
                        (DateTime.Now.Year - x.DateBirthP.Year)
                        .ToString()
                })
                .ToList();
        }

        public PatientHistoryViewModel GetPatientHistory(long patientId, DateTime activeDate)
        {
            var patient = _context.Patients
                .First(x => x.PatientsId == patientId);

            var appointments = _context.Appointments
                .AsNoTracking()
                .Include(x => x.Doctors)
                .Include(x => x.MedicalRecord)
                    .ThenInclude(x => x.Details)
                .Where(x => x.PatientId == patientId &&
                    x.DataAppointment.Date == activeDate.Date)
                .OrderByDescending(x => x.DataAppointment)
                .ToList();

            var tests = _context.TestResults
                .Include(x => x.LabTest)
                .Where(x => x.PatientId == patientId)
                .ToList();

            return new PatientHistoryViewModel
            {
                PatientId = patient.PatientsId,

                FullName =
                    $"{patient.LastNameP} " +
                    $"{patient.FirstNameP} " +
                    $"{patient.MiddleNameP}",

                Appointments = appointments.Select(a => new AppointmentHistoryModel
                {
                    Prescriptions = a.MedicalRecord != null
                        ? _context.Prescription.Include(x => x.Medication)
                            .Where(p => p.MedicalRecordId == a.MedicalRecord.MedicalRecordId)
                            .Select(p => new PrescriptionViewModel
                            {
                                PrescriptionId = p.PrescriptionId,
                                MedicationName = p.Medication.Name,
                                Dosage = p.Dosage,
                                Frequency = p.Frequency,
                                Duration = p.Duration,
                                Comment = p.Comment
                            }).ToList()
                    : new List<PrescriptionViewModel>(),

                    AppointmentId = a.AppointmentsId,

                    DateAppointment = a.DataAppointment,

                    Complaint = a.Complaint,

                    Status = a.Status,

                    DoctorName = a.Doctors != null
                            ? $"{a.Doctors.LastNameD} " +
                              $"{a.Doctors.FirstNameD} " +
                              $"{a.Doctors.MiddleNameD}"
                            : "Не указан",

                    Details = a.MedicalRecord != null
                            ? a.MedicalRecord.Details
                                .Select(d => new MedicalRecordDetailsModel
                                {
                                    MedRecDetId = d.MedRecDetId,
                                    Type = d.Type,
                                    Content = d.Content
                                })
                                .ToList()
                            : new List<MedicalRecordDetailsModel>()
                })
                    .ToList(),

                Tests = tests
            };
        }
        public List<DateTime> GetPatientAppointmentDates(long patientId)
        {
            return _context.Appointments
                .Where(x => x.PatientId == patientId)
                .OrderByDescending(x => x.DataAppointment)
                .Select(x => x.DataAppointment.Date)
                .Distinct()
                .ToList();
        }
        public List<PatientSimpleModel> GetTodayPatients()
        {
            var today = DateTime.Today;

            return _context.Appointments
                .Where(x => x.DataAppointment.Date == today)
                .Select(x => x.Patients)
                .Distinct()
                .Select(x => new PatientSimpleModel
                {
                    PatientId = x.PatientsId,

                    LastNameP = x.LastNameP,

                    FirstNameP = x.FirstNameP,

                    EmailP = x.EmailP,

                    Age =
                        (DateTime.Now.Year - x.DateBirthP.Year)
                        .ToString()
                })
                .ToList();
        }
        public async Task<List<PatientSimpleModel>> SearchPatientsBlazor(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return GetTodayPatients();
            }

            return await _context.Patients
                .Where(x =>
                    x.LastNameP.Contains(term) ||
                    x.FirstNameP.Contains(term) ||
                    (x.MiddleNameP != null &&
                     x.MiddleNameP.Contains(term)))
                .Select(x => new PatientSimpleModel
                {
                    PatientId = x.PatientsId,

                    LastNameP = x.LastNameP,

                    FirstNameP = x.FirstNameP,

                    EmailP = x.EmailP,

                    Age =
                        (DateTime.Now.Year - x.DateBirthP.Year)
                        .ToString()
                })
                .ToListAsync();
        }
        public PatientLabHistoryViewModel GetPatientLabs(long patientId)
        {
            var patient = _context.Patients
                .First(x => x.PatientsId == patientId);

            if (patient == null)
                throw new Exception($"Patient not found: {patientId}");

            var tests = _context.TestResults
                .Include(x => x.LabTest)
                .Where(x => x.PatientId == patientId)
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            return new PatientLabHistoryViewModel
            {
                PatientId = patient.PatientsId,

                FullName =
                    $"{patient.LastNameP} " +
                    $"{patient.FirstNameP}",

                Tests = tests
            };
        }

        public EditMedicalDetailModel GetMedicalDetailModel(long detailId, long patientId)
        {
            var detail = _context.MedicalRecordDetails.First(x => x.MedRecDetId == detailId);

            var model = new EditMedicalDetailModel
            {
                MedRecDetId = detail.MedRecDetId,
                PatientId = patientId,
                Type = detail.Type,
                Content = detail.Content
            };

            return model;
        }

        public void ChangeMedicalDetail(EditMedicalDetailModel model)
        {
            var detail = _context.MedicalRecordDetails.First(x => x.MedRecDetId == model.MedRecDetId);

            detail.Content = model.Content;

            _context.SaveChanges();
        }

        public PatientTimelineItemModelSimple GetTimeline(long patientId)
        {
            var patient = _context.Patients.First(x => x.PatientsId == patientId);

            var items = new List<PatientTimelineItemModel>();

            var appointments = _context.Appointments.Where(x => x.PatientId == patientId).ToList();

            items.AddRange(appointments.Select(a => new PatientTimelineItemModel
            {
                Date = a.DataAppointment,
                Type = "Приём",
                Title = "Приём у врача",
                Description = a.Complaint,
                AppointmentId = a.AppointmentsId
            }));

            var tests = _context.TestResults.Where(x => x.PatientId == patientId).ToList();

            items.AddRange(tests.Select(t => new PatientTimelineItemModel
            {
                Date = t.CreatedAt,
                Type = "Анализ",
                Title = t.TestName,
                Description = t.Status
            }));

            var prescriptions = _context.Prescription.Include(x => x.Medication)
                .Where(x => x.MedicalRecord.MedCard.PatientId == patientId).ToList();

            items.AddRange(prescriptions.Select(p => new PatientTimelineItemModel
            {
                Date = p.CreatedAt,
                Type = "Лечение",
                Title = p.Medication.Name,
                Description = p.Comment
            }));

            return new PatientTimelineItemModelSimple
            {
                PatientId = patientId,
                FullName = $"{patient.LastNameP} {patient.FirstNameP}",
                Items = items.OrderByDescending(x => x.Date).ToList()
            };
        }

        public List<ScheduleDoctor> GetDoctorSchedule(long doctorId)
        {
            return _context.ScheduleDoctor
                .Where(x => x.DoctorId == doctorId)
                .OrderBy(x => x.DayOfWeek)
                .ToList();
        }

        public List<CalendarEventModel> GetDoctorCalendar(long doctorId)
        {
            return _context.Appointments
                .Where(x => x.DoctorId == doctorId)
                .Select(x => new CalendarEventModel
                {
                    AppointmentId = x.AppointmentsId,
                    Title = x.Patients.LastNameP + " " + x.Patients.FirstNameP,
                    Start = x.DataAppointment,
                    End = x.DataAppointment.AddMinutes(30),
                    Color = x.Status == "Запланирован" ? "#2196f3" :
                            x.Status == "В процессе" ? "#ff9800" : "#4caf50"
                }) .ToList();
        }
    }
}
