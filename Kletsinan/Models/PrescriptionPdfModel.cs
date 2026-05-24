namespace Kletsinan.Models
{
    public class PrescriptionPdfModel
    {
        public string PatientName { get; set; }

        public string DoctorName { get; set; }

        public DateTime AppointmentDate { get; set; }

        public List<PrescriptionModel> Prescriptions { get; set; }
    }
}
