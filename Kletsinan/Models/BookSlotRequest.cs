namespace Kletsinan.Models
{
    public class BookSlotRequest
    {
        public long DoctorId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string PatientName { get; set; }
        public DateTime BookingDate { get; set; }
    }
}
