using System.ComponentModel.DataAnnotations;

namespace Kletsinan.Models
{
    public class AppointmentSimpleModel
    {
        public long AppointmentId { get; set; }

        [Display(Name = "Дата приема")]
        public DateTime DataAppointment { get; set; }

        [Display(Name = "Имя пациента")]
        public string PatientName { get; set; }

        public string? Status { get; set; }

    }
}
