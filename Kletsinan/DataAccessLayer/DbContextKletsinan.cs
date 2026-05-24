using Kletsinan.Authorize;
using Kletsinan.Domains;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace Kletsinan.DataAccessLayer
{
    public class DbContextKletsinan : IdentityDbContext<AppUser, IdentityRole, string>
    {
        public DbSet<TestResults> TestResults { get; set; }

        public DbSet<ScheduleDoctor> ScheduleDoctor { get; set; }

        public DbSet<Documents> Documents { get; set; }

        public DbSet<MedCards> MedCards { get; set; }

        public DbSet<Appointments> Appointments { get; set; }

        public DbSet<Patients> Patients { get; set; }

        public DbSet<Diagnosis> Diagnosis { get; set; }

        public DbSet<Doctors> Doctors { get; set; }

        public DbSet<MedicalRecord> MedicalRecord { get; set; }

        public DbSet<MedicalRecordDetails> MedicalRecordDetails { get; set; }

        public DbSet<MedicalTemplate> MedicalTemplates { get; set; }

        public DbSet<MedicalTemplateItem> MedicalTemplatesItem { get; set; }

        public DbSet<MedicalRecordDiagnosis> MedicalRecordDiagnosis { get; set; }

        public DbSet<Prescription> Prescription { get; set; }

        public DbSet<Service> Service { get; set; }

        public DbSet<LabTest> LabTest { get; set; }

        public DbSet<ServiceAppointment> ServiceAppointment { get; set; }

        public DbSet<Medications> Medications { get; set; }

        public DbContextKletsinan(DbContextOptions options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); 

            modelBuilder.Entity<MedicalRecord>()
                .HasOne(m => m.Doctor)
                .WithMany(d => d.MedicalRecords)
                .HasForeignKey(m => m.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MedicalRecord>()
                .HasOne(m => m.MedCard)
                .WithMany(c => c.MedicalRecordOfMedCards)
                .HasForeignKey(m => m.MedCardId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MedicalRecord>()
                .HasOne(m => m.Appointment)
                .WithOne(a => a.MedicalRecord)
                .HasForeignKey<MedicalRecord>(m => m.AppointmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TestResults>()
                .HasOne(t => t.Patients)
                .WithMany(p => p.TestOfPatients)
                .HasForeignKey(t => t.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TestResults>()
                .HasOne(t => t.MedCards)
                .WithMany(m => m.TestOfMedCards)
                .HasForeignKey(t => t.MedCardId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Doctors>()
                .HasOne(d => d.AppUser)
                .WithOne(u => u.Doctor)
                .HasForeignKey<Doctors>(d => d.AppUserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Doctors>()
                .HasIndex(d => d.AppUserId)
                .IsUnique();

            modelBuilder.Entity<MedicalRecordDiagnosis>()
                .HasKey(x => new { x.MedicalRecordId, x.DiagnosisId });

            modelBuilder.Entity<MedicalRecordDiagnosis>()
                .HasOne(x => x.MedicalRecord)
                .WithMany(x => x.Diagnoses)
                .HasForeignKey(x => x.MedicalRecordId);

            modelBuilder.Entity<MedicalRecordDiagnosis>()
                .HasOne(x => x.Diagnosis)
                .WithMany(x => x.MedicalRecord)
                .HasForeignKey(x => x.DiagnosisId);

            modelBuilder.Entity<ScheduleDoctor>()
                .HasOne(s => s.Doctor)
                .WithMany(d => d.ScheduleDoctor)
                .HasForeignKey(s => s.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MedicalRecordDetails>()
                .HasIndex(x => new { x.MedicalRecordId, x.Type })
                .IsUnique();
        }
    }
}
