using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Options;
using StandingOut.Data;
using StandingOutStore.Business.Services;
using StandingOutStore.Business.Services.Interfaces;
using DTO = StandingOut.Data.DTO;
using Models = StandingOut.Data.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using StandingOut.Data.DTO;
using System.Linq;
using StandingOut.Data.Enums;
using System.Collections.Generic;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.Extensions.Configuration;
namespace StandingOutStore.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private const string AppScheme = "Cookies";      // the real app cookie
        private const string ExternalScheme = "External"; // short-lived cookie used only during the Google round trip
        private const string provider = "Google";
        private readonly UserManager<Models.User> _userManager;
        private readonly IUserClaimsPrincipalFactory<Models.User> _claimsFactory;
        private readonly IApplicationLogger _ApplicationLogger;
        private readonly IIdentityUserService _IdentityUserService;
        private readonly AppSettings _AppSettings;
        private readonly IConfiguration _configuration;
        public AccountController(UserManager<Models.User> userManager, IUserClaimsPrincipalFactory<Models.User> claimsFactory, IApplicationLogger ApplicationLogger,
             IIdentityUserService identityUserService, IOptions<AppSettings> appSettings, IConfiguration configuration
            )
        {
            _userManager = userManager;
            _claimsFactory = claimsFactory;
            _ApplicationLogger = ApplicationLogger;
            _IdentityUserService = identityUserService;
            _AppSettings = appSettings.Value;
            _configuration = configuration;
        }

        #region Login, Register and Logout
        [HttpGet]
        public async Task<IActionResult> Login(string returnUrl="/", bool? straightToGoogle=false, string error = "")

        {

            if (User.Identity?.IsAuthenticated == true)
                return Redirect(returnUrl);
            //return RedirectToLocal(returnUrl);

            var model = new LoginViewModel { ReturnUrl = returnUrl, Error = error };

            return View(model);
        }

        [HttpGet]
        public IActionResult Register(string returnUrl = null)
          => View(new DTO.SystemObjects.RegisterUser { ReturnUrl = returnUrl });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SignInWithGoogle(string returnUrl = null)
        {
            var redirectUrl = Url.Action(nameof(GoogleCallback), "Account", new { returnUrl });
            var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
            properties.Items["source"] = "login";
            return Challenge(properties, provider);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SignUpWithGoogle(string returnUrl = null)
        {
            var redirectUrl = Url.Action(nameof(GoogleCallback), "Account", new { returnUrl });
            var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
            properties.Items["source"] = "signup";
            return Challenge(properties, provider);
        }

        [HttpGet]
        public async Task<IActionResult> GoogleCallback(string returnUrl = null)
        {
            // Google signs into the temporary "External" cookie, not the app cookie
            var result = await HttpContext.AuthenticateAsync(ExternalScheme);
            if (!result.Succeeded || result.Principal == null)
            {
                await HttpContext.SignOutAsync(ExternalScheme);
                return RedirectToAction(nameof(Login), new { returnUrl, error = "Google sign-in failed. Please try again." });
            }

            var providerKey = result.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
            var email = result.Principal.FindFirstValue(ClaimTypes.Email);

            if (string.IsNullOrEmpty(providerKey) || string.IsNullOrEmpty(email))
            {
                await HttpContext.SignOutAsync(ExternalScheme);
                return RedirectToAction(nameof(Login), new { returnUrl, error = "Google did not return an email address." });
            }

            // 1. Already linked to a local account?
            var user = await _userManager.FindByLoginAsync(provider, providerKey);
            var fromLogin = result.Properties?.Items.TryGetValue("source", out var src) == true && src == "login";
            if (user == null && fromLogin)
            {
                await HttpContext.SignOutAsync(ExternalScheme);
                return RedirectToAction(nameof(Login), new { returnUrl, error = "No account was found for this Google login. Please Create an account." });
            }



            #region Add by Wizcraft on 25-06-2021 for check user enter currect Gmail Id and comment code in SessionController in Classroom Area 
            //if (user == null && !string.IsNullOrEmpty(user.identity.name))
            //{
            //    return redirecttoaction("emailnotlinked", "account", new { redirecturl = returnurl });
            //}
            //if (user != null && !string.isnullorempty(user.identity.name))
            //{
            //    if (user.email != user.identity.name)
            //    {
            //        return redirecttoaction("emailnotlinked", "account", new { redirecturl = returnurl });
            //    }
            //}
            #endregion

            if (user == null)
            {
                user = await _userManager.FindByEmailAsync(email);

                if (user == null)
                {
                    user = new StandingOut.Data.Models.User
                    {
                        FirstName = result.Principal.FindFirstValue(ClaimTypes.GivenName),
                        LastName = result.Principal.FindFirstValue(ClaimTypes.Surname),
                        Email = result.Principal.FindFirstValue(ClaimTypes.Email),
                        UserName = result.Principal.FindFirstValue(ClaimTypes.Email),
                        ContactEmail = result.Principal.FindFirstValue(ClaimTypes.Email),
                        GoogleEmail = result.Principal.FindFirstValue(ClaimTypes.Email),
                        CreatedDate = DateTime.Now
                    };
                    #region In case of new user we set UserType & StripPlanId
                    if (!string.IsNullOrEmpty(returnUrl))
                    {
                        string urlString = returnUrl.ToLower();
                        bool isCompany = System.Text.RegularExpressions.Regex.IsMatch(urlString, (@"\bcompany\b"));
                        bool isTutor = System.Text.RegularExpressions.Regex.IsMatch(urlString, (@"\btutor\b"));
                        string[] userType = returnUrl.Split("/");
                        #region Add For VLE by Bharat
                        if (!string.IsNullOrEmpty(urlString))
                        {
                            try
                            {
                                var uri = new Uri(urlString);
                                var segments = uri.Segments.Select(s => s.Trim('/')).ToList();
                                if (segments.Count > 0)
                                {
                                    if (segments.Last().Equals("VLE", StringComparison.OrdinalIgnoreCase))
                                    {
                                        user.IsVleUser = true;
                                        user.StripePlanId = Guid.Parse(segments[4]);
                                        string vleValue = segments.Last();
                                        segments.RemoveAt(segments.Count - 1);
                                        returnUrl = $"{uri.Scheme}://{uri.Host}{(uri.IsDefaultPort ? "" : ":" + uri.Port)}{string.Join("/", segments)}";
                                    }
                                }
                            }
                            catch (Exception)
                            {
                                await _ApplicationLogger.LogApplicationErrorInDB("Error parsing returnUrl For VLE", HttpContext);
                            }
                        }

                        #endregion

                        #region Find UserType
                        if (userType.Length == 7)
                        {
                            user.StripePlanId = Guid.Parse(userType[6]);
                        }
                        if (isCompany && userType.Contains("company"))
                        {
                            user.UserType = UserRoleType.Company;
                        }
                        if (isTutor && userType.Contains("tutor"))
                        {
                            if (userType.Contains("companyprocess"))
                            {
                                user.UserType = UserRoleType.CompanyTutor;
                            }
                            else
                            {
                                user.UserType = UserRoleType.Tutor;
                            }
                        }
                        if (!isCompany && !isTutor)
                        {
                            if (userType.Contains("session-request"))
                            {
                                user.UserType = userType.Contains("student") ? UserRoleType.Student : UserRoleType.Parent;
                            }
                            else if (userType.Contains("course-sign-in"))
                            {
                                user.UserType = UserRoleType.Student;
                            }
                            else if (userType.Contains("course-student-enroll"))
                            {
                                user.UserType = UserRoleType.Student;
                            }
                            else if (userType.Contains("course-guardian-enroll"))
                            {
                                user.UserType = UserRoleType.Parent;
                            }
                            else
                            {
                                bool isInvited = System.Text.RegularExpressions.Regex.IsMatch(urlString, @"\binvite-to-register\b");

                                if (isInvited)
                                {
                                    //In case of user invite to register as student or parent
                                    var uri = new Uri(returnUrl);

                                    var query = Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(uri.Query);

                                    if (query.TryGetValue("type", out var typeValue) && int.TryParse(typeValue, out int type))
                                    {
                                        user.UserType = type == 1 ? UserRoleType.Student : UserRoleType.Parent;
                                    }
                                    else
                                    {
                                        user.UserType = UserRoleType.Student; // default if type missing
                                    }
                                    returnUrl = _AppSettings.MainSiteUrl + "/my/timetable";
                                }
                                else
                                {
                                    //In case of user login with google from login page
                                    return Redirect(_AppSettings.MainSiteUrl);
                                }
                            }
                        } 
                        #endregion
                    }
                    #endregion
                    #region Create New User and Assing Role
                    var userCreationResult = await _IdentityUserService.RegisterGoogleUser(user);
                    //var userCreationResult = await _userManager.CreateAsync(user);
                    if (!userCreationResult.Succeeded)
                    {
                        //throw new Exception("External authentication error");
                        if (userCreationResult.Errors != null && userCreationResult.Errors.Any())
                        {
                            var errors = userCreationResult.Errors.ToList();

                            foreach (var error in errors)
                            {
                                await _ApplicationLogger.LogApplicationErrorInDB($"User creation failed: {error.Code} - {error.Description}", HttpContext);
                            }

                            var errorMessage = string.Join(", ", errors.Select(e => e.Description));

                            throw new Exception($"User creation failed: {errorMessage}");
                        }
                    }
                    else
                    {
                        #region User Role Add by Wizcraft
                        if (!string.IsNullOrEmpty(returnUrl))
                        {
                            string urlString = returnUrl.ToLower();
                            bool isCompany = System.Text.RegularExpressions.Regex.IsMatch(urlString, (@"\bcompany\b"));
                            bool isTutor = System.Text.RegularExpressions.Regex.IsMatch(urlString, (@"\btutor\b"));
                            string[] userType = returnUrl.Split("/");

                            if (isCompany && userType.Contains("company"))
                            {
                                await _userManager.AddToRoleAsync(user, "Admin");
                            }
                            if (isTutor && userType.Contains("tutor"))
                            {
                                await _userManager.AddToRoleAsync(user, "Tutor");
                            }
                        }
                        #endregion
                    } 
                    #endregion

                    user = await _userManager.FindByEmailAsync(user.Email);
                    await _userManager.AddLoginAsync(user, new UserLoginInfo(provider, providerKey, provider));
                    #region Update Google Picture
                    var picture = result.Principal.FindFirstValue("picture");
                    try
                    {
                        if (user.GoogleProfilePicture != picture)
                        {
                            user.GoogleProfilePicture = picture;

                            var result1 = await _userManager.UpdateAsync(user);

                            if (!result1.Succeeded)
                            {
                                foreach (var error in result1.Errors)
                                {
                                    await _ApplicationLogger.LogApplicationErrorInDB($"User creation failed: {error.Code} - {error.Description}", HttpContext);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        await _ApplicationLogger.LogApplicationErrorInDB($"Main Error: {ex.Message}", HttpContext);
                        if (ex.InnerException != null)
                        {
                            await _ApplicationLogger.LogApplicationErrorInDB($"Inner Error: {ex.InnerException.Message}", HttpContext);
                        }
                    }
                    #endregion
                }

            }

            await ProcessAdditionalClaims(result, user, provider);
            await SignInUserAsync(user, isPersistent: false);
            await HttpContext.SignOutAsync(ExternalScheme); // discard the temporary cookie
            return Redirect(returnUrl);
            //return RedirectToLocal(returnUrl);
        }


        [HttpGet]
        public async Task<IActionResult> Logout(string returnUrl = "/")
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(AppScheme);
            await HttpContext.SignOutAsync(ExternalScheme);
            return RedirectToAction("Index", "Home");
        }




        #endregion
        #region Helper Method
        private async Task<string> ProcessAdditionalClaims(AuthenticateResult externalResult, StandingOut.Data.Models.User user, string provider)
        {
            //Get Expires at for third party so we can use it.
            var expires_at = externalResult.Properties.GetTokenValue("expires_at");
            if (expires_at != null)
                await _userManager.SetAuthenticationTokenAsync(user, provider, "expires_at", expires_at);

            //Get Refresh Token for third party so we can use it.
            var refresh_token = externalResult.Properties.GetTokenValue("refresh_token");
            if (refresh_token != null)
                await _userManager.SetAuthenticationTokenAsync(user, provider, "refresh_token", refresh_token);

            //Get Access Token for third party so we can use it.
            var access_token = externalResult.Properties.GetTokenValue("access_token");
            if (access_token != null)
                await _userManager.SetAuthenticationTokenAsync(user, provider, "access_token", access_token);

            return access_token;
        }
        private async Task SignInUserAsync(Models.User user, bool isPersistent)
        {
            var principal = await _claimsFactory.CreateAsync(user);
            var identity = (ClaimsIdentity)principal.Identity;
            var expires = DateTime.UtcNow.AddHours(72);

            string companyName = await _IdentityUserService.GetCompanyByUserRole(user);


            identity.AddClaims(new[]
            {
                new Claim("idp", "Google"),  // "local" or "Google"
                new Claim("name", user.Email ?? user.UserName ?? ""),
                new Claim("email", user.Email ?? ""),
                new Claim("sub", user.Id.ToString()),
                new Claim("_orgnm", companyName ?? ""),
                new Claim("_mynm", user.FullName ?? ""),
                new Claim("_typ", user.UserType.ToString()),
                new Claim("_2uSubId", user.SubscriptionId.HasValue ? user.SubscriptionId.ToString().ToUpper() : string.Empty)
            });

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var jwt = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: principal.Claims,
                expires: expires,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)));

            var props = new AuthenticationProperties { IsPersistent = isPersistent, ExpiresUtc = expires };
            props.StoreTokens([new AuthenticationToken { Name = "access_token", Value = jwt }]);

            await HttpContext.SignInAsync(AppScheme, principal, props);
            HttpContext.User = principal;
        }

        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (string.IsNullOrWhiteSpace(returnUrl))
                return RedirectToAction("Index", "Home");

            // Local URLs
            if (Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            // Allow only configured application URLs
            if (Uri.TryCreate(returnUrl, UriKind.Absolute, out var uri))
            {
                var allowedHosts = new[]
                {
                    new Uri(_AppSettings.MainSiteUrl).Host,
                    new Uri(_AppSettings.ClassRoomSiteUrl).Host,
                    new Uri(_AppSettings.IdentitySiteUrl).Host
                };

                if (uri.Scheme == Uri.UriSchemeHttps &&  allowedHosts.Contains(uri.Host, StringComparer.OrdinalIgnoreCase))
                {
                    return Redirect(uri.ToString());
                }
            }

            return RedirectToAction("Index", "Home");
        }
        //private IActionResult RedirectToLocal(string returnUrl)
        //{
        //    if (!string.IsNullOrEmpty(returnUrl))
        //    {
        //        if (Url.IsLocalUrl(returnUrl))
        //            return LocalRedirect(returnUrl);

        //        //if (Uri.TryCreate(returnUrl, UriKind.Absolute, out var uri) &&
        //        //    (uri.Host == "localhost" ||
        //        //     uri.Host.Equals("2utoring.com", StringComparison.OrdinalIgnoreCase) ||
        //        //     uri.Host.EndsWith(".2utoring.com", StringComparison.OrdinalIgnoreCase)))
        //        //    return Redirect(returnUrl);

        //        if (Uri.TryCreate(returnUrl, UriKind.Absolute, out var uri))
        //        {
        //            var allowedHosts = new[]
        //            {
        //                new Uri(_AppSettings.MainSiteUrl).Host,
        //                new Uri(_AppSettings.ClassRoomSiteUrl).Host,
        //                new Uri(_AppSettings.IdentitySiteUrl).Host
        //            };

        //            if (uri.Scheme == Uri.UriSchemeHttps && allowedHosts.Contains(uri.Host, StringComparer.OrdinalIgnoreCase))
        //            {
        //                return Redirect(uri.ToString());
        //            }
        //        }
        //    }
        //    return RedirectToAction("Index", "Home");
        //}
        #endregion

        #region Additional  Action Methods

        [HttpGet]
        public IActionResult Forbidden() => View();
        public async Task<IActionResult> AccessDenied() => View();
        public async Task<IActionResult> TooEarlyToClass() => View();
        public async Task<IActionResult> PermissionDenied() => View();

        [HttpGet]
        public async Task<IActionResult> CodeVerification(string id, string returnUrl)
        {
            ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
            #region Verification Code and User IP
            StandingOut.Data.Models.User user = _userManager.FindByIdAsync(id).Result;
            //string iPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            //user.IPAddress = iPAddress;
            Random generator = new();
            String code = generator.Next(0, 1000000).ToString("D6");
            user.VerificationCode = code;
            await _IdentityUserService.SendEmailConfirmation(user.Email, code);
            await _IdentityUserService.Update(user);
            ViewData["Msg"] = "Please check your inbox we have emailed you verification code!";
            #endregion


            StandingOut.Data.DTO.CodeVerification model = new()
            {
                UserId = id,
                ReturnUrl = returnUrl
            };
            return View(model);

        }

        [HttpPost]
        public async Task<IActionResult> CodeVerification(StandingOut.Data.DTO.CodeVerification model)
        {
            ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
            if (ModelState.IsValid)
            {
                #region comment if user need to login after Register
                StandingOut.Data.Models.User user = _userManager.FindByIdAsync(model.UserId).Result;

                if (user.VerificationCode == model.VCode)
                {
                    user.EmailConfirmed = true;
                    await _IdentityUserService.Update(user);
                    await SignInUserAsync(user, isPersistent: false);
                    if (string.IsNullOrEmpty(model.ReturnUrl)) model.ReturnUrl = "/Home";
                    return View("Redirect", new RedirectViewModel { RedirectUrl = model.ReturnUrl });
                }
                ModelState.AddModelError("Info", "Entered verification code not matched!");
                return View(model);

                #endregion
            }
            return View(model);
        }



        public async Task<IActionResult> VerifyEmail(string key, string token)
        {
            ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
            StandingOut.Data.Models.User user = _userManager.FindByIdAsync(key).Result;
            IdentityResult result = _userManager.ConfirmEmailAsync(user, token).Result;
            if (result.Succeeded)
            {
                ViewData["Message"] = "Thank you for verifing your email, Please login here!";
                return View();
            }
            else
            {
                ViewData["Message"] = "Error while verifing your email!";
                return View();
            }

        }

        //public async Task<IActionResult> LinkAccount(string linkAccountKeyOne, string linkAccountKeyTwo, string returnUrl)
        //{
        //    ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
        //    var vm = await BuildLoginViewModelAsync("");
        //    vm.ReturnUrl = returnUrl;

        //    // auto send them to the google page
        //    if (vm.VisibleExternalProviders.Count() > 0)
        //    {
        //        return RedirectToAction("Challenge", "External", new { provider = vm.VisibleExternalProviders.First().AuthenticationScheme, link = true, returnUrl = returnUrl, linkAccountKeyOne = linkAccountKeyOne, linkAccountKeyTwo = linkAccountKeyTwo });
        //    }

        //    return View(vm);
        //}

        public async Task<IActionResult> ForgottenPassword()
        {
            ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgottenPassword(StandingOut.Data.DTO.ForgotPassword model)
        {
            ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
            if (ModelState.IsValid)
            {
                try
                {
                    await _IdentityUserService.SendResetPasswordEmail(model.Email);
                    return View("ForgotPasswordConfirmation");
                }

                catch (Exception)
                {
                    return View("ForgotPasswordConfirmation");
                }
            }

            return View("ForgottenPassword");
        }

        public async Task<IActionResult> ForgotPasswordConfirmation()
        {
            ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
            return View();
        }

        public async Task<IActionResult> ResetPassword(string id)
        {
            ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
            var user = await _IdentityUserService.GetByForgottenKey(id);

            if (user == null)
                return View("ResetPasswordExpired");
            var model = new StandingOut.Data.DTO.ResetPassword { ForgottenKey = id };
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(StandingOut.Data.DTO.ResetPassword model)
        {
            ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
            if (ModelState.IsValid)
            {
                try
                {
                    await _IdentityUserService.ResetForgotPassword(model.ForgottenKey, model.Password);
                    return View("ResetConfirmation");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }

            }
            return View(model);
        }

        public async Task<IActionResult> ResetPasswordExpired()
        {
            ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
            return View();
        }

        public async Task<IActionResult> ResetConfirmation()
        {
            ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
            return View();
        }

        public async Task<IActionResult> AccountInUse(string redirectUrl, string linkAccountKeyOne, string linkAccountKeyTwo)
        {
            ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
            ViewBag.LinkAccountKeyOne = linkAccountKeyOne;
            ViewBag.LinkAccountKeyTwo = linkAccountKeyTwo;
            return View(new RedirectViewModel { RedirectUrl = string.IsNullOrEmpty(redirectUrl) ? _AppSettings.MainSiteUrl : redirectUrl });
        }
        public async Task<IActionResult> EmailNotLinked(string redirectUrl)
        {
            ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
            return View(new RedirectViewModel { RedirectUrl = string.IsNullOrEmpty(redirectUrl) ? _AppSettings.MainSiteUrl : redirectUrl });
        }
        public async Task<IActionResult> AccountAlreadyLinked(string redirectUrl)
        {
            ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
            return View(new RedirectViewModel { RedirectUrl = string.IsNullOrEmpty(redirectUrl) ? _AppSettings.MainSiteUrl : redirectUrl });
        }

        public async Task<IActionResult> AccountLinkError(string redirectUrl)
        {
            ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
            return View(new RedirectViewModel { RedirectUrl = string.IsNullOrEmpty(redirectUrl) ? _AppSettings.MainSiteUrl : redirectUrl });
        }

        public async Task<IActionResult> LinkAccountConfirmation(string redirectUrl)
        {
            ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
            return View(new RedirectViewModel { RedirectUrl = string.IsNullOrEmpty(redirectUrl) ? _AppSettings.MainSiteUrl : redirectUrl });
        }

        #endregion


    }
}






