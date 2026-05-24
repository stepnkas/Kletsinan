using Kletsinan.Domains;

namespace Kletsinan.Models
{
    public class DiagnosisNode
    {
        public long Id { get; set; }

        public Diagnosis Data { get; set; }
        public List<DiagnosisNode> Children { get; set; } = new();
        public bool IsExpanded { get; set; }
    }
}
