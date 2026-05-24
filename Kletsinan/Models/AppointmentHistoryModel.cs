namespace Kletsinan.Models
{
    public class AppointmentHistoryModel
    {
        public long AppointmentId { get; set; }

        public DateTime DateAppointment { get; set; }

        public string DoctorName { get; set; }

        public string Complaint { get; set; }

        public string Status { get; set; }

        public List<MedicalRecordDetailsModel> Details { get; set; }

        public List<PrescriptionViewModel>? Prescriptions { get; set; } = new();
    }
}
