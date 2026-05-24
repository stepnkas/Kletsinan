using Kletsinan.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kletsinan.Domains
{
    [Table("Appointments")]
    public class Appointments : MyEntity<long>
    {
        [Key]
        public long AppointmentsId { get; set; }

        public override long GetId() => AppointmentsId;

        public DateTime DataAppointment {  get; set; }

        public string? Status { get; set; }

        public string Complaint { get; set; }

        public long PatientId { get; set; }
        public long DoctorId { get; set; }
        public long? ServiceId { get; set; }


        [ForeignKey(nameof(ServiceId))]
        public Service Service { get; set; }

        [ForeignKey(nameof(PatientId))]
        public virtual Patients Patients { get; set; }

        [ForeignKey(nameof(DoctorId))]
        public virtual Doctors Doctors { get; set; }

        public long? SourceMedicalRecordId { get; set; }

        public virtual MedicalRecord MedicalRecord { get; set; }
    }
}
