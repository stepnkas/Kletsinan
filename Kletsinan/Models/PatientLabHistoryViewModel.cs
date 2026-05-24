using Kletsinan.Domains;

namespace Kletsinan.Models
{
    public class PatientLabHistoryViewModel
    {
        public long PatientId { get; set; }

        public string FullName { get; set; }

        public List<TestResults> Tests { get; set; }
    }
}
