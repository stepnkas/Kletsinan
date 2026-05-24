using Kletsinan.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kletsinan.Domains
{
    [Table("MedicalTemplates")]
    public class MedicalTemplate : MyEntity<long>
    {
        [Key]
        public long MedTempId { get; set; }
        public override long GetId() => MedTempId;

        public string Name { get; set; }
        public string Shortcut { get; set; }

        public virtual ICollection<MedicalTemplateItem> Items { get; set; }
    }
}
