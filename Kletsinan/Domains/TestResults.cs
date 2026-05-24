using Kletsinan.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kletsinan.Domains
{
    [Table("TestResults")]
    public class TestResults : MyEntity<long>
    {
        [Key]
        public long TestResultsId {  get; set; }

        public override long GetId() => TestResultsId;

        public string? TestName {  get; set; }

        public string? ResultValue { get; set; }

        public DateTime? DateResult { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? LabTestId { get; set; }
        public long PatientId { get; set; }
        public long MedCardId { get; set; }
        public long? MedicalRecordId { get; set; }

        [ForeignKey(nameof(MedicalRecordId))]
        public virtual MedicalRecord? MedicalRecord { get; set; }

        [ForeignKey(nameof(LabTestId))]
        public virtual LabTest LabTest { get; set; }

        [ForeignKey(nameof(PatientId))]
        public virtual Patients Patients { get; set; }

        [ForeignKey(nameof(MedCardId))]
        public virtual MedCards MedCards { get; set; }
    }
}