using Kletsinan.Abstract;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kletsinan.Domains
{
    [Table("Prescriptions")]
    public class Prescription : MyEntity<long>
    {
        public long PrescriptionId { get; set; }

        public override long GetId() => PrescriptionId;

        public long MedicalRecordId { get; set; }
        public long MedicationId { get; set; }


        public string Dosage { get; set; }

        public string Frequency { get; set; }

        public string Duration { get; set; }

        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;


        [ForeignKey(nameof(MedicalRecordId))]
        public virtual MedicalRecord MedicalRecord { get; set; }

        [ForeignKey(nameof(MedicationId))]
        public virtual Medications Medication { get; set; }
    }
}
