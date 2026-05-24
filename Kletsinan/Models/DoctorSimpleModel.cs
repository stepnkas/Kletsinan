using System.ComponentModel.DataAnnotations;

namespace Kletsinan.Models
{
    public class DoctorSimpleModel
    {
        public long DoctorId { get; set; }

        [Display(Name = "Фамилия")]
        public string FirstNameD { get; set; }

        [Display(Name = "Фамилия")]
        public string LastNameD { get; set; }

        [Display(Name ="Специализация")]
        public string Specialization { get; set; }
    }
}
