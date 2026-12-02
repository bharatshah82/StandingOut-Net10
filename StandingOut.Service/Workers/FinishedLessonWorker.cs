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
using StandingOut.Data.DTO;
using StandingOut.Shared;
using Microsoft.Extensions.Configuration;
using StandingOut.Data.Enums;

namespace StandingOut.Service.Workers
{
    public class FinishedLessonWorker : BackgroundService
    {
        private readonly ILogger<RefundWorker> _logger;
        private readonly int _Interval;
        private readonly IUnitOfWork _UnitOfWork;
        private readonly ISessionAttendeeService _SessionAttendeeService;
        private readonly DateTimeOffset _StartTime;
        private readonly IFinishedLesson _FinishedLesson;
        IConfiguration configuration;
        string ServiceName = "";
        bool TestMode = false;
        public FinishedLessonWorker(ILogger<RefundWorker> logger, IUnitOfWork unitOfWork, ISessionAttendeeService sessionAttendeeService, IClassSessionSubscriptionFeatureService classSessionSubscriptionFeatureService, IClassSessionService classSessionService, IVendorEarningService vendorEarningService, IConfiguration iConfig, ISettingService settingService,IFinishedLesson finishedLesson)
        {
            _logger = logger;
            _UnitOfWork = unitOfWork;
            _SessionAttendeeService = sessionAttendeeService;
            _FinishedLesson = finishedLesson;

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
                _StartTime = DateTime.Now.AddMinutes(-1);
                _Interval = Convert.ToInt32(ServiceUtilities.CalculateRunInterval(0, RunInterval, 0));
                #endregion

            }
            else
            {
                #region For Live
                _StartTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, 3, 10, 0);
                _StartTime = _StartTime.AddDays(1);
                _Interval = Convert.ToInt32(ServiceUtilities.CalculateRunInterval(0, 0, 24));
                #endregion
            }

            #endregion

        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            int interval = 1000;
            while (!stoppingToken.IsCancellationRequested)
            {
                if (ServiceUtilities.CanRun(_StartTime))
                {
                    interval = _Interval;
                    _logger.LogInformation($"{ServiceName}:-Finished Lesson Worker Running At: {DateTimeOffset.Now.ToString("dd/MM/yyyy hh:mm")}");
                    try
                    {
                        await DoFinishedLessonAsync(stoppingToken);
                    }
                    catch (Exception courseErrorEx)
                    {
                        

                        string message = $"Message: {courseErrorEx.Message} - Stack Trace: {courseErrorEx.StackTrace}";

                        if (courseErrorEx.InnerException != null)
                        {
                            message += $" - Inner Message: {courseErrorEx.InnerException.Message} - Inner Stack Trace: {courseErrorEx.InnerException.StackTrace}";
                        }

                        _logger.LogError(courseErrorEx, $"{ServiceName}:- {courseErrorEx.Message}");
                    }
                }
                //this must always be at the bottom
                await Task.Delay(interval, stoppingToken);
            }
        }

        //This method run for make lesson finished if lesson started and tutor not finished or not auto finished
        //This method finished lession and generate verdor earning 
        private async Task DoFinishedLessonAsync(CancellationToken stoppingToken)
        {
            try
            {
                if (stoppingToken.IsCancellationRequested) return;
                
                await _FinishedLesson.LessonFinished(ServiceName);
                _logger.LogInformation($"{ServiceName}:-Finished Lesson Worker Completed At: {DateTimeOffset.Now.ToString("dd/MM/yyyy hh:mm")}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ServiceName}:- {ex.Message}");
            }
        }


    }
}
