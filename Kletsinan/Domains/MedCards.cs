using Kletsinan.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kletsinan.Domains
{
    [Table("MedCards")]
    public class MedCards : MyEntity<long>
    {
        [Key]
        public long MedCardsId { get; set; }

        public override long GetId() => MedCardsId;

        public DateTime CreatedAt { get; set; }

        public long PatientId { get; set; }

        [ForeignKey(nameof(PatientId))]
        public virtual Patients Patients { get; set; }

        public virtual ICollection<MedicalRecord> MedicalRecordOfMedCards { get; set; }

        public virtual ICollection<Documents> DocumentsOfMedCard { get; set; }

        public virtual ICollection<TestResults> TestOfMedCards { get; set; }
    }
}
