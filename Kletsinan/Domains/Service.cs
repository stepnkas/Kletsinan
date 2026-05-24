using Kletsinan.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kletsinan.Domains
{
    [Table("Services")]
    public class Service : MyEntity<long>
    {
        [Key]
        public long ServiceId { get; set; }

        public override long GetId() => ServiceId;

        public string Name { get; set; }
    }
}
