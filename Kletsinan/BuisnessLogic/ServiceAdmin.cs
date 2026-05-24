using Kletsinan.Authorize;
using Kletsinan.DataAccessLayer;
using Kletsinan.Domains;
using Kletsinan.Models;
using MapsterMapper;
using Microsoft.AspNetCore.Identity;

namespace Kletsinan.BuisnessLogic
{
    public class ServiceAdmin
    {
        private readonly DbContextKletsinan _context;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public ServiceAdmin(DbContextKletsinan context, IMapper mapper, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _mapper = mapper;
            _roleManager = roleManager;
            _userManager = userManager;
        }
        public async Task<List<AppUser>> Search(string term)
        {
            var users = _userManager.Users.ToList();
            var result = new List<AppUser>();

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);

                if (roles.Contains(AuthConstants.Roles.Admin) || roles.Contains(AuthConstants.Roles.UserDef))
                    continue;

                bool isUsed = _context.Doctors.Any(d => d.AppUserId == u.Id);
                if (isUsed) continue;

                if (u.Email.Contains(term))
                {
                    result.Add(new AppUser
                    {
                        Id = u.Id,
                        Email = u.Email
                    });
                }
            }

            return result.Take(10).ToList();
        }
        public async Task<bool> IsAdmin(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var roles = await _userManager.GetRolesAsync(user);
            return roles.Contains(AuthConstants.Roles.Admin);
        }
        public async Task Bind(long doctorId, string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains(AuthConstants.Roles.Admin))
                throw new Exception("Нельзя привязать администратора");

            var doctor = _context.Doctors.Find(doctorId);
            doctor.AppUserId = userId;

            _context.SaveChanges();
        }

        public async Task Unbind(long doctorId)
        {
            var doctor = _context.Doctors.Find(doctorId);

            if (doctor?.AppUserId != null)
            {
                var isAdmin = await IsAdmin(doctor.AppUserId);
                if (isAdmin)
                    throw new Exception("Нельзя отвязать администратора");
            }

            doctor.AppUserId = null;
            _context.SaveChanges();
        }

        public AppUser? GetCurrent(long doctorId)
        {
            var doctor = _context.Doctors.Find(doctorId);

            if (doctor?.AppUserId == null)
                return null;

            var user = _userManager.Users
                .FirstOrDefault(x => x.Id == doctor.AppUserId);

            return new AppUser
            {
                Id = user.Id,
                Email = user.Email
            };
        }

        private void UploadDoctorImage(DoctorModel model)
        {
            if (model.FileImage != null)
            {
                string extension = Path.GetExtension(model.FileImage.FileName);

                string filename = Guid.NewGuid().ToString() + extension;

                model.ImageUrl = filename;

                string fullFilename = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "FileStorage",
                    "ImageDoctor",
                    filename);

                using (var stream = System.IO.File.Create(fullFilename))
                {
                    model.FileImage.CopyTo(stream);
                }
            }
        }

        private void FillDoctorProperties(Doctors entity, DoctorModel model)
        {
            _context.Entry(entity).CurrentValues.SetValues(model);

            if (model.FileImage != null)
            {
                UploadDoctorImage(model);
                entity.ImageUrl = model.ImageUrl;
            }

            _context.SaveChanges();
        }

        public void UpdateDoctor(DoctorModel model)
        {
            var entity = _context
                .Doctors
                .FirstOrDefault(p => p.DoctorsId == model.DoctorId);


            if (entity == null)
                throw new Exception("Doctor not found");

            FillDoctorProperties(entity, model);
        }
        public DoctorModel CreateDoctorEditModel()
        {
            var model = new DoctorModel();

            return model;
        }

        public void CreateDoctor(DoctorModel model)
        {
            var entity = new Doctors();
            _context.Doctors.Add(entity);
            FillDoctorProperties(entity, model);
        }

        public async Task<UserEditModel> GetUserEditModelAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var model = _mapper.Map<UserEditModel>(user);

            var roles = await _userManager.GetRolesAsync(user);
            var allRoles = _roleManager.Roles.ToList();

            var checkBoxList = new List<CheckBoxItemStringId>();
            foreach (var role in allRoles)
            {
                var checkBox = new CheckBoxItemStringId
                {
                    Id = role.Id,
                    Name = role.Name,
                    IsChecked = roles.Any(x => x == role.Name)
                };
                checkBoxList.Add(checkBox);
            }
            model.RolesList = checkBoxList;

            return model;
        }

        public async Task UpdateUserAsync(UserEditModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
                throw new Exception("User not found");

            user.Firstname = model.Firstname;
            user.Lastname = model.Lastname;
            //user.PhoneNumber = model.Phone;
            user.PostAddress = model.PostAddress;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                
            }

            var currentRolesList = await _userManager
                .GetRolesAsync(user);
            
            foreach (var roleName in currentRolesList)
            {
                if (model.RolesList.Any(x =>
                    x.Name == roleName && !x.IsChecked))
                {
                    await _userManager
                        .RemoveFromRoleAsync(user, roleName);
                }
            }

            
            foreach (var item in model
                .RolesList.Where(x => x.IsChecked))
            {
                if (!currentRolesList.Contains(item.Name))
                {
                    await _userManager
                        .AddToRoleAsync(user, item.Name);
                }
            }
        }
        public async Task<List<UserSimpleModel>> GetUserModelsAsync()
        {
            var users = _userManager
                .Users
                .ToList();

            var modelList = new List<UserSimpleModel>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                var model = _mapper.Map<UserSimpleModel>(user);
                model.RolesList = roles.ToList();
                modelList.Add(model);
            }

            return modelList;
        }
        public List<RoleSimpleModel> GetRoleModels()
        {
            return _roleManager.Roles
                .Select(x => _mapper.Map<RoleSimpleModel>(x))
                .ToList();
        }

        public async Task<RoleEditModel> GetRoleEditModelAsync(string roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role == null)
                throw new Exception($"Role '{roleId}' not found!");

            //var allPermissions = ClaimsHelper.GetAllPermissions();

            //var currentClaims = await _roleManager.GetClaimsAsync(role);

            //var checkBoxList = allPermissions.Select(x =>
            //new CheckBoxItemStringId
            //{
            //    Id = $"{x.ClaimType}.{x.ClaimValue}",
            //    Name = $"{x.ClaimType}.{x.ClaimValue}",
            //    IsChecked = currentClaims.Any(y => y.Value == x.ClaimValue)
            //}).ToList();

            var model = new RoleEditModel()
            {
                Id = roleId,
                Name = role.Name
            };
            //model.PermissionsList = checkBoxList;



            var allRoles = _roleManager
                .Roles
                .Where(x => x.Name != AuthConstants.Roles.UserDef)
                .ToList();
            var usersCheckBoxList = new List<CheckBoxItemStringId>();
            foreach (var r in allRoles)
            {
                var users = await _userManager
                    .GetUsersInRoleAsync(r.Name);

                bool isChecked = r.Name == role.Name;
                var list = users.Select(u => new CheckBoxItemStringId
                {
                    Id = u.Id,
                    Name = u.UserName,
                    IsChecked = isChecked
                }).ToList();
                usersCheckBoxList.AddRange(list);
            }

            model.UsersList = usersCheckBoxList;

            return model;
        }
    }
}
