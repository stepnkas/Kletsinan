using System.ComponentModel.DataAnnotations;

namespace Kletsinan.Models
{
    public class TestResultsModel
    {
        public long TestResultsId { get; set; }

        public string? TestName { get; set; }

        [StringLength(5000, ErrorMessage = "Максимум 5000 символов")]
        public string? ResultValue { get; set; }

        public DateTime? DateResult { get; set; }

        public string Status { get; set; }

        public long MedCardsId { get; set; }

        public long PatientId { get; set; }

        public long AppointmentId { get; set; }
    }
}
