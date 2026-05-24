using Kletsinan.Abstract;
using Kletsinan.Authorize;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace Kletsinan.Domains
{
    [Table("Doctors")]
    public class Doctors : MyEntity<long>
    {
        [Key]
        public long DoctorsId { get; set; }

        public override long GetId() => DoctorsId;

        public string LastNameD { get; set; }

        public string FirstNameD { get; set; }

        public string? MiddleNameD { get; set; }

        public string Specialization {  get; set; }

        public string ImageUrl { get; set; }

        public string? AppUserId { get; set; } 

        public virtual AppUser? AppUser { get; set; }

        public virtual ICollection<Appointments> AppointmentsOfDoctors { get; set; }

        public virtual ICollection<Documents>? DocumentsOfDoctors { get; set; }

        public virtual ICollection<MedicalRecord> MedicalRecords { get; set; }

        public virtual ICollection<ScheduleDoctor>? ScheduleDoctor { get; set; }
    }
}
