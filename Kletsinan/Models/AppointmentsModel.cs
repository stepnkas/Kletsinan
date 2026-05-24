using Kletsinan.Domains;
using System.ComponentModel.DataAnnotations;

namespace Kletsinan.Models
{
    public class AppointmentsModel
    {
        public long AppointmentsId { get; set; }

        public long MedicalRecordId { get; set; }

        [Required(ErrorMessage = "Укажите дату приёма")]
        public DateTime DataAppointment { get; set; }

        [StringLength(100, ErrorMessage = "Максимум 50 символов")]
        public string? Status { get; set; }

        public string Complaint { get; set; }

        public string FullNameP {  get; set; }

        public string FullNameD { get; set; }

        public List<TestResultsModel>? Tests { get; set; } = new();

        public bool NeedTest { get; set; }

        [StringLength(200, ErrorMessage = "Максимум 200 символов")]
        public string? TestName { get; set; }

        public List<MedicalRecordDetailsModel> Details { get; set; } = new();

        public long? PatientId { get; set; }

        public long? ServiceId { get; set; }

        [StringLength(200, ErrorMessage = "Максимум 200 символов")]
        public string? ServiceName { get; set; }

        public List<PrescriptionModel>? Prescriptions { get; set; } = new();
    }
}
