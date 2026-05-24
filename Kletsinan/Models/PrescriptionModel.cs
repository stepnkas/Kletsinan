namespace Kletsinan.Models
{
    public class PrescriptionModel
    {
        public long PrescriptionId { get; set; }

        public long? MedicationId { get; set; }

        public string MedicationName { get; set; }

        public string Dosage { get; set; }

        public string Frequency { get; set; }

        public string Duration { get; set; }

        public string? Comment { get; set; }
    }
}
