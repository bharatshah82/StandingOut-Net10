using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SendGrid;
using SendGrid.Helpers.Mail;
using StandingOut.Data;
using StandingOut.Data.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace StandingOut.Shared.Helpers.EmailHelper
{
    public class EmailHelper:IEmailHelper
    {
        
        private readonly IUnitOfWork _UnitOfWork;
        private string fromEmail;
        private string fromName;

        public EmailHelper(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }

        public void Dispose()
        {
            
        }

        public async Task<bool> SendEmailWithTemplate(IEnumerable<string> toEmails, string subject, string templateName, Dictionary<string, string> fields)
        {
            var settings = await _UnitOfWork.Repository<Setting>().GetQueryable().AsNoTracking().FirstOrDefaultAsync();
            fromEmail = fromEmail ?? settings.SendGridFromEmail;
            fromName = "StandingOut";
            string body = File.ReadAllText($"Templates\\{templateName}");

            if (fields != null)
            {
                foreach (var field in fields)
                {
                    body = body.Replace($"{{{{{field.Key}}}}}", field.Value ?? string.Empty);
                }
            }

            // Remove invalid & duplicate emails
            toEmails = toEmails?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

            if (toEmails == null || !toEmails.Any())
                return false;

            var client = new SendGridClient(settings.SendGridApi);

            var message = new SendGridMessage
            {
                From = new EmailAddress(fromEmail, fromName),
                Subject = subject
            };

            message.AddContent(MimeType.Html, body);

            message.Personalizations = new List<Personalization>();

            foreach (var email in toEmails)
            {
                message.Personalizations.Add(new Personalization
                {
                    Tos = new List<EmailAddress>
            {
                new EmailAddress(email)
            }
                });
            }

            var response = await client.SendEmailAsync(message);

            if (response.StatusCode != System.Net.HttpStatusCode.Accepted)
            {
                var error = await response.Body.ReadAsStringAsync();
                throw new Exception(error);
            }

            return true;
        }
        public async Task<bool> SendEmailWithTemplate(string toEmail, string subject, string templateName, Dictionary<string, string> fields)
        {
            var settings = await _UnitOfWork.Repository<Setting>().GetQueryable().AsNoTracking().FirstOrDefaultAsync();
            fromEmail = fromEmail ?? settings.SendGridFromEmail;
            fromName = "StandingOut";

            string body = File.ReadAllText($"Templates\\{templateName}");

            if (fields != null)
            {
                foreach (var field in fields)
                {
                    body = body.Replace($"{{{{{field.Key}}}}}", field.Value ?? string.Empty);
                }
            }

            var client = new SendGridClient(settings.SendGridApi);

            var message = new SendGridMessage
            {
                From = new EmailAddress(fromEmail, fromName),
                Subject = subject
            };

            message.AddTo(new EmailAddress(toEmail));
            message.AddContent(MimeType.Html, body);

            var response = await client.SendEmailAsync(message);

            if (response.StatusCode != System.Net.HttpStatusCode.Accepted)
            {
                var error = await response.Body.ReadAsStringAsync();
                throw new Exception(error);
            }

            return true;
        }
    }
}
