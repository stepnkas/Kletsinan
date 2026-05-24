using Kletsinan.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;
using static System.Reflection.Metadata.BlobBuilder;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Kletsinan.Domains
{
    [Table("ScheduleDoctor")]
    public class ScheduleDoctor : MyEntity<long>
    {
        [Key]
        public long ScheduleId { get; set; }

        public override long GetId() => ScheduleId;

        [ForeignKey(nameof(Doctors))]
        public long DoctorId { get; set; }

        public virtual Doctors Doctor {  get; set; }

        public DayOfWeek DayOfWeek { get; set; }

        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public TimeSpan? LunchStart { get; set; }
        public TimeSpan? LunchEnd { get; set; }

        public int SlotDurationMinutes { get; set; } = 15;
    }
    
}
