using System.ComponentModel.DataAnnotations;

namespace Kletsinan.Models
{
    public class PatientSimpleModel
    {
        public long PatientId { get; set; }

        [Display(Name = "Фамилия")]
        public string LastNameP { get; set; }

        [Display(Name = "Имя")]
        public string FirstNameP { get; set; }

        [Display(Name = "Эл. почта")]
        public string EmailP { get; set; }

        [Display(Name = "Возраст")]
        public string Age { get; set; }
    }
}
