namespace Kletsinan.Domains
{
    public class MedicalRecordDiagnosis
    {
        public long Id { get; set; }

        public long MedicalRecordId { get; set; }
        public virtual MedicalRecord MedicalRecord { get; set; }

        public long DiagnosisId { get; set; }
        public virtual Diagnosis Diagnosis { get; set; }
    }
}
