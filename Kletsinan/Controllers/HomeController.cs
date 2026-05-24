using Kletsinan.Abstract;
using Kletsinan.DataAccessLayer;
using Kletsinan.Domains;
using Kletsinan.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Numerics;

namespace Kletsinan.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DbContextKletsinan _context;
        private readonly IRepository<Appointments, long> _repositoryAppo;
        private readonly IRepository<Doctors, long> _repositoryDoctor;
        private readonly IRepository<Patients, long> _repositoryPatient;

        public HomeController(ILogger<HomeController> logger, IRepository<Appointments, long> repositoryAppo, IRepository<Doctors, long> repositoryDoctor, IRepository<Patients, long> repositoryPatient, DbContextKletsinan context)
        {
            _logger = logger;
            _repositoryDoctor = repositoryDoctor;
            _repositoryPatient = repositoryPatient;
            _repositoryAppo = repositoryAppo;
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new IndexPageModel
            {
                AppointmentsCount = _repositoryAppo.GetCount(),
                DoctorsCount = _repositoryDoctor.GetCount(),
                PatientsCount = _repositoryPatient.GetCount()
            };


            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet]
        public IActionResult Doctors()
        {
            var model = _context.Doctors
                .Select(x => new DoctorModel
                {
                    DoctorId = x.DoctorsId,
                    FirstNameD = x.FirstNameD,
                    LastNameD = x.LastNameD,
                    Specialization = x.Specialization,
                    ImageUrl = x.ImageUrl
                })
                .ToList();

            return View(model);
        }

        [HttpGet]
        public IActionResult Patients()
        {
            var model = _context.Patients
                .OrderByDescending(x => x.PatientsId)
                .Take(50)
                .Select(x => new PatientPublicModel
                {
                    Id = x.PatientsId,
                    Name = x.FirstNameP + " " + x.LastNameP,
                    Gender = x.Gender
                })
                .ToList();

            return View(model);
        }
    }
}
