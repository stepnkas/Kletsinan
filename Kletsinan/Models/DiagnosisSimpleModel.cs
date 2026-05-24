using System.ComponentModel.DataAnnotations;

namespace Kletsinan.Models
{
    public class DiagnosisSimpleModel
    {
        public long DiagnosisId { get; set; }

        [Display(Name = "Код в МКБ-10")]
        public string Code { get; set; }

        [Display(Name = "Название диагноза")]
        public string Name { get; set; }
    }
}
