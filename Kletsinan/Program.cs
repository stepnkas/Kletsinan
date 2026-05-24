using Kletsinan.Authorize;
using Kletsinan.BuisnessLogic;
using Kletsinan.DataAccessLayer;
using Kletsinan.DataStorage;
using Kletsinan.Helpers;
using Kletsinan.Mapping;
using Mapster;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Kletsinan
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.SetupRepository();

            builder.Services
                .AddDefaultIdentity<AppUser>(options => options.SignIn.RequireConfirmedEmail = false)
                .AddRoles<IdentityRole>()
                .AddDefaultUI()
                .AddEntityFrameworkStores<DbContextKletsinan>();

            RegisterMapper.RegisterSettings();
            builder.Services.AddMapster();

            builder.Services.AddTransient<FileStorageProvider>();
            builder.Services.AddTransient<DataSeeder>();
            builder.Services.AddScoped<ScheduleService>();
            builder.Services.AddTransient<ServiceAdmin>();
            builder.Services.AddTransient<PdfService>();
            builder.Services.AddTransient<DoctorService>(); 
            builder.Services.AddTransient<PatientService>();
            builder.Services.AddTransient<DiagnosisImport>();

            builder.Services.AddServerSideBlazor();

            builder.Services.AddServerSideBlazor()
                .AddCircuitOptions(options => { options.DetailedErrors = true; });

            
            //builder.Services.AddScoped<AuthenticationStateProvider, RevalidatingIdentityAuthenticationStateProvider<AppUser>>();

            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(opt =>
            {
                opt.IdleTimeout = TimeSpan.FromSeconds(60);
                opt.Cookie.HttpOnly = true;
                opt.Cookie.IsEssential = true;
            });

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddAuthorizationCore();



            

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseSession();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.MapRazorPages();

            app.MapBlazorHub();

            if (app.Environment.IsDevelopment())
            {
                app.DbSeedWithScope();
                
            }

            app.Run();
        }
    }
}
