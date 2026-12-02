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
using StandingOut.Data.Models;

namespace StandingOut.Service.Workers
{
    public class CommissionWorker : BackgroundService
    {
        private readonly ILogger<CommissionWorker> _logger;
        private readonly int _Interval;
        private readonly IUnitOfWork _UnitOfWork;
        IConfiguration configuration;
        string ServiceName = "";
        bool TestMode = false;
        public CommissionWorker(ILogger<CommissionWorker> logger, IUnitOfWork unitOfWork, IConfiguration iConfig)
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
                    
                    await ProcessCommissionAsync(stoppingToken);
                    
                }
                catch (Exception Ex)
                {

                    string message = $"Message: {Ex.Message} - Stack Trace: {Ex.StackTrace}";

                    if (Ex.InnerException != null)
                    {
                        message += $" - Inner Message: {Ex.InnerException.Message} - Inner Stack Trace: {Ex.InnerException.StackTrace}";
                    }
                    _logger.LogError(Ex, $"{ServiceName}:- {Ex.Message}");
                }

                //this must always be at the bottom
                await Task.Delay(_Interval, stoppingToken);
            }
        }

        private async Task ProcessCommissionAsync(CancellationToken stoppingToken)
        {
            if (stoppingToken.IsCancellationRequested)
                return;

            const string workerName = "CommissionWorker";

            var processDate = DateTime.UtcNow.AddMonths(-1);
            int day = processDate.Day;
            int month = processDate.Month;
            int year = processDate.Year;

            var run = await _UnitOfWork.Repository<ServiceWorker>().GetSingle(x =>x.WorkerName == workerName && x.RunMonth == month && x.RunYear == year);

            // Already completed => do nothing
            if (run?.Status == "Completed")
            {
                _logger.LogInformation($"Commission worker already completed for {month}/{year}");

                return;
            }

            // First run
            if (run == null)
            {
                run = new ServiceWorker
                {
                    WorkerName = workerName,
                    RunDay= day,
                    RunMonth = month,
                    RunYear = year,
                    Status = "Running",
                    StartedDate = DateTime.UtcNow,
                    RetryCount = 0
                };

                await _UnitOfWork.Repository<ServiceWorker>().Insert(run);
            }
            else
            {
                // Retry after failure
                run.Status = "Running";
                run.RetryCount++;
                run.ErrorMessage = null;

                await _UnitOfWork.Repository<ServiceWorker>().Update(run);
            }

            try
            {
                _logger.LogInformation($"{ServiceName}:- Commission worker running for {month}/{year} at: {DateTimeOffset.Now.ToString("dd/MM/yyyy hh:mm")}");
                #region Process Commission
                var startDate = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
                var endDate = startDate.AddMonths(1);
                var attendees = await _UnitOfWork.Repository<Models.SessionAttendee>().Get(x => !x.IsDeleted && !x.Refunded && !x.ClassSession.Cancel && x.CreatedDate >= startDate && x.CreatedDate < endDate);
                if (attendees.Count == 0)
                {
                    return;
                }

                var commissionData = attendees.GroupBy(x => new { x.TutorId, x.CompanyId })
                .Select(g =>
                {
                    decimal revenue = g.Sum(x => x.AmountCharged);
                    decimal commission =
                        revenue <= 500 ? 0.10m :
                        revenue <= 2000 ? 0.08m :
                        revenue <= 5000 ? 0.06m :
                        0.04m;

                    return new CommissionCalculationDto
                    {
                        TutorId = g.Key.TutorId,
                        CompanyId = g.Key.CompanyId,
                        IsCompanyTutor = g.Key.CompanyId.HasValue,
                        Revenue = revenue,
                        Commission = commission
                    };
                })
                .ToList();

                #region Update Tutor Commission
                var tutorList = commissionData.Where(x => !x.IsCompanyTutor).ToList();
                _logger.LogInformation($"Found {tutorList.Count} records tutor for update commission records");
                foreach (var t in tutorList)
                {
                    var tutor = await _UnitOfWork.Repository<Models.Tutor>().GetSingle(x => x.TutorId == t.TutorId);
                    if (tutor == null)
                    { continue; }
                    tutor.Commission = t.Commission;
                    await _UnitOfWork.Repository<Models.Tutor>().Update(tutor);
                }
                #endregion

                #region Update Tutor Commission

                var companyList = commissionData.Where(x => x.IsCompanyTutor).GroupBy(x => x.CompanyId)
                    .Select(g =>
                    {
                        decimal totalRevenue = g.Sum(x => x.Revenue);
                        decimal commission =
                            totalRevenue <= 500 ? 0.10m :
                            totalRevenue <= 2000 ? 0.08m :
                            totalRevenue <= 5000 ? 0.06m :
                            0.04m;

                        return new CompanyCommissionDto
                        {
                            TutorIds = g.Where(x => x.TutorId.HasValue).Select(x => x.TutorId.Value).Distinct().ToList(),
                            CompanyId = g.Key,
                            Revenue = totalRevenue,
                            Commission = commission
                        };
                    }).ToList();
                _logger.LogInformation($"{ServiceName}:- Found {companyList.Count} records company for update commission records");
                foreach (var c in companyList)
                {
                    var company = await _UnitOfWork.Repository<Models.Company>().GetSingle(x => x.CompanyId == c.CompanyId);
                    if (company == null)
                    { continue; }
                    company.Commission = c.Commission;
                    await _UnitOfWork.Repository<Models.Company>().Update(company);
                    foreach (var t in c.TutorIds)
                    {
                        var tutor = await _UnitOfWork.Repository<Models.Tutor>().GetSingle(x => x.TutorId == t);
                        if (tutor == null)
                        { continue; }
                        tutor.Commission = c.Commission;
                        await _UnitOfWork.Repository<Models.Tutor>().Update(tutor);
                    }

                }
                #endregion

                #endregion
                run.Status = "Completed";
                run.CompletedDate = DateTime.UtcNow;
                run.ErrorMessage = null;
                await _UnitOfWork.Repository<ServiceWorker>().Update(run);
                _logger.LogInformation($"{ServiceName}:- Commission worker completed successfully for {month}/{year} at: {DateTimeOffset.Now.ToString("dd/MM/yyyy hh:mm")}");
            }
            catch (Exception ex)
            {
                run.Status = "Failed";
                run.ErrorMessage = ex.ToString();

                await _UnitOfWork.Repository<ServiceWorker>().Update(run);
                _logger.LogError(ex, $"{ServiceName}:- {ex.Message}");
                

                // Re-throw so ExecuteAsync logs it too
                throw;
            }
        }

      
       

    }
    public class CommissionCalculationDto
    {
        public Guid? TutorId { get; set; }
        public Guid? CompanyId { get; set; }
        public bool IsCompanyTutor { get; set; }
        public decimal Revenue { get; set; }
        public decimal Commission { get; set; }
    }

    public class CompanyCommissionDto
    {
        public List<Guid> TutorIds { get; set; }
        public Guid? CompanyId { get; set; }
        public decimal Revenue { get; set; }
        public decimal Commission { get; set; }
    }

}
