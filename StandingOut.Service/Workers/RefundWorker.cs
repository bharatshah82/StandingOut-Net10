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
    public class RefundWorker : BackgroundService
    {
        private readonly ILogger<RefundWorker> _logger;
        private readonly int _Interval;
        private readonly IUnitOfWork _UnitOfWork;
        private readonly ISessionAttendeeService _SessionAttendeeService;
        private readonly DateTimeOffset _StartTime;
        IConfiguration configuration;
        string ServiceName = "";
        bool TestMode = false;
        public RefundWorker(ILogger<RefundWorker> logger, IUnitOfWork unitOfWork, ISessionAttendeeService sessionAttendeeService, IClassSessionSubscriptionFeatureService classSessionSubscriptionFeatureService, IClassSessionService classSessionService, IVendorEarningService vendorEarningService, IConfiguration iConfig, ISettingService settingService, IFinishedLesson finishedLesson)
        {
            _logger = logger;
            _UnitOfWork = unitOfWork;
            _SessionAttendeeService = sessionAttendeeService;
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
                _StartTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, 3, 05, 0);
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
                    _logger.LogInformation($"{ServiceName}:- Refund Worker Running At : {DateTimeOffset.Now.ToString("dd/MM/yyyy hh:mm")}");
                    try
                    {
                        await DoRefundAsync(stoppingToken);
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
        private async Task DoRefundAsync(CancellationToken stoppingToken)
        {
            try
            {
                if (stoppingToken.IsCancellationRequested) return;
                //var sessionList = await _UnitOfWork.Repository<Models.ClassSession>()
                //    .Get(x => x.Refunded == false && x.Started == false && x.Ended == false && x.Complete == false && x.Course.IsDemoCourse == false
                //    && DateTime.Now > x.StartDate.AddMinutes(15), includeProperties: "SessionAttendees");

                var sessionList = await _UnitOfWork.Repository<Models.ClassSession>()
                  .Get(x => x.Refunded == false && x.Started == false && x.Ended == false && x.Complete == false && x.Course.IsDemoCourse == false
                  && DateTime.Now.ToUniversalTime() > x.StartDate.AddMinutes(15).ToUniversalTime());
                if (sessionList.Count > 0)
                {
                    foreach (var item in sessionList)
                    {
                        if (item.SessionAttendees.Count == 0)
                        {
                            item.SessionAttendees = await _UnitOfWork.Repository<Models.SessionAttendee>().Get(x => x.ClassSessionId == item.ClassSessionId);
                        }

                        bool IsRefundSuccess = false;
                        if (item.SessionAttendees.Count > 0)
                        {
                            if (item.SessionAttendees.All(x => x.Refunded == true))
                            {
                                IsRefundSuccess = true;
                            }
                            else
                            {
                                foreach (var attendee in item.SessionAttendees.Where(x => x.Refunded == false).ToList())
                                {
                                    IsRefundSuccess = await _SessionAttendeeService.Refund(item.ClassSessionId, attendee.SessionAttendeeId, false, true);
                                    if (IsRefundSuccess)
                                    {
                                        _logger.LogInformation($"{ServiceName}:- Refund success for SessionAttendeeId : {attendee.SessionAttendeeId}");
                                    }
                                    else
                                    {
                                        _logger.LogError($"{ServiceName}:- Refund failed for SessionAttendeeId : {attendee.SessionAttendeeId}");
                                    }
                                }
                            }
                        }

                        if (IsRefundSuccess)
                        {
                            item.Refunded = true;
                            item.Cancel = true;
                            await _UnitOfWork.Repository<Models.ClassSession>().Update(item);
                            #region Cancel Course
                            var course = await _UnitOfWork.Repository<Models.Course>().GetSingle(x => x.CourseId == item.CourseId && x.ClassSessions.All(x => x.Refunded == true));
                            if (course != null)
                            {
                                item.Course.Started = false;
                                item.Course.Completed = false;
                                item.Course.Cancelled = true;
                                item.Course.Published = false;
                                await _UnitOfWork.Repository<Models.Course>().Update(item.Course);
                            }
                            #endregion 
                            _logger.LogInformation($"{ServiceName}:- Refund success for ClassSessionId : {item.ClassSessionId}");
                        }

                    }
                    _logger.LogInformation($"{ServiceName}:- Refund Worker Completed At : {DateTimeOffset.Now.ToString("dd/MM/yyyy hh:mm")}");
                }
                else
                {
                    _logger.LogInformation($"{ServiceName}:- Refund Worker No Action Taken ");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ServiceName}:- {ex.Message}");
            }
        }

    }
}
