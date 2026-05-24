using Mapster;
using System.ComponentModel.DataAnnotations;

namespace Kletsinan.Models
{
    public class UserEditModel
    {
        [Display(Name = "Идентификатор юзера")]
        public string UserId { get; set; }


        [Display(Name = "Логин юзера")]
        public string UserName { get; set; }

        [Display(Name = "Электронная почта")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }


        [Display(Name = "Номер телефона")]
        [DataType(DataType.PhoneNumber)]
        public string? Phone { get; set; }

        [Display(Name = "Имя пользователя")]
        public string? Firstname { get; set; }

        [Display(Name = "Фамилия пользователя")]
        public string? Lastname { get; set; }

        [Display(Name = "Почтовый адрес")]
        public string? PostAddress { get; set; }


        [AdaptIgnore]
        public List<CheckBoxItemStringId> RolesList { get; set; }
    }
}
