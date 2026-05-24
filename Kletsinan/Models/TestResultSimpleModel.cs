using System.ComponentModel.DataAnnotations;

namespace Kletsinan.Models
{
    public class TestResultSimpleModel
    {
        public long TestResultsId { get; set; }

        [Display(Name = "Дата появления результатов")]
        public DateTime DateResult { get; set; }
    }
}
