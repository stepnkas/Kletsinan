using Kletsinan.Abstract;
using Kletsinan.EnumModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kletsinan.Domains
{
    [Table("MedicalTemplateItems")]
    public class MedicalTemplateItem : MyEntity<long>
    {
        [Key]
        public long MedTempItemId { get; set; }

        public override long GetId() => MedTempItemId;

        public long MedicalTemplateId { get; set; }

        [ForeignKey(nameof(MedicalTemplateId))]
        public virtual MedicalTemplate MedicalTemplate { get; set; }


        public RecordType Type { get; set; }

        public string Content { get; set; }
    }
}
