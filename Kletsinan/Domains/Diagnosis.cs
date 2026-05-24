using Kletsinan.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kletsinan.Domains
{
    [Table("Diagnosis")]
    public class Diagnosis : MyEntity<long>
    {
        [Key]
        public long DiagnosisId { get; set; }

        public override long GetId() => DiagnosisId;

        public string Code { get; set; } //код диагноза в МКБ-10 (A00, A00.1)

        public string Name { get; set; }

        public string? ParentCode { get; set; } // A00 → родитель
        public int Level { get; set; } // уровень (0-3)

        public virtual ICollection<MedicalRecordDiagnosis> MedicalRecord { get; set; }
    }
}
