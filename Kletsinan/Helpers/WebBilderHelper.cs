using Kletsinan.Abstract;
using Kletsinan.DataAccessLayer;
using Kletsinan.Domains;
using Microsoft.EntityFrameworkCore;


namespace Kletsinan.Helpers
{
    public static class WebBilderHelper
    {
        public static void DbSeedWithScope(this IApplicationBuilder app)
        {
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var container = scope.ServiceProvider;

                var seeder = container.GetService<DataSeeder>();
                seeder?.Seed(container);
            }
        }

        private static void AddRepository<T>(IServiceCollection services)
            where T : MyEntity<long>
        {
            services.AddTransient<IRepository<T, long>, RepositoryGenericSql<T, long>>();
        }

        public static void SetupRepository(this WebApplicationBuilder builder)
        {
            var section = builder.Configuration.GetSection("RepositoryType");

            if (section.Value == "Sql")
            {
                var connectionString = builder
                    .Configuration
                    .GetConnectionString("DefaultConnection") ??
                    throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

                builder.Services.AddDbContext<DbContextKletsinan>(options => options.UseSqlServer(connectionString));

                builder.Services.AddScoped<DbContextKletsinan>();

                AddRepository<Doctors>(builder.Services);
                AddRepository<Patients>(builder.Services);
                AddRepository<MedCards>(builder.Services);
                AddRepository<Appointments>(builder.Services);
                AddRepository<Diagnosis>(builder.Services);
                AddRepository<Documents>(builder.Services);
                AddRepository<ScheduleDoctor>(builder.Services);
                AddRepository<TestResults>(builder.Services);
                AddRepository<MedicalRecord>(builder.Services);
                AddRepository<MedicalRecordDetails>(builder.Services);
                AddRepository<MedicalTemplate>(builder.Services);
                AddRepository<MedicalTemplateItem>(builder.Services);
                AddRepository<Prescription>(builder.Services);
                AddRepository<Service>(builder.Services);
                AddRepository<LabTest>(builder.Services);
                AddRepository<ServiceAppointment>(builder.Services);
                AddRepository<Medications>(builder.Services);
            }
            else
            {
                throw new Exception("Not supported repository type!");
            }
        }
    }
}
