using Kletsinan.Domains;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Kletsinan.Models
{
    public class AppointmentsCreateModel
    {
        public long AppointmentsId { get; set; }

        [Required(ErrorMessage = "Введите имя")]
        [StringLength(100, ErrorMessage = "Максимум 100 символов")]
        public string FirstNameP { get; set; }

        [Required(ErrorMessage = "Введите фамилию")]
        [StringLength(100, ErrorMessage = "Максимум 100 символов")]
        public string LastNameP { get; set; }

        [StringLength(100, ErrorMessage = "Максимум 100 символов")]
        public string? MiddleNameP { get; set; }

        [Phone(ErrorMessage = "Введите корректный номер телефона")]
        [StringLength(30, ErrorMessage = "Максимум 30 символов")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Введите Email")]
        [StringLength(150, ErrorMessage = "Максимум 150 символов")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Выберите время")]
        public DateTime? SelectedTime { get; set; }

        [StringLength(20, ErrorMessage = "Максимум 20 символов")]
        public string? Gender { get; set; }

        [Required(ErrorMessage = "Выберите врача")]
        public long DoctorId { get; set; }

        public long PatientId { get; set; }

        [StringLength(2000, ErrorMessage = "Максимум 2000 символов")]
        public string? Complaint { get; set; }

        public List<SelectListItem> Doctors { get; set; }

        public List<Patients> Patient { get; set; }
    }
}
