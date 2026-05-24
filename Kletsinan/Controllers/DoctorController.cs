using Kletsinan.Abstract;
using Kletsinan.Authorize;
using Kletsinan.BuisnessLogic;
using Kletsinan.DataAccessLayer;
using Kletsinan.Domains;
using Kletsinan.EnumModel;
using Kletsinan.Models;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Kletsinan.Controllers
{
    [Authorize(Roles = AuthConstants.Roles.Doctor)]
    public class DoctorController : Controller
    {
        private readonly DoctorService _contentDoctor;
        private readonly PatientService _contentPatient;
        private readonly PdfService _pdfService;
        private readonly UserManager<AppUser> _userManager;
        private readonly IRepository<Doctors, long> _repoDoctor;
        private readonly IRepository<Patients, long> _repoPatient;
        private readonly IRepository<TestResults, long> _repoTestLab;
        private readonly IMapper _mapper;

        public DoctorController(DoctorService doctorService, PatientService patientService, PdfService pdfService, IRepository<Doctors, long> repoDoctor, IRepository<Patients, long> repoPatient, UserManager<AppUser> userManager, IRepository<TestResults, long> repoTestLab, IMapper mapper)
        {
            _contentDoctor = doctorService;
            _contentPatient = patientService;
            _repoPatient = repoPatient;
            _pdfService = pdfService;
            _userManager = userManager;
            _repoDoctor = repoDoctor;
            _repoTestLab = repoTestLab;
            _mapper = mapper;
        }
        public IActionResult Index(DateTime? date)
        {
            var userId = _userManager.GetUserId(User);

            var dates = _contentDoctor.GetAvailableDates(userId);

            var selectedDate = date ?? dates.FirstOrDefault();

            var model = _contentDoctor.GetAppointmentsByDate(userId, selectedDate);

            ViewBag.Dates = dates;
            ViewBag.ActiveDate = selectedDate;

            return View(model);
        }
        public IActionResult StartAppointment(long appointmentId)
        {
            _contentDoctor.StartAppointment(appointmentId);

            var model = _contentDoctor.GetAppointment(appointmentId);

            var medicalRecord = _contentDoctor.GetRecord(appointmentId);

            var existingDetails = new Dictionary<RecordType, string>();

            if (medicalRecord != null)
            {
                existingDetails = _contentDoctor.GetInfoForDetails(medicalRecord.MedicalRecordId);

                model.Prescriptions = _contentDoctor.GetPrescriptions(medicalRecord.MedicalRecordId);
            }

            if (model.Prescriptions == null || !model.Prescriptions.Any())
            {
                model.Prescriptions = new List<PrescriptionModel>
                {
                    new PrescriptionModel()
                };
            }

            model.Details = Enum.GetValues(typeof(RecordType))
                .Cast<RecordType>()
                .Select(t => new MedicalRecordDetailsModel
                {
                    Type = t,
                    Content = existingDetails.TryGetValue(t, out var savedContent) ? savedContent : null
                }).ToList();

            return View(model);
        }

        [HttpPost]
        public IActionResult FinishAppointment(AppointmentsModel model, List<long> diagnosisIds, string ServiceConclusion, string ServiceFinalStatus)
        {
            _contentDoctor.FinishAppointment(model, diagnosisIds, ServiceConclusion, ServiceFinalStatus);

            return RedirectToAction("Index");
        }


        public IActionResult EditTestLabView(long trId, long appId, long patientId)
        {
            var testLabModel = _repoTestLab.Read(trId).Adapt<TestResultsModel>();

            testLabModel.AppointmentId = appId;
            testLabModel.PatientId = patientId;

            return View(testLabModel);
        }

        [HttpPost]
        public IActionResult EditTestLabView(TestResultsModel model)
        {
            if (!ModelState.IsValid)
            {
                _contentDoctor.FillTestResult(model);

                return RedirectToAction("PatientLabs", new
                {
                    patientId = model.PatientId
                });
            }

            return View(model);
        }



        public IActionResult CreateTestLabView()
        {
            var model = new TestResultsModel();

            return View(nameof(EditTestLabView), model);
        }
        public IActionResult DownloadPdfAppo(long appointmentId)
        {
            var patientname = _contentPatient.GetNameByAppointment(appointmentId);
            var pdfBytes = _pdfService.GenerateAndSavePdf(appointmentId);

            return File(pdfBytes, "application/pdf", $"{patientname}.pdf");
        }

        public IActionResult DownloadPdfForLabTest(long testResultId)
        {
            //var patientname = _contentDoctor.GetPatientName(labTestId);
            var patientname = _contentPatient.GetNameByTestResult(testResultId);

            var pdfBytes = _pdfService.GenerateLabProtocolPdf(testResultId);

            return File(pdfBytes, "application/pdf", $"протокол_на_{patientname}.pdf");
        }

        /*
       public IActionResult PatientHistory(string search)
       {
           var model = new List<PatientSimpleModel>();

           if (!string.IsNullOrEmpty(search))
           {
               model = _contentDoctor.SearchPatients(search);
           }

           ViewBag.Search = search;

           return View(model);
       }
        */

        public IActionResult PatientHistory()
        {
           return View();
        }

        public IActionResult PatientCard(long patientId, DateTime? date)
        {
            var activeDate = date ?? DateTime.Today;

            var model = _contentDoctor.GetPatientHistory(patientId, activeDate);

            ViewBag.ActiveDate = activeDate;

            ViewBag.Dates = _contentDoctor.GetPatientAppointmentDates(patientId);

            return View(model);
        }

        public IActionResult PatientLabs(long patientId)
        {
            var model = _contentDoctor.GetPatientLabs(patientId);

            return View(model);
        }

        public IActionResult EditMedicalDetail(long detailId, long patientId)
        {
            var model = _contentDoctor.GetMedicalDetailModel(detailId, patientId);

            return View(model);
        }

        [HttpPost]
        public IActionResult EditMedicalDetail(EditMedicalDetailModel model)
        {
            _contentDoctor.ChangeMedicalDetail(model);

            return RedirectToAction("PatientCard", new { patientId = model.PatientId });
        }

        public IActionResult Timeline(long patientId)
        {
            var model = _contentDoctor.GetTimeline(patientId);

            return View(model);
        }

        public IActionResult Schedule()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var doctor = _repoDoctor
                .GetAll()
                .FirstOrDefault(x => x.AppUserId == userId);

            if (doctor == null)
                return NotFound();

            var model = _contentDoctor.GetDoctorCalendar(doctor.DoctorsId);

            return View(model);
        }

        public IActionResult DownloadPrescriptionPdf(long appointmentId)
        {
            var patientname = _contentPatient.GetNameByAppointment(appointmentId);

            var pdfBytes = _pdfService.GeneratePrescriptionPdf(appointmentId);

            return File(pdfBytes, "application/pdf", $"назначения_{patientname}.pdf" );
        }
    }
}
