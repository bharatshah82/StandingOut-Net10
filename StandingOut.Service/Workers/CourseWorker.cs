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
using Microsoft.Extensions.Configuration;

namespace StandingOut.Service.Workers
{
    public class CourseWorker : BackgroundService
    {
        private readonly ILogger<CourseWorker> _logger;
        private readonly int _Interval;
        private readonly IUnitOfWork _UnitOfWork;
        IConfiguration configuration;
        string ServiceName = "";
        bool TestMode = false;
        public CourseWorker(ILogger<CourseWorker> logger, IUnitOfWork unitOfWork, IConfiguration iConfig)
        {
            _logger = logger;

            _UnitOfWork = unitOfWork;

            #region Service Setting
            configuration = iConfig;
            ServiceName = configuration.GetValue<string>("AppSettings:ServiceData:Name");
            TestMode = configuration.GetValue<bool>("AppSettings:ServiceData:TestMode");
            _logger = logger;

            if (TestMode)
            {
                #region For Test
                int RunInterval = configuration.GetValue<int>("AppSettings:ServiceData:RunInterval");
                _Interval = Convert.ToInt32(ServiceUtilities.CalculateRunInterval(0, RunInterval, 0));
                #endregion

            }
            else
            {
                #region For Live
                _Interval = Convert.ToInt32(ServiceUtilities.CalculateRunInterval(0, 15, 0));
                #endregion
            }

            #endregion
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            while (!stoppingToken.IsCancellationRequested)
            {
                
                try
                {
                    _logger.LogInformation($"{ServiceName}:- Course worker running at: {DateTimeOffset.Now.ToString("dd/MM/yyyy hh:mm")}");
                    await DoCleanUpAsync(stoppingToken);
                    _logger.LogInformation($"{ServiceName}:- Course worker completed at: {DateTimeOffset.Now.ToString("dd/MM/yyyy hh:mm")}");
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
                //this must always be at the bottom
                await Task.Delay(_Interval, stoppingToken);
            }
        }

        private async Task DoCleanUpAsync(CancellationToken stoppingToken)
        {
            try
            {
                if (stoppingToken.IsCancellationRequested) return;
                var StudentParentCourse = await _UnitOfWork.Repository<Models.Course>().Get(x => x.UniqueNumber != null, includeProperties: "ClassSessions");
                if (StudentParentCourse.Count == 0)
                {
                    _logger.LogInformation($"{ServiceName}:- Course worker no action taken");
                }
                else
                {
                    foreach (var item in StudentParentCourse)
                    {
                        if (DateTime.Now.ToUniversalTime() >= item.CreatedDate.Value.AddMinutes(15).ToUniversalTime())
                        {
                            var IsCoursePurchase = await _UnitOfWork.Repository<Models.OrderItem>().GetSingle(x => x.CourseId == item.CourseId);
                            if (IsCoursePurchase == null)
                            {

                                foreach (var cls in item.ClassSessions)
                                {
                                    var sessionInvite = await _UnitOfWork.Repository<Models.SessionInvite>().Get(x => x.ClassSessionId == cls.ClassSessionId);
                                    if (sessionInvite.Count > 0)
                                    {
                                        await _UnitOfWork.Repository<Models.SessionInvite>().Delete(sessionInvite);
                                    }
                                }
                                await _UnitOfWork.Repository<Models.ClassSession>().Delete(item.ClassSessions);
                                await _UnitOfWork.Repository<Models.Course>().Delete(item);
                            }
                        }
                    }
                    
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ServiceName}:- {ex.Message}");
            }
        }


    }
}
