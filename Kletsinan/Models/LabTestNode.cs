using Kletsinan.Domains;

namespace Kletsinan.Models
{
    public class LabTestNode
    {
        public LabTest Data { get; set; }
        public List<LabTestNode> Children { get; set; } = new();
        public bool IsExpanded { get; set; }
    }
}
