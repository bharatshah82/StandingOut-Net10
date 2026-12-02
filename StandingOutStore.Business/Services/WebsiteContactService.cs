using StandingOutStore.Business.Services.Interfaces;
using System;
using System.Collections.Generic;
using Models = StandingOut.Data.Models;
using DTO = StandingOut.Data.DTO;
using System.Threading.Tasks;
using StandingOut.Data.DTO.CompanyRegister;
using StandingOut.Data.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using StandingOut.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using StandingOut.Shared.Mapping;

namespace StandingOutStore.Business.Services
{
    public class WebsiteContactService : IWebsiteContactService
    {
        private readonly IUnitOfWork _UnitOfWork;
        private bool _Disposed;
        private readonly IHostingEnvironment _Enviroment;
        private readonly AppSettings _AppSettings;
        private readonly IHttpContextAccessor _HttpContext;
        private readonly UserManager<Models.User> _UserManager;


        public WebsiteContactService(IUnitOfWork unitOfWork, IHostingEnvironment hosting, IHttpContextAccessor httpContext, IOptions<AppSettings> appSettings, UserManager<Models.User> userManager)
        {
            _UnitOfWork = unitOfWork;
            _Enviroment = hosting;
            _HttpContext = httpContext;
            _AppSettings = appSettings.Value;
            _UserManager = userManager;

        }
        public void Dispose()
        {
            if (!_Disposed)
            {
                GC.Collect();
            }
        }
        public async Task<bool> Create(DTO.WebsiteContact contact)
        {

            #region Send Email to Admin
            string firstName = char.ToUpper(contact.FirstName[0]) + contact.FirstName.Substring(1);
            string lastName = char.ToUpper(contact.LastName[0]) + contact.LastName.Substring(1);
            string senderFullName = firstName + " " + lastName;
            string Days = GetDayNames(contact.Days);
            try
            {
                var settings = await _UnitOfWork.Repository<Models.Setting>().GetQueryable().AsNoTracking().FirstOrDefaultAsync();
                await Utilities.EmailUtilities.SendTemplateEmail(settings.SendGridApi,
                    System.IO.Path.Combine(_Enviroment.ContentRootPath, "Templates\\ProfileVisitorMessage.html"),
                    new Dictionary<string, string>()
                    {
                                { "{{siteUrl}}", _AppSettings.MainSiteUrl },
                                { "{{receiverFullName}}", "Admin"},
                                { "{{senderFullName}}", senderFullName },
                                { "{{senderEmail}}", contact.ContactEmail },
                                { "{{subject}}", contact.SubjectName },
                                { "{{level}}", contact.StudyLevelName },
                                { "{{lookingFor}}", contact.SearchFor },
                                { "{{days}}", Days },
                                { "{{time}}", contact.Time },
                                { "{{message}}", contact.Description},
                    }, settings.ContactUsEmail, contact.ContactEmail, senderFullName + $" has sent you a message");

                var model = Mappings.Mapper.Map<DTO.WebsiteContact, Models.WebsiteContact>(contact);
                var ObjContract = await _UnitOfWork.Repository<Models.WebsiteContact>().Insert(model);
                return true;
            }
            catch
            {
                return false;
            }
            #endregion

        }

        public static string GetDayNames(string days)
        {
            if (string.IsNullOrWhiteSpace(days))
                return string.Empty;

            return string.Join(", ", days.Split(',')
                    .Select(d =>
                    {
                        if (int.TryParse(d, out int day) && day >= 0 && day <= 6)
                            return Enum.GetName(typeof(DayOfWeek), day);

                        return d;
                    }));
        }

    }
}
