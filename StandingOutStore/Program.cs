
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Google.Apis.Calendar.v3;
using Google.Apis.Drive.v3;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StandingOut.Data;
using StandingOutStore.Filters.GlobalException;
using StandingOutStore.Middlewares;
using Models = StandingOut.Data.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

namespace StandingOutStore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var configuration = builder.Configuration;
            var environment = builder.Environment;
            var services = builder.Services;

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

            #region Data Protection Provider
            // Cookie sharing with StandingOutStore (must match the Store project exactly)
            //var protectionProvider = DataProtectionProvider.Create(new DirectoryInfo(configuration["IdentityServer:keyring"]));
            //var dataProtector = protectionProvider.CreateProtector("CookieAuthenticationMiddleware", "Cookie", "v2");
            //var ticketFormat = new TicketDataFormat(dataProtector);

            services.AddDataProtection().SetApplicationName("2utoring").PersistKeysToDbContext<DbEntities>();
            var protectionProvider = services.BuildServiceProvider().GetRequiredService<IDataProtectionProvider>();
            var dataProtector = protectionProvider.CreateProtector("CookieAuthenticationMiddleware", "Cookie", "v2");
            var ticketFormat = new TicketDataFormat(dataProtector);

            #endregion

            // Identity
            services.AddIdentityCore<Models.User>()
                .AddRoles<IdentityRole>()
                .AddUserManager<UserManager<Models.User>>()
                .AddRoleManager<RoleManager<IdentityRole>>()
                .AddEntityFrameworkStores<DbEntities>();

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
                loggingBuilder.AddConfiguration(
                    configuration.GetSection("Logging"));

                loggingBuilder.AddConsole();
                loggingBuilder.AddDebug();
            });

            // Routing
            services.AddRouting(options =>
            {
                options.LowercaseUrls = true;
            });

            // MVC and JSON
            services.AddControllersWithViews(config =>
            {
                config.Filters.Add(typeof(GlobalExceptionFilter));
            })
            .AddRazorRuntimeCompilation()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DictionaryKeyPolicy =
                    JsonNamingPolicy.CamelCase;

                options.JsonSerializerOptions.PropertyNamingPolicy =
                    JsonNamingPolicy.CamelCase;

                options.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter());
            });

            // JWT
            JwtSecurityTokenHandler.DefaultMapInboundClaims = false;

            // Session
            services.AddDistributedMemoryCache();

            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromDays(1);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Authentication
            services.AddAuthentication(options =>
            {
                options.DefaultScheme = "Cookies";
                options.DefaultChallengeScheme = "Cookies";
            })
            .AddCookie("Cookies", options =>
            {
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.LoginPath = new PathString("/Account/Login");
                options.AccessDeniedPath = new PathString("/Account/Forbidden");
                options.Cookie.Name = configuration["IdentityServer:cookie_name"];
                options.TicketDataFormat = ticketFormat;
                var cookieDomain = configuration["IdentityServer:cookie_domain"];
                if (!string.IsNullOrWhiteSpace(cookieDomain))
                {
                    options.Cookie.Domain = cookieDomain;
                }
            })
            .AddCookie("External", options =>
            {
                options.Cookie.Name = "app.external";
                options.Cookie.IsEssential = true;
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.ExpireTimeSpan = TimeSpan.FromMinutes(10);
            })
            .AddGoogle("Google", options =>
            {
                options.SignInScheme = "External";
                options.ClientId = configuration["Authentication:Google:ClientId"];
                options.ClientSecret = configuration["Authentication:Google:ClientSecret"];
                options.ClaimActions.MapJsonKey(ClaimTypes.GivenName, "givenName");
                options.ClaimActions.MapJsonKey(ClaimTypes.Surname, "surname");
                options.ClaimActions.MapJsonKey(ClaimTypes.Gender, "gender");

                options.Scope.Clear();
                options.Scope.Add("openid");
                options.Scope.Add("email");
                options.Scope.Add("profile");
                options.Scope.Add(DriveService.Scope.DriveFile);
                options.Scope.Add(CalendarService.Scope.CalendarEvents);

                options.AccessType = "offline";
                options.AuthorizationEndpoint += "?prompt=consent";
                options.SaveTokens = true;

                options.Events.OnCreatingTicket = ctx =>
                {
                    var picture = ctx.User.GetString("picture");

                    if (!string.IsNullOrEmpty(picture))
                    {
                        ctx.Identity?.AddClaim(
                            new Claim("picture", picture));
                    }

                    var tokens = ctx.Properties.GetTokens().ToList();

                    tokens.Add(new AuthenticationToken
                    {
                        Name = "TicketCreated",
                        Value = DateTime.UtcNow.ToString("O")
                    });

                    ctx.Properties.StoreTokens(tokens);

                    return Task.CompletedTask;
                };

                options.Events.OnRemoteFailure = ctx =>
                {
                    ctx.Response.Redirect("https://2utoring.com");
                    ctx.HandleResponse();

                    return Task.CompletedTask;
                };
            });

            // Build Application
            var app = builder.Build();

            // Initialize Database
            InitializeApplicationDatabase(app);

            // Exception Handling
            if (environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");

                app.UseStatusCodePagesWithReExecute(
                    "/Home/StatusCode", "?code={0}");

                app.UseHsts();
            }

            // Middleware Pipeline
            app.UseHttpsRedirection();

            app.UseResponseCompression();

            app.UseStaticFiles();

            app.UseCookiePolicy();

            app.UseRouting();

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseSession();

            // Application Routes
            app.MapApplicationRoutes();

            app.Run();
        }

        private static void InitializeApplicationDatabase(WebApplication app)
        {
            using var serviceScope = app.Services.GetRequiredService<IServiceScopeFactory>().CreateScope();
            try
            {
                var db = serviceScope.ServiceProvider.GetRequiredService<DbEntities>();

                var pending = db.Database.GetPendingMigrations();

                //File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "pending-migrations.txt"),string.Join(Environment.NewLine, pending));

                db.Database.Migrate();
            }
            catch (Exception ex)
            {
                //File.WriteAllText(Path.Combine(AppContext.BaseDirectory,"migration-error.txt"),ex.ToString());
            }
        }
    }
}
