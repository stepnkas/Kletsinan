using Kletsinan.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kletsinan.Domains
{
    [Table("LabTests")]
    public class LabTest : MyEntity<long>
    {
        [Key]
        public long LabTestId { get; set; }

        public override long GetId() => LabTestId;

        public string Name { get; set; }

        public long? ParentName { get; set; }

        public long? ParentId { get; set; } 

        [ForeignKey(nameof(ParentId))]
        public virtual LabTest Parent { get; set; }

        public virtual ICollection<LabTest> Children { get; set; }

        public long? PatientId { get; set; } 

        [ForeignKey(nameof(PatientId))]
        public virtual Patients? Patient { get; set; }

        public int Level { get; set; }

        public bool IsCategory { get; set; }
    }
}