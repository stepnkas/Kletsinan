using Kletsinan.Abstract;
using Kletsinan.Authorize;
using Kletsinan.BuisnessLogic;
using Kletsinan.DataAccessLayer;
using Kletsinan.Domains;
using Kletsinan.Models;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Numerics;
using static System.Net.Mime.MediaTypeNames;

namespace Kletsinan.Controllers
{
    [Authorize(Roles =AuthConstants.Roles.Admin)]
    public class AdminController : Controller
    {
        private readonly ServiceAdmin _contentAdmin;
        private readonly DbContextKletsinan _context;
        private readonly IRepository<Doctors, long> _repoDoctor;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public AdminController(ServiceAdmin contentAdmin, DbContextKletsinan context, IRepository<Doctors, long> repoDoctor, UserManager<AppUser> userManager, IMapper mapper)
        {
            _contentAdmin = contentAdmin;
            _context = context;
            _repoDoctor = repoDoctor;
            _userManager = userManager;
            _mapper = mapper;
        }

        public IActionResult CreateSchedule()
        {
            var model = new CreateScheduleModel
            {
                Doctors = _repoDoctor.GetAll()
            .Select(d => new SelectListItem
            {
                Value = d.DoctorsId.ToString(),
                Text = d.LastNameD + " " + d.FirstNameD
            }).ToList()
            };

            return View(model);
        }
        [HttpPost]
        public IActionResult CreateSchedule(CreateScheduleModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Doctors = _repoDoctor.GetAll()
                    .Select(d => new SelectListItem
                    {
                        Value = d.DoctorsId.ToString(),
                        Text = d.LastNameD + " " + d.FirstNameD
                    }).ToList();

                return View(model);
            }
            var oldSchedules = _context.ScheduleDoctor
                    .Where(x => x.DoctorId == model.DoctorId)
                    .ToList();

            if (oldSchedules.Any())
            {
                _context.ScheduleDoctor.RemoveRange(oldSchedules);
            }
            foreach (var day in model.SelectedDays)
            {
                var existing = _context.ScheduleDoctor
                    .FirstOrDefault(x => x.DoctorId == model.DoctorId && x.DayOfWeek == day);

                if (existing != null)
                {
                    existing.StartTime = model.StartTime;
                    existing.EndTime = model.EndTime;
                    existing.LunchStart = model.LunchStart;
                    existing.LunchEnd = model.LunchEnd;
                    existing.SlotDurationMinutes = model.SlotDuration;
                }
                else
                {
                    var schedule = new ScheduleDoctor
                    {
                        DoctorId = model.DoctorId,
                        DayOfWeek = day,
                        StartTime = model.StartTime,
                        EndTime = model.EndTime,
                        LunchStart = model.LunchStart,
                        LunchEnd = model.LunchEnd,
                        SlotDurationMinutes = model.SlotDuration
                    };

                    _context.ScheduleDoctor.Add(schedule);
                }
            }
            
            _context.SaveChanges();

            return RedirectToAction("Index", "Home");
        }
        public IActionResult CreateDoctorView()
        {
            var model = new DoctorModel();

            return View(nameof(EditDoctorView), model);
        }
        public IActionResult EditDoctorView(long doctorId)
        {
            var doctorModel = _repoDoctor
                .Read(doctorId)
                .Adapt<DoctorModel>();

            return View(doctorModel);
        }
        [HttpPost]
        public IActionResult EditDoctorView(DoctorModel model)
        {
            if (ModelState.IsValid)
            {
                var entity = _mapper.Map<Doctors>(model);

                if (model.DoctorId == 0)
                    _contentAdmin.CreateDoctor(model);
                else
                    _contentAdmin.UpdateDoctor(model);

                string url = Url.Action(nameof(AdminDoctorsView), "Admin");

                return Redirect(url);
            }
            return View(model);
        }
        public IActionResult AdminDoctorsView()
        {
            var doctor = _repoDoctor.GetAll().ProjectToType<DoctorSimpleModel>().ToList();

            return View(doctor);
        }

        
        public async Task<IActionResult> RemoveUserView(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction(nameof(Index));

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return RedirectToAction(nameof(Index));

            var roles = await _userManager.GetRolesAsync(user);

            var model = new UserSimpleModel
            {
                UserId = user.Id,
                UserName = user.UserName,
                RolesList = roles.ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveUserConfirmed(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return RedirectToAction(nameof(Index));

            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains(AuthConstants.Roles.Admin))
            {
                ModelState.AddModelError("", "Нельзя удалить администратора");
                return RedirectToAction(nameof(Index));
            }

            if (User.Identity.Name == user.UserName)
            {
                ModelState.AddModelError("", "Нельзя удалить самого себя");
                return RedirectToAction(nameof(Index));
            }

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Ошибка удаления пользователя");
            }
            return RedirectToAction(nameof(Index));
        }


        public IActionResult ManageRolesView()
        {
            var modelList = _contentAdmin
                .GetRoleModels();

            return View(modelList);
        }
        public async Task<IActionResult> ManageUsersView()
        {
            var modelList = await _contentAdmin
                .GetUserModelsAsync();

            return View(modelList);
        }
        public async Task<IActionResult> EditRoleView(string roleId)
        {
            var model = await _contentAdmin
                .GetRoleEditModelAsync(roleId);

            return View(model);
        }

        public async Task<IActionResult> EditUserView(string userId)
        {
            var model = await _contentAdmin
                .GetUserEditModelAsync(userId);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditUserView(UserEditModel model)
        {
            if (ModelState.IsValid)
            {
                await _contentAdmin.UpdateUserAsync(model);

                string url = Url.Action("Index", "Admin");
                return Redirect(url);
            }

            return View(model);
        }
        
        public IActionResult EditUserGetRoleView(long doctorId)
        {
            var doctorModel = _repoDoctor
                .Read(doctorId)
                .Adapt<UserGetRoleModel>();

            var users = _userManager.Users
                .Where(u => !_context.Doctors.Any(d => d.AppUserId == u.Id))
                .Select(u => new SelectListItem
                {
                    Value = u.Id,
                    Text = u.Email
                }).ToList();

            var currentUser = _userManager.Users
                .FirstOrDefault(u => u.Id == doctorModel.AppUserId);

            var model = new UserGetRoleModel
            {
                DoctorsId = doctorModel.DoctorsId,
                FirstNameD = doctorModel.FirstNameD,
                LastNameD = doctorModel.LastNameD,
                Email = currentUser?.Email,
                AppUserId = doctorModel.AppUserId,
                Users = users
            };

            return View(model);
        }
        [HttpPost]
        public IActionResult EditUserGetRoleView(UserGetRoleModel model)
        {
            var doctor = _repoDoctor.Read(model.DoctorsId).Adapt<UserGetRoleModel>();

            doctor.FirstNameD = model.FirstNameD;
            doctor.LastNameD = model.LastNameD;
            doctor.Email = model.Email;
            doctor.AppUserId = model.AppUserId;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
       

        public IActionResult Index()
        {
            return View();
        }
    }
}
