using Kletsinan.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kletsinan.Domains
{
    [Table("ServiceAppointments")]
    public class ServiceAppointment : MyEntity<long>
    {
        [Key]
        public long ServiceAppoId { get; set; }

        public override long GetId() => ServiceAppoId;

        public long ServiceId { get; set; }

        [ForeignKey(nameof(ServiceId))]
        public virtual Service Service { get; set; }

        public long PatientId { get; set; }
        public long DoctorId { get; set; } // тот кто назанчил
        public long? MedicalRecordId { get; set; }
        public long? TargetDoctorId { get; set; } // тот кто выполняет

        public long? ScheduleDoctorId { get; set; }

        [ForeignKey(nameof(ScheduleDoctorId))]
        public virtual ScheduleDoctor ScheduleDoctor { get; set; }

        public string Status { get; set; }

        public DateTime StartDate { get; set; }  
        public DateTime EndDate { get; set; }
    }
}
