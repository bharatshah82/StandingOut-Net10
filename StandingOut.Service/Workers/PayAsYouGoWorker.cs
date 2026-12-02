using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StandingOut.Data;
using StandingOutStore.Business.Services.Interfaces;
using Models = StandingOut.Data.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using StandingOut.Shared.SOSharedServices.Interfaces;

namespace StandingOut.Service.Workers
{
    public class PayAsYouGoWorker : BackgroundService
    {
        private readonly ILogger<PayAsYouGoWorker> _logger;
        private readonly int _Interval;
        private readonly IUnitOfWork _UnitOfWork;
        private readonly IStripeService _StripeService;
        private readonly IPayAsYouGoService _PayAsYouGoService;
        private readonly string DestinationAccountId;
        private readonly double CalculationTime;
        IConfiguration configuration;
        string ServiceName = "";
        bool TestMode = false;
        public PayAsYouGoWorker(ILogger<PayAsYouGoWorker> logger, IUnitOfWork unitOfWork, IStripeService stripeService, IConfiguration iConfig, ISettingService settingService, IPayAsYouGoService PayAsYouGoService)
        {

            #region Service Setting
            configuration = iConfig;
            ServiceName = configuration.GetValue<string>("AppSettings:ServiceData:Name");
            TestMode = configuration.GetValue<bool>("AppSettings:ServiceData:TestMode");
            DestinationAccountId = configuration.GetValue<string>("AppSettings:ServiceData:DestinationAccountId");
            CalculationTime = configuration.GetValue<double>("AppSettings:ServiceData:CalculationTime");
            _logger = logger;

            if (TestMode)
            {
                _Interval = configuration.GetValue<int>("AppSettings:ServiceData:RunInterval");
            }
            else
            {
                _Interval = 15;
            }
            #endregion
            _UnitOfWork = unitOfWork;
            _PayAsYouGoService = PayAsYouGoService;
            _StripeService = stripeService;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation($"{ServiceName}:- PayAsYouGo Worker Running At: {DateTimeOffset.Now:dd/MM/yyyy HH:mm}");
                    await DoPayAsYouGoAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"{ServiceName}:- {ex.Message}");
                }

                // _Interval is in minutes
                await Task.Delay(TimeSpan.FromMinutes(_Interval), stoppingToken);
            }
        }

        private async Task DoPayAsYouGoAsync(CancellationToken stoppingToken)
        {
            try
            {
                if (stoppingToken.IsCancellationRequested) return;

                var result = await _PayAsYouGoService.CalculateLast7DaysBillingAsync(CalculationTime);
                if (result.Any())
                {
                    var settings = await _UnitOfWork.Repository<Models.Setting>().GetQueryable().AsNoTracking().FirstAsync();
                    foreach (var item in result)
                    {
                        var usr = item.CompanyId != null ? "CompanyId: " + item.CompanyId.ToString() : "TutorId: " + item.TutorId.ToString();
                        var sessionIds = item.Sessions.Select(x => x.ClassSessionId).Distinct().ToList();
                        if (string.IsNullOrEmpty(item.StripeCustomerId))
                        {
                            _logger.LogInformation($"{ServiceName}:- PayAsYouGo worker running but StripeCustomerId for this {usr} was not found");
                            continue;
                        }

                        if (!sessionIds.Any())
                            continue;


                        bool IsBillingSuccess = await _StripeService.ProcessBillingPaymentAsync(settings, item.StripeCustomerId, item.TotalCharges, item.CurrencyCode, 0, sessionIds, DestinationAccountId);
                        if (IsBillingSuccess)
                        {
                            await _PayAsYouGoService.MarkSessionsAsPaidAsync(sessionIds);
                        }
                        else
                        {
                            _logger.LogInformation($"{ServiceName}:- PayAsYouGo billing for this {usr} is failed");
                        }
                    }

                }
                else
                {
                    _logger.LogInformation($"{ServiceName}:- No PayAsYouGo Billing Found");
                }

                _logger.LogInformation($"{ServiceName}:- PayAsYouGo Worker Completed At: {DateTimeOffset.Now.ToString("dd/MM/yyyy hh:mm")}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ServiceName}:- {ex.Message}");
            }
        }


    }
}
