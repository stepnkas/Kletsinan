namespace Kletsinan.Models
{
    public class MedicalRecordCardModel
    {
        public long MedicalRecordId { get; set; }

        public DateTime CreatedAt { get; set; }

        public string DoctorName { get; set; }

        public string Complaints { get; set; }

        public List<string> Diagnoses { get; set; } = new();

        public List<MedicalRecordDetailsModel> Details { get; set; } = new();
    }
}
