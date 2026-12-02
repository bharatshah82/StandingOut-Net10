
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using StandingOut.Data;
using StandingOut.Hubs.Hubs;
using StandingOut.Hubs.Providers;
using StandingOut.Hubs.Filters.GlobalException;
using StandingOut.Hubs.Middlewares;
using Models = StandingOut.Data.Models;

namespace StandingOut.Hubs
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // PDF Renderer License
            NReco.PdfRenderer.License.SetLicenseKey(
                "PDF_Renderer_Bin_Pack_250242938557",
                "VcCe2SuAyUem6Pd8xDAVX4r0LHqlquriwZzeK7VcV9+VjUotZUSurQ9WQQu96qTDIE1An9UlEiusMTKj5c5lJ7mrAbHK5SpoGJJyQ4q8cusEBoaQQvb8Dv+cQ63l0ab2CFu3SqNNhD8xaeXSGsY1VHujVfgyZKoYc/J+Df8Owgw="
            );

            var configuration = builder.Configuration;
            var environment = builder.Environment;
            var services = builder.Services;

            // CORS
            var origins = new List<string>
            {
                "https://classroom.2utoring.com",
                "https://testclassroom.2utoring.com",
                "https://devclassroom.2utoring.com"
            };

            if (environment.IsDevelopment())
            {
                origins.Add("https://localhost:44316");
            }

            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.WithOrigins(origins.ToArray());
                    policy.AllowAnyMethod();
                    policy.AllowAnyHeader();
                    policy.AllowCredentials();
                });
            });

            // Application Dependencies
            services.AddAppDatabase(configuration);
            services.AddHttpContextAccessor();
            services.AddHelpers();
            services.AddApplicationServices();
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

            // Identity
            services.AddIdentityCore<Models.User>()
                .AddRoles<IdentityRole>()
                .AddUserManager<UserManager<Models.User>>()
                .AddRoleManager<RoleManager<IdentityRole>>()
                .AddEntityFrameworkStores<DbEntities>();

            // Controllers and JSON
            services.AddControllers(options =>
            {
                options.Filters.Add(typeof(GlobalExceptionFilter));
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

            // Keep JWT claim types as issued (name/email), matching StandingOutStore tokens
            JwtSecurityTokenHandler.DefaultMapInboundClaims = false;

            // JWT Authentication
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = configuration["Jwt:Issuer"],
                        ValidateAudience = true,
                        ValidAudience = configuration["Jwt:Audience"],
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!)),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromMinutes(1),
                        NameClaimType = "name",
                        RoleClaimType = "role"
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            var accessToken = context.Request.Query["access_token"];

                            if (!string.IsNullOrEmpty(accessToken) &&
                                context.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                            {
                                context.Token = accessToken;
                            }

                            return Task.CompletedTask;
                        }
                    };
                });

            // SignalR
            services.AddSingleton<IUserIdProvider, UserIdProvider>();
            services.AddSignalR(options =>{options.MaximumReceiveMessageSize = int.MaxValue;});

            // Build Application
            var app = builder.Build();

            // Middleware Pipeline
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
            app.UseStaticFiles();
            app.UseRouting();
            app.UseCors("AllowAll");
            app.UseCookiePolicy();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseResponseCompression();

            // Endpoints
            app.MapHub<ChatHub>("/hubs/chat", options =>{options.ApplicationMaxBufferSize = int.MaxValue;});
            app.MapHub<WhiteboardHub>("/hubs/whiteboard", options =>{options.ApplicationMaxBufferSize = int.MaxValue;});
            app.MapHub<TutorCommandHub>("/hubs/tutorCommand", options =>{options.ApplicationMaxBufferSize = int.MaxValue;});
            app.MapHub<LiveViewHub>("/hubs/liveview", options =>{options.ApplicationMaxBufferSize = int.MaxValue;});
            app.MapControllerRoute(name: "Default",pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}

