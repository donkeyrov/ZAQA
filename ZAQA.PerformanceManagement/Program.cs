using Microsoft.EntityFrameworkCore;
using ZAQA.PerformanceManagement.Data;
using Microsoft.Extensions;
using ZAQA.PerformanceManagement;
using ZAQA.PerformanceManagement.Repositories;
using Syncfusion.Blazor;
using Blazored.SessionStorage;
using System.Net;
using Blazored.Toast;
using Syncfusion.Blazor.Popups;

IConfiguration configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        configuration.GetConnectionString("DefaultConnection")), ServiceLifetime.Transient);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddFluentEmail(configuration.GetSection("MailSettings").GetValue<string>("frommail"))
    .AddRazorRenderer()
    .AddSmtpSender(new System.Net.Mail.SmtpClient
        {
            EnableSsl = bool.Parse(configuration.GetSection("MailSettings").GetValue<string>("ssl")),
            Host = configuration.GetSection("MailSettings").GetValue<string>("host"),
            Port = configuration.GetSection("MailSettings").GetValue<int>("port"),
            Credentials = new NetworkCredential(configuration.GetSection("MailSettings").GetValue<string>("username"), configuration.GetSection("MailSettings").GetValue<string>("pwd")),
            DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network
        }
    );
builder.Services.AddServerSideBlazor();
builder.Services.AddBlazoredSessionStorage();
builder.Services.AddScoped<SfDialogService>();
builder.Services.AddSyncfusionBlazor();
builder.Services.AddBlazoredToast();
builder.Services.AddTransient<UserRepository>();
builder.Services.AddTransient<ModuleRepository>();
builder.Services.AddTransient<UserRoleRepository>();
builder.Services.AddTransient<UserLogRepository>();
builder.Services.AddTransient<RoleModuleRepository>();
builder.Services.AddTransient<SystemLogRepository>();
builder.Services.AddTransient<FileUpload>();
builder.Services.AddTransient<TownRepository>();
builder.Services.AddTransient<BranchRepository>();
builder.Services.AddTransient<DepartmentRepository>();
builder.Services.AddTransient<SectionRepository>();
builder.Services.AddTransient<GenderRepository>();
builder.Services.AddTransient<JobGradeRepository>();
builder.Services.AddTransient<JobTitleRepository>();
builder.Services.AddTransient<EmployeeTypeRepository>();
builder.Services.AddTransient<PositionRepository>();
builder.Services.AddTransient<StatusRepository>();
builder.Services.AddTransient<RatingRepository>();
builder.Services.AddTransient<AppraisalPeriodRepository>();
builder.Services.AddTransient<AppraisalPeriod_ArchRepository>();
builder.Services.AddTransient<TemplateRepository>();
builder.Services.AddTransient<Template_ArchRepository>();
builder.Services.AddTransient<TemplateCategoryRepository>();
builder.Services.AddTransient<TemplateCategory_ArchRepository>();
builder.Services.AddTransient<TemplateDetailRepository>();
builder.Services.AddTransient<TemplateDetail_ArchRepository>();
builder.Services.AddTransient<KeyPerformanceIndicatorRepository>();
builder.Services.AddTransient<KeyPerformanceIndicator_ArchRepository>();
builder.Services.AddTransient<KeyPerformanceIndicatorActivitiesRepository>();
builder.Services.AddTransient<KeyPerformanceIndicatorActivities_ArchRepository>();
builder.Services.AddTransient<UserKpiRepository>();
builder.Services.AddTransient<UserKpi_ArchRepository>();
builder.Services.AddTransient<UserAppraisalRepository>();
builder.Services.AddTransient<UserAppraisal_ArchRepository>();
builder.Services.AddTransient<SettingsRepository>();
builder.Services.AddTransient<SectionCommentRepository>();
builder.Services.AddTransient<SectionCommentArchRepository>();
builder.Services.AddTransient<TrainingAndDevelopmentRepository>();
builder.Services.AddTransient<TrainingAndDevelopmentArchRepository>();
builder.Services.AddTransient<FinalAppraisalRepository>();
builder.Services.AddTransient<FinalAppraisalArchRepository>();
builder.Services.AddTransient<AppraisalRepository>();
builder.Services.AddTransient<Appraisal_ArchRepository>();
builder.Services.AddTransient<FeedbackFormRepository>();
builder.Services.AddTransient<FeedbackRequestRepository>();
builder.Services.AddTransient<FeedbackRequest_ArchRepository>();
builder.Services.AddTransient<RoleRepository>();
builder.Services.AddTransient<ArchiveRepository>();
builder.Services.AddTransient<CommentRepository>();
builder.Services.AddTransient<CommentArchRepository>();
builder.Services.AddSingleton<ExportService>();
builder.Services.AddTransient<MailRepository>();


var app = builder.Build();

//Register Syncfusion license
Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MzEzNzY5MEAzMjM0MmUzMDJlMzBLaEdRM0gyWHpHV2FIZUIyc05vYlB0YldTZkc5YWtHR3dwWFYyVjRYNkVRPQ==;Mgo+DSMBaFt7QHJqXU1hXk5Hd0BLVGpAblJ3T2ZQdVt5ZDU7a15RRnJfQV1hSX9Sc0FmUXhXcQ==;Mgo+DSMBPh8sVXJwS0R+VFpFdEBBXHxAd1p/VWJYdVt5flBPcDwsT3RfQFljSn5RdkRiXHtbeHxSRg==;ORg4AjUWIQA/Gnt2UVhiQllPd11dXmJWd1p/THNYflR1fV9DaUwxOX1dQl9nSX1TdEViWHpadX1UTmI=;Mgo+DSMBMAY9C3t2UVhiQllPd11dXmJWd1p/THNYflR1fV9DaUwxOX1dQl9nSX1TdEViWHpadX1WRWk=;MzEzNzY5NUAzMjM0MmUzMDJlMzBGanBlR3A3ZkhWaldnZWRuTTJJL2FXZUsyMStzNkRKNzIxdlJ4OE94YldrPQ==;MzEzNzY5NkAzMjM0MmUzMDJlMzBpYndZVUNYT0lDQUkwOUU5S3pYMlpDclBDbHlaV2FUbzdWRjkzc2RWazhNPQ==;MzEzNzY5N0AzMjM0MmUzMDJlMzBvZXdXUTBEZkNDK1NHdTVGblFDTXd5RXZUbWR5eDJ0SUVkWHpzYnh0NUtZPQ==");
//Register Bold license
Bold.Licensing.BoldLicenseProvider.RegisterLicense("EYMyDobfUIHK24dtm0sUuepcwGUPG4Xv/qxBuQwN/7s=");


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();
app.MapControllers();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
