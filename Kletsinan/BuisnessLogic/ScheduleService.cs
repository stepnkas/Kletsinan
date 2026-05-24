using Kletsinan.DataAccessLayer;
using Kletsinan.Domains;
using Kletsinan.Models;

namespace Kletsinan.BuisnessLogic
{
    public class ScheduleService
    {
        private readonly DbContextKletsinan _context;

        public ScheduleService(DbContextKletsinan context)
        {
            _context = context;
        }

        public List<TimeSlotModel> GetSlots(long doctorId, DateTime date)
        {
            var schedule = _context.ScheduleDoctor
        .FirstOrDefault(x => x.DoctorId == doctorId && x.DayOfWeek == date.DayOfWeek);

            if (schedule == null)
                return new();

            var appointments = _context.Appointments
                .Where(a => a.DoctorId == doctorId && a.DataAppointment.Date == date.Date)
                .ToList();

            var result = new List<TimeSlotModel>();

            var current = date.Date + schedule.StartTime;
            var end = date.Date + schedule.EndTime;

            while (current < end)
            {
                var slotEnd = current.AddMinutes(schedule.SlotDurationMinutes);

                bool overlapsLunch = false;

                if (schedule.LunchStart.HasValue && schedule.LunchEnd.HasValue)
                {
                    var lunchStart = date.Date + schedule.LunchStart.Value;
                    var lunchEnd = date.Date + schedule.LunchEnd.Value;

                    overlapsLunch = current < lunchEnd && slotEnd > lunchStart;
                }

                bool isBooked = appointments.Any(a => a.DataAppointment == current);

                if (!overlapsLunch)
                {
                    result.Add(new TimeSlotModel
                    {
                        Start = current,
                        End = slotEnd, 
                        isBooked = isBooked
                    });
                }

                current = slotEnd;
            }

            return result;
        }
        /*
        public List<TimeSlotModel> GetTimeSlots(long doctorId, DateTime date)
        {
            var schedule = _context.ScheduleDoctor
                .FirstOrDefault(x => x.DoctorId == doctorId && x.DayOfWeek == date.DayOfWeek);

            if (schedule == null) return new List<TimeSlotModel>();

            var appointments = _context.Appointments
                .Where(a => a.Doctors.DoctorsId == doctorId && a.DataAppointment.Date == date.Date)
                .ToList();

            var slots = new List<TimeSlotModel>();

            var current = date.Date + schedule.StartTime;
            var end = date.Date + schedule.EndTime;

            var lunchStart = date.Date.AddHours(13);
            var lunchEnd = date.Date.AddHours(14);

            while (current < end)
            {
                var slotEnd = current.AddMinutes(schedule.SlotDurationMinutes);

                bool overlapsLunch = schedule.LunchStart.HasValue &&
                                     schedule.LunchEnd.HasValue &&
                                     current < date.Date + schedule.LunchEnd &&
                                     slotEnd > date.Date + schedule.LunchStart;

                bool isBooked = appointments.Any(a => a.DataAppointment == current);

                if (!overlapsLunch)
                {
                    slots.Add(new TimeSlotModel
                    {
                        Start = current,
                        End = slotEnd,
                        isBooked = isBooked
                    });
                }

                current = slotEnd;
            }

            return slots;
        }
        */
        public void BookSlot(BookSlotRequest request)
        {
            var patient = _context.Patients
                .FirstOrDefault(p => p.EmailP == request.PatientName);

            if (patient == null)
            {
                patient = new Patients
                {
                    EmailP = request.PatientName,
                    FirstNameP = request.PatientName
                };
                _context.Patients.Add(patient);
                _context.SaveChanges();
            }

            var doctor = _context.Doctors.Find(request.DoctorId);

            var appointment = new Appointments
            {
                DataAppointment = request.StartTime,
                Status = "Запланирован",
                Patients = patient,
                Doctors = doctor
            };

            _context.Appointments.Add(appointment);
            _context.SaveChanges();
        }
    }
}
