using Kletsinan.Abstract;
using Kletsinan.Domains;
using Microsoft.EntityFrameworkCore;

namespace Kletsinan.BuisnessLogic
{
    public class PatientService
    {
        private readonly IRepository<Appointments, long> _appoRepo;
        private readonly IRepository<LabTest, long> _labRepo;
        private readonly IRepository<TestResults, long> _testRepo;

        public PatientService(IRepository<Appointments, long> appoRepo, IRepository<LabTest, long> labRepo, IRepository<TestResults, long> testRepo)
        {
            _appoRepo = appoRepo;
            _labRepo = labRepo;
            _testRepo = testRepo;
        }

        public string GetNameByAppointment(long id)
        {
            var appo = _appoRepo.GetAdvanced(_appoRepo.FromDbSet(), a => a.Patients)
                                .FirstOrDefault(x => x.AppointmentsId == id);

            return FormatName(appo?.Patients);
        }

        public string GetNameByTestResult(long id)
        {
            var result = _testRepo.GetAdvanced(_testRepo.FromDbSet(), r => r.Patients)
                                 .FirstOrDefault(x => x.TestResultsId == id);

            return $"{result.Patients.FirstNameP}_{result.Patients.LastNameP}";
        }

        private string FormatName(Patients? p)
        {
            if (p == null) return "Unknown_Patient";
            return $"{p.FirstNameP}_{p.LastNameP}";
        }
    }
}
