using Kletsinan.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace Kletsinan.Domains
{
    [Table("MedicalRecord")]
    public class MedicalRecord : MyEntity<long>
    {
        [Key]
        public long MedicalRecordId { get; set; }

        public override long GetId() => MedicalRecordId;

        public string Complaints { get; set; }          
        
        public DateTime CreatedAt { get; set; }

        public long DoctorId { get; set; }
        public long MedCardId { get; set; }
        public long AppointmentId { get; set; }


        [ForeignKey(nameof(MedCardId))]
        public virtual MedCards MedCard { get; set; }

        [ForeignKey(nameof(DoctorId))]
        public virtual Doctors Doctor { get; set; }

        [ForeignKey(nameof(AppointmentId))]
        public virtual Appointments Appointment { get; set; }

        public virtual ICollection<MedicalRecordDiagnosis> Diagnoses { get; set; }
        public virtual ICollection<MedicalRecordDetails> Details { get; set; }
    }
}
