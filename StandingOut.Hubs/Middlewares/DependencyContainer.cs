using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StandingOut.Data;
using System.Data;
using Microsoft.Data.SqlClient;
using StandingOut.Business.Services.Interfaces;
using StandingOut.Business.Services;
using StandingOut.Shared.Helpers.GoogleHelper;
using Microsoft.AspNetCore.DataProtection;
using StandingOut.Shared.Helpers.AzureFileHelper;
using SSBSI = StandingOutStore.Business.Services.Interfaces;
using SSBS = StandingOutStore.Business.Services;

namespace StandingOut.Hubs.Middlewares
{
    public static class DependencyContainer
    {
        public static IServiceCollection AddAppDatabase(this IServiceCollection services, IConfiguration configuration)
        {

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            //services.AddDbContextPool<DbEntities>(options => options.UseSqlServer(connectionString, b => b.MigrationsAssembly("StandingOut.Data")));
            services.AddDbContext<DbEntities>(options => options.UseSqlServer(connectionString, b => b.MigrationsAssembly("StandingOut.Data")));
            services.AddDataProtection().SetApplicationName("2utoring").PersistKeysToDbContext<DbEntities>();
            services.AddScoped<IDbConnection>(_ => new SqlConnection(connectionString));
            services.Configure<AppSettings>(configuration.GetSection("AppSettings"));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }

        public static IServiceCollection AddHelpers(this IServiceCollection services)
        {
            services.AddScoped<IGoogleHelper, GoogleHelper>();
            services.AddScoped<IAzureFileHelper, AzureFileHelper>();
            return services;
        }

        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            //our services
            services.AddScoped<ISessionWhiteBoardService, SessionWhiteBoardService>();
            services.AddScoped<ISessionAttendeeService, SessionAttendeeService>();
            services.AddScoped<IClassSessionService, ClassSessionService>();
            services.AddScoped<ISessionGroupService, SessionGroupService>();
            services.AddScoped<ISessionMediaService, SessionMediaService>();
            services.AddScoped<ISessionDocumentService, SessionDocumentService>();
            services.AddScoped<ISessionMessageService, SessionMessageService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ISettingService, SettingService>();
            services.AddScoped<IErrorLogService, ErrorLogService>();

            services.AddScoped<SSBSI.IClassSessionService, SSBS.ClassSessionService>();
            services.AddScoped<SSBSI.ISubscriptionFeatureService, SSBS.SubscriptionFeatureService>();
            services.AddScoped<SSBSI.IClassSessionSubscriptionFeatureService, SSBS.ClassSessionSubscriptionFeatureService>();
            services.AddScoped<SSBSI.ITutorSubscriptionFeatureService, SSBS.TutorSubscriptionFeatureService>();
            services.AddScoped<SSBSI.ICompanySubscriptionFeatureService, SSBS.CompanySubscriptionFeatureService>();
            services.AddScoped<SSBSI.IDemoCourseSubscriptionFeature, SSBS.DemoCourseSubscriptionFeature>();



            return services;
        }
    }
}
