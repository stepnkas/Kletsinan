using Kletsinan.Domains;

namespace Kletsinan.Models
{
    public class PatientHistoryViewModel
    {
        public long PatientId { get; set; }

        public string FullName { get; set; }

        public List<AppointmentHistoryModel> Appointments { get; set; }

        public List<TestResults> Tests { get; set; }
    }
}
