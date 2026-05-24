using Kletsinan.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kletsinan.Domains
{
    [Table("Patients")]
    public class Patients : MyEntity<long>
    {
       [Key]
       public long PatientsId { get; set; }

        public override long GetId() => PatientsId;

        public string LastNameP { get; set; }
        
        public string FirstNameP { get; set; }

        public string? MiddleNameP { get; set; }

        public DateTime DateBirthP { get; set; }

        public string Gender { get; set; }

        public string? PhoneP { get; set; }

        public string EmailP { get; set; }

        public virtual ICollection<Appointments> AppointmentsOfPatients { get; set; }

        public virtual MedCards MedCard { get; set; }

        public virtual ICollection<Documents>? DocumentsOfPatients { get; set; }

        public virtual ICollection<TestResults> TestOfPatients { get; set; }

        public virtual ICollection<LabTest>? LabOfTests { get; set; }
    }
}
