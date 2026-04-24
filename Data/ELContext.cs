using E_LEARNP.Models;
using E_LEARNP.Models.ViewModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace E_LEARNP.Data
{
    public class ELContext : DbContext
    {
        public ELContext(DbContextOptions<ELContext> options) : base(options)
        {
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseLazyLoadingProxies();
        //}
        public DbSet<stut>stuts{ get; set; }
        public DbSet<ok> oks { get; set; }
        public DbSet<Register_Student> Register_Students { get; set; }
        public DbSet<Form> StudentForms { get; set; }
        public DbSet<Questn> Questns { get; set; }
        public DbSet<Form> Forms { get; set; }
        public DbSet<StudentFormHistory> StudentFormHistories { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<ScheduledQuestion> ScheduledQuestions { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<TeacherSubject> TeacherSubjects { get; set; }
        public DbSet<ExamAttempt> ExamAttempts { get; set; }
        public DbSet<Score> Scores { get; set; }
        public DbSet<CAScore> CAScores { get; set; }
        public DbSet<SubJect> SubJects { get; set; }
        public DbSet<ContinuousAssessment> ContinuousAssessments { get; set; }
        public DbSet<CATitleDefinition>CATitleDefinitions { get; set; }
        public DbSet<TermSessionWeightConfig> TermSessionWeightConfigs { get; set; }
        public DbSet<Admin> Admins { get; set; }

        public DbSet<CBTWeightConfig> CBTWeightConfigs { get; set; }
        //public DbSet<GlobalMarkDistribution> GlobalMarkDistributions { get; set; }
        //public DbSet<ExamWeightConfig> ExamWeightConfigs { get; set; }
        //public DbSet<CBTComponent> CBTComponents { get; set; }
        public DbSet<Term> Terms { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<ExamType>ExamTypes { get; set; }
        public DbSet<AssessmentPolicy> AssessmentPolicies { get; set; }
        public DbSet<BroadsheetSubmission> BroadsheetSubmissions { get; set; }

        public DbSet<AssessmentPolicyExamType> AssessmentPolicyExamTypes { get; set; }
        public DbSet<AssessmentPolicyCAType> AssessmentPolicyCATypes { get; set; }
        public DbSet<StudentPhone> StudentPhones { get; set; }


        //public DbSet<SCHDU> SCHDUs { get; set; }
        //public DbSet<SUBJ> SUBJs { get; set; }

        //public DbSet<Examination> Examinations { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder
        //        .UseLazyLoadingProxies()
        //        .UseSqlServer("DefaultConnection");
        //}
        public DbSet<EssayExam> EssayExams { get; set; }
        public DbSet<EssayQuestion> EssayQuestions { get; set; }
        public DbSet<School> Schools { get; set; }
        public DbSet<SchoolSettings> SchoolSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique constraint on ExamId
            modelBuilder.Entity<EssayExam>()
                .HasIndex(e => e.ExamId)
                .IsUnique();

            // Relationship: one exam → many questions
            modelBuilder.Entity<EssayQuestion>()
                .HasOne(q => q.Exam)
                .WithMany(e => e.EssayQuestions)
                .HasForeignKey(q => q.ExamRefId);

            modelBuilder.Entity<Exam>()
                .HasMany(e => e.ScheduledQuestions)
                .WithOne(q => q.Exam)
                .HasForeignKey(q => q.ExamId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ExamAttempt>()
                .HasOne(ea => ea.Student)
                .WithMany()
                .HasForeignKey(ea => ea.StudentId);

       //     modelBuilder.Entity<School>()
       //.HasOne(s => s.Settings)
       //.WithOne(ss => ss.School)
       //.HasForeignKey<SchoolSettings>(ss => ss.SchoolId);

       //     modelBuilder.Entity<Register_Student>()
       //         .HasOne(s => s.School)
       //         .WithMany(sc => sc.Students)
       //         .HasForeignKey(s => s.SchoolId);






            // Seed ExamTypes
            modelBuilder.Entity<ExamType>().HasData(
                new ExamType { Id = 1, Name = "EXAM" },
                new ExamType { Id = 2, Name = "MIDTERM" },
                new ExamType { Id = 3, Name = "ISTTEST" },
                new ExamType { Id = 4, Name = "MOCK" },
                new ExamType { Id = 5, Name = "2ND TEST" }
            );

            
        }


    }
}
