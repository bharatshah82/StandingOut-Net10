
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
using StandingOut.Middlewares;

namespace StandingOut
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var configuration = builder.Configuration;
            var environment = builder.Environment;
            var services = builder.Services;

            // NReco PDF License
            NReco.PdfRenderer.License.SetLicenseKey(
                "PDF_Renderer_Bin_Pack_250242938557",
                "VcCe2SuAyUem6Pd8xDAVX4r0LHqlquriwZzeK7VcV9+VjUotZUSurQ9WQQu96qTDIE1An9UlEiusMTKj5c5lJ7mrAbHK5SpoGJJyQ4q8cusEBoaQQvb8Dv+cQ63l0ab2CFu3SqNNhD8xaeXSGsY1VHujVfgyZKoYc/J+Df8Owgw="
            );

            // Cookie Policy
            services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });



            // Application Dependencies
            services.AddAppDatabase(configuration);
            services.AddHttpContextAccessor();
            services.AddHelpers();
            services.AddApplicationServices();


            // Authorization
            services.AddAuthorization();

            // Response Compression
            services.AddResponseCompression(options =>
            {
                options.Providers.Add<BrotliCompressionProvider>();
                options.Providers.Add<GzipCompressionProvider>();
            });

            // Logging
            services.AddLogging(loggingBuilder =>
            {
                loggingBuilder.AddConfiguration(configuration.GetSection("Logging"));
                loggingBuilder.AddConsole();
                loggingBuilder.AddDebug();
            });

            // HSTS and HTTPS
            if (!environment.IsDevelopment())
            {
                services.AddHsts(options =>
                {
                    options.Preload = true;
                    options.MaxAge = TimeSpan.FromDays(30);
                });

                services.AddHttpsRedirection(options =>
                {
                    options.RedirectStatusCode = StatusCodes.Status308PermanentRedirect;
                    options.HttpsPort = 443;
                });
            }


            // Cookie sharing with StandingOutStore (must match the Store project exactly)
            //var protectionProvider = DataProtectionProvider.Create(new DirectoryInfo(configuration["IdentityServer:keyring"]));
            //var dataProtector = protectionProvider.CreateProtector("CookieAuthenticationMiddleware", "Cookie", "v2");
            //var ticketFormat = new TicketDataFormat(dataProtector);
            services.AddDataProtection().SetApplicationName("2utoring").PersistKeysToDbContext<DbEntities>();
            var protectionProvider = services.BuildServiceProvider().GetRequiredService<IDataProtectionProvider>();
            var dataProtector = protectionProvider.CreateProtector("CookieAuthenticationMiddleware", "Cookie", "v2");
            var ticketFormat = new TicketDataFormat(dataProtector);

            // Identity
            services.AddIdentityCore<Models.User>()
                .AddRoles<IdentityRole>()
                .AddUserManager<UserManager<Models.User>>()
                .AddRoleManager<RoleManager<IdentityRole>>()
                .AddEntityFrameworkStores<DbEntities>();

            // MVC
            services.AddControllersWithViews(config =>
            {
                config.Filters.Add(typeof(GlobalExceptionFilter));
            })
            .AddRazorRuntimeCompilation()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

            services.AddHttpClient();

            // Routing
            services.AddRouting(options =>
            {
                options.LowercaseUrls = true;
            });

            // JWT
            JwtSecurityTokenHandler.DefaultMapInboundClaims = false;

            // Authentication
            services.AddAuthentication(options =>
            {
                options.DefaultScheme = "Cookies";
                options.DefaultChallengeScheme = "Cookies";
            })
            .AddCookie("Cookies", options =>
            {
                var loginUrl = configuration["IdentityServer:LoginUrl"] ?? throw new InvalidOperationException("IdentityServer:LoginUrl is not configured.");
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.AccessDeniedPath = new PathString("/Account/Forbidden");
                options.Cookie.Name = configuration["IdentityServer:cookie_name"];
                var cookieDomain = configuration["IdentityServer:cookie_domain"];
                if (!string.IsNullOrWhiteSpace(cookieDomain))
                {
                    options.Cookie.Domain = cookieDomain;
                }
                options.TicketDataFormat = ticketFormat;
                options.Events.OnRedirectToLogin = ctx =>
                {
                    if (ctx.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return Task.CompletedTask;
                    }

                    var returnUrl = $"{ctx.Request.Scheme}://{ctx.Request.Host}{ctx.Request.PathBase}{ctx.Request.Path}{ctx.Request.QueryString}";
                    
                    ctx.Response.Redirect(QueryHelpers.AddQueryString(loginUrl, "returnUrl", returnUrl));
                    return Task.CompletedTask;
                };
            });

            // Build Application
            var app = builder.Build();

            // Middleware
            if (environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseResponseCompression();
            app.UseStaticFiles(new StaticFileOptions
            {
                OnPrepareResponse = context =>
                {
                    context.Context.Response.Headers["Cache-Control"] = "no-cache, no-store";
                    context.Context.Response.Headers["Expires"] = "-1";
                }
            });
            app.UseRouting();
            app.UseCookiePolicy();
            app.UseAuthentication();
            app.UseAuthorization();

            // CUSTOM CLASSROOM ROUTING
            app.MapControllerRoute(name: "ClassroomMain", pattern: "c/{id}/{userid}", defaults: new { controller = "Sessions", action = "Main" });
            app.MapControllerRoute(name: "DemoClassroom", pattern: "cdemo/{id}/{userid}", defaults: new { controller = "Sessions", action = "Main" });
            app.MapControllerRoute(name: "ClassroomComplete", pattern: "f/{id}", defaults: new { controller = "Sessions", action = "Complete" });
            app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

            // Initialize Migrations / Sample Data
            SampleData.InitializeMigrations(app.Services);

            app.Run();
        }
    }
}
