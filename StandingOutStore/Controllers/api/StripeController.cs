using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StandingOut.Data;
using StandingOut.Data.DTO;
using StandingOut.Data.Enums;
using StandingOut.Data.Models;
using StandingOut.Shared;
using StandingOut.Shared.Mapping;
using StandingOutStore.Business.Services;
using StandingOutStore.Business.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using DTO = StandingOut.Data.DTO;
using Models = StandingOut.Data.Models;
using StandingOut.Shared.Helpers.Extensions;
using StandingOut.Shared.Helpers.EmailHelper;

namespace StandingOutStore.Controllers.api
{
    [Authorize]
    [Produces("application/json")]
    [Route("api/Stripe")]
    public class StripeController : Controller
    {
        private readonly IStripeService _StripeService;
        private readonly ISessionAttendeeService _SessionAttendeeService;
        private readonly UserManager<Models.User> _UserManager;
        private readonly ITutorService _TutorService;
        private ICompanyService _CompanyService;
        private readonly IClassSessionSubscriptionFeatureService classSessionSubscriptionFeatureService;
        private readonly IClassSessionService _ClassSessionService;
        private readonly IOrderService orderService;
        private readonly ICourseService courseService;
        private readonly IUnitOfWork unitOfWork;
        private readonly IStripeCountryService _StripeCountryService;
        private readonly ISettingService _SettingService;
        private readonly IHostingEnvironment _Enviroment;
        private readonly AppSettings _AppSettings;
        private readonly ICompanySubscriptionFeatureService companySubscriptionFeatureService;
        private readonly ITutorSubscriptionFeatureService tutorSubscriptionFeatureService;
        private readonly IEmailHelper _EmailHelper;

        public StripeController(UserManager<Models.User> userManager, IStripeService stripeService,
            ISessionAttendeeService sessionAttendeeService, ITutorService tutorService, ICompanyService companyService,
            IClassSessionSubscriptionFeatureService classSessionSubscriptionFeatureService,
            IClassSessionService classSessionService, IOrderService orderService, ICourseService courseService,
            IUnitOfWork unitOfWork, IStripeCountryService stripeCountryService, ISettingService settingService,
            IHostingEnvironment hosting, IOptions<AppSettings> appSettings,
            ICompanySubscriptionFeatureService companySubscriptionFeatureService,
            ITutorSubscriptionFeatureService tutorSubscriptionFeatureService,
            IEmailHelper emailHelper
            )
        {
            _UserManager = userManager;
            _StripeService = stripeService;
            _SessionAttendeeService = sessionAttendeeService;
            _TutorService = tutorService;
            _CompanyService = companyService;
            this.classSessionSubscriptionFeatureService = classSessionSubscriptionFeatureService;
            this._ClassSessionService = classSessionService;
            this.orderService = orderService;
            this.courseService = courseService;
            this.unitOfWork = unitOfWork;
            _StripeCountryService = stripeCountryService;
            _SettingService = settingService;
            _Enviroment = hosting;
            _AppSettings = appSettings.Value;
            this.companySubscriptionFeatureService = companySubscriptionFeatureService;
            this.tutorSubscriptionFeatureService = tutorSubscriptionFeatureService;
            _EmailHelper = emailHelper;
        }

        [HttpGet("validatePromoCode")]
        [ProducesResponseType(typeof(Stripe.Coupon), 200)]
        public async Task<IActionResult> ValidatePromoCode(string promoCode)
        {
            var coupon = await _StripeService.ValidatePromoCode(promoCode);
            if (coupon != null)
            {
                return Ok(Mappings.Mapper.Map<Stripe.Coupon, DTO.Coupon>(coupon));
            }
            return Ok(null);
        }
        [HttpGet("card")]
        [ProducesResponseType(typeof(DTO.StripeCard), 200)]
        public async Task<IActionResult> GetCard()
        {
            var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
            if (string.IsNullOrEmpty(user.StripeCustomerId))
                return Ok(null);
            var stripeCard = await _StripeService.GetPaymentMethodByCustomer(user.StripeCustomerId);
            return Ok(Mappings.Mapper.Map<Stripe.PaymentMethod, DTO.StripeCard>(stripeCard));
        }

        [HttpDelete("card")]
        [ProducesResponseType(typeof(void), 200)]
        public async Task<IActionResult> DeleteCard()
        {
            var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
            if (string.IsNullOrEmpty(user.StripeCustomerId))
                throw new Exception("Customer not set up with payment provider");
            await _StripeService.DeletePaymentMethodByCustomer(user.StripeCustomerId);
            return Ok();
        }

        /// <summary>
        /// DEPRECATED - Instead use ConfirmBasketPayment..
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("confirmSessionPayment")]
        [ProducesResponseType(typeof(DTO.PaymentResponse), 200)]
        public async Task<IActionResult> ConfirmSessionPayment([FromBody] DTO.Payment model)
        {
            throw new NotImplementedException("Deprecated.. Use StripeController ConfirmBasketPayment flow");
            //try
            //{
            //    var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
            //    if (string.IsNullOrEmpty(model.PaymentMethodId) && string.IsNullOrEmpty(user.StripeCustomerId))
            //        return BadRequest("No payment method could be determined");

            //    // NOTE: Ensure we do the commission calc on Attendee Create so that we create a payment intent amount along with tutor transfer amount (using SOcut)
            //    var featureSet = await classSessionSubscriptionFeatureService.GetSubscriptionFeatureSetByClassSessionId(model.ClassSessionId);
            //    var session = await _ClassSessionService.GetById(model.ClassSessionId);
            //    var standingOutCut = await _SessionAttendeeService.CalcStandingOutCut(session, session.Owner.TutorId.Value, featureSet.ToClassSessionFeatures().Admin_CommissionPerStudent_StudentAttendancePerMonthTiers);

            //    var result = await _StripeService.ConfirmSessionPayment(user, model, standingOutCut);
            //    if (!result.RequiresAction)
            //        await _SessionAttendeeService.Create(result, user, standingOutCut);
            //    return Ok(result);
            //}
            //catch (DTO.SafeguardingException ex)
            //{
            //    // This should ONLY be triggered if the user has attempted to get around the front end validation safeguards
            //    return BadRequest("Oops! Something went wrong...");
            //}
            //catch (DTO.PaymentException ex)
            //{
            //    // To return back to the user to inform of an issue processing
            //    return BadRequest(ex.Message);
            //}
            //catch (Exception ex)
            //{
            //    // Something went wrong!
            //    return StatusCode(500, ex.Message);
            //}
        }

        /// <summary>
        /// First CreateBasketOrder before calling this..
        /// Passes in a Basket for which payment is being made. (Could be called twice eg when RequiresAction=true)
        /// - Create order for user -> returns newOrder;
        /// - foreach course  - get future lessons per course
        /// -   Create enrolment per lesson
        /// - Commit transaction
        /// - Initiate Payment - record it against Order
        /// - Send invite emails for each course
        /// - TODO later - Windows service to cleanup Courses created by WebUsers which have no enrolment..
        /// -   Assumption: Any Courses which Web Users create , they PAY for those immediately.
        /// -   Significance - To free up the tutor slots which were booked for Web User created Course.
        /// -   chk CreatorUserId to Identify Courses created by Web users...
        /// </summary>
        /// <param name="basketModel"></param>
        /// <returns></returns>
        [HttpPost("confirmBasketPayment")]
        [ProducesResponseType(typeof(DTO.PaymentResponse), 200)]
        public async Task<IActionResult> ConfirmBasketPayment([FromBody] DTO.BasketDto basketModel)
        {
            try
            {
                var user = await _UserManager.FindByEmailAsync(User.Identity.Name); // Buyer
                if (string.IsNullOrEmpty(basketModel.Payment.PaymentMethodId) && string.IsNullOrEmpty(user.StripeCustomerId))
                    return BadRequest("No payment method could be determined");

                var newOrder = await orderService.GetById(basketModel.OrderId.Value);
                if (newOrder == null) return BadRequest("Please specify a valid order to pay..");
                if (newOrder.OrderPaymentStatus == OrderPaymentStatus.Paid)
                    return Ok("Order already paid..");


                var courseId = basketModel.BasketItems.FirstOrDefault().CourseId;
                var course = await this.courseService.GetOrderedCourseById(courseId);
                var stripeCountry = course.Tutor.Users.FirstOrDefault().StripeCountry;

                SubscriptionFeatureSet featureSet = null;
                if (course != null && course.CompanyId.HasValue)
                    featureSet = await companySubscriptionFeatureService.GetSubscriptionFeatureSetByCompanyId(course.CompanyId.Value);
                else
                    featureSet = await tutorSubscriptionFeatureService.GetSubscriptionFeatureSetByTutorId(course.TutorId.Value);
                List<DTO.CommissionPerStudentTier> commissionPerStudentTiers = featureSet.ToClassSessionFeatures().Admin_CommissionPerStudent_StudentAttendancePerMonthTiers;
                //decimal vendorEarningAmount = await _SessionAttendeeService.GetVendorEarningAmount(course.CourseId, Guid.Parse(course.TutorId.ToString()), newOrder.SessionAttendees, commissionPerStudentTiers);
                decimal StandingOutCharges = await _SessionAttendeeService.GetStandingOutCharges(course.CourseId, Guid.Parse(course.TutorId.ToString()), newOrder.SessionAttendees, commissionPerStudentTiers);

                var paymentResult = await _StripeService.ConfirmOrderPayment(user, newOrder, basketModel, course, StandingOutCharges);
                await orderService.SetOrderPaymentProgress(paymentResult);
                if (paymentResult.PaymentSucceeded)
                {
                    await orderService.SendCourseInvites(user, newOrder, basketModel);
                    if (!string.IsNullOrEmpty(basketModel.VoucherCodeId))
                    {
                        var discount = new Models.Discount
                        {
                            CourseId = courseId,
                            VoucherCodeId = Guid.Parse(basketModel.VoucherCodeId),
                            UserId = user.Id
                        };
                        await unitOfWork.Repository<Models.Discount>().Insert(discount);
                    }

                }




                #region Send Email
                try
                {
                    var settings = await _SettingService.Get();
                    var tutorUser = course.Tutor.Users.FirstOrDefault();
                    string studentFullName = user.FirstName + " " + user.LastName;
                    #region  Prepare Invitation Email Data
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    var currentTime = DateTime.UtcNow;
                    var availableSessions = course.ClassSessions.Where(x => !x.IsDeleted && currentTime <= x.StartDate.UtcDateTime.AddMinutes(14)).OrderBy(x => x.StartDate).ToList();
                    var coursePriceTotal = availableSessions.Sum(x => x.PricePerPerson);
                    string timeZoneString = course.StartDate?.ToTimeZoneDisplay() ?? string.Empty;
                    if (availableSessions.Count > 0)
                    {
                        sb.Append("<table style='border-collapse:collapse; width:100%;'>");
                        sb.Append("<thead><tr>");
                        sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;'>Lesson Name</th>");
                        sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;  width: 25%;'>Description</th>");
                        sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;'>Subject</th>");
                        sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;'>Level</th>");
                        sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;'> Date & Time</th>");
                        sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;'>Price</th>");
                        sb.Append("</tr></thead>");
                        sb.Append("<tbody>");
                        foreach (var item in availableSessions)
                        {
                            sb.Append("<tr style='font-size: 12px;'>");
                            sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;'>" + item.Name + "</td>");
                            sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;  width: 25%;'>" + item.LessonDescriptionBody + "</td>");
                            sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;'>" + item.Subject.Name + "</td>");
                            sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;'>" + item.StudyLevel.Name + "</td>");
                            sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;'>" + item.StartDate.ToString("dd-MM-yyyy hh:mm tt") + "</td>");
                            sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;'>" + stripeCountry.CurrencySymbol + (item.PricePerPerson > 0 ? item.PricePerPerson.ToString("#.##") : "0.00") + "</td>");
                            sb.Append("</tr>");
                        }
                        sb.Append("</tbody>");
                        sb.Append("</table>");

                    }
                    #endregion

                    string templateName = "TutorStudentSignedUpLesson.html";
                    string emailsubject = studentFullName + $" has signed up to your lesson";
                    #region Purchase notification email send to tutor
                    var filds = new Dictionary<string, string>
                      {
                         { "siteUrl", _AppSettings.MainSiteUrl },
                         { "studentFullName", studentFullName },
                         { "tutorFullName", course.Tutor.Name },
                         { "courseName", course.Name },
                         { "courseDateTime", DateTimeOffset.Parse(course.StartDate.Value.ToString()).ToString("dd-MM-yyyy hh:mm tt") },
                         { "coursePrice", stripeCountry.CurrencySymbol + (coursePriceTotal>0?coursePriceTotal.ToString("#.##"):"0.00") },
                         { "courseDescription",course.Description },
                         { "classSessionDetail",sb.ToString() }
                      };
                    await _EmailHelper.SendEmailWithTemplate(tutorUser.Email, emailsubject, templateName, filds);
                    if (course.Company != null)
                    {
                        filds["tutorFullName"] = course.Company.Name;
                        await _EmailHelper.SendEmailWithTemplate(course.Company.EmailAddress, emailsubject, templateName, filds);
                    }
                    #endregion





                    //await Utilities.EmailUtilities.SendTemplateEmail(settings.SendGridApi,
                    //System.IO.Path.Combine(_Enviroment.ContentRootPath, "Templates\\TutorStudentSignedUpLesson.html"),
                    //new Dictionary<string, string>()
                    //{
                    //            { "{{siteUrl}}", _AppSettings.MainSiteUrl },
                    //            { "{{studentFullName}}", studentFullName },
                    //            { "{{tutorFullName}}", course.Tutor.Name },
                    //            { "{{lessonName}}", course.Name },
                    //            { "{{lessonStartDate}}", DateTimeOffset.Parse(course.StartDate.Value.ToString()).ToString("dd-MM-yyyy hh:mm tt") },
                    //            { "{{lessonPrice}}", stripeCountry.CurrencySymbol + course.PricePerPerson.ToString("#.##") },
                    //            { "{{classSessionId}}", course.CourseId.ToString() }
                    //}, tutorUser.Email, settings.SendGridFromEmail, studentFullName + $" has signed up to your lesson");

                    //#region Email to Comapny
                    //if (course.Company != null)
                    //{
                    //    await Utilities.EmailUtilities.SendTemplateEmail(settings.SendGridApi,
                    //  System.IO.Path.Combine(_Enviroment.ContentRootPath, "Templates\\TutorStudentSignedUpLesson.html"),
                    //  new Dictionary<string, string>()
                    //    {
                    //            { "{{siteUrl}}", _AppSettings.MainSiteUrl },
                    //            { "{{studentFullName}}", studentFullName },
                    //            { "{{tutorFullName}}", course.Company.Name },
                    //            { "{{lessonName}}", course.Name },
                    //            { "{{lessonStartDate}}", DateTimeOffset.Parse(course.StartDate.Value.ToString()).ToString("dd-MM-yyyy hh:mm tt") },
                    //            { "{{lessonPrice}}", stripeCountry.CurrencySymbol + course.PricePerPerson.ToString("#.##") },
                    //            { "{{classSessionId}}", course.CourseId.ToString() }
                    //    }, course.Company.EmailAddress, settings.SendGridFromEmail, studentFullName + $" has signed up to your lesson");
                    //}
                    //#endregion
                }
                catch { }

                #endregion

                return Ok(paymentResult);

                // NOTE: Ensure we do the commission calc on Lesson End so that we create a tutor transfer along with tutor transfer amount (and calc the SOcut then)
            }
            catch (DTO.PaymentException)
            {
                return BadRequest("Oops! Something went wrong...");
                // Log Payment exception to error log
                // To return back to the user to inform of an issue processing
                // return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                // Something went wrong!
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("createBasketOrder")]
        [ProducesResponseType(typeof(DTO.BasketCreateOrderResponse), 200)]
        public async Task<IActionResult> CreateBasketOrder([FromBody] DTO.BasketDto basketModel)
        {
            var response = new DTO.BasketCreateOrderResponse { Basket = basketModel };
            var user = await _UserManager.FindByEmailAsync(User.Identity.Name); // Buyer

            using (var transaction = unitOfWork.GetContext().Database.BeginTransaction())
            {
                Models.Order newOrder;
                Models.VoucherCode voucher = null;
                if (!basketModel.OrderId.HasValue || basketModel.OrderId == Guid.Empty)
                {
                    newOrder = await orderService.CreateNewOrder(user, basketModel);
                }
                else
                {
                    newOrder = await orderService.GetById(basketModel.OrderId.Value);
                }
                if (newOrder == null) response.FailResponses.Add(
                    new KeyValuePair<string, string>(basketModel.BasketId.ToString(), "Unable to create order"));

                var stripeCountry = await _StripeCountryService.GetById(Guid.Parse(user.StripeCountryID.ToString()));
                bool supportedPayout = stripeCountry != null ? stripeCountry.SupportedPayout : true;
                var setting = await _SettingService.Get();
                // Course-lesson has age, maxpersons, priceperperson

                if (basketModel.VoucherCodeId != null)
                {
                    voucher = await unitOfWork.Repository<Models.VoucherCode>().GetSingle(x => x.VoucherCodeId == Guid.Parse(basketModel.VoucherCodeId));
                }

                var createEnrolmentsResult = await CreateCourseEnrolments(user, newOrder, basketModel, setting, voucher);
                if (createEnrolmentsResult.response.FailResponses.Any())
                {
                    return BadRequest(createEnrolmentsResult.response);
                }
                decimal finalCourseAmount = CalculateOrderTotal(createEnrolmentsResult.attendees);
                //if (voucher != null){finalCourseAmount = finalCourseAmount - ((finalCourseAmount * voucher.PercentageDiscount) / 100); }
                basketModel.TotalToPay = finalCourseAmount;
                var updOrder = await orderService.UpdateOrderTotal(newOrder, basketModel.TotalToPay);
                if (updOrder == null)
                    response.FailResponses.Add(
                        new KeyValuePair<string, string>(response.OrderId.ToString(), "Unable to give order totals"));

                if (response.FailResponses.Any())
                    return BadRequest(response);

                response.OrderId = newOrder.OrderId;
                transaction.Commit();
            }
            ;

            return Ok(response);
        }

        private BasketCreateOrderResponse ValidateSessionEnrolmentRequest(Models.ClassSession classSession, User user)
        {
            BasketCreateOrderResponse response = new BasketCreateOrderResponse();

            if (!user.DateOfBirth.HasValue || (classSession.IsUnder16 && user.DateOfBirth.Value.AddYears(19) < DateTime.UtcNow))
                response.FailResponses.Add(new KeyValuePair<string, string>(classSession.ClassSessionId.ToString(),
                    "User (" + user.Id + ") attempted to access a underage lesson"));
            else if (!classSession.IsUnder16 && user.DateOfBirth.Value.AddYears(17) > DateTime.UtcNow)
                response.FailResponses.Add(new KeyValuePair<string, string>(classSession.ClassSessionId.ToString(),
                    "User (" + user.Id + ") attempted to access a overage lesson"));

            if (classSession.SessionAttendees.Any(x => x.UserId == user.Id && !x.IsDeleted && !x.Refunded && !x.Removed))
                response.FailResponses.Add(new KeyValuePair<string, string>(classSession.ClassSessionId.ToString(),
                    "You've already signed up to this lesson!"));

            if (classSession.SessionAttendees.Count(x => !x.IsDeleted && !x.Refunded && !x.Removed) >= classSession.Course.MaxClassSize)
                response.FailResponses.Add(new KeyValuePair<string, string>(classSession.ClassSessionId.ToString(),
                    "It looks like this lesson has filled up. Not to worry though, there's plenty more excellent sessions to choose from!"));

            return response;
        }

        private async Task<(BasketCreateOrderResponse response, List<Models.SessionAttendee> attendees)> CreateCourseEnrolments(User user, Models.Order newOrder, BasketDto basketModel, Models.Setting setting, Models.VoucherCode voucher)
        {
            List<Models.SessionAttendee> sessionAttendees = new List<Models.SessionAttendee>();
            BasketCreateOrderResponse response = new BasketCreateOrderResponse();
            foreach (var bi in basketModel.BasketItems)
            {
                // Ideally basketItem should have ClassSessions as user UI should be shown how many lessons and at what times they are enroling for
                var classSessions = await courseService.GetFutureLessons(bi.CourseId);

                foreach (var session in classSessions)
                {
                    var validationResponse = ValidateSessionEnrolmentRequest(session, user);
                    if (validationResponse.FailResponses.Any())
                    {
                        return (validationResponse, sessionAttendees);
                    }

                    var sessionAttendee = await _ClassSessionService.Enrol(user, session.ClassSessionId, newOrder, setting, voucher);
                    if (sessionAttendee != null)
                    {
                        sessionAttendees.Add(sessionAttendee);
                    }
                    else
                    {
                        response.FailResponses.Add(
                            new KeyValuePair<string, string>(
                                session.ClassSessionId.ToString(), "No more spaces on session."));
                    }
                }
            }
            return (response, sessionAttendees);
        }

        private decimal CalculateOrderTotal(List<Models.SessionAttendee> enrolments)
        {
            return enrolments.Sum(a => a.AmountCharged);
        }

        [HttpPatch("connectPaymentMethod")]
        [ProducesResponseType(typeof(DTO.StripeCard), 200)]
        public async Task<IActionResult> ConnectPaymentMethod([FromBody] DTO.PaymentCardConnect model)
        {
            try
            {
                var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
                var result = await _StripeService.ConnectPaymentMethod(user, model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost("pagedReceipts")]
        [ProducesResponseType(typeof(DTO.StripePagedList<DTO.ReceiptIndex>), 200)]
        public async Task<IActionResult> GetPagedReceipts([FromBody] DTO.StripeSearch model)
        {
            if (await _UserManager.IsInRoleAsync(await _UserManager.FindByEmailAsync(User.Identity.Name), "Tutor") || User.IsInRole("Admin"))
                Forbid();
            var user = await _UserManager.FindByNameAsync(User.Identity.Name);
            return Ok(await _StripeService.GetPagedReceipts(model, user));
        }

        [Authorize]
        [HttpGet("StripeConnectRedirect")]
        [ProducesResponseType(typeof(string), 200)]
        public async Task<IActionResult> GetStripeConnectRedirect()
        {
            if (!await _UserManager.IsInRoleAsync(await _UserManager.FindByEmailAsync(User.Identity.Name), "Tutor"))
                Forbid();
            var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
            //var tutor = await _TutorService.GetById(user.TutorId.Value);
            var redirect = await _StripeService.GetStripeConnectOAuthLink(user);
            return Ok(redirect);
        }


        [Authorize]
        [HttpGet("BankAccounts")]
        [ProducesResponseType(typeof(IEnumerable<DTO.StripeBankAccount>), 200)]
        public async Task<IActionResult> GetBankAccounts()
        {
            List<Stripe.BankAccount> accounts = new List<Stripe.BankAccount>();
            if (await _UserManager.IsInRoleAsync(await _UserManager.FindByEmailAsync(User.Identity.Name), "Tutor"))
            {
                var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
                var tutor = await _TutorService.GetById(user.TutorId.Value);
                accounts = await _StripeService.GetBankAccounts(tutor: tutor);
            }
            else if (await _UserManager.IsInRoleAsync(await _UserManager.FindByEmailAsync(User.Identity.Name), "Admin"))
            {
                var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
                var company = await _CompanyService.GetByAdminUser(user);
                accounts = await _StripeService.GetBankAccounts(company: company);
            }
            else
            {
                Forbid();
            }
            return Ok(Mappings.Mapper.Map<List<Stripe.BankAccount>, List<DTO.StripeBankAccount>>(accounts));
        }

        [Authorize]
        [HttpGet("LoginLink")]
        [ProducesResponseType(typeof(string), 200)]
        public async Task<IActionResult> GetLoginLink()
        {

            string redirect = string.Empty;
            if (await _UserManager.IsInRoleAsync(await _UserManager.FindByEmailAsync(User.Identity.Name), "Tutor"))
            {
                var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
                var tutor = await _TutorService.GetById(user.TutorId.Value);
                redirect = await _StripeService.GetLoginLink(tutor.StripeConnectAccountId);
            }
            else if (await _UserManager.IsInRoleAsync(await _UserManager.FindByEmailAsync(User.Identity.Name), "Admin"))
            {
                var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
                var company = await _CompanyService.GetByAdminUser(user);
                redirect = await _StripeService.GetLoginLink(company.StripeConnectAccountId);
            }
            else
            {
                Forbid();
            }
            return Ok(redirect);
        }

        [Authorize]
        [HttpPatch("StripeConnect/Bank/{bankId}")]
        [ProducesResponseType(typeof(string), 200)]
        public async Task<IActionResult> UpdateBank(string bankId)
        {

            var user = await _UserManager.FindByEmailAsync(User.Identity.Name);

            if (await _UserManager.IsInRoleAsync(await _UserManager.FindByEmailAsync(User.Identity.Name), "Tutor"))
            {

                var tutor = await _TutorService.GetById(user.TutorId.Value);
                if (string.IsNullOrEmpty(tutor.StripeConnectBankAccountId) || tutor.StripeConnectBankAccountId != bankId)
                {
                    tutor.StripeConnectBankAccountId = bankId;
                    tutor = await _TutorService.Update(tutor);
                }
            }
            else if (await _UserManager.IsInRoleAsync(await _UserManager.FindByEmailAsync(User.Identity.Name), "Admin"))
            {

                var company = await _CompanyService.GetByAdminUser(user);
                if (string.IsNullOrEmpty(company.StripeConnectBankAccountId) || company.StripeConnectBankAccountId != bankId)
                {
                    company.StripeConnectBankAccountId = bankId;
                    company = await _CompanyService.Update(company);
                }
            }
            else
            {
                return Forbid();
            }
            return Ok();




            //if (!await _UserManager.IsInRoleAsync(await _UserManager.FindByEmailAsync(User.Identity.Name), "Tutor"))
            //    Forbid();
            //if (string.IsNullOrWhiteSpace(bankId))
            //{
            //    return BadRequest();
            //}

            //var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
            //var tutor = await _TutorService.GetById(user.TutorId.Value);
            //tutor.StripeConnectBankAccountId = bankId;
            //tutor = await _TutorService.Update(tutor);
            //return Ok();
        }



    }
}