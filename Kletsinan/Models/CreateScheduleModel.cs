using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Kletsinan.Models
{
    public class CreateScheduleModel
    {
        public long ScheduleId { get; set; }

        [Required(ErrorMessage = "Выберите врача")]
        public long DoctorId { get; set; }

        public List<SelectListItem> Doctors { get; set; } = new();

        public DayOfWeek DayOfWeek { get; set; }

        [Required(ErrorMessage = "Укажите время начала")]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "Укажите время окончания")]
        public TimeSpan EndTime { get; set; }
        public TimeSpan? LunchStart { get; set; }
        public TimeSpan? LunchEnd { get; set; }

        [Range(5, 180, ErrorMessage = "Длительность должна быть от 5 до 180 минут")]
        public int SlotDuration { get; set; } = 15;

        [Required(ErrorMessage = "Выберите хотя бы один день")]
        public List<DayOfWeek> SelectedDays { get; set; } = new();
    }
}
