namespace Kletsinan.Models
{
    public class PatientTimelineItemModel
    {
        public DateTime Date { get; set; }

        public string Type { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public long? AppointmentId { get; set; }

        public long? MedicalRecordId { get; set; }
    }
}
