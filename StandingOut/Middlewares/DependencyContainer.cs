using System;
using System.Data;
using System.IO;
using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StandingOut.Business.Helpers.AcuityScheduling;
using StandingOut.Business.Services;
using StandingOut.Business.Services.Interfaces;
using StandingOut.Data;
using StandingOut.Data.Sample;
using StandingOut.Filters.GlobalException;
using StandingOut.Shared.Helpers.AzureFileHelper;
using StandingOut.Shared.Helpers.GoogleHelper;
using StandingOut.Shared.Helpers.Twilio;
using DTO = StandingOut.Data.DTO;
using Models = StandingOut.Data.Models;
using sossi = StandingOut.Shared.SOSharedServices.Interfaces;
using soss = StandingOut.Shared.SOSharedServices.Services;
using ssbs = StandingOutStore.Business.Services;
using ssbsi = StandingOutStore.Business.Services.Interfaces;
using Microsoft.Extensions.Configuration;
namespace StandingOut.Middlewares
{
    public static class DependencyContainer
    {
        public static IServiceCollection AddAppDatabase(this IServiceCollection services, IConfiguration configuration)
        {

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            //services.AddDbContextPool<DbEntities>(options => options.UseSqlServer(connectionString, b => b.MigrationsAssembly("StandingOut.Data")));
            services.AddDbContext<DbEntities>(options => options.UseSqlServer(connectionString, b => b.MigrationsAssembly("StandingOut.Data")));
            
            services.AddScoped<IDbConnection>(_ => new SqlConnection(connectionString));
            services.Configure<AppSettings>(configuration.GetSection("AppSettings"));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }

        public static IServiceCollection AddHelpers(this IServiceCollection services)
        {
            // Helpers
            services.AddScoped<ITwilioHelper, TwilioHelper>();
            services.AddScoped<IAcuitySchedulingHelper, AcuitySchedulingHelper>();
            services.AddScoped<IGoogleHelper, GoogleHelper>();
            services.AddScoped<IAzureFileHelper, AzureFileHelper>();
            services.AddScoped<sossi.IPayAsYouGoService, soss.PayAsYouGoService>();
            return services;
        }

        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Business Services
            services.AddScoped<IErrorLogService, ErrorLogService>();
            services.AddScoped<DTO.IApplicationLogger, DTO.ApplicationLogger>();
            services.AddScoped<IClassSessionService, ClassSessionService>();
            services.AddScoped<IClassSessionVideoRoomService, ClassSessionVideoRoomService>();
            services.AddScoped<ISafeguardReportService, SafeguardReportService>();
            services.AddScoped<ISessionAttendeeService, SessionAttendeeService>();
            services.AddScoped<ISessionGroupService, SessionGroupService>();
            services.AddScoped<ISessionMediaService, SessionMediaService>();
            services.AddScoped<ISessionMessageService, SessionMessageService>();
            services.AddScoped<ISessionWhiteBoardService, SessionWhiteBoardService>();
            services.AddScoped<ITutorService, TutorService>();
            services.AddScoped<ISettingService, SettingService>();
            services.AddScoped<ISystemToolService, SystemToolService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ISessionDocumentService, SessionDocumentService>();
            services.AddScoped<IManagementInfoService, ManagementInfoService>();

            // StandingOutStore Business Services
            services.AddScoped<ssbsi.ISessionAttendeeService, ssbs.SessionAttendeeService>();
            services.AddScoped<ssbsi.ITutorSubscriptionService, ssbs.TutorSubscriptionService>();
            services.AddScoped<ssbsi.ICompanySubscriptionService, ssbs.CompanySubscriptionService>();
            services.AddScoped<ssbsi.ICompanyService, ssbs.CompanyService>();
            services.AddScoped<ssbsi.IStripePlanService, ssbs.StripePlanService>();
            services.AddScoped<ssbsi.ITutorService, ssbs.TutorService>();

            services.AddScoped<ICompanyTutorService, CompanyTutorService>();
            services.AddScoped<ISearchService, SearchService>();
            services.AddScoped<IHubService, HubService>();
            services.AddScoped<IJWTService, JWTService>();

            services.AddScoped<ssbsi.IClassSessionService, ssbs.ClassSessionService>();
            services.AddScoped<ssbsi.ISubscriptionFeatureService, ssbs.SubscriptionFeatureService>();
            services.AddScoped<ssbsi.IClassSessionSubscriptionFeatureService, ssbs.ClassSessionSubscriptionFeatureService>();
            services.AddScoped<ssbsi.ITutorSubscriptionFeatureService, ssbs.TutorSubscriptionFeatureService>();
            services.AddScoped<ssbsi.ICompanySubscriptionFeatureService, ssbs.CompanySubscriptionFeatureService>();
            services.AddScoped<ssbsi.IVendorEarningService, ssbs.VendorEarningService>();
            services.AddScoped<ssbsi.IDemoCourseSubscriptionFeature, ssbs.DemoCourseSubscriptionFeature>();

           

            return services;
        }
    }
}
