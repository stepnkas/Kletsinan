namespace Kletsinan.Models
{
    public class MedicalRecordSimpleModel
    {
        public long MedicalRecordId { get; set; }

        public string Anamnesis { get; set; }
        public string ObjectiveStatus { get; set; }
        public string Recommendations { get; set; }
        public string Treatment { get; set; }
    }
}
