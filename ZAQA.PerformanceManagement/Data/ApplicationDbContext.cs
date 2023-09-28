using ZAQA.SHARED;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ZAQA.PerformanceManagement.Repositories;

namespace ZAQA.PerformanceManagement.Data
{
    /// <summary>
    /// 
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="options"></param>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelBuilder"></param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Appraisal_Arch>().HasNoKey();
        }

        /// <summary>
        /// 
        /// </summary>
        public DbSet<Appraisal_Arch> AppraisalArches { get; set; }
        public DbSet<Appraisal> Appraisals { get; set; }
        public DbSet<AppraisalPeriod> AppraisalPeriods { get; set; }
        public DbSet<AppraisalPeriod_Arch> AppraisalPeriodArches { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<EmployeeType> EmployeeTypes { get; set; }
        public DbSet<FeedbackRequest> FeedbackRequests { get; set; }
        public DbSet<FeedbackForm> FeedbackForms { get; set; }
        public DbSet<FeedbackRequest_Arch> FeedbackRequestArches { get; set; }
        public DbSet<Gender> Genders { get; set; }
        public DbSet<GradingScheme> GradingSchemes { get; set; }
        public DbSet<JobGrade> JobGrades { get; set; }
        public DbSet<JobTitle> JobTitles { get; set; }
        public DbSet<KeyPerformanceIndicator> KeyPerformanceIndicators { get; set; }
        public DbSet<KeyPerformanceIndicator_Arch> KeyPerformanceIndicatorArches { get; set; }
        public DbSet<KeyPerformanceIndicatorActivities> KeyPerformanceIndicatorActivities { get; set; }
        public DbSet<KeyPerformanceIndicatorActivities_Arch> KeyPerformanceIndicatorActivities_Arches { get; set; }
        public DbSet<Mail> Mails { get; set; }
        public DbSet<Mail_Arch> MailArches { get; set; }
        public DbSet<Meeting> Meetings { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<RoleModule> RoleModules { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<Settings> Settings { get; set; }
        public DbSet<Status> Statuses { get; set; }
        public DbSet<SystemLog> SystemLogs { get; set; }
        public DbSet<Template> Templates { get; set; }
        public DbSet<Template_Arch> TemplateArches { get; set; }
        public DbSet<TemplateCategory> TemplateCategories { get; set; }
        public DbSet<TemplateCategory_Arch> TemplateCategoryArches { get; set; }
        public DbSet<TemplateDetail> TemplateDetails { get; set; }
        public DbSet<TemplateDetail_Arch> TemplateDetailArches { get; set; }
        public DbSet<Town> Towns { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserAppraisal> UserAppraisals { get; set; }
        public DbSet<UserAppraisal_Arch> UserAppraisalArches { get; set; }
        public DbSet<UserKpi> UserKpis { get; set; }
        public DbSet<UserKpi_Arch> UserKpiArches { get; set; }
        public DbSet<UserLog> UserLogs { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<FinalAppraisal> FinalAppraisals { get; set; }
        public DbSet<SectionComments> SectionComments { get; set; }
        public DbSet<TrainingAndDevelopment> TrainingAndDevelopments { get; set; }
        public DbSet<FeedbackForms_Arch> FeedbackFormsArches { get; set; }
        public DbSet<Comment_Arch> CommentArches { get; set; }
        public DbSet<SectionComments_Arch> SectionCommentsArches { get; set; }
        public DbSet<TrainingAndDevelopment_Arch> TrainingAndDevelopmentArches { get; set; }
        public DbSet<FinalAppraisal_Arch> FinalAppraisalArches { get; set; }
    }
}
