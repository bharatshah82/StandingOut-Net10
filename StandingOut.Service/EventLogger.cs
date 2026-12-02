using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StandingOut.Data;
using System.Threading.Tasks;

namespace StandingOut.Service
{
    //public class EventLogger
    //{
    //    private static IUnitOfWork _UnitOfWork;
    //    public EventLogger(IUnitOfWork unitOfWork)
    //    {
    //        _UnitOfWork = unitOfWork;
    //    }
    //    public static async Task LogMessage(ILogger logger, string msg, LogLevel logLevel)
    //    {
    //        var settings = await _UnitOfWork.Repository<Data.Models.Setting>().GetQueryable().AsNoTracking().FirstOrDefaultAsync();
    //        if (logLevel == LogLevel.Error || logLevel == LogLevel.Critical)
    //        {
    //            if (logLevel == LogLevel.Critical)
    //                logger.LogCritical(msg);
    //            else
    //                logger.LogError(msg);

    //            string projectName = "Standing Out Service";

    //            if (!string.IsNullOrWhiteSpace(settings.SendGridApi))
    //            {
    //                await Utilities.EmailUtilities.SendEmail(
    //                    apiKey: settings.SendGridApi,
    //                    to: "dilbir@standingouteducation.com",
    //                    from: "dilbir@standingouteducation.com",
    //                    subject: $"Error While Processing - {projectName}",
    //                    body: string.Format("<b>Message:</b><br /> {0}", msg),
    //                    attachments: null,
    //                    BCC: null,
    //                    CC: null
    //                );
    //            }
    //        }
    //        else if (logLevel == LogLevel.Warning)
    //        {
    //            logger.LogWarning(msg);
    //        }
    //        else if (logLevel == LogLevel.Information)
    //        {
    //            logger.LogInformation(msg);
    //        }
    //        else if (logLevel == LogLevel.Debug)
    //        {
    //            logger.LogDebug(msg);
    //        }
    //        else
    //        {
    //            logger.LogTrace(msg);
    //        }
    //    }


    //}
}
