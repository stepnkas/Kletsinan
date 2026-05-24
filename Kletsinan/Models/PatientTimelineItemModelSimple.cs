namespace Kletsinan.Models
{
    public class PatientTimelineItemModelSimple
    {
        public long PatientId { get; set; }

        public string FullName { get; set; }

        public List<PatientTimelineItemModel> Items { get; set; }
    }
}
