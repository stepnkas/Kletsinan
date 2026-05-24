using Kletsinan.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kletsinan.Domains
{
    [Table("Medications")]
    public class Medications : MyEntity<long>
    {
        [Key]
        public long MedicationId { get; set; }

        public override long GetId() => MedicationId;

        public string Name { get; set; }
    }
}
