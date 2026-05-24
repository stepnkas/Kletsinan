namespace Kletsinan.Models
{
    public class TimeSlotModel
    {
        public long ScheduleId { get; set; }

        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public bool isBooked { get; set; }

        public long DoctorId { get; set; }
        public DateTime? SelectedTime { get; set; }
    }
}
