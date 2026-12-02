
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace StandingOutStore.Middlewares
{
    public static class RoutesContainer
    {
        public static IEndpointRouteBuilder MapApplicationRoutes(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapMyAreaRoutes();
            endpoints.MapSearchAndCourseRoutes();
            endpoints.MapEnrollmentRoutes();
            endpoints.MapStaticPageRoutes();
            endpoints.MapPublicPageRoutes();
            endpoints.MapPlanRoutes();

            endpoints.MapControllerRoute("Default", "{controller=Home}/{action=Index}/{id?}");
            return endpoints;
        }

        private static void MapMyAreaRoutes(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapControllerRoute("MyTimetable", "my/timetable", new { area = "My", controller = "Home", action = "Timetable" });
            endpoints.MapControllerRoute("MySafeguarding", "my/safeguarding", new { area = "My", controller = "Home", action = "Safeguarding" });
            endpoints.MapControllerRoute("MySettings", "my/settings", new { area = "My", controller = "Home", action = "Settings" });
            endpoints.MapControllerRoute("MyReceipts", "my/receipts", new { area = "My", controller = "Home", action = "Receipts" });
            endpoints.MapControllerRoute("MyLms", "my/lms", new { area = "My", controller = "Home", action = "Lms" });
            endpoints.MapControllerRoute("MyAssessment", "my/assessment", new { area = "My", controller = "Home", action = "assessment" });

            // Default area routing
            endpoints.MapControllerRoute(
                name: "areaRoute",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
        }

        private static void MapSearchAndCourseRoutes(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapControllerRoute("InviteToRegister", "invite-to-register", new { controller = "Home", action = "InviteToRegister" });
            endpoints.MapControllerRoute("CompanyPlans", "company-plans", new { controller = "Home", action = "Pricing" });
            endpoints.MapControllerRoute("TutorPlans", "tutor-plans", new { controller = "Home", action = "Pricing" });

            endpoints.MapControllerRoute(name: "Search", pattern: "find-a-lesson/{*data}", defaults: new { controller = "Search", action = "CourseSearch" });
            endpoints.MapControllerRoute(name: "MainSearch", pattern: "main-search/{*data}", defaults: new { controller = "Search", action = "MainSearch" });
            endpoints.MapControllerRoute(name: "TutorCourseSearch", pattern: "tutor-course-search/{*data}", defaults: new { controller = "Search", action = "TutorCourseSearch" });
            endpoints.MapControllerRoute(name: "TutorSearch", pattern: "tutor-search/{*data}", defaults: new { controller = "Search", action = "TutorSearch" });
            endpoints.MapControllerRoute(name: "CourseSearch", pattern: "course-search/{*data}", defaults: new { controller = "Search", action = "CourseSearch" });

            endpoints.MapControllerRoute(name: "MyCourse", pattern: "my-course", defaults: new { controller = "Course", action = "ParentStudentCouse" });
            endpoints.MapControllerRoute(name: "TutorIdVerification", pattern: "tutor-id-verification", defaults: new { controller = "Home", action = "GetPayoutStatus" });
            endpoints.MapControllerRoute(name: "CompanyIdVerification", pattern: "company-id-verification", defaults: new { controller = "Home", action = "GetPayoutStatus" });
            endpoints.MapControllerRoute(name: "SupportGuides", pattern: "company-support-guides", defaults: new { controller = "Home", action = "CompanySupportGuides" });
            endpoints.MapControllerRoute(name: "SupportGuides", pattern: "tutor-support-guides", defaults: new { controller = "Home", action = "TutorSupportGuides" });

            endpoints.MapControllerRoute("CompanyView", "company/{id}", new { controller = "Company", action = "View" });
            endpoints.MapControllerRoute("TutorView", "tutor/{id}", new { controller = "Tutors", action = "View" });
        }

        private static void MapEnrollmentRoutes(this IEndpointRouteBuilder endpoints)
        {
            // Course
            endpoints.MapControllerRoute("courseView", "Invitation-course-detail/{id}", new { controller = "Course", action = "View" });
            endpoints.MapControllerRoute("courseDetail", "course-details", new { controller = "Course", action = "CourseDetail" });
            endpoints.MapControllerRoute("StudentEnroll", "course-student-enroll/{id}", new { controller = "Course", action = "StudentEnroll" });
            endpoints.MapControllerRoute("GuardianEnroll", "course-guardian-enroll/{id}", new { controller = "Course", action = "GuardianEnroll" });
            endpoints.MapControllerRoute("SessionRequest", "session-request/{id}/{type}", new { controller = "Course", action = "SessionRequest" });
            endpoints.MapControllerRoute("CourseSignIn", "course-sign-in/{id}/{type}", new { controller = "Course", action = "CourseSignIn" });

            // Lessons
            endpoints.MapControllerRoute("LessonView", "lesson/{id}", new { controller = "Lessons", action = "View" });
            endpoints.MapControllerRoute("StudentEnroll", "student-enroll/{id}", new { controller = "Lessons", action = "StudentEnroll" });
            endpoints.MapControllerRoute("GuardianEnroll", "guardian-enroll/{id}", new { controller = "Lessons", action = "GuardianEnroll" });

            endpoints.MapControllerRoute("SignIn", "login", new { controller = "Home", action = "SignIn" });
        }

        private static void MapStaticPageRoutes(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapControllerRoute("TermsOfUse", "terms-of-use", new { controller = "Pages", action = "TermsOfUse" });
            endpoints.MapControllerRoute("OnlineSafetySafeguarding", "online-safety-safeguarding", new { controller = "Pages", action = "OnlineSafetySafeguarding" });
            endpoints.MapControllerRoute("SafeguardingPolicy", "safeguarding-policy", new { controller = "Pages", action = "SafeguardingPolicy" });
            endpoints.MapControllerRoute("AcceptableUse", "website-acceptable-use-policy", new { controller = "Pages", action = "AcceptableUse" });
            endpoints.MapControllerRoute("CookiePolicy", "cookie-policy", new { controller = "Pages", action = "CookiePolicy" });
            endpoints.MapControllerRoute("PrivacyPolicy", "privacy-policy", new { controller = "Pages", action = "PrivacyPolicy" });
            endpoints.MapControllerRoute("TermsAndConditions", "terms-of-website-use", new { controller = "Pages", action = "TermsAndConditions" });
            endpoints.MapControllerRoute("CancellationForm", "cancellation-form", new { controller = "Pages", action = "CancellationForm" });
            endpoints.MapControllerRoute("ClassroomSellingPage", "our-virtual-classroom", new { controller = "Pages", action = "ClassroomSellingPage" });
        }

        private static void MapPublicPageRoutes(this IEndpointRouteBuilder endpoints)
        {
            // Interactive pages
            endpoints.MapControllerRoute("ClassRoom", "digital-classroom", new { controller = "Home", action = "ClassRoom" });
            endpoints.MapControllerRoute("ContactUs", "contact-us", new { controller = "Home", action = "ContactUs" });
            endpoints.MapControllerRoute("EducationPartnerships", "education-partnerships", new { controller = "Home", action = "EducationPartnerships" });
            endpoints.MapControllerRoute("ContactUsComplete", "contact-us-complete", new { controller = "Home", action = "ContactUsComplete" });
            endpoints.MapControllerRoute("WaitingList", "waiting-list", new { controller = "Home", action = "WaitingList" });

            // New design
            endpoints.MapControllerRoute("ClassRoom", "digital-classroom", new { controller = "Home", action = "ClassRoom" });
            endpoints.MapControllerRoute("Pricing", "pricing", new { controller = "Home", action = "Pricing" });
            endpoints.MapControllerRoute("About", "about", new { controller = "Home", action = "About" });
            endpoints.MapControllerRoute("Safeguarding", "safeguarding", new { controller = "Home", action = "Safeguarding" });

            // Tutors
            endpoints.MapControllerRoute("Overview", "tutors/overview", new { controller = "Tutors", action = "OverView" });
            endpoints.MapControllerRoute("HowItWorks", "tutors/how-it-works", new { controller = "Tutors", action = "HowItWorks" });
            endpoints.MapControllerRoute("JoinAsTutor", "tutors/join-as-tutor", new { controller = "Tutors", action = "JoinAsTutor" });

            // Students & parents
            endpoints.MapControllerRoute("Overview", "students-parents/overview", new { controller = "StudentsParents", action = "OverView" });
            endpoints.MapControllerRoute("HowItWorks", "students-parents/how-it-works", new { controller = "StudentsParents", action = "HowItWorks" });

            // Agencies
            endpoints.MapControllerRoute("Overview", "agencies/overview", new { controller = "Company", action = "OverView" });
            endpoints.MapControllerRoute("HowItWorks", "agencies/how-it-works", new { controller = "Company", action = "HowItWorks" });
        }

        private static void MapPlanRoutes(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapControllerRoute("CompanyPlans", "company/plans", new { area = "Admin", controller = "CompanyRegister", action = "Index" });
            endpoints.MapControllerRoute("TutorPlans", "tutor/plans", new { area = "Tutor", controller = "Register", action = "Index" });
        }
    }
}