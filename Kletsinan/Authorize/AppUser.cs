using Kletsinan.Domains;
using Microsoft.AspNetCore.Identity;

namespace Kletsinan.Authorize
{
    public class AppUser : IdentityUser
    {
        public bool IsBuyer { get; set; }

        public string? Firstname { get; set; }

        public string? Lastname { get; set; }

        public string? PostAddress { get; set; }

        public virtual Doctors? Doctor { get; set; }
    }
}
