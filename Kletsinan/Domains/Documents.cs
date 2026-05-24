using Kletsinan.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kletsinan.Domains
{
    [Table("Documents")]
    public class Documents : MyEntity<long>
    {
        [Key]
        public long DocummentsId { get; set; }

        public override long GetId() => DocummentsId;

        public string DocumentType { get; set; }

        public string NameDoc { get; set; }

        public byte[] Content { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? PatientId { get; set; }
        public long? DoctorId { get; set; }
        public long? MedCardId { get; set; }

        [ForeignKey(nameof(PatientId))]
        public virtual Patients? Patients { get; set; }

        [ForeignKey(nameof(DoctorId))]
        public virtual Doctors? Doctors { get; set; }

        [ForeignKey(nameof(MedCardId))]
        public virtual MedCards? MedCards { get; set; }
    }
}
