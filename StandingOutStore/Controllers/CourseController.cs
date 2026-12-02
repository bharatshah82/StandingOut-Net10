using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StandingOut.Data.Enums;
using StandingOutStore.Business.Services.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;
using Models = StandingOut.Data.Models;

namespace StandingOutStore.Controllers
{
    public class CourseController : Controller
    {
        private readonly UserManager<Models.User> _UserManager;
        private readonly ICourseService _CourseService;
        private readonly IUserService _UserService;
        public CourseController(UserManager<Models.User> userManager, ICourseService courseService, IUserService userService)
        {
            _UserManager = userManager;
            _CourseService = courseService;
            _UserService = userService;
        }

        // Route is course/{id}
        [HttpGet]
        public async Task<IActionResult> View(Guid id)
        {
            var FutureLessions = await _CourseService.GetFutureLessons(id);
            if (FutureLessions.Count == 0)
            {
                //return NotFound();

                return RedirectToAction("TooLate");
            }
            var course = await _CourseService.GetById(id);
            ViewData["Title"] = course.Name.Length <= 60 ? course.Name : Utilities.StringUtilities.GetTextOfLength(course.Name, 60);
            ViewBag.Description = $"Sign up to {course.Name} with {course.Tutor.Users.FirstOrDefault().FirstName} {course.Tutor.Users.FirstOrDefault().LastName} here.";
            ViewBag.CourseId = id;
            ViewBag.CanUserBuy = !(User.Identity.IsAuthenticated && (await _UserManager.IsInRoleAsync(await _UserManager.FindByEmailAsync(User.Identity.Name), "Tutor") || User.IsInRole("Admin")));
            ViewBag.IsLoggedIn = User.Identity.IsAuthenticated;
            if (User.Identity.IsAuthenticated)
            {
                var user = await _UserManager.FindByNameAsync(User.Identity.Name);
                ViewBag.IsGuardian = user.IsParent;
            }
            else
                ViewBag.IsGuardian = false;
            return View("courseDetail");
        }

        // Route is course-student-enroll/{id}
        [Authorize]
        public async Task<IActionResult> StudentEnroll(Guid id, bool? cameFromLinkAccount)
        {
            bool isPriceZero = false;
            if (await _UserManager.IsInRoleAsync(await _UserManager.FindByEmailAsync(User.Identity.Name), "Tutor") || User.IsInRole("Admin"))
                return RedirectToRoute("courseView", new { id = id });
            var FutureLessions = await _CourseService.GetFutureLessons(id);
            if (FutureLessions != null && FutureLessions.Count > 0)
            {
                isPriceZero = FutureLessions[0].PricePerPerson == 0 ? true : false;
            }
            if (FutureLessions.Count == 0)
            {
                //return NotFound();
                return RedirectToAction("TooLate");
            }
            ViewBag.IsPriceZero = isPriceZero;
            ViewBag.CourseId = id;
            ViewBag.CameFromLinkAccount = cameFromLinkAccount;
            return View();
        }

        // Route is course-guardian-enroll/{id}
        [Authorize]
        public async Task<IActionResult> GuardianEnroll(Guid id, bool? cameFromLinkAccount)
        {
            bool isPriceZero = false;
            if (await _UserManager.IsInRoleAsync(await _UserManager.FindByEmailAsync(User.Identity.Name), "Tutor") || User.IsInRole("Admin"))
                return RedirectToRoute("courseView", new { id = id });
            var FutureLessions = await _CourseService.GetFutureLessons(id);
            if (FutureLessions != null && FutureLessions.Count > 0)
            {
                isPriceZero = FutureLessions[0].PricePerPerson == 0 ? true : false;
            }
            if (FutureLessions.Count == 0)
            {
                //return NotFound();
                return RedirectToAction("TooLate");
            }
            ViewBag.IsPriceZero = isPriceZero;
            ViewBag.CourseId = id;
            ViewBag.CameFromLinkAccount = cameFromLinkAccount;
            return View();
        }

        // Route is course-sign-in/{id}
        [Authorize]
        public async Task<IActionResult> CourseSignIn(Guid id, string type, bool? cameFromLinkAccount)
        {

            if (await _UserManager.IsInRoleAsync(await _UserManager.FindByEmailAsync(User.Identity.Name), "Tutor") || User.IsInRole("Admin"))
                return RedirectToRoute("courseView", new { id = id });
            var FutureLessions = await _CourseService.GetFutureLessons(id);
            if (FutureLessions.Count > 0)
            {
                if (FutureLessions[0].SessionAttendees.Any(x => x.Email == User.Identity.Name && x.ClassSessionId == FutureLessions[0].ClassSessionId))
                {
                    return RedirectToRoute("MyTimetable");
                }
            }

            if (FutureLessions.Count == 0)
            {
                //return NotFound();
                return RedirectToAction("TooLate");
            }

            ViewBag.CourseId = id;
            ViewBag.CameFromLinkAccount = cameFromLinkAccount;
            if (!type.Contains("MyCourse"))
            {
                var usr = await _UserService.GetByEmail(User.Identity.Name);
                if (usr != null && usr.IsParent)
                {
                    return RedirectToRoute("GuardianEnroll", new { id = id });
                }
                else
                {
                    return RedirectToRoute("StudentEnroll", new { id = id });
                }
            }


            //return View();
            return RedirectToRoute("MyCourse");

        }

        public async Task<IActionResult> ParentStudentCouse(bool isRequestSend = false, Guid id = default)
        {
            ViewBag.RequestUserId = null;

            if (User.Identity.IsAuthenticated)
            {
                var user = await _UserManager.FindByEmailAsync(User.Identity.Name);

                if (user != null)
                {
                    if (!isRequestSend && user.IsSetupComplete && id != Guid.Empty)
                    {
                        var sessionRequest = await _CourseService.GetSessionRequestById(id);

                        if (sessionRequest != null)
                        {
                            sessionRequest.RequestUserId = user.Id;

                            await _CourseService.UpdateRequestUser(sessionRequest);
                            isRequestSend = true;
                        }
                    }

                    ViewBag.RequestUserId = user.Id;
                }
            }

            ViewBag.isRequestSend = isRequestSend;

            return View();
        }

        [Authorize]
        public async Task<IActionResult> SessionRequest(Guid id)
        {
            var user = await _UserManager.FindByEmailAsync(User.Identity.Name);

            if (user == null)
                return RedirectToRoute("MyCourse");

            if (!user.IsSetupComplete)
            {
                ViewBag.IsPriceZero = false;
                ViewBag.CourseId = null;
                ViewBag.CameFromLinkAccount = false;
                ViewBag.isFromSessionRequest = true;

                ViewBag.SessionRequestId = id;

                if (user.UserType == UserRoleType.Parent)
                {
                    return View("GuardianEnroll");
                }
                else
                {
                    return View("StudentEnroll");
                }
            }

            // User is already setup.
            // Update request immediately.
            var sessionRequest = await _CourseService.GetSessionRequestById(id);

            if (sessionRequest != null)
            {
                sessionRequest.RequestUserId = user.Id;
                await _CourseService.UpdateRequestUser(sessionRequest);
            }

            return RedirectToRoute("MyCourse", new { isRequestSend = true, id = id });
        }


        public async Task<IActionResult> CourseDetail()
        {
            ViewBag.CourseId = null;
            return View();
        }

        public async Task<IActionResult> TooLate()
        {
            return View();
        }


    }

}
