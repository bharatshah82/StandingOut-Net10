using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using StandingOutStore.Business.Services.Interfaces;
using StandingOut.Data.Models;
using System.Security.Claims;
using System.Threading.Tasks;
using StandingOut.Data.Enums;
namespace StandingOutStore.Middlewares
{
    public class RefreshClaimsMiddleware
    {
        private readonly RequestDelegate _next;

        public RefreshClaimsMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, UserManager<User> userManager)
        {
            if (context.User.Identity != null && context.User.Identity.IsAuthenticated)
            {
                
                string orgName = context.User.FindFirst("_orgnm")?.Value;
                if (string.IsNullOrEmpty(orgName))
                {
                    var user = await userManager.FindByNameAsync(context.User.Identity.Name);
                    if (user.UserType == UserRoleType.Company || user.UserType == UserRoleType.CompanyTutor)
                    {
                        var identity = context.User.Identity as ClaimsIdentity;
                        var userService = context.RequestServices.GetRequiredService<IUserService>();
                        string companyName = await userService.GetCompanyByUserRole(user);
                        RemoveClaim(identity, "_orgnm");
                        identity.AddClaim(new Claim("_orgnm", companyName ?? ""));
                    }
                }
            }
            await _next(context);
        }

        private void RemoveClaim(ClaimsIdentity identity, string claimType)
        {
            var claim = identity?.FindFirst(claimType);

            if (claim != null)
                identity.RemoveClaim(claim);
        }
    }
}