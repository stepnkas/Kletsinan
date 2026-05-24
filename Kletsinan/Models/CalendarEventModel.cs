namespace Kletsinan.Models
{
    public class CalendarEventModel
    {
        public string Title { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string Color { get; set; }
        public long AppointmentId { get; set; }
    }
}
