using Kletsinan.Abstract;
using Kletsinan.EnumModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kletsinan.Domains
{
    [Table("MedicalRecordDetails")]
    public class MedicalRecordDetails : MyEntity<long>
    {
        [Key]
        public long MedRecDetId { get; set; }

        public override long GetId() => MedRecDetId;

        public long? TemplateId { get; set; }
        public long MedicalRecordId { get; set; }


        [ForeignKey(nameof(MedicalRecordId))]
        public virtual MedicalRecord MedicalRecord { get; set; }

        [ForeignKey(nameof(TemplateId))]
        public virtual MedicalTemplate? Template { get; set; }


        public RecordType Type { get; set; }
        public string Content { get; set; }
    }
}
