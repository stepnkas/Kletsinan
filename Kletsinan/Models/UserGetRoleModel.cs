using Mapster;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Kletsinan.Models
{
    public class UserGetRoleModel
    {
        public long DoctorsId { get; set; }

        public string FirstNameD { get; set; }
        public string LastNameD { get; set; }

        public string? Email { get; set; }

        public string? AppUserId { get; set; }

        [AdaptIgnore]
        public List<SelectListItem> Users { get; set; }

    }
}
