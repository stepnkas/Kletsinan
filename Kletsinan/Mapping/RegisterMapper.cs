using Kletsinan.Authorize;
using Kletsinan.Domains;
using Kletsinan.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace Kletsinan.Mapping
{
    public class RegisterMapper
    {
        public static void RegisterSettings()
        {
            TypeAdapterConfig.GlobalSettings
                .NewConfig<Appointments, AppointmentSimpleModel>()
                .Map(dst => dst.AppointmentId, src => src.AppointmentsId)
                .Map(dst => dst.Status, src => src.Status)
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<Patients, PatientSimpleModel>()
                .Map(x => x.PatientId, str => str.PatientsId)
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<Doctors, DoctorSimpleModel>()
                .Map(dst => dst.DoctorId, src => src.DoctorsId)
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<Diagnosis, DiagnosisSimpleModel>()
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<Documents, DocumentSimpleModel>()
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<ScheduleDoctor, ScheduleDoctorSimpleModel>()
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<TestResults, TestResultSimpleModel>()
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<MedicalRecord, MedicalRecordSimpleModel>()
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<MedCards, MedCardSimpleModel>()
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<Appointments, AppointmentsCreateModel>()
                .Map(dst => dst.FirstNameP, src => src.Patients.FirstNameP)
                .Map(dst => dst.LastNameP, src => src.Patients.LastNameP)
                .Map(dst => dst.MiddleNameP, src => src.Patients.MiddleNameP)
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<Doctors, AppointmentsCreateModel>()
                .Map(dst => dst.DoctorId, src => src.DoctorsId)
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<Patients, AppointmentsCreateModel>()
                .Map(dst => dst.PatientId, src => src.PatientsId)
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<Doctors, DoctorModel>()
                .Map(dst => dst.DoctorId, src => src.DoctorsId)
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<UserEditModel, AppUser>()
                .Ignore(x => x.Id)
                .Map(x => x.PhoneNumber, x => x.Phone);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<AppUser, UserSimpleModel>()
                .Map(x => x.UserId, x => x.Id)
                .RequireDestinationMemberSource(true);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<AppUser, UserEditModel>()
                .Map(x => x.UserId, x => x.Id)
                .Map(x => x.Phone, x => x.PhoneNumber)
                .RequireDestinationMemberSource(true);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<AppUser, UserGetRoleModel>()
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<Doctors, UserGetRoleModel>()
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<Appointments, AppointmentsModel>()
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<TestResults, TestResultsModel>()
                .Map(x => x.MedCardsId, x=> x.MedCardId)
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<ScheduleDoctor, CreateScheduleModel>()
                .Map(x => x.ScheduleId, x => x.ScheduleId)
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<MedicalRecordDetails, MedicalRecordDetailsModel>()
                .Map(x => x.MedRecDetId, x => x.MedRecDetId)
                .Map(x => x.TemplateId, x => x.TemplateId)
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<Diagnosis, DiagnosisNode>()
                .Map(x => x.Id, x => x.DiagnosisId)
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<ScheduleDoctor, TimeSlotModel>()
                .Map(x => x.ScheduleId, x => x.ScheduleId)
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig<TestResults, LabTest>
                .NewConfig()
                .Map(dest => dest.Name, src => src.TestName);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<TestResults, MedCards>()
                .Map(x => x.MedCardsId, src => src.MedCardId)
                .RequireDestinationMemberSource(false);

            TypeAdapterConfig.GlobalSettings
                .NewConfig<LabTest, Patients>()
                .Map(x => x.PatientsId, src => src.PatientId)
                .RequireDestinationMemberSource(false);

        }
    }
}
