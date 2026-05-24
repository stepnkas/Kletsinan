using Kletsinan.EnumModel;

namespace Kletsinan.Models
{
    public class MedicalRecordDetailsModel
    {
        public long MedRecDetId { get; set; }

        public RecordType Type { get; set; }
        public string Content { get; set; }
        public long? TemplateId { get; set; }
    }
}
