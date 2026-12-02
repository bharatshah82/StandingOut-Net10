using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StandingOut.Data.DTO;
using StandingOut.Data.Enums;
using Models = StandingOut.Data.Models;
using StandingOutStore.Business.Services.Interfaces;
using System.Configuration;
using Microsoft.Extensions.Configuration;

namespace StandingOut.Service.Workers
{
    public class PayoutWorker : BackgroundService
    {
        private readonly ILogger<PayoutWorker> _logger;
        private readonly IStripeService _StripeService;
        private readonly IClassSessionService _ClassSessionService;
        private readonly IVendorEarningService vendorEarningService;
        private readonly IVendorPayoutService vendorPayoutService;
        private readonly ITutorService _TutorService;
        private readonly ISettingService _SettingService;
        private readonly ISessionAttendeeService _SessionAttendeeService;
        private readonly DateTime _StartTime;
        private readonly int _Interval;
        Models.Setting settings = null;
        IConfiguration configuration;
        string ServiceName = "";
        bool TestMode = false;
        public PayoutWorker(ILogger<PayoutWorker> logger, IStripeService stripeService, IClassSessionService classSessionService,
            ITutorService tutorService, ISettingService settingService, ISessionAttendeeService sessionAttendeeService,
            IVendorEarningService vendorEarningService, IVendorPayoutService vendorPayoutService, IConfiguration iConfig)
        {
            #region Service Setting
            configuration = iConfig;
            ServiceName = configuration.GetValue<string>("AppSettings:ServiceData:Name");
            TestMode = configuration.GetValue<bool>("AppSettings:ServiceData:TestMode");
            _logger = logger;

            if (TestMode)
            {
                #region For Test
                int RunInterval = configuration.GetValue<int>("AppSettings:ServiceData:RunInterval");
                _StartTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, DateTime.Today.Hour, DateTime.Today.Minute, DateTime.Today.Second);
                _StartTime =  DateTime.Now.AddMinutes(-1);
                _Interval = Convert.ToInt32(ServiceUtilities.CalculateRunInterval(0, RunInterval, 0));
                #endregion

            }
            else
            {
                #region For Live
                _StartTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, 3, 0, 0);
                _StartTime = _StartTime.AddDays(1);
                _Interval = Convert.ToInt32(ServiceUtilities.CalculateRunInterval(0, 0, 24));
                #endregion
            }

            #endregion
            _StripeService = stripeService;
            _ClassSessionService = classSessionService;
            _TutorService = tutorService;
            _SettingService = settingService;
            _SessionAttendeeService = sessionAttendeeService;
            this.vendorEarningService = vendorEarningService;
            this.vendorPayoutService = vendorPayoutService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            int interval = 1000;
            while (!stoppingToken.IsCancellationRequested)
            {
                //check if you can run
                if (ServiceUtilities.CanRun(_StartTime))
                {
                    interval = _Interval;
                    _logger.LogInformation($"{ServiceName}:- PayoutWorker running at: {DateTimeOffset.Now.ToString("dd/MM/yyyy hh:mm")}");
                    settings = await _SettingService.Get();
                    try
                    {
                        DateTimeOffset endDateFilter = DateTimeOffset.UtcNow.Date; // Payout run date of 10th Jan means pick lessons which ended on 9th Jan
                        DateTimeOffset paymentDateFilter = DateTimeOffset.UtcNow.Date.AddDays(-7); // Payout run date of 10th Jan means pick enrolments/orders created before 3rd Jan are picked, not after that., This is due to Manual payout setup in Stripe on 7 day rolling basis.
                        var earningsToPayout = await vendorEarningService.GetVendorEarningsEligibleForPayout(endDateFilter, paymentDateFilter);
                        await DoPayoutAsync(stoppingToken, earningsToPayout);
                    }
                    catch (Exception payoutErrorEx)
                    {
                        

                        string message = $"Message: {payoutErrorEx.Message} - Stack Trace: {payoutErrorEx.StackTrace}";

                        if (payoutErrorEx.InnerException != null)
                        {
                            message += $" - Inner Message: {payoutErrorEx.InnerException.Message} - Inner Stack Trace: {payoutErrorEx.InnerException.StackTrace}";
                        }
                        _logger.LogError(payoutErrorEx, $"{ServiceName}:- {payoutErrorEx.Message}");
                    }
                }
                //this must always be at the bottom
                await Task.Delay(interval, stoppingToken);
            }
        }

        private async Task DoPayoutAsync(CancellationToken stoppingToken, List<Models.VendorEarning> vendorEarnings)
        {
            try
            {
                var listOfTutors = vendorEarnings.Where(x => x.TutorId.HasValue).Select(x => x.TutorId).Distinct();
                var listOfCompanies = vendorEarnings.Where(x => x.CompanyId.HasValue).Select(x => x.CompanyId).Distinct();
                await ProcessTutorPayouts(stoppingToken, listOfTutors, vendorEarnings);
                await ProcessCompanyPayouts(stoppingToken, listOfCompanies, vendorEarnings);
                _logger.LogInformation($"{ServiceName}:- PayoutWorker completed at: {DateTimeOffset.Now.ToString("dd/MM/yyyy hh:mm")}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ServiceName}:- {ex.Message}");
            }
        }

        private async Task ProcessCompanyPayouts(CancellationToken stoppingToken, IEnumerable<Guid?> listOfCompanies, List<Models.VendorEarning> vendorEarnings)
        {
            _logger.LogInformation($"{ServiceName}:- Running for company payout at: {DateTimeOffset.Now.ToString("dd/MM/yyyy hh:mm")}");
            if (listOfCompanies.Count() == 0)
            {
                _logger.LogInformation($"{ServiceName}:- There is no payout pending for any company on {DateTimeOffset.Now.ToString("dd-MMM-yyyy")}");
                return;
            }
            foreach (var companyId in listOfCompanies)
            {
                if (stoppingToken.IsCancellationRequested) return;

                var company = vendorEarnings.FirstOrDefault(x => x.CompanyId != null && x.CompanyId == companyId).Company;
                var companyLessons = vendorEarnings.Where(x => x.CompanyId.HasValue && x.CompanyId == companyId)
                        .Select(x => x.ClassSession).ToList();
                if (!string.IsNullOrEmpty(company.StripeConnectAccountId) && !string.IsNullOrEmpty(company.StripeConnectBankAccountId))
                {
                    var vendor = new Vendor
                    {
                        VendorId = companyId.Value,
                        VendorType = VendorType.Company,
                        StripeConnectAccountId = company.StripeConnectAccountId,
                        StripeConnectBankAccountId = company.StripeConnectBankAccountId
                    };
                    await ProcessPayoutsForVendorLessons(stoppingToken, vendor, companyLessons, vendorEarnings);
                }
            }
            _logger.LogInformation($"{ServiceName}:- Company payout completed at : {DateTimeOffset.Now.ToString("dd/MM/yyyy hh:mm")}");

        }

        private async Task ProcessTutorPayouts(CancellationToken stoppingToken, IEnumerable<Guid?> listOfTutors, List<Models.VendorEarning> vendorEarnings)
        {
            _logger.LogInformation($"{ServiceName}:- Running for tutor payout at: {DateTimeOffset.Now.ToString("dd/MM/yyyy hh:mm")}");
            if (listOfTutors.Count() == 0)
            {
                _logger.LogInformation($"{ServiceName}:- There is no payout pending for any tutor on {DateTimeOffset.Now.ToString("dd-MMM-yyyy")}");
                return;
            }

            foreach (var tutorId in listOfTutors)
            {
                var tutor = vendorEarnings.FirstOrDefault(x => x.TutorId != null && x.CompanyId == null && x.TutorId.Value == tutorId).Tutor;
                var tutorLessons = vendorEarnings.Where(x => x.TutorId.HasValue && x.CompanyId == null && x.TutorId.Value == tutorId)
                        .Select(x => x.ClassSession).ToList();
                if (!string.IsNullOrEmpty(tutor.StripeConnectAccountId) && !string.IsNullOrEmpty(tutor.StripeConnectBankAccountId))
                {
                    var vendor = new Vendor
                    {
                        VendorId = tutor.TutorId,
                        VendorType = VendorType.Tutor,
                        StripeConnectAccountId = tutor.StripeConnectAccountId,
                        StripeConnectBankAccountId = tutor.StripeConnectBankAccountId
                    };
                    await ProcessPayoutsForVendorLessons(stoppingToken, vendor, tutorLessons, vendorEarnings);
                }
            }
            _logger.LogInformation($"{ServiceName}:- Tutor payout completed at : {DateTimeOffset.Now.ToString("dd/MM/yyyy hh:mm")}");
        }
        private async Task ProcessPayoutsForVendorLessons(CancellationToken stoppingToken, Vendor vendor, List<Models.ClassSession> lessons, List<Models.VendorEarning> vendorEarnings)
        {
            foreach (var lesson in lessons)
            {
                if (stoppingToken.IsCancellationRequested) return;

                var earningsToPayout = vendorEarnings.Where(x => x.ClassSessionId == lesson.ClassSessionId && !x.VendorPayoutId.HasValue).ToList();
                var totalAmount = earningsToPayout.Sum(x => x.EarningAmount);
                if (earningsToPayout.Count > 0)
                {
                    var payoutDetails = await DoLessonPayout(vendor, lesson, totalAmount);
                    if (payoutDetails.Item2 != null)
                    {
                        if (string.IsNullOrWhiteSpace(payoutDetails.Item2.FailureCode))
                        {
                            decimal finalAmount = 0m;
                            if (payoutDetails.Item2.Amount > 0)
                            {
                                //finalAmount = Convert.ToDecimal(payoutDetails.Item2.Amount) / 100;
                                finalAmount = Convert.ToDecimal(payoutDetails.Item2.Amount) / lesson.Owner.StripeCountry.DecimalMultiplier; //change by wizcraft 16-04-2021
                            }

                            var vendorPayout = new Models.VendorPayout
                            {
                                PaymentDate = DateTime.UtcNow,
                                AmountPaid = finalAmount,
                                PaymentProviderFieldSet = new Models.PaymentProviderFieldSet
                                {
                                    PaymentProvider = PaymentProvider.Stripe,
                                    VendorPayoutId = payoutDetails.Item2.Id,
                                }
                            };
                            if (vendor.VendorType == VendorType.Tutor)
                                vendorPayout.TutorId = vendor.VendorId;
                            else
                                vendorPayout.CompanyId = vendor.VendorId;

                            var payoutRecord = await vendorPayoutService.Create(vendorPayout);
                            if (payoutRecord != null)
                            {
                                _logger.LogInformation($"{ServiceName}:- Create VendorPayout for {vendor.VendorType} : {vendor.VendorId}");
                            }

                            earningsToPayout.ForEach(x => x.VendorPayoutId = payoutRecord.VendorPayoutId);
                            await vendorEarningService.Update(earningsToPayout);
                            _logger.LogInformation($"{ServiceName}:- Update VendorEarning for {vendor.VendorType} : {vendor.VendorId}");
                        }
                        else
                        {
                            // Notify of failure..
                            _logger.LogError(new ApplicationException($"{ServiceName}:- ProcessPayoutsForVendorLessons payout for SessionId:{lesson.ClassSessionId}, amount: {totalAmount}, failure code: {payoutDetails.Item2.FailureCode}"), payoutDetails.Item2.FailureCode);
                        }
                    }
                }
            }
        }

        private async Task<(decimal amount, Stripe.Payout)> DoLessonPayout(Vendor vendor, Models.ClassSession lesson, decimal totalAmount)
        {
            var balance = await _StripeService.GetBalance(settings, vendor.StripeConnectAccountId);
            decimal totalAvailable = balance.Available.Sum(o => o.Amount);
            _logger.LogInformation($"{ServiceName}:- Payout amount = {totalAmount} and TotalBalance = {totalAvailable / lesson.Owner.StripeCountry.DecimalMultiplier} for {vendor.VendorType} Id = {vendor.VendorId}");
            //if (totalAmount * 100m <= totalAvailable)
            #region Create PayoutLog
            decimal stripeBalance = totalAvailable / lesson.Owner.StripeCountry.DecimalMultiplier;
            if (totalAmount < 1)
            {
                await CreatePayoutLog(vendor, lesson, totalAmount, stripeBalance, "Payout Not Process: Your payout amount must be one or more then one");
                return (totalAmount, null);
            }
            //else if (totalAmount > stripeBalance && lesson.Owner.StripeCountry.SupportedPayout == false)
            else if (totalAmount > stripeBalance)
            {
                await CreatePayoutLog(vendor, lesson, totalAmount, stripeBalance, "Payout Not Process: You have insufficient funds in your Stripe account for this transfer.");
                return (totalAmount, null);
            }
            /*else if (totalAmount > stripeBalance)
            {
                await CreatePayoutLog(vendor, lesson, totalAmount, stripeBalance, "You have insufficient funds in your Stripe account for this transfer.");
                return (totalAmount, null);
            }*/
            /*else if (lesson.Owner.StripeCountry.SupportedPayout == false)
            {
                await CreatePayoutLog(vendor, lesson, totalAmount, stripeBalance, "Your stripe country not supported");
                return (totalAmount, null);
            }*/
            #endregion
            if (totalAmount >= 1 && totalAmount * lesson.Owner.StripeCountry.DecimalMultiplier <= totalAvailable)//change by wizcraft 16-04-2021
            {
                var payoutResult = await _StripeService.DoPayout(settings.StripeKey, totalAmount, lesson, vendor.StripeConnectAccountId, vendor.StripeConnectBankAccountId);
                _logger.LogInformation($"{ServiceName}:- Process patout for {vendor.VendorType} :{vendor.VendorId} ");
                return payoutResult;
            }
            return (totalAmount, null);
        }

        private async Task CreatePayoutLog(Vendor vendor, Models.ClassSession lesson, decimal payoutAmount, decimal stripeBalance, string reason)
        {
            Models.PayoutFailure model = new Models.PayoutFailure
            {
                LessonId = lesson.ClassSessionId,
                VendorType = vendor.VendorType,
                VendorId = vendor.VendorId,
                PayoutAmount = payoutAmount,
                StripeBalance = stripeBalance,
                CurrencyCode = lesson.Owner.StripeCountry.CurrencyCode,
                FailureReason = reason
            };
            await vendorPayoutService.CreatePayoutLog(model);
        }
    }
}
