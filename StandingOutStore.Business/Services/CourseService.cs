using StandingOutStore.Business.Services.Interfaces;
using StandingOut.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using Models = StandingOut.Data.Models;
using DTO = StandingOut.Data.DTO;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Identity;
using StandingOut.Data.Enums;
using Mapping = StandingOut.Shared.Mapping;
using StandingOut.Shared.Helpers.GoogleHelper;
using System.Linq.Dynamic.Core;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using StandingOut.Shared.Helpers.AzureFileHelper;
using StandingOut.Data.DTO;
using StandingOut.Shared;
using Newtonsoft.Json;
using StandingOut.Shared.Helpers.EmailHelper;
using StandingOut.Shared.Helpers.Extensions;

namespace StandingOutStore.Business.Services
{
    public class CourseService : ICourseService
    {
        private readonly IUnitOfWork _UnitOfWork;
        private bool _Disposed;
        private readonly IAzureFileHelper _AzureFileHelper;
        private readonly IGoogleHelper _GoogleHelper;
        private readonly IEmailHelper _EmailHelper;
        private readonly IHostingEnvironment _Enviroment;
        private readonly IHttpContextAccessor _HttpContext;
        private readonly AppSettings _AppSettings;
        private readonly IStripeCountryService _StripeCountryService;
        private readonly UserManager<Models.User> _UserManager;
        private readonly ISubscriptionFeatureService _subscriptionFeatureService;
        public CourseService(IUnitOfWork unitOfWork, IAzureFileHelper azureFileHelper, IGoogleHelper googleHelper, IEmailHelper emailHelper, IHostingEnvironment hosting, IHttpContextAccessor httpContext, IOptions<AppSettings> appSettings, IStripeCountryService stripeCountryService, UserManager<Models.User> userManager, ISubscriptionFeatureService subscriptionFeatureService)
        {
            _UnitOfWork = unitOfWork;
            _UserManager = userManager;
            _AzureFileHelper = azureFileHelper;
            _GoogleHelper = googleHelper;
            _EmailHelper = emailHelper;
            _HttpContext = httpContext;
            _AppSettings = appSettings.Value;
            _Enviroment = hosting;
            _StripeCountryService = stripeCountryService;
            _subscriptionFeatureService = subscriptionFeatureService;
        }
        public void Dispose()
        {
            if (!_Disposed)
            {
                GC.Collect();
            }
        }
        public async Task<Models.Course> Create(Models.Course model)
        {
            if (model.ClassSessions.Count > 0)
            {
                foreach (var item in model.ClassSessions)
                {
                    item.ChatActive = true;
                    if (item.RequiresGoogleAccount == true)
                    {
                        item.SessionDirectoryName = _GoogleHelper.SessionFolderName(item);
                        item.MasterStudentDirectoryName = _GoogleHelper.MasterStudentFolderName(item);
                        var sessionDetails = await _GoogleHelper.CreateSessionDirectory(item);
                        item.BaseTutorDirectoryId = sessionDetails.BaseTutorFolder.Id;
                        item.BaseStudentDirectoryId = sessionDetails.BaseStudentFolder.Id;
                        item.MasterStudentDirectoryId = sessionDetails.MasterStudentFolder.Id;
                        item.SessionDirectoryId = sessionDetails.SessionFolder.Id;
                        item.SharedStudentDirectoryId = sessionDetails.SharedStudentFolder.Id;
                    }
                }
            }
            await _UnitOfWork.Repository<Models.Course>().Insert(model);
            return model;
        }

        public async Task<bool> GetExistingClassSession(List<DTO.ClassSession> classSessionsList)
        {
            bool IsClassSessionExist = false;
            if (classSessionsList.Count > 0)
            {
                foreach (var item in classSessionsList)
                {
                    var cs = await _UnitOfWork.Repository<Models.ClassSession>().GetSingle(x => x.OwnerId == item.OwnerId && x.ClassSessionId != item.ClassSessionId && !x.IsDeleted && x.StartDate == item.StartDate && x.EndDate == item.EndDate);
                    if (cs != null)
                    {
                        IsClassSessionExist = true;
                        break;
                    }
                }
            }
            return IsClassSessionExist;
        }
        public async Task<bool> CourseNotification(Guid courseId)
        {

            var courseObj = await _UnitOfWork.Repository<Models.Course>().GetSingle(o => o.CourseId == courseId, includeProperties: "ClassSessions, Tutor.Users,Subject, StudyLevel");
            var user = courseObj.Tutor.Users.FirstOrDefault();
            #region Tutor Name
            string fName = user.FirstName;
            string lName = user.LastName;
            fName = char.ToUpper(fName[0]) + fName.Substring(1);
            lName = char.ToUpper(lName[0]) + lName.Substring(1);
            #endregion
            var coursePriceTotal = courseObj.ClassSessions.Sum(x => x.PricePerPerson);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            if (courseObj.ClassSessions.Count > 0)
            {
                sb.Append("<table style='border-collapse:collapse; width:100%;'>");
                sb.Append("<thead><tr>");
                sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;'>Lesson Name</th>");
                sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;'>Description</th>");
                sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;'>Subject</th>");
                sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;'>Level</th>");
                sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;'> Date & Time</th>");
                sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;'>Price</th>");
                sb.Append("</tr></thead>");
                sb.Append("<tbody>");
                foreach (var item in courseObj.ClassSessions)
                {
                    TimeSpan ts = item.EndDate - item.StartDate;
                    string duration = ts.Minutes.ToString();
                    sb.Append("<tr style='font-size: 12px;'>");
                    sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;'>" + item.Name + "</td>");
                    sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;'>" + item.LessonDescriptionBody + "</td>");
                    sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;'>" + courseObj.Subject.Name + "</td>");
                    sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;'>" + courseObj.StudyLevel.Name + "</td>");
                    sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;'>" + item.StartDate.ToString("MM/dd/yyyy h:mm tt") + "</td>");
                    sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;'>£" + item.PricePerPerson.ToString("#.##") + "</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</tbody>");
                sb.Append("</table>");
            }
            var settings = await _UnitOfWork.Repository<Models.Setting>().GetQueryable().AsNoTracking().FirstOrDefaultAsync();
            await Utilities.EmailUtilities.SendTemplateEmail
                (
                    settings.SendGridApi,
                    System.IO.Path.Combine(_Enviroment.ContentRootPath, "Templates\\CourseNotification.html"),
                    new Dictionary<string, string>()
                 {
                     { "{{siteUrl}}", _AppSettings.MainSiteUrl },
                     { "{{tutorFullName}}", fName + " " + lName },
                     { "{{courseName}}", courseObj.Name },
                     { "{{courseDateTime}}", DateTimeOffset.Parse(courseObj.StartDate.Value.ToString()).ToString("dd-MM-yyyy hh:mm tt") },
                     { "{{coursePrice}}", "£" + (coursePriceTotal>0?coursePriceTotal.ToString("#.##"):"0.00") },
                     {"{{courseDetail}}",courseObj.Description },
                     {"{{classSessionDetail}}",sb.ToString() },
                     { "{{courseSignUpUrl}}", _AppSettings.MainSiteUrl + "/login"},
                 },
                    user.Email,
                    settings.SendGridFromEmail,
                    $"{fName + " " + lName} a new course has been created for you"
                );

            courseObj.UniqueNumber = null;
            courseObj.IPAddress = null;
            await _UnitOfWork.Repository<Models.Course>().Update(courseObj);
            return true;
        }
        public async Task<Models.Course> UpdateCourse(Models.Course model)
        {


            foreach (var item in model.ClassSessions)
            {
                item.ChatActive = true;
                if (item.ClassSessionId == Guid.Empty)
                {
                    if (item.RequiresGoogleAccount == true && item.BaseTutorDirectoryId == null)
                    {
                        item.SessionDirectoryName = _GoogleHelper.SessionFolderName(item);
                        item.MasterStudentDirectoryName = _GoogleHelper.MasterStudentFolderName(item);
                        var sessionDetails = await _GoogleHelper.CreateSessionDirectory(item);
                        item.BaseTutorDirectoryId = sessionDetails.BaseTutorFolder.Id;
                        item.BaseStudentDirectoryId = sessionDetails.BaseStudentFolder.Id;
                        item.MasterStudentDirectoryId = sessionDetails.MasterStudentFolder.Id;
                        item.SessionDirectoryId = sessionDetails.SessionFolder.Id;
                        item.SharedStudentDirectoryId = sessionDetails.SharedStudentFolder.Id;
                    }
                    await _UnitOfWork.Repository<Models.ClassSession>().Insert(item);
                }
                else
                {
                    if (item.RequiresGoogleAccount == true)
                    {
                        if (item.BaseTutorDirectoryId == null)
                        {
                            await _GoogleHelper.CreateSessionDirectory(item);
                            //item.SessionDirectoryName = _GoogleHelper.SessionFolderName(item);
                            //item.MasterStudentDirectoryName = _GoogleHelper.MasterStudentFolderName(item);
                            //var sessionDetails = await _GoogleHelper.CreateSessionDirectory(item);
                            //item.BaseTutorDirectoryId = sessionDetails.BaseTutorFolder.Id;
                            //item.BaseStudentDirectoryId = sessionDetails.BaseStudentFolder.Id;
                            //item.MasterStudentDirectoryId = sessionDetails.MasterStudentFolder.Id;
                            //item.SessionDirectoryId = sessionDetails.SessionFolder.Id;
                            //item.SharedStudentDirectoryId = sessionDetails.SharedStudentFolder.Id;
                        }
                        else
                        {
                            await _UnitOfWork.Repository<Models.ClassSession>().Update(item);
                        }
                    }
                    else
                    {
                        await _UnitOfWork.Repository<Models.ClassSession>().Update(item);
                    }
                }

            }
            await _UnitOfWork.Repository<Models.Course>().Update(model);
            return model;
        }

        public async Task<DTO.GDrive> checkAndCreateGoogleDriverFolders(DTO.GDrive model)
        {
            DTO.GDrive returnModel = new DTO.GDrive();
            if (model.classSessionId != null)
            {
                var classSession = await _UnitOfWork.Repository<Models.ClassSession>().GetSingle(x => x.ClassSessionId == model.classSessionId);
                if (model.status)
                {
                    if (classSession.BaseTutorDirectoryId == null && classSession.BaseStudentDirectoryId == null)
                    {
                        classSession.RequiresGoogleAccount = model.status;
                        await _GoogleHelper.CreateSessionDirectory(classSession);
                        returnModel.ApiResponse = true;
                        returnModel.BaseTutorDirectoryId = classSession.BaseTutorDirectoryId;
                        returnModel.SessionDirectoryName = classSession.SessionDirectoryName;
                        returnModel.SessionDirectoryId = classSession.SessionDirectoryId;
                        returnModel.BaseStudentDirectoryId = classSession.BaseStudentDirectoryId;
                        returnModel.BaseTutorDirectoryId = classSession.BaseTutorDirectoryId;
                        returnModel.SharedStudentDirectoryId = classSession.SharedStudentDirectoryId;
                        returnModel.MasterStudentDirectoryName = classSession.MasterStudentDirectoryName;
                        returnModel.MasterStudentDirectoryId = classSession.MasterStudentDirectoryId;
                        returnModel.MasterFilesCopied = classSession.MasterFilesCopied;
                    }
                    else
                    {

                        classSession.RequiresGoogleAccount = model.status;
                        await _UnitOfWork.Repository<Models.ClassSession>().Update(classSession);
                        returnModel.ApiResponse = true;
                        returnModel.BaseTutorDirectoryId = classSession.BaseTutorDirectoryId;
                        returnModel.SessionDirectoryName = classSession.SessionDirectoryName;
                        returnModel.SessionDirectoryId = classSession.SessionDirectoryId;
                        returnModel.BaseStudentDirectoryId = classSession.BaseStudentDirectoryId;
                        returnModel.BaseTutorDirectoryId = classSession.BaseTutorDirectoryId;
                        returnModel.SharedStudentDirectoryId = classSession.SharedStudentDirectoryId;
                        returnModel.MasterStudentDirectoryName = classSession.MasterStudentDirectoryName;
                        returnModel.MasterStudentDirectoryId = classSession.MasterStudentDirectoryId;
                        returnModel.MasterFilesCopied = classSession.MasterFilesCopied;

                    }

                }
                else
                {

                    classSession.RequiresGoogleAccount = model.status;
                    await _UnitOfWork.Repository<Models.ClassSession>().Update(classSession);
                    returnModel.ApiResponse = true;
                    returnModel.BaseTutorDirectoryId = classSession.BaseTutorDirectoryId;
                    returnModel.SessionDirectoryName = classSession.SessionDirectoryName;
                    returnModel.SessionDirectoryId = classSession.SessionDirectoryId;
                    returnModel.BaseStudentDirectoryId = classSession.BaseStudentDirectoryId;
                    returnModel.BaseTutorDirectoryId = classSession.BaseTutorDirectoryId;
                    returnModel.SharedStudentDirectoryId = classSession.SharedStudentDirectoryId;
                    returnModel.MasterStudentDirectoryName = classSession.MasterStudentDirectoryName;
                    returnModel.MasterStudentDirectoryId = classSession.MasterStudentDirectoryId;
                    returnModel.MasterFilesCopied = classSession.MasterFilesCopied;
                }


            }
            return returnModel;

        }

        public async Task DeleteCourse(Guid courseId)
        {
            var RemoveCourse = await _UnitOfWork.Repository<Models.Course>().GetSingle(x => x.CourseId == courseId, includeProperties: "ClassSessions");
            if (RemoveCourse != null)
            {
                RemoveCourse.IsDeleted = true;
                foreach (var item in RemoveCourse.ClassSessions)
                {
                    item.IsDeleted = true;
                }
                await _UnitOfWork.Repository<Models.Course>().Update(RemoveCourse);
            }

        }
        public async Task DeleteCourseClassSession(Guid classSessionId)
        {
            var RemoveCourseClassSession = await _UnitOfWork.Repository<Models.ClassSession>().GetSingle(x => x.ClassSessionId == classSessionId && x.IsDeleted == false);
            if (RemoveCourseClassSession != null)
            {
                RemoveCourseClassSession.IsDeleted = true;
                await _UnitOfWork.Repository<Models.ClassSession>().Update(RemoveCourseClassSession);
            }

        }
        public async Task<List<Models.Course>> GetCompanyCoureses(Guid companyId)
        {
            return await _UnitOfWork.Repository<Models.Course>().Get(x => x.CompanyId == companyId && x.IsDeleted == false, includeProperties: "ClassSessions");

        }
        public async Task<Models.Course> GetCouresClassSession(Guid courseId)
        {
            var courseModel = await _UnitOfWork.Repository<Models.Course>().GetSingle(x => x.CourseId == courseId && x.IsDeleted == false, includeProperties: "Company,Subject, StudyLevel,SubjectCategory,Tutor,Tutor.TutorAvailabilities,ClassSessions,ClassSessions.SessionMedia,OrderItems");
            courseModel.ClassSessions = courseModel.ClassSessions.Where(x => x.IsDeleted == false).ToList();
            return courseModel;
        }

        public async Task<Models.Course> GetById(Guid courseId)
        {
            var courseModel = await _UnitOfWork.Repository<Models.Course>().GetSingle(x => x.CourseId == courseId && x.IsDeleted == false, includeProperties: "Tutor,Tutor.Users");
            courseModel.ClassSessions = courseModel.ClassSessions.Where(x => x.IsDeleted == false).ToList();

            return courseModel;
        }

        public async Task<Models.Course> GetOrderedCourseById(Guid courseId)
        {
            var courseModel = await _UnitOfWork.Repository<Models.Course>().GetSingle(x => x.CourseId == courseId && x.IsDeleted == false, includeProperties: "ClassSessions,Subject,StudyLevel,Tutor.Users.StripeCountry, Company.AdminUser.StripeCountry");
            return courseModel;
        }
        public async Task<DTO.PagedList<DTO.Course>> GetPaged(DTO.SearchModel model, Guid id, string role)
        {
            string includes = "Company,Subject, StudyLevel,SubjectCategory, ClassSessions,Tutor.Users, ClassSessions.SessionAttendees,OrderItems";
            IQueryable<Models.Course> data = _UnitOfWork.Repository<Models.Course>().GetQueryable(includeProperties: includes);


            if (!string.IsNullOrWhiteSpace(role) && id != Guid.Empty)
            {

                if (role == "Admin")
                {
                    data = data.Where(o => o.CompanyId == id);
                }
                else
                {
                    data = data.Where(o => o.TutorId == id);
                }
            }

            if (!string.IsNullOrWhiteSpace(model.Search))
            {
                string search = model.Search.ToLower();
                data = data.Where(o => o.Name != null && o.Name.Contains(model.Search));
            }

            if (model.StartDate.HasValue)
            {
                data = data.Where(o => o.StartDate >= model.StartDate);
            }

            if (model.EndDate.HasValue)
            {
                data = data.Where(o => o.StartDate < model.EndDate);
            }

            //if (!string.IsNullOrEmpty(model.Filter))
            //{
            //    if (model.Filter == "upcoming")
            //    {
            //        data = data.Where(o => o.EndDate.HasValue && o.EndDate.Value.UtcDateTime >= DateTime.UtcNow.AddHours(-1) && !o.Completed);
            //    }
            //    else if (model.Filter == "previous")
            //    {
            //        data = data.Where(o => o.EndDate.HasValue && o.EndDate.Value.UtcDateTime < DateTime.Now.AddHours(-1).ToUniversalTime() || o.Completed);

            //    }
            //}
            if (!string.IsNullOrEmpty(model.Filter))
            {
                var cutoffTime = DateTimeOffset.UtcNow.AddHours(-1);

                if (model.Filter == "upcoming")
                {
                    data = data.Where(o =>
                        o.EndDate.HasValue &&
                        o.EndDate.Value >= cutoffTime &&
                        !o.Completed);
                }
                else if (model.Filter == "previous")
                {
                    data = data.Where(o =>
                        (o.EndDate.HasValue && o.EndDate.Value < cutoffTime) ||
                        o.Completed);
                }
            }

            var result = new DTO.PagedList<DTO.Course>();

            System.Reflection.PropertyInfo prop = typeof(Models.Course).GetProperty(model.SortType);
            if (prop != null && (model.Order == "ASC" || model.Order == "DESC") && !model.SortType.Trim().Contains(" ")) //These are checks are to reduce the likelyhood of SQL Injection
            {
                data = data.OrderBy($"{model.SortType.Trim().Replace(" ", "")} {model.Order}"); //Sames for these bits
            }
            else
            {
                if (model.SortType == "SubjectName")
                {
                    data = model.Order == "ASC" ? data.OrderBy(o => o.Subject.Name) : data.OrderByDescending(o => o.Subject.Name);
                }
                else if (model.SortType == "StudyLevelName")
                {
                    data = model.Order == "ASC" ? data.OrderBy(o => o.StudyLevel.Name) : data.OrderByDescending(o => o.StudyLevel.Name);
                }
                else if (model.SortType == "ClassSession")
                {
                    data = model.Order == "ASC" ? data.OrderBy(o => o.ClassSessions.Count) : data.OrderByDescending(o => o.ClassSessions.Count);
                }
                //else if (model.SortType == "Status")
                //{
                //    data = model.Order == "ASC" ? data.OrderBy(o => o.SessionAttendees.Where(o => o.Refunded == false && o.TutorPaid == TutorPaymentStatus.Paid).Count() == 0) : data.OrderByDescending(o => o.SessionAttendees.Where(o => o.Refunded == false && o.TutorPaid == TutorPaymentStatus.Paid).Count() == 0);
                //}
            }

            var temp = await data.Skip((model.Page - 1) * model.Take).Take(model.Take).ToListAsync();

            foreach (var item in temp)
            {
                item.ClassSessions = item.ClassSessions.Where(x => x.IsDeleted == false).OrderBy(y => y.StartDate).ToList();
                item.PricePerPerson = item.ClassSessions.Sum(x => x.PricePerPerson);
            }

            //result.Data = Mapping.Mappings.Mapper.Map<List<Models.Course>, List<DTO.Course>>(temp);
            try
            {
                result.Data = Mapping.Mappings.Mapper.Map<List<Models.Course>, List<DTO.Course>>(temp);
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                var inner = ex.InnerException?.Message;
                var stack = ex.InnerException?.StackTrace;
                throw;
            }
            result.Data = result.Data.OrderBy(x => x.StartDate).ToList();
            //foreach (var item in result.Data)
            //{
            //    //item.ClassSessionsCount = item.ClassSessions.Count;
            //    //item.CourseAttendeesCount = item.ClassSessions.Sum(x => x.SessionAttendeesCount);
            //    //item.ClassSessionsTotalAmount = item.ClassSessions.Sum(x => x.PricePerPerson);
            //}


            result.Paged.Page = model.Page;
            result.Paged.Take = model.Take;
            result.Paged.TotalCount = await data.CountAsync();

            if (result.Paged.TotalCount > 0)
                result.Paged.TotalPages = (int)Math.Ceiling(Convert.ToDecimal(result.Paged.TotalCount) / Convert.ToDecimal(result.Paged.Take));
            else
                result.Paged.TotalPages = 0;

            return result;
        }

        public async Task<DTO.CourseCardSet> GetCardSet(Guid courseId)
        {

            DTO.CourseCardSet model = await _UnitOfWork.Repository<Models.Course>()
              .GetQueryable(x => x.CourseId == courseId && x.IsDeleted == false
                  , includeProperties: "Subject, SubjectCategory, StudyLevel,ClassSessions.Subject, ClassSessions.SubjectCategory, ClassSessions.StudyLevel, ClassSessions.Owner, ClassSessions.Owner.Tutor, ClassSessions.Owner.Tutor.TutorQualifications, ClassSessions.Owner.Tutor.TutorSubjects, ClassSessions.Owner.Tutor.TutorSubjects.Subject, ClassSessions.SessionAttendees")
              .AsNoTracking()
               .Select(x => new DTO.CourseCardSet()
               {
                   Course = Mapping.Mappings.Mapper.Map<Models.Course, DTO.Course>(x),
                   LessonList = Mapping.Mappings.Mapper.Map<List<Models.ClassSession>, List<DTO.LessonCard>>(x.ClassSessions.Where(y => y.IsDeleted == false && y.StartDate.UtcDateTime >= DateTime.UtcNow.AddHours(1)).ToList()),
                   Tutor = Mapping.Mappings.Mapper.Map<Models.User, DTO.TutorCard>(x.Tutor.Users.FirstOrDefault())
               }).FirstOrDefaultAsync();
            if (model != null && model.Course != null && model.Course.ClassSessions != null)
            {
                model.Course.ClassSessions = new List<ClassSession>();
            }
            return model;
        }

        public async Task<List<Models.ClassSession>> GetFutureLessons(Guid courseId)
        {
            try
            {
                var course = await _UnitOfWork.Repository<Models.Course>()
                        .GetSingle(
                            x => x.CourseId == courseId
                              && !x.IsDeleted
                              && x.ClassSessions.Any(),
                            includeProperties: "Subject, SubjectCategory, StudyLevel,ClassSessions.Subject, ClassSessions.SubjectCategory, ClassSessions.StudyLevel, ClassSessions.Owner, ClassSessions.Owner.Tutor, ClassSessions.Owner.Tutor.TutorQualifications, ClassSessions.Owner.Tutor.TutorSubjects, ClassSessions.Owner.Tutor.TutorSubjects.Subject, ClassSessions.SessionAttendees");

                if (course != null)
                {
                    var cutoffTime = DateTime.UtcNow.AddMinutes(-14);

                    var classSessions = course.ClassSessions
                        .Where(x => !x.IsDeleted
                                 && x.StartDate.UtcDateTime >= cutoffTime)
                        .ToList();

                    return classSessions;
                }

                return new List<Models.ClassSession>();
            }
            catch (Exception)
            {

                throw;
            }
        }
        //public async Task<List<Models.ClassSession>> GetFutureLessons(Guid courseId)
        //{

        //    var course = await _UnitOfWork.Repository<Models.Course>()
        //      .GetSingle(x => x.CourseId == courseId && !x.IsDeleted && x.ClassSessions.Any(),
        //        includeProperties: "Subject, SubjectCategory, StudyLevel,ClassSessions.Subject, ClassSessions.SubjectCategory, ClassSessions.StudyLevel, ClassSessions.Owner, ClassSessions.Owner.Tutor, ClassSessions.Owner.Tutor.TutorQualifications, ClassSessions.Owner.Tutor.TutorSubjects, ClassSessions.Owner.Tutor.TutorSubjects.Subject, ClassSessions.SessionAttendees");
        //    if (course != null)
        //    {
        //        var classSessions = course.ClassSessions.Where(x => x.StartDate.UtcDateTime >= DateTime.UtcNow.AddMinutes(5) && x.IsDeleted == false).ToList();
        //        return classSessions;
        //    }
        //    return new List<Models.ClassSession>();
        //}
        public async Task<Models.Course> GetPurchaseCouresData(Guid courseId)
        {
            var courseModel = await _UnitOfWork.Repository<Models.Course>().GetSingle(x => x.CourseId == courseId && x.IsDeleted == false, includeProperties: "Subject, StudyLevel,SubjectCategory,Tutor,Tutor.Users.StripeCountry,ClassSessions");
            //courseModel.ClassSessions = courseModel.ClassSessions.Where(x => x.IsDeleted == false && x.StartDate.UtcDateTime >= DateTime.UtcNow.AddMinutes(5)).ToList();
            courseModel.ClassSessions = courseModel.ClassSessions.Where(x => x.IsDeleted == false && x.StartDate.UtcDateTime >= DateTime.UtcNow.AddMinutes(-14)).ToList();
            return courseModel;
        }
        public async Task<DTO.CourseProfile> GetCouresInfo(Guid courseId)
        {
            CourseProfile CourseData = new CourseProfile();
            DTO.StripeCountry stripeCountry = new DTO.StripeCountry();
            string includeProperties = "ClassSessions,ClassSessions.SessionAttendees,Tutor.Users,Company,Subject,StudyLevel,OrderItems";
            var data = await _UnitOfWork.Repository<Models.Course>().GetSingle(o => o.CourseId == courseId, includeProperties: includeProperties);
            var ObjCourse = Mapping.Mappings.Mapper.Map<Models.Course, DTO.Course>(data);
            var ObjTutor = Mapping.Mappings.Mapper.Map<Models.Tutor, DTO.Tutor>(data.Tutor);
            if (ObjTutor.StripeCountryID != null)
            {
                var sCountry = await _StripeCountryService.GetById(Guid.Parse(ObjTutor.StripeCountryID.ToString()));
                stripeCountry = Mapping.Mappings.Mapper.Map<Models.StripeCountry, DTO.StripeCountry>(sCountry);
            }
            var classSession = ObjCourse.ClassSessions.Where(y => !y.IsDeleted && y.StartDate.UtcDateTime >= DateTime.UtcNow.AddMinutes(-14)).OrderBy(x => x.StartDate).ToList();
            //var classSession = ObjCourse.ClassSessions.Where(y => y.StartDate.UtcDateTime >= DateTime.UtcNow.AddMinutes(5) && y.EndDate.UtcDateTime >= DateTime.UtcNow && y.IsDeleted == false).ToList();
            ObjCourse.ClassSessions.Clear();
            ObjCourse.ClassSessions = classSession.OrderBy(x => x.StartDate).ToList();
            ObjCourse.StartDate = ObjCourse.ClassSessions.First().StartDate;
            ObjCourse.ClassSessionsTotalAmount = classSession.Sum(x => x.PricePerPerson);
            ObjCourse.ClassSessionsCount = classSession.Count;

            //ObjCourse.CourseAttendeesCount = data.ClassSessions.Sum(x => x.SessionAttendees.Where(o => o.Refunded == false).Count());
            ObjTutor.SubjectStudyLevelSetup = new List<DTO.SubjectStudyLevelSetup>();
            var tutorPriceList = await _UnitOfWork.Repository<Models.SubjectStudyLevelSetup>().Get(o => o.TutorId == ObjTutor.TutorId && o.IsDeleted == false, includeProperties: "Subject,StudyLevel");
            List<Models.SubjectStudyLevelSetup> subjectStudyLevelSetup = new List<Models.SubjectStudyLevelSetup>();
            if (data.Company != null)
            {
                ObjTutor.CurrentCompany = Mapping.Mappings.Mapper.Map<Models.Company, DTO.Company>(data.Company);
                var companyPriceList = await _UnitOfWork.Repository<Models.SubjectStudyLevelSetup>().Get(o => o.CompanyId == data.Company.CompanyId && o.IsDeleted == false, includeProperties: "Subject,StudyLevel");
                foreach (var item1 in tutorPriceList)
                {
                    var P1 = companyPriceList.Where(o => o.SubjectId == item1.SubjectId && o.StudyLevelId == item1.StudyLevelId).Select(x => x).FirstOrDefault();
                    if (P1 != null)
                    {
                        subjectStudyLevelSetup.Add(P1);
                    }
                }
            }
            else
            {
                subjectStudyLevelSetup = tutorPriceList;
            }
            if (subjectStudyLevelSetup.Count > 0)
            {
                ObjTutor.TutorPriceLesson.OneToOneMinPrice = subjectStudyLevelSetup.Min(x => x.PricePerPerson);
                ObjTutor.TutorPriceLesson.OneToOneMaxPrice = subjectStudyLevelSetup.Max(x => x.PricePerPerson);
                ObjTutor.TutorPriceLesson.GroupMinPrice = Convert.ToDecimal(subjectStudyLevelSetup.Min(x => x.GroupPricePerPerson));
                ObjTutor.TutorPriceLesson.GroupMaxPrice = Convert.ToDecimal(subjectStudyLevelSetup.Max(x => x.GroupPricePerPerson));
                ObjTutor.TutorSubjectNameList = subjectStudyLevelSetup.Where(x => !x.IsDeleted).Select(x => x.Subject.Name).Distinct().ToList();
            }
            var tutorQualification = await _UnitOfWork.Repository<Models.TutorQualification>().Get(o => o.TutorId == ObjTutor.TutorId && o.IsDeleted == false);
            ObjTutor.TutorQualification = tutorQualification.Where(x => !x.IsDeleted).Select(x => x.Name).ToList();

            //var TutorLessonList = await _UnitOfWork.Repository<Models.ClassSession>().Get(o => o.OwnerId == ObjTutor.UserId && o.IsDeleted == false && o.Complete == true && o.EndedAtDate >= DateTime.Now.AddDays(-30));
            var TutorLessonList = await _UnitOfWork.Repository<Models.ClassSession>().Get(o => o.OwnerId == ObjTutor.UserId && o.IsDeleted == false && o.Complete == true);
            if (TutorLessonList.Count > 0)
            {
                ObjTutor.TutorPriceLesson.OneToOneLessonCount = TutorLessonList.Count(x => x.MaxPersons == 1 && x.Complete == true);
                ObjTutor.TutorPriceLesson.GroupLessonCount = TutorLessonList.Count(x => x.MaxPersons > 1 && x.Complete == true);
            }

            CourseData.Course = ObjCourse;
            CourseData.Tutor = ObjTutor;
            CourseData.StripeCountry = stripeCountry;
            CourseData.RelatedCourseList = await GetRelatedCouresDetail(ObjCourse);
            return CourseData;
        }

        public async Task<List<DTO.CourseDetail>> GetRelatedCouresDetail(Course co)
        {
            List<CourseDetail> courseDetailList = new List<CourseDetail>();
            //string includeProperties = "OrderItems,ClassSessions,ClassSessions.SessionAttendees,Tutor.Users,Tutor.TutorQualifications,Tutor.TutorAvailabilities,Subject,StudyLevel";
            string includeProperties = "OrderItems,ClassSessions,Tutor.Users,Tutor.TutorQualifications,Subject,StudyLevel";
            var data = await _UnitOfWork.Repository<Models.Course>().Get(x => x.CourseId != co.CourseId && x.SubjectId == co.SubjectId
            && x.IsDeleted == false && x.CourseType == CourseType.Public, includeProperties: includeProperties);

            foreach (var item in data.Where(x => x.EndDate.Value.UtcDateTime >= DateTime.UtcNow).ToList())
            {
                //if (item.OrderItems.Count < item.MaxClassSize)
                //{
                var classSession = item.ClassSessions.Where(y => y.IsDeleted == false && y.StartDate.UtcDateTime >= DateTime.UtcNow.AddMinutes(5)).OrderBy(x => x.StartDate).FirstOrDefault();
                if (classSession != null)
                {
                    DTO.StripeCountry stripeCountry = new DTO.StripeCountry();
                    #region Tutor Availabilities and Booked slot
                    int totalSlotCount = await GetFutureAvailableSlot(item.Tutor.TutorId);
                    int totalBookedSlot = await GetBookedSlot(item.Tutor.Users.FirstOrDefault().Id);
                    #endregion
                    if (item.Tutor.Users.FirstOrDefault().StripeCountryID != null)
                    {
                        var sCountry = await _StripeCountryService.GetById(Guid.Parse(item.Tutor.Users.FirstOrDefault().StripeCountryID.ToString()));
                        stripeCountry = Mapping.Mappings.Mapper.Map<Models.StripeCountry, DTO.StripeCountry>(sCountry);
                    }
                    courseDetailList.Add(new CourseDetail
                    {
                        CourseId = item.CourseId,
                        CourseName = item.Name,
                        SubjectName = item.Subject.Name,
                        StudyLevelName = item.StudyLevel.Name,
                        ClassSessionsCount = item.ClassSessions.Count(),
                        CourseTotalAmount = item.ClassSessions.Sum(x => x.PricePerPerson),
                        TotalBookedSlot = totalBookedSlot,
                        TotalSlotCount = totalSlotCount,
                        StartDate = classSession.StartDate,
                        EndDate = classSession.EndDate,
                        PlacesRemaining = item.MaxClassSize - item.OrderItems.Count,
                        TutorId = item.Tutor.TutorId,
                        TutorName = item.Tutor.Users.FirstOrDefault().Title + ". " + item.Tutor.Users.FirstOrDefault().FirstName + " " + item.Tutor.Users.FirstOrDefault().LastName,
                        TutorDBSStatus = item.Tutor.DbsApprovalStatus,
                        TutorImage = !string.IsNullOrEmpty(item.Tutor.ProfileImageFileLocation) ? $"/Tutor/Home/DownloadTutorProfileImage/{item.Tutor.TutorId}?dummy={Guid.NewGuid()}" : "",
                        TutorQualification = item.Tutor.TutorQualifications.Select(x => x.Name).ToList(),
                        StripeCountry = stripeCountry
                    });
                }
                //}

                if (courseDetailList.Count == 3)
                    break;
            }
            return courseDetailList;
        }

        public async Task<int> GetFutureAvailableSlot(Guid tutorId)
        {
            var tutorAvailability = await _UnitOfWork.Repository<Models.TutorAvailability>().Get(o => o.TutorId == tutorId && o.IsDeleted == false
                       && o.StartTime.AddDays(Convert.ToInt32(o.NoOfWeek * 7)).ToUniversalTime() >= DateTime.Now.ToUniversalTime());
            int totalSlotCount = 0;
            foreach (var av in tutorAvailability)
            {
                totalSlotCount = totalSlotCount + Convert.ToInt32((av.NoOfWeek == 0 ? 1 : av.NoOfWeek));
                var nextDate = DateTime.Now;
                double d = (double)((nextDate - av.StartTime).Days) / 7.0;
                int noOfDays = Convert.ToInt32(Math.Ceiling(d)); //less then 0 mean previus date return minus value 
                if (Convert.ToInt32(av.DayOfWeek) != -1 && noOfDays > 0)
                {
                    totalSlotCount = totalSlotCount - noOfDays;
                }
            }
            return totalSlotCount;
        }
        public async Task<int> GetBookedSlot(string OwnerId)
        {
            var classSessions = await _UnitOfWork.Repository<Models.ClassSession>().Get(x => x.OwnerId == OwnerId && x.StartDate.ToUniversalTime() >= DateTime.UtcNow && x.IsDeleted == false);
            return classSessions.Count();
        }

        public async Task<DTO.DemoCourse> CreateDemo(DTO.DemoCourse model)
        {
            try
            {
                var context = _UnitOfWork.GetContext();
                var course = await _UnitOfWork.Repository<Models.Course>().GetSingle(x => x.TutorId == model.TutorId && x.IsDemoCourse == true, includeProperties: "ClassSessions");
                if (course != null)
                {

                    #region Old code
                    //var result = context.Database.ExecuteSqlCommand(
                    //    "dbo.usp_UpdateDemoClass @courseId = {0}, @tutorId = {1}, @courseStartDateTime = {2}, @courseEndDateTime={3}, @requiresGoogleAccount={4}, @companyId={5}",
                    //    course.CourseId.ToString(),
                    //    model.TutorId.ToString(),
                    //    model.StartDate,
                    //    model.EndDate,
                    //    isGooleLinked,
                    //    model.CompanyId!=Guid.Empty?model.CompanyId:null); 
                    #endregion

                    #region New Code
                    course.CompanyId = model.CompanyId;
                    course.StartDate = model.StartDate;
                    course.EndDate = model.EndDate;
                    course.RequiresGoogleAccount = model.RequiresGoogleAccount;
                    course.Published = true;
                    course.Started = false;
                    course.Completed = false;
                    course.Cancelled = false;
                    foreach (var item in course.ClassSessions)
                    {
                        #region Set ClassSession Data
                        item.StartDate = model.StartDate;
                        item.EndDate = model.EndDate;
                        item.RequiresGoogleAccount = model.RequiresGoogleAccount;
                        item.Started = false;
                        item.Ended = false;
                        item.Cancel = false;
                        item.Complete = false;
                        item.Refunded = false;
                        item.StartedAtDate = null;
                        item.EndedAtDate = null;
                        item.DueEndDate = null;
                        item.HubId = null;
                        #endregion

                        //item.BaseTutorDirectoryId = null;
                        //item.SessionDirectoryName = null;
                        //item.SessionDirectoryId = null;
                        //item.BaseStudentDirectoryId = null;
                        //item.SharedStudentDirectoryId = null;
                        //item.MasterStudentDirectoryName = null;
                        //item.MasterStudentDirectoryId = null;
                        //item.MasterFilesCopied = false;
                        //var result1 = context.Database.ExecuteSqlCommand("dbo.usp_DeleteDemoClassData @classSessionId = {0}", item.ClassSessionId.ToString());
                    }
                    await UpdateCourse(course);
                    #endregion
                    var classSessionObj = course.ClassSessions.FirstOrDefault();
                    model.CourseId = course.CourseId;
                    model.ClassSessionId = classSessionObj.ClassSessionId;
                    model.ClassroomUrl = _AppSettings.ClassRoomSiteUrl;

                    return model;
                }
                else
                {
                    var result1 = context.Database.ExecuteSqlRaw(
                        "dbo.usp_CreateDemoClass @tutorId = {0},@courseStartDateTime = {1}, @courseEndDateTime={2},@requiresGoogleAccount={3}, @companyId={4}",
                        model.TutorId.ToString(),
                        model.StartDate,
                        model.EndDate,
                        model.RequiresGoogleAccount,
                        model.CompanyId
                        );
                    var newCourse = await _UnitOfWork.Repository<Models.Course>().GetSingle(x => x.TutorId == model.TutorId && x.IsDemoCourse == true, includeProperties: "ClassSessions");
                    if (newCourse != null && model.HasGoogleAccountLinked == true)
                    {
                        await UpdateCourse(newCourse);
                    }
                    var classSessionObj = newCourse.ClassSessions.FirstOrDefault();
                    model.CourseId = newCourse.CourseId;
                    model.ClassSessionId = classSessionObj.ClassSessionId;
                    model.ClassroomUrl = _AppSettings.ClassRoomSiteUrl;
                    return model;
                }

            }
            catch (Exception)
            {

                return null;
            }


        }
        public async Task<bool> CheckForFreeSubscription(Guid companyId)
        {

            var subfeatures = await _subscriptionFeatureService.GetSubscriptionFeaturesForCompany(companyId);
            var featureSet = new SubscriptionFeatureSet(subfeatures);
            if (featureSet != null && featureSet.ToClassSessionFeatures().Payment_Type == "Free")
            {
                return true;
            }
            return false;
        }

        public async Task<bool> AddSessionAttendee(Models.User user, Guid courseId)
        {
            int result = 0;

            var course = await _UnitOfWork.Repository<Models.Course>().GetSingle(x => x.CourseId == courseId, includeProperties: "ClassSessions.Owner,ClassSessions.SessionAttendees");

            if (course == null || course.ClassSessions == null || !course.ClassSessions.Any())
                return false;

            var now = DateTime.Now;

            foreach (var session in course.ClassSessions.OrderBy(x => x.StartDate))
            {
                // Already purchased
                if (session.SessionAttendees.Any(x => x.UserId == user.Id))
                    continue;

                // Skip sessions that started more than 14 minutes ago
                if (now > session.StartDate.AddMinutes(14))
                    continue;

                var model = new Models.SessionAttendee
                {
                    OrderId = null,
                    OrderItemId = null,
                    ClassSessionId = session.ClassSessionId,
                    AmountCharged = 0,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    UserId = user.Id,
                    SessionAttendeeDirectoryName =
                        $"{CapitalizeAndSlugify(user.FirstName)} {CapitalizeAndSlugify(user.LastName)}, {CapitalizeAndSlugify(session.Name)}, {session.StartDate:h tt, dd-MM-y}".ToLower()
                };

                result += await _UnitOfWork.Repository<Models.SessionAttendee>().Insert(model);
            }

            return result > 0;
        }


        public static string CapitalizeAndSlugify(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;
            text = Utilities.StringUtilities.Slugify(text[0].ToString() + (text.Length > 1 ? text.Substring(1) : string.Empty));
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;
            return text;
        }

        public async Task<bool> UpdateLessonTime(DTO.LessonTime model)
        {
            var session = await _UnitOfWork.Repository<Models.ClassSession>()
                .GetSingle(x => x.ClassSessionId == model.classSessionId && x.IsDeleted == false, includeProperties: "Owner,Course.ClassSessions,SessionAttendees"
                );

            if (session == null)
                return false;

            // Update selected session
            session.StartDate = model.StartDate;
            session.EndDate = model.EndDate;

            await _UnitOfWork.Repository<Models.ClassSession>().Update(session);

            var course = session.Course;

            if (course != null)
            {
                // Get all active sessions
                var classSessions = course.ClassSessions.Where(x => !x.IsDeleted).ToList();

                if (classSessions.Any())
                {
                    // Recalculate course dates
                    course.StartDate = classSessions.Min(x => x.ClassSessionId == model.classSessionId ? model.StartDate : x.StartDate);

                    course.EndDate = classSessions.Max(x => x.ClassSessionId == model.classSessionId ? model.EndDate : x.EndDate);

                    await _UnitOfWork.Repository<Models.Course>().Update(course);
                }
            }
            await LessonTimeUpdateNotification(session);
            return true;
        }

        public async Task<bool> LessonTimeUpdateNotification(Models.ClassSession session)
        {
            var owner = session.Owner;
            string tutorFullName = char.ToUpper(owner.FirstName[0]) + owner.FirstName.Substring(1) + " " + char.ToUpper(owner.LastName[0]) + owner.LastName.Substring(1);
            var settings = await _UnitOfWork.Repository<Models.Setting>().GetQueryable().AsNoTracking().FirstOrDefaultAsync();
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            foreach (var stud in session.SessionAttendees)
            {
                string studentFullName = $"{CapitalizeAndSlugify(stud.FirstName)} {CapitalizeAndSlugify(stud.LastName)}";
                await Utilities.EmailUtilities.SendTemplateEmail
               (
                   settings.SendGridApi,
                   System.IO.Path.Combine(_Enviroment.ContentRootPath, "Templates\\LessonTimeUpdateNotification.html"),
                   new Dictionary<string, string>()
                {

                     { "{{studentFullName}}", studentFullName },
                     { "{{tutorFullName}}", tutorFullName },
                     { "{{lessonName}}", session.Name },
                     { "{{startDateTime}}", DateTimeOffset.Parse(session.StartDate.ToString()).ToString("dd-MM-yyyy hh:mm tt") },
                     { "{{endDateTime}}", DateTimeOffset.Parse(session.EndDate.ToString()).ToString("dd-MM-yyyy hh:mm tt") },
                     {"{{classSessionDetail}}",sb.ToString() },
                     { "{{signinUrl}}", _AppSettings.MainSiteUrl + "/login"},
                },
                   stud.Email,
                   settings.SendGridFromEmail,
                   $"Lesson Time Update Notification"
               );

            }
            return true;
        }

        public async Task<DTO.SessionRequest> AddOrUpdateSessionRequest(DTO.SessionRequest model)
        {
            Models.SessionRequest entity;

            if (model.SessionRequestId.HasValue && model.SessionRequestId != Guid.Empty)
            {
                entity = await _UnitOfWork.Repository<Models.SessionRequest>()
                    .GetSingle(x => x.SessionRequestId == model.SessionRequestId.Value);

                if (entity == null)
                    throw new Exception("Session request not found.");
            }
            else
            {
                entity = new Models.SessionRequest();
            }

            // Common Mapping
            entity.Name = model.Name;
            entity.Description = model.Description;
            entity.RequestUserId = model.RequestUserId;
            entity.TutorId = model.TutorId;
            entity.CompanyId = model.CompanyId;
            entity.SubjectId = model.SubjectId;
            entity.StudyLevelId = model.StudyLevelId;
            entity.IsUnder18 = model.isUnder18;
            entity.MaxClassSize = model.MaxClassSize;
            entity.RequiresGoogleAccount = model.RequiresGoogleAccount;
            entity.RequestStatus = model.RequestStatus;

            entity.InviteEmails = JsonConvert.SerializeObject(model.InviteEmails);

            if (model.SessionRequestId.HasValue && model.SessionRequestId != Guid.Empty)
            {
                await _UnitOfWork.Repository<Models.SessionRequest>().Update(entity);
            }
            else
            {
                await _UnitOfWork.Repository<Models.SessionRequest>().Insert(entity);
            }

            // Save generated Id for new record
            model.SessionRequestId = entity.SessionRequestId;

            #region TimeSlots

            var timeSlotRepo = _UnitOfWork.Repository<Models.SessionRequestTimeSlot>();

            // Delete existing slots
            var existingSlots = await timeSlotRepo.Get(x => x.SessionRequestId == entity.SessionRequestId);

            if (existingSlots.Any())
            {
                foreach (var slot in existingSlots)
                {
                    await timeSlotRepo.Delete(slot);
                }
            }

            // Insert latest slots
            if (model.TimeSlots != null && model.TimeSlots.Any())
            {
                foreach (var slot in model.TimeSlots)
                {
                    await timeSlotRepo.Insert(new Models.SessionRequestTimeSlot
                    {
                        SessionRequestId = entity.SessionRequestId,
                        SlotNo = slot.SlotNo,
                        StartDate = slot.StartDate.Value,
                        EndDate = slot.EndDate.Value
                    });
                }
            }

            #endregion

            if (!string.IsNullOrEmpty(entity.RequestUserId))
            {
                await SendRequestEmail(entity.SessionRequestId);
            }

            return model;
        }
        public async Task DeleteSessionRequest(Guid SessionRequestId)
        {
            var sessionRequest = await _UnitOfWork.Repository<Models.SessionRequest>().GetSingle(x => x.SessionRequestId == SessionRequestId, includeProperties: "TimeSlots");
            if (sessionRequest != null)
            {
                await _UnitOfWork.Repository<Models.SessionRequestTimeSlot>().Delete(sessionRequest.TimeSlots.ToList());
                await _UnitOfWork.Repository<Models.SessionRequest>().Delete(sessionRequest);
            }

        }
        public async Task<Models.SessionRequest> GetSessionRequestById(Guid SessionRequestId)
        {
            var sessionRequest = await _UnitOfWork.Repository<Models.SessionRequest>().GetSingle(x => x.SessionRequestId == SessionRequestId);

            return sessionRequest;
        }
        public async Task<bool> UpdateRequestUser(Models.SessionRequest model)
        {
            bool isUpdate = await _UnitOfWork.Repository<Models.SessionRequest>().Update(model) > 0;
            if (isUpdate)
            {
                await SendRequestEmail(model.SessionRequestId);
            }
            return isUpdate;
        }
        public async Task<bool> SendRequestEmail(Guid sessionRequestId)
        {
            var sessionRequest = await _UnitOfWork.Repository<Models.SessionRequest>()
                .GetSingle(
                    x => x.SessionRequestId == sessionRequestId,
                    includeProperties: "RequestUser,TimeSlots,Subject,StudyLevel,Tutor.Users,Company.AdminUser");

            if (sessionRequest == null)
                return false;

            string studentOrParentName = "";
            if (sessionRequest.RequestUser.UserType==UserRoleType.Student)
                studentOrParentName = sessionRequest.RequestUser?.FullName ?? "";
            else
                studentOrParentName = sessionRequest.RequestUser?.ParentFullName ?? "";

            string studentOrParentContactNumber = !string.IsNullOrWhiteSpace(sessionRequest.RequestUser?.MobileNumber) ? sessionRequest.RequestUser.MobileNumber : sessionRequest.RequestUser?.TelephoneNumber ?? "";
            string studentOrParentEmailAddress = sessionRequest.RequestUser?.Email ?? "";

            var tutorUser = sessionRequest.Tutor?.Users?.FirstOrDefault();
            string tutorName = sessionRequest.Tutor?.Users?.FirstOrDefault()?.FullName ?? "";
            string tutorContactNumber = !string.IsNullOrWhiteSpace(tutorUser?.MobileNumber) ? tutorUser.MobileNumber : tutorUser?.TelephoneNumber ?? "";
            string tutorEmailAddress = !string.IsNullOrWhiteSpace(tutorUser?.Email) ? tutorUser.Email : tutorUser?.UserName ?? "";
            bool isCompanyTutor = tutorUser.UserType == UserRoleType.CompanyTutor;


            string companyContactNumber = "";
            string companyEmailAddress = "";
            string companyName = "";
            

            if (sessionRequest.CompanyId != null)
            {
                companyName = sessionRequest.Company?.Name ?? "";
                companyContactNumber = !string.IsNullOrWhiteSpace(sessionRequest.Company?.MobileNumber) ? sessionRequest.Company.MobileNumber : sessionRequest.Company?.TelephoneNumber ?? "";
                companyEmailAddress = sessionRequest.Company?.EmailAddress;
                if (string.IsNullOrWhiteSpace(companyEmailAddress))
                {
                    companyEmailAddress = sessionRequest.Company?.AdminUser?.Email ?? string.Empty;
                }
            }


            string lessonRows = string.Join("", sessionRequest.TimeSlots.OrderBy(x => x.StartDate).Select(x => $"<div style='margin-bottom:4px;'>{x.StartDate:dd/MM/yyyy hh:mmtt} - {x.EndDate:hh:mmtt}</div>"));

            string lessonSchedule = $@"
                                       <tr>
                                           <td style='padding:12px;border-bottom:1px solid #eee;'>
                                               {sessionRequest.Name}
                                           </td>
                                       
                                           <td style='padding:12px;border-bottom:1px solid #eee;'>
                                               {sessionRequest.Subject.Name}
                                           </td>
                                       
                                           <td style='padding:12px;border-bottom:1px solid #eee;'>
                                               {sessionRequest.StudyLevel.Name}
                                           </td>
                                       
                                           <td style='padding:12px;border-bottom:1px solid #eee;text-align:center;'>
                                               <span style='display:inline-block; min-width:24px;padding:6px 12px;background:#2f80ed;color:#fff;border-radius:5px;font-weight:bold;'>
                                                   {sessionRequest.TimeSlots.Count}
                                               </span>
                                           </td>
                                       
                                           <td style='padding:12px;border-bottom:1px solid #eee;line-height:1.8;'>
                                               {lessonRows}
                                           </td>
                                       </tr>";


            Dictionary<string, string> filds = new Dictionary<string, string>();
            filds.Clear();
            #region Send Email To Company
            if (sessionRequest.Company != null)
            {
                string requestedTutor = $@"<p style=""color:#485465; font-size:14px; font-family: Manrope, sans-serif; line-height:21px;"">
                                             <span style=""font-weight: 700"">Requested tutor:</span> {tutorName}
                                          </p>";

                filds = new Dictionary<string, string>
                   {
                    { "siteUrl", _AppSettings.MainSiteUrl },
                    { "helloName", companyName },
                    { "studentOrParentName", studentOrParentName },
                    { "studentOrParentContactNumber", studentOrParentContactNumber },
                    { "studentOrParentEmailAddress", studentOrParentEmailAddress },
                    { "requestedTutor", requestedTutor },
                    { "courseName", sessionRequest.Name },
                    { "subject", sessionRequest.Subject?.Name ?? "" },
                    { "studyLevel", sessionRequest.StudyLevel?.Name ?? "" },
                    { "lessonCount", sessionRequest.TimeSlots.Count.ToString() },
                    { "lessonSchedule", lessonSchedule },
                    { "signUpUrl", _AppSettings.MainSiteUrl + "/login"},
                   };
               
                await _EmailHelper.SendEmailWithTemplate(companyEmailAddress, "You have received a new booking request", "SessionRequest.html", filds);
            }
            #endregion
            #region Send Email To Tutor
            filds.Clear();
            filds =new Dictionary<string, string>
                   {
                    { "siteUrl", _AppSettings.MainSiteUrl },
                    { "helloName", tutorName },
                    { "studentOrParentName", studentOrParentName },
                    { "studentOrParentContactNumber", studentOrParentContactNumber },
                    { "studentOrParentEmailAddress", studentOrParentEmailAddress },
                    { "requestedTutor", string.Empty },
                    { "courseName", sessionRequest.Name },
                    { "subject", sessionRequest.Subject?.Name ?? "" },
                    { "studyLevel", sessionRequest.StudyLevel?.Name ?? "" },
                    { "lessonCount", sessionRequest.TimeSlots.Count.ToString() },
                    { "lessonSchedule", lessonSchedule },
                    { "signUpUrl", _AppSettings.MainSiteUrl + "/login"},
                   };
            await _EmailHelper.SendEmailWithTemplate(tutorEmailAddress, "You have received a new booking request", "SessionRequest.html", filds);
            #endregion

            #region Send Email To Student Or Parent

            string agencyTutorHtml;
            string regardName;

            if (!string.IsNullOrWhiteSpace(companyName))
            {
                agencyTutorHtml = $@"
                <p style=""color:#485465; font-size:14px; font-family: Manrope, sans-serif; line-height:21px;""><span style=""font-weight:700"">Agency:</span> {companyName}</p>
                <p style=""color:#485465; font-size:14px; font-family: Manrope, sans-serif; line-height:21px;""><span style=""font-weight:700"">Requested Tutor:</span> {tutorName}</p>";
                regardName = companyName;
            }
            else
            {
                regardName = tutorName;
                agencyTutorHtml = $@"<p style=""color:#485465; font-size:14px; font-family: Manrope, sans-serif; line-height:21px;""><span style=""font-weight:700"">Tutor:</span> {tutorName}</p>";
            }

            filds.Clear();
            filds = new Dictionary<string, string>
               {
                    { "siteUrl", _AppSettings.MainSiteUrl },
                    { "studentParentName", studentOrParentName },
                    { "agencyTutorHtml", agencyTutorHtml },
                    { "tutorName", tutorName },
                    { "contactNumber", tutorContactNumber },
                    { "emailAddress", tutorEmailAddress },
                    { "courseName", sessionRequest.Name },
                    { "subject", sessionRequest.Subject?.Name ?? "" },
                    { "studyLevel", sessionRequest.StudyLevel?.Name ?? "" },
                    { "lessonCount", sessionRequest.TimeSlots.Count.ToString() },
                    { "lessonSchedule", lessonSchedule },
                    { "regardName", regardName },
                    { "signUpUrl", _AppSettings.MainSiteUrl + "/login"},
               };
            await _EmailHelper.SendEmailWithTemplate(studentOrParentEmailAddress, "Your booking request has been received", "SessionRequestInfo.html", filds);
            #endregion
            return true;
        }

        public async Task<DTO.PagedList<DTO.SessionRequestList>> GetSessionRequest(DTO.SearchModel model, Guid id, string role)
        {
            var result = new DTO.PagedList<DTO.SessionRequestList>();
            await DeleteOldSessionRequests(id, role);
            IQueryable<Models.SessionRequest> data = _UnitOfWork.Repository<Models.SessionRequest>()
                .GetQueryable(includeProperties: "RequestUser,TimeSlots,Subject,StudyLevel,Tutor.Users,Company.AdminUser");

            // Role Filter
            if (!string.IsNullOrWhiteSpace(role) && id != Guid.Empty)
            {
                if (role == "Admin")
                    data = data.Where(x => x.CompanyId == id);
                else
                    data = data.Where(x => x.TutorId == id);
            }


            #region Search
            if (!string.IsNullOrWhiteSpace(model.Search))
            {
                string search = model.Search.ToLower();

                data = data.Where(x =>
                    (x.Name != null && x.Name.ToLower().Contains(search)) ||
                    (x.Subject.Name != null && x.Subject.Name.ToLower().Contains(search)) ||
                    (x.StudyLevel.Name != null && x.StudyLevel.Name.ToLower().Contains(search)));
            }
            #endregion


            #region Filter
            data = data.Where(x => x.RequestStatus == "Pending");
            /*
            if (!string.IsNullOrWhiteSpace(model.Filter))
            {
                switch (model.Filter.ToLower())
                {
                    case "pending":
                        data = data.Where(x => x.RequestStatus == "Pending");
                        break;

                    case "approved":
                        data = data.Where(x => x.RequestStatus == "Approved");
                        break;

                    case "rejected":
                        data = data.Where(x => x.RequestStatus == "Rejected");
                        break;

                    case "inprocess":
                        data = data.Where(x => x.RequestStatus == "InProcess");
                        break;
                }
            } */
            #endregion


            #region Sorting
            if (!string.IsNullOrWhiteSpace(model.SortType))
            {
                switch (model.SortType)
                {
                    case "Name":
                        data = model.Order == "ASC"
                            ? data.OrderBy(x => x.Name)
                            : data.OrderByDescending(x => x.Name);
                        break;

                    case "TutorName":
                        data = model.Order == "ASC"
                            ? data.OrderBy(x => x.Tutor.Users.FirstOrDefault().FirstName)
                            : data.OrderByDescending(x => x.Tutor.Users.FirstOrDefault().FirstName);
                        break;

                    case "SubjectName":
                        data = model.Order == "ASC"
                            ? data.OrderBy(x => x.Subject.Name)
                            : data.OrderByDescending(x => x.Subject.Name);
                        break;

                    case "StudyLevelName":
                        data = model.Order == "ASC"
                            ? data.OrderBy(x => x.StudyLevel.Name)
                            : data.OrderByDescending(x => x.StudyLevel.Name);
                        break;

                    case "MaxClassSize":
                        data = model.Order == "ASC"
                            ? data.OrderBy(x => x.MaxClassSize)
                            : data.OrderByDescending(x => x.MaxClassSize);
                        break;

                    case "LessonCount":
                        data = model.Order == "ASC"
                            ? data.OrderBy(x => x.TimeSlots.Count)
                            : data.OrderByDescending(x => x.TimeSlots.Count);
                        break;

                    case "StartDate":
                        data = model.Order == "ASC"
                            ? data.OrderBy(x => x.TimeSlots.Min(t => t.StartDate))
                            : data.OrderByDescending(x => x.TimeSlots.Min(t => t.StartDate));
                        break;

                    case "EndDate":
                        data = model.Order == "ASC"
                            ? data.OrderBy(x => x.TimeSlots.Max(t => t.EndDate))
                            : data.OrderByDescending(x => x.TimeSlots.Max(t => t.EndDate));
                        break;

                    default:
                        data = data.OrderByDescending(x => x.SessionRequestId);
                        break;
                }
            }
            else
            {
                data = data.OrderByDescending(x => x.SessionRequestId);
            }
            #endregion

            // Total Count
            result.Paged.TotalCount = await data.CountAsync();

            // Paging
            var temp = await data
                .Skip((model.Page - 1) * model.Take)
                .Take(model.Take)
                .ToListAsync();

            var setupRepository = _UnitOfWork.Repository<Models.SubjectStudyLevelSetup>();

            var subjectStudyLevelIds = temp
                .Select(x => new
                {
                    x.CompanyId,
                    x.TutorId,
                    x.SubjectId,
                    x.StudyLevelId
                })
                .ToList();

            var setupData = await setupRepository
                .GetQueryable()
                .Where(x =>
                    subjectStudyLevelIds.Any(y =>
                        y.SubjectId == x.SubjectId &&
                        y.StudyLevelId == x.StudyLevelId &&
                        (
                            (y.CompanyId != null && y.CompanyId == x.CompanyId) ||
                            (y.CompanyId == null && y.TutorId == x.TutorId)
                        )))
                .ToListAsync();

            result.Data = temp.Select(sr =>
            {
                var setup = setupData.FirstOrDefault(x =>
                    x.SubjectId == sr.SubjectId &&
                    x.StudyLevelId == sr.StudyLevelId &&
                    (
                        (sr.CompanyId != null && x.CompanyId == sr.CompanyId) ||
                        (sr.CompanyId == null && x.TutorId == sr.TutorId)
                    ));

                return new DTO.SessionRequestList
                {
                    SessionRequestId = sr.SessionRequestId,
                    Name = sr.Name,
                    Description = sr.Description,

                    RequestUserId = sr.RequestUserId,
                    RequestUserName = sr.RequestUser?.FirstName + " " + sr.RequestUser?.LastName,
                    RequestUserEmail= sr.RequestUser?.Email,
                    RequestUserContactNo = sr.RequestUser?.MobileNumber!=null? sr.RequestUser?.MobileNumber: sr.RequestUser?.TelephoneNumber,

                    TutorId = sr.TutorId,
                    TutorName = sr.Tutor?.Users?.FirstOrDefault()?.FullName,

                    CompanyId = sr.CompanyId,

                    SubjectId = sr.SubjectId,
                    SubjectName = sr.Subject?.Name,

                    StudyLevelId = sr.StudyLevelId,
                    StudyLevelName = sr.StudyLevel?.Name,

                    isUnder18 = sr.IsUnder18,
                    MaxClassSize = sr.MaxClassSize,
                    RequiresGoogleAccount = sr.RequiresGoogleAccount,
                    RequestStatus = sr.RequestStatus,

                    PricePerPerson = setup.PricePerPerson,

                    InviteEmails = string.IsNullOrWhiteSpace(sr.InviteEmails)
                        ? new List<string>()
                        : JsonConvert.DeserializeObject<List<string>>(sr.InviteEmails),

                    TimeSlots = sr.TimeSlots
                        .OrderBy(x => x.SlotNo)
                        .Select(x => new DTO.TimeSlot
                        {
                            SlotNo = x.SlotNo,
                            StartDate = x.StartDate,
                            EndDate = x.EndDate
                        })
                        .ToList()
                };
            }).ToList();

            // Final ordering (optional)
            //result.Data = result.Data.OrderBy(x => x.Name).ToList();

            result.Paged.Page = model.Page;
            result.Paged.Take = model.Take;

            result.Paged.TotalPages = result.Paged.TotalCount > 0
                ? (int)Math.Ceiling((decimal)result.Paged.TotalCount / model.Take)
                : 0;

            return result;
        }
        public async Task DeleteOldSessionRequests(Guid id, string role)
        {
            if (string.IsNullOrWhiteSpace(role) || id == Guid.Empty)
                return;

            var cutoffTime = DateTimeOffset.UtcNow.AddMinutes(-15);

            List<Models.SessionRequest> oldRequests;

            if (role == "Admin")
            {
                oldRequests = await _UnitOfWork.Repository<Models.SessionRequest>()
                    .Get(
                        x => string.IsNullOrEmpty(x.RequestUserId)
                             && x.CreatedDate < cutoffTime
                             && x.CompanyId == id,
                        includeProperties: "TimeSlots");
            }
            else
            {
                oldRequests = await _UnitOfWork.Repository<Models.SessionRequest>()
                    .Get(
                        x => string.IsNullOrEmpty(x.RequestUserId)
                             && x.CreatedDate < cutoffTime
                             && x.TutorId == id,
                        includeProperties: "TimeSlots");
            }

            foreach (var request in oldRequests)
            {
                if (request.TimeSlots != null && request.TimeSlots.Any())
                {
                    await _UnitOfWork.Repository<Models.SessionRequestTimeSlot>().Delete(request.TimeSlots.ToList());
                }

                await _UnitOfWork.Repository<Models.SessionRequest>().Delete(request);
            }
        }
        public async Task<List<string>> CreateCourseFromSessionRequest(DTO.CourseRequest model)
        {
            List<string> error = new List<string>();
            var sessionRequest = await _UnitOfWork.Repository<Models.SessionRequest>().GetSingle(x => x.SessionRequestId == model.SessionRequestId, includeProperties: "RequestUser,TimeSlots,Subject,StudyLevel,Tutor.Users.StripeCountry,Company.AdminUser");
            if (sessionRequest == null)
                error.Add("No session request was found.");
            if (!sessionRequest.TimeSlots.Any())
                error.Add("The requested time slot is not available.");

            var tutorUser = sessionRequest.Tutor.Users.FirstOrDefault();
            if (tutorUser == null)
                error.Add("The tutor is not available for the requested time slot.");

            var tutorUserId = tutorUser.Id;

            var startDate = sessionRequest.TimeSlots.Min(x => x.StartDate);
            var endDate = sessionRequest.TimeSlots.Max(x => x.EndDate);

            #region Create Course and ClassSession Object

            Guid SubjectCategoryId = Guid.Parse("9DF87A2B-C750-4870-8FD7-0A9360429098");

            Models.Course course = new Models.Course();
            course.TutorId = sessionRequest.TutorId;
            course.IsUnder18 = sessionRequest.IsUnder18;
            course.CourseType = CourseType.Private;
            course.StartDate = startDate;
            course.EndDate = endDate;
            course.RequiresGoogleAccount = sessionRequest.RequiresGoogleAccount;
            course.Name = sessionRequest.Name;
            course.Description = sessionRequest.Description;
            course.SubjectId = sessionRequest.SubjectId;
            course.SubjectCategoryId = SubjectCategoryId;
            course.StudyLevelId = sessionRequest.StudyLevelId;
            course.MaxClassSize = sessionRequest.MaxClassSize;
            course.PricePerPerson = model.PricePerPerson;
            course.Published = true;
            course.CreatorUserId = tutorUserId;
            course.IsOneToOne = sessionRequest.MaxClassSize == 1;
            course.IsDemoCourse = false;
            course.CompanyId = sessionRequest.CompanyId;
            int count = 1;
            foreach (var item in sessionRequest.TimeSlots)
            {
                if (item.StartDate < DateTimeOffset.Now.AddMinutes(-15))
                    continue;
                string lessonName = sessionRequest.Subject.Name + "-" + sessionRequest.StudyLevel.Name + "-" + count;
                Models.ClassSession classSession = new Models.ClassSession
                {
                    Name = lessonName,
                    StartDate = item.StartDate,
                    EndDate = item.EndDate,
                    ReadMessagesTutor = 1,
                    MaxPersons = sessionRequest.MaxClassSize,
                    PricePerPerson = model.PricePerPerson,
                    SubjectId = sessionRequest.SubjectId,
                    SubjectCategoryId = SubjectCategoryId,
                    StudyLevelId = sessionRequest.StudyLevelId,
                    IsUnder16 = sessionRequest.IsUnder18,
                    Type = ClassSessionType.Private,
                    RequiresGoogleAccount = sessionRequest.RequiresGoogleAccount,
                    LessonDescriptionBody = sessionRequest.Description,
                    BaseTutorDirectoryId = null,
                    SessionDirectoryName = null,
                    SessionDirectoryId = null,
                    BaseStudentDirectoryId = null,
                    SharedStudentDirectoryId = null,
                    MasterStudentDirectoryName = null,
                    MasterStudentDirectoryId = null,
                    OwnerId = tutorUserId
                };
                course.ClassSessions.Add(classSession);
                count = count + 1;
            }



            #endregion

            int result = 0;
            if (course.ClassSessions.Count > 0)
            {
                result = await _UnitOfWork.Repository<Models.Course>().Insert(course);
            }
            else
            {
                error.Add("The requested time slot has already passed. Please remove the request.");
            }
            if (result > 0)
            {
                await CreateTutorAvailabilities(course);
                course = await CreateSessionFolder(course);
                var InviteEmails = string.IsNullOrWhiteSpace(sessionRequest.InviteEmails) ? new List<string>() : JsonConvert.DeserializeObject<List<string>>(sessionRequest.InviteEmails);
                string senderEmailAddress = string.Empty;
                string InviteBy = string.Empty;
                string InviteById = string.Empty;
                if (sessionRequest.CompanyId != null)
                {
                    senderEmailAddress = sessionRequest.Company?.EmailAddress;
                    InviteBy = "Company";
                    if (string.IsNullOrWhiteSpace(senderEmailAddress))
                    {
                        senderEmailAddress = sessionRequest.Company?.AdminUser?.Email ?? string.Empty;
                        InviteById = sessionRequest.Company?.AdminUser?.Id.ToString() ?? string.Empty;
                    }
                }
                else
                {
                    InviteBy = "Tutor";
                    senderEmailAddress = sessionRequest.Tutor?.Users?.FirstOrDefault()?.Email ?? string.Empty;
                    InviteById = sessionRequest.Tutor?.Users?.FirstOrDefault()?.Id.ToString() ?? string.Empty;
                }
                if (InviteEmails.Count > 0)
                {
                    bool isEmailSend = await SendInivite(course, InviteBy, InviteById, senderEmailAddress, InviteEmails);
                }
                sessionRequest.RequestStatus = "Approved";
                await _UnitOfWork.Repository<Models.SessionRequest>().Update(sessionRequest);
            }
            return error;

        }
        public async Task<Models.Course> CreateTutorAvailabilities(Models.Course course)
        {
            if (course.ClassSessions == null || !course.ClassSessions.Any())
                return course;

            foreach (var slot in course.ClassSessions)
            {
                var startTime = slot.StartDate.DateTime;
                var endTime = slot.EndDate.DateTime;
                var specificDate = slot.StartDate.Date;

                var existingAvailability = await _UnitOfWork
                    .Repository<Models.TutorAvailability>()
                    .GetSingle(x =>
                        !x.IsDeleted &&
                        x.TutorId == course.TutorId.Value &&
                        x.SpecificDate == specificDate &&
                        x.StartTime == startTime &&
                        x.EndTime == endTime);

                if (existingAvailability != null)
                    continue;

                var timeZoneDiff = slot.StartDate.Offset.TotalHours;

                var tutorAvailability = new Models.TutorAvailability
                {
                    TutorId = course.TutorId.Value,
                    DayOfWeek = (DayOfWeek)(-1),
                    SpecificDate = specificDate,

                    StartTime = startTime,
                    EndTime = endTime,

                    SlotType = AvailabilityType.Added,
                    SlotDescription = "Single Event Add",

                    NoOfWeek = 0,
                    RepeatedSlot = null,
                    OriginDate = null,

                    TimeZoneDiff = timeZoneDiff,
                    CurrentZoneDiff = timeZoneDiff
                };

                await _UnitOfWork.Repository<Models.TutorAvailability>().Insert(tutorAvailability);
            }

            return course;
        }
        public async Task<Models.Course> CreateSessionFolder(Models.Course course)
        {
            #region Add Google Drive folder
            if (course.ClassSessions.Count > 0)
            {
                foreach (var item in course.ClassSessions)
                {
                    item.ChatActive = true;
                    if (item.RequiresGoogleAccount == true)
                    {
                        item.SessionDirectoryName = _GoogleHelper.SessionFolderName(item);
                        item.MasterStudentDirectoryName = _GoogleHelper.MasterStudentFolderName(item);
                        var sessionDetails = await _GoogleHelper.CreateSessionDirectory(item);
                        item.BaseTutorDirectoryId = sessionDetails.BaseTutorFolder.Id;
                        item.BaseStudentDirectoryId = sessionDetails.BaseStudentFolder.Id;
                        item.MasterStudentDirectoryId = sessionDetails.MasterStudentFolder.Id;
                        item.SessionDirectoryId = sessionDetails.SessionFolder.Id;
                        item.SharedStudentDirectoryId = sessionDetails.SharedStudentFolder.Id;
                    }
                }
                await _UnitOfWork.Repository<Models.Course>().Update(course);

            }
            return course;
            #endregion
        }

        public async Task<bool> SendInivite(Models.Course course, string inviteBy, string inviteById, string senderEmailAddress, List<string> InviteEmails)
        {
            if (course == null || course.ClassSessions == null || !course.ClassSessions.Any())
                return false;

            #region Add Invite
            if (course.ClassSessions.Count > 0)
            {
                var classSession = course.ClassSessions.FirstOrDefault();

                foreach (var email in InviteEmails)
                {
                    Models.SessionInvite sessionInvite = new Models.SessionInvite();

                    sessionInvite = new Models.SessionInvite();
                    sessionInvite.InviteSent = true;
                    sessionInvite.ClassSessionId = classSession.ClassSessionId;
                    sessionInvite.Email = email;
                    sessionInvite.InviteBy = inviteBy;
                    sessionInvite.InviteById = inviteById;
                    await _UnitOfWork.Repository<Models.SessionInvite>().Insert(sessionInvite);
                }


            }
            #endregion
            #region  Prepare Invitation Email Data
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            var stripeCountry = course.Tutor.Users.FirstOrDefault().StripeCountry;
            var currentTime = DateTime.UtcNow;

            var tutorUser = course.Tutor.Users.FirstOrDefault();
            string tutorFullName = $"{tutorUser.FirstName.ToTitleCase()} {tutorUser.LastName.ToTitleCase()}";
            var availableSessions = course.ClassSessions.Where(x => !x.IsDeleted && currentTime <= x.StartDate.UtcDateTime.AddMinutes(14)).OrderBy(x => x.StartDate).ToList();
            var coursePriceTotal = availableSessions.Sum(x => x.PricePerPerson);
            string timeZoneString = course.StartDate?.ToTimeZoneDisplay() ?? string.Empty;
            if (availableSessions.Count > 0)
            {
                sb.Append("<table style='border-collapse:collapse; width:100%;'>");
                sb.Append("<thead><tr>");
                sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;'>Lesson Name</th>");
                sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;  width: 25%;'>Description</th>");
                sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;'>Subject</th>");
                sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;'>Level</th>");
                sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;'> Date & Time</th>");
                sb.Append("<th style='text-align: left;padding: 8px; background-color: #4CAF50;color: white;'>Price</th>");
                sb.Append("</tr></thead>");
                sb.Append("<tbody>");
                foreach (var item in availableSessions)
                {
                    sb.Append("<tr style='font-size: 12px;'>");
                    sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;'>" + item.Name + "</td>");
                    sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;  width: 25%;'>" + item.LessonDescriptionBody + "</td>");
                    sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;'>" + item.Subject.Name + "</td>");
                    sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;'>" + item.StudyLevel.Name + "</td>");
                    sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;'>" + item.StartDate.ToString("dd-MM-yyyy hh:mm tt") + "</td>");
                    sb.Append("<td style='text-align: left;padding: 8px;border: 1px solid #eee;'>" + stripeCountry.CurrencySymbol + (item.PricePerPerson > 0 ? item.PricePerPerson.ToString("#.##") : "0.00") + "</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</tbody>");
                sb.Append("</table>");

            }
            #endregion
            #region Send Email
            #region Send To Student
            string templateName = "SessionInvite.html";
            string subject = $"{tutorFullName} has invited you to take part in their course on 2utoring";
            var filds = new Dictionary<string, string>
                            {
                                { "siteUrl", _AppSettings.MainSiteUrl },
                                { "userFullName", "there" },
                                { "lessonLable", "Course" },
                                { "courseDetail", course.Description },
                                { "tutorFullName", tutorFullName },
                                { "lessonName", course.Name },
                                { "lessonDateTime", DateTimeOffset.Parse(course.StartDate.Value.ToString()).ToString("dd-MM-yyyy hh:mm tt") + " " + timeZoneString },
                                { "lessonPrice", stripeCountry.CurrencySymbol + (coursePriceTotal > 0 ? coursePriceTotal.ToString("#.##") : "0.00") },
                                { "classSessionDetail", sb.ToString() },
                                { "lessonSignUpUrl", _AppSettings.MainSiteUrl + "/Invitation-course-detail/" + course.CourseId }
                            };
            await _EmailHelper.SendEmailWithTemplate(InviteEmails, subject, templateName, filds);
            #endregion
            #region Send To Tutor
            if (tutorUser.UserType == UserRoleType.CompanyTutor)
            {
                string tutortemplateName = "CourseNotification.html";
                string tutoremailsubject = $"{tutorFullName} a new course has been created for you";
                var tutorfilds = new Dictionary<string, string>
              {
                     { "siteUrl", _AppSettings.MainSiteUrl },
                     { "tutorFullName", tutorFullName },
                     { "courseName", course.Name },
                     { "courseDateTime", DateTimeOffset.Parse(course.StartDate.Value.ToString()).ToString("dd-MM-yyyy hh:mm tt") },
                     { "coursePrice", "£" + (coursePriceTotal>0?coursePriceTotal.ToString("#.##"):"0.00") },
                     {"courseDescription",course.Description },
                     {"classSessionDetail",sb.ToString() },
                     { "courseSignUpUrl", _AppSettings.MainSiteUrl + "/login"},
              };
                await _EmailHelper.SendEmailWithTemplate(tutorUser.Email, tutoremailsubject, tutortemplateName, tutorfilds);
            }
            #endregion
            #endregion
            return true;
        }

    }
}
