using Kletsinan.Abstract;
using Kletsinan.DataAccessLayer;
using Kletsinan.Domains;
using Kletsinan.Models;
using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace Kletsinan.Controllers
{
    public class AppointmentsController : Controller
    {
        //private readonly DbContextKletsinan _context;
        private readonly IRepository<Appointments, long> _repoAppo;
        private readonly IRepository<Doctors, long> _repoDoctor;
        private readonly IRepository<Patients, long> _repoPatient;
        private readonly IMapper _mapper;
        private readonly DbContextKletsinan _context;

        public AppointmentsController(IRepository<Appointments, long> repoAppo, IRepository<Doctors, long> repoDoctor, IRepository<Patients, long> repoPatient, IMapper mapper, DbContextKletsinan context)
        {
            _repoAppo = repoAppo;
            _repoDoctor = repoDoctor;
            _repoPatient = repoPatient;
            _mapper = mapper;
            _context = context;
        }

        // GET: AppointmentsController
        public IActionResult Index()
        {
            return View();
        }

        public ActionResult Details(int id)
        {
            return View();
        }

        public IActionResult CreateAppointmentView()
        {
            var model = new AppointmentsCreateModel
            {
                Doctors = _repoDoctor.GetAll()
                .Where(x => x.Specialization == "Терапевт")
                .Select(d => new SelectListItem
            {
                Value = d.DoctorsId.ToString(),
                Text = d.LastNameD + " " + d.FirstNameD
            }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult CreateAppointmentView(AppointmentsCreateModel model)
        {
            if (ModelState.IsValid)
            {
                model.Doctors = _repoDoctor.GetAll()
                    .Where(x => x.Specialization == "Терапевт")
                    .Select(d => new SelectListItem
                    {
                        Value = d.DoctorsId.ToString(),
                        Text = d.LastNameD + " " + d.FirstNameD
                    }).ToList();

                return View(model);
            }

            if (model.SelectedTime == null)
            {
                ModelState.AddModelError("", "Выберите время");

                model.Doctors = _repoDoctor.GetAll()
                    .Where(x => x.Specialization == "Терапевт")
                    .Select(d => new SelectListItem
                    {
                        Value = d.DoctorsId.ToString(),
                        Text = d.LastNameD + " " + d.FirstNameD
                    }).ToList();

                return View(model);
            }

            var doctor = _context.Doctors
                .FirstOrDefault(d =>
                    d.DoctorsId == model.DoctorId &&
                    d.Specialization == "Терапевт" &&
                    d.AppUserId != null);

            if (doctor == null)
            {
                ModelState.AddModelError("", "Некорректный врач");

                model.Doctors = _repoDoctor.GetAll()
                    .Where(x => x.Specialization == "Терапевт")
                    .Select(d => new SelectListItem
                    {
                        Value = d.DoctorsId.ToString(),
                        Text = d.LastNameD + " " + d.FirstNameD
                    }).ToList();

                return View(model);
            }

            bool alreadyBooked = _context.Appointments.Any(a =>
                a.Doctors.DoctorsId == model.DoctorId &&
                a.DataAppointment == model.SelectedTime.Value);

            if (alreadyBooked)
            {
                ModelState.AddModelError("", "Это время уже занято");

                model.Doctors = _repoDoctor.GetAll()
                    .Where(x => x.Specialization == "Терапевт")
                    .Select(d => new SelectListItem
                    {
                        Value = d.DoctorsId.ToString(),
                        Text = d.LastNameD + " " + d.FirstNameD
                    }).ToList();

                return View(model);
            }
            var patient = model.Patient = _repoPatient.GetAll().Where(p => p.EmailP == model.Email).ToList();


            if (patient == null || patient.Count == 0)
            {
                var Newpatient = new Patients
                {
                    FirstNameP = model.FirstNameP,
                    LastNameP = model.LastNameP,
                    MiddleNameP = model.MiddleNameP,
                    PhoneP = model.Phone,
                    EmailP = model.Email,
                    DateBirthP = DateTime.Now,
                    Gender = model.Gender = "не указали"
                };

                _context.Patients.Add(Newpatient);

                var appointment = new Appointments
                {
                    DataAppointment = model.SelectedTime.Value,
                    Complaint = model.Complaint,
                    Status = "Запланирован",
                    Patients = Newpatient,
                    Doctors = doctor
                };

                _context.Appointments.Add(appointment);
                _context.SaveChanges();
            }
            else
            {
                var patient1 = _context.Patients
                    .FirstOrDefault(p => p.EmailP == model.Email);

                var appointment = new Appointments
                {
                    DataAppointment = model.SelectedTime.Value,
                    Complaint = model.Complaint,
                    Status = "Запланирован",
                    Patients = patient1,
                    Doctors = doctor
                };
                _context.Appointments.Add(appointment);
                _context.SaveChanges();
            }
            
            _context.SaveChanges();

            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AppointmentsController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AppointmentsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AppointmentsController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AppointmentsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
