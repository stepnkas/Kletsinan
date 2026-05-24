using System.ComponentModel.DataAnnotations;

namespace Kletsinan.Models
{
    public class ScheduleDoctorSimpleModel
    {
        public long ScheduleId { get; set; }

        public long DoctorId { get; set; }

        [Display(Name = "Имя доктора")]
        public string DoctorName { get; set; }
    }
}
