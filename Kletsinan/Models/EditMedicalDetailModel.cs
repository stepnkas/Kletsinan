using Kletsinan.EnumModel;

namespace Kletsinan.Models
{
    public class EditMedicalDetailModel
    {
        public long MedRecDetId { get; set; }

        public long PatientId { get; set; }

        public RecordType Type { get; set; }

        public string Content { get; set; }
    }
}
