using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Syncfusion.Blazor;
using System.Net;
using ZAQA.PerformanceManagement.Data;
using ZAQA.PerformanceManagement.Repositories;
using Blazored.SessionStorage;
using Blazored.Toast;

namespace ZAQA.PerformanceManagement
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    Configuration.GetConnectionString("DefaultConnection")), ServiceLifetime.Transient);
            // Add services to the container.
            services.AddRazorPages();
            services.AddFluentEmail(Configuration.GetSection("MailSettings").GetValue<string>("frommail"))
                .AddRazorRenderer()
                .AddSmtpSender(new System.Net.Mail.SmtpClient
                {
                    EnableSsl = bool.Parse(Configuration.GetSection("MailSettings").GetValue<string>("ssl")),
                    Host = Configuration.GetSection("MailSettings").GetValue<string>("host"),
                    Port = Configuration.GetSection("MailSettings").GetValue<int>("port"),
                    Credentials = new NetworkCredential(Configuration.GetSection("MailSettings").GetValue<string>("username"), Configuration.GetSection("MailSettings").GetValue<string>("pwd")),
                    DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network
                }
                );

            services.AddServerSideBlazor();
            services.AddBlazoredSessionStorage();
            services.AddSyncfusionBlazor(options => { options.IgnoreScriptIsolation = true; });
            services.AddTransient<UserRepository>();
            services.AddTransient<ModuleRepository>();
            services.AddTransient<UserRoleRepository>();
            services.AddTransient<UserLogRepository>();
            services.AddTransient<SystemLogRepository>();
            services.AddTransient<FileUpload>();

        }
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            //Register Syncfusion license
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Mgo+DSMBMAY9C3t2VVhhQlFaclhJXGFWfVJpTGpQdk5xdV9DaVZUTWY/P1ZhSXxRdkNjWn5YdHdUT2FYUEw=;NjUwNjE4QDMyMzAyZTMxMmUzMEtINnBkUzUycms1OW93YWZsU3NrZEJRQXM5aXBqUG5SRnRRdjJLdHNkRzA9");
            //Register Bold license
            Bold.Licensing.BoldLicenseProvider.RegisterLicense("EYMyDobfUIHK24dtm0sUuepcwGUPG4Xv/qxBuQwN/7s=");

            // Configure the HTTP request pipeline.
            if (!env.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseRouting();
            //app.UseCookiePolicy();
            app.UseAuthentication();
            app.UseAuthorization();
            
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapBlazorHub();
                endpoints.MapFallbackToPage("/_Host");
            });
        }
    }
}
