using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace StandingOut.Shared.Helpers.EmailHelper
{
    public interface IEmailHelper : IDisposable
    {         
        Task<bool> SendEmailWithTemplate(IEnumerable<string> toEmails, string subject, string templateName, Dictionary<string, string> fields);
        Task<bool> SendEmailWithTemplate(string toEmail, string subject, string templateName, Dictionary<string, string> fields);
    }
}
