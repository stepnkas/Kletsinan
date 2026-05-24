using System.ComponentModel.DataAnnotations;

namespace Kletsinan.Models
{
    public class DocumentSimpleModel
    {
        public long DocummentsId { get; set; }

        [Display(Name = "Тип документа")]
        public string DocumentType { get; set; }

        [Display(Name = "Название документа")]
        public string NameDoc { get; set; }
    }
}
