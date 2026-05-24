using Mapster;
using System.ComponentModel.DataAnnotations;

namespace Kletsinan.Models
{
    public class UserSimpleModel
    {
        [Display(Name = "Идентификатор юзера")]
        public string UserId { get; set; }


        [Display(Name = "Логин юзера")]
        public string UserName { get; set; }


        [Display(Name = "Роли")]
        [AdaptIgnore]
        public List<string> RolesList { get; set; }
    }
}
