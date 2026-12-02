using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StandingOut.Data;
using StandingOut.Shared.Helpers.AzureFileHelper;
using StandingOut.Shared.Helpers.EmailHelper;
using StandingOut.Shared.Helpers.GoogleHelper;
using StandingOut.Shared.Helpers.Twilio;
using StandingOutStore.Business.Services;
using StandingOutStore.Business.Services.Interfaces;
using BusinessServices = StandingOut.Business.Services;
using SOSSI = StandingOut.Shared.SOSharedServices.Interfaces;
using SOSS = StandingOut.Shared.SOSharedServices.Services;

// Aliases to resolve ambiguity between StandingOut.* and StandingOutStore.* namespaces
using ClassSessionService = StandingOutStore.Business.Services.ClassSessionService;
using ClassSessionVideoRoomService = StandingOutStore.Business.Services.ClassSessionVideoRoomService;
using CompanyTutorService = StandingOutStore.Business.Services.CompanyTutorService;
using ErrorLogService = StandingOutStore.Business.Services.ErrorLogService;
using IClassSessionService = StandingOutStore.Business.Services.Interfaces.IClassSessionService;
using IClassSessionVideoRoomService = StandingOutStore.Business.Services.Interfaces.IClassSessionVideoRoomService;
using ICompanyTutorService = StandingOutStore.Business.Services.Interfaces.ICompanyTutorService;
using IErrorLogService = StandingOutStore.Business.Services.Interfaces.IErrorLogService;
using ISearchService = StandingOutStore.Business.Services.Interfaces.ISearchService;
using ISessionAttendeeService = StandingOutStore.Business.Services.Interfaces.ISessionAttendeeService;
using ISessionDocumentService = StandingOutStore.Business.Services.Interfaces.ISessionDocumentService;
using ISessionGroupService = StandingOutStore.Business.Services.Interfaces.ISessionGroupService;
using ISessionMediaService = StandingOutStore.Business.Services.Interfaces.ISessionMediaService;
using ISettingService = StandingOutStore.Business.Services.Interfaces.ISettingService;
using ITutorService = StandingOutStore.Business.Services.Interfaces.ITutorService;
using IUserService = StandingOutStore.Business.Services.Interfaces.IUserService;
using IIdentityUserService = StandingOutStore.Business.Services.Interfaces.IIdentityUserService;
using SearchService = StandingOutStore.Business.Services.SearchService;
using SessionAttendeeService = StandingOutStore.Business.Services.SessionAttendeeService;
using SessionDocumentService = StandingOutStore.Business.Services.SessionDocumentService;
using SessionGroupService = StandingOutStore.Business.Services.SessionGroupService;
using SessionMediaService = StandingOutStore.Business.Services.SessionMediaService;
using SettingService = StandingOutStore.Business.Services.SettingService;
using TutorService = StandingOutStore.Business.Services.TutorService;
using UserService = StandingOutStore.Business.Services.UserService;
using IdentityUserService = StandingOutStore.Business.Services.IdentityUserService;
using StandingOut.Data.DTO;
using Microsoft.AspNetCore.DataProtection;

namespace StandingOutStore.Middlewares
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
            services.AddScoped<ITwilioHelper, TwilioHelper>();
            services.AddScoped<IGoogleHelper, GoogleHelper>();
            services.AddScoped<IAzureFileHelper, AzureFileHelper>();
            services.AddScoped<IEmailHelper, EmailHelper>();
            services.AddScoped<SOSSI.IPayAsYouGoService, SOSS.PayAsYouGoService>();
            return services;
        }

        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Core
            services.AddScoped<IApplicationLogger, ApplicationLogger>();
            services.AddScoped<IErrorLogService, ErrorLogService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IIdentityUserService, IdentityUserService>();
            services.AddScoped<ISettingService, SettingService>();
            services.AddScoped<ISearchService, SearchService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<ICommonPublicService, CommonPublicServices>();
            services.AddScoped<INotificationMessageService, NotificationMessageService>();
            services.AddScoped<IWebsiteContactService, WebsiteContactService>();
            services.AddScoped<ISafeguardingReportService, SafeguardingReportService>();

            // Tutors
            services.AddScoped<ITutorService, TutorService>();
            services.AddScoped<ITutorAvailabilityService, TutorAvailabilityService>();
            services.AddScoped<ITutorCertificateService, TutorCertificateService>();
            services.AddScoped<ITutorQualificationService, TutorQualificationService>();
            services.AddScoped<ITutorSubjectService, TutorSubjectService>();
            services.AddScoped<ITutorSubjectStudyLevelService, TutorSubjectStudyLevelService>();

            // Courses / subjects / sessions
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<ICourseInviteService, CourseInviteService>();
            services.AddScoped<ISubjectService, SubjectService>();
            services.AddScoped<ISubjectCategoryService, SubjectCategoryService>();
            services.AddScoped<IStudyLevelService, StudyLevelService>();
            services.AddScoped<IClassSessionService, ClassSessionService>();
            services.AddScoped<BusinessServices.Interfaces.IClassSessionService, BusinessServices.ClassSessionService>();
            services.AddScoped<IClassSessionVideoRoomService, ClassSessionVideoRoomService>();
            services.AddScoped<ISessionAttendeeService, SessionAttendeeService>();
            services.AddScoped<ISessionMediaService, SessionMediaService>();
            services.AddScoped<ISessionInviteService, SessionInviteService>();
            services.AddScoped<ISessionDocumentService, SessionDocumentService>();
            services.AddScoped<ISessionGroupService, SessionGroupService>();
            services.AddScoped<ITutoringPlanService, TutoringPlanService>();
            services.AddScoped<IAssessmentService, AssessmentService>();

            // Companies
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<ICompanySubscriptionService, CompanySubscriptionService>();
            services.AddScoped<ITutorSubscriptionService, TutorSubscriptionService>();
            services.AddScoped<ICompanySubjectService, CompanySubjectService>();
            services.AddScoped<ICompanySubjectStudyLevelService, CompanySubjectStudyLevelService>();
            services.AddScoped<ISubjectStudyLevelSetupService, SubjectStudyLevelSetupService>();
            services.AddScoped<ICompanyTutorService, CompanyTutorService>();

            // Subscriptions / features
            services.AddScoped<ISubscriptionFeatureService, SubscriptionFeatureService>();
            services.AddScoped<IClassSessionSubscriptionFeatureService, ClassSessionSubscriptionFeatureService>();
            services.AddScoped<ITutorSubscriptionFeatureService, TutorSubscriptionFeatureService>();
            services.AddScoped<ICompanySubscriptionFeatureService, CompanySubscriptionFeatureService>();
            services.AddScoped<IDemoCourseSubscriptionFeature, DemoCourseSubscriptionFeature>();

            // Payments
            services.AddScoped<IStripePlanService, StripePlanService>();
            services.AddScoped<IStripeCountryService, StripeCountryService>();
            services.AddScoped<IStripeService, StripeService>();
            services.AddScoped<IPromoCodeService, PromoCodeService>();
            services.AddScoped<IVoucherCodeService, VoucherCodeService>();
            services.AddScoped<IPaymentProviderFieldsetService, PaymentProviderFieldsetService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IVendorEarningService, VendorEarningService>();
            services.AddScoped<IVendorPayoutService, VendorPayoutService>();

            return services;
        }
    }
}