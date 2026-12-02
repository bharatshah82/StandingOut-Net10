using Google.Apis.Calendar.v3.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OfficeOpenXml.FormulaParsing.Excel.Functions;
using StandingOut.Data;
using StandingOut.Data.Enums;
using StandingOut.Shared;
using StandingOutStore.Business.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DTO = StandingOut.Data.DTO;
using Mapping = StandingOut.Shared.Mapping;
using Models = StandingOut.Data.Models;



namespace StandingOutStore.Business.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _UnitOfWork;
        private readonly IHostingEnvironment _Enviroment;
        private readonly IHttpContextAccessor _HttpContext;
        private readonly AppSettings _AppSettings;
        private readonly UserManager<Models.User> _UserManager;
        private bool _Disposed;
        private readonly ISubscriptionFeatureService subscriptionFeatureService;
        private readonly IStripeService _StripeService;

        public UserService(IUnitOfWork unitOfWork, IHostingEnvironment hosting, IHttpContextAccessor httpContext, IOptions<AppSettings> appSettings, UserManager<Models.User> userManager, ISubscriptionFeatureService subscriptionFeatureService,IStripeService stripeService)
        {
            _UnitOfWork = unitOfWork;
            _Enviroment = hosting;
            _HttpContext = httpContext;
            _AppSettings = appSettings.Value;
            _UserManager = userManager;
            this.subscriptionFeatureService = subscriptionFeatureService;
            _StripeService = stripeService;
        }

        public UserService(IUnitOfWork unitOfWork, AppSettings appSettings)
        {
            _UnitOfWork = unitOfWork;
            _AppSettings = appSettings;
        }

        public void Dispose()
        {
            if (!_Disposed)
            {
                GC.Collect();
            }
        }


        //public async Task<Models.User> GetByEmail(string name)
        //{
        //    var user = await _UserManager.Users.Include("Tutor").FirstOrDefaultAsync(o => o.Email.ToLower().Trim() == name.ToLower().Trim() && o.IsDeleted == false);

        //    if (user != null && user.IsDeleted == true)
        //        return null;

        //    return user;
        //}
        public async Task<Models.User> GetByEmail(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            name = name.Trim().ToLower();

            var user = await _UserManager.Users
                .Include(o => o.Tutor)
                .FirstOrDefaultAsync(o => o.Email.ToLower() == name && !o.IsDeleted);

            return user;
        }

        public async Task<Models.User> GetById(string id)
        {
            var user = await _UserManager.FindByIdAsync(id);

            if (user.IsDeleted == true)
                return null;

            return user;
        }

        public async Task<List<UserLoginInfo>> GetUserLoginInfo(string id)
        {
            var data = await _UserManager.GetLoginsAsync(await _UnitOfWork.GetContext().Users.Include("Tutor").FirstOrDefaultAsync(o => o.Id == id));
            return data.ToList();
        }

        public async Task<IList<Models.User>> GetStudents()
        {
            return await _UserManager.Users.Where(x => x.SessionAttendees.Any(o => o.IsDeleted == false)).ToListAsync();
        }

        public async Task<DTO.PagedList<DTO.UserProfile>> GetStudentsPaged(DTO.SearchModel model, Models.User user, string tutorUserId, Guid? companyId = null)
        {
            IQueryable<Models.User> data;

            //var user = _UserManager.Users.FirstOrDefault(o => o.Email == "jg12345test@gmail.com");

            if (!string.IsNullOrEmpty(tutorUserId))
            {
                data = _UserManager.Users.Include("SessionAttendees")
                    .Where(x => x.IsDeleted == false && (x.UserType == StandingOut.Data.Enums.UserRoleType.Student || x.UserType == StandingOut.Data.Enums.UserRoleType.Parent) && x.SessionAttendees.Any(o => o.IsDeleted == false && o.ClassSession.OwnerId == tutorUserId && o.ClassSession.Course.IsDemoCourse == false));
            }
            else if (companyId != Guid.Empty && companyId != null)
            {
                data = _UserManager.Users.Include("SessionAttendees")
                    .Where(x => x.IsDeleted == false && (x.UserType == StandingOut.Data.Enums.UserRoleType.Student || x.UserType == StandingOut.Data.Enums.UserRoleType.Parent) && x.SessionAttendees.Any(o => o.IsDeleted == false && o.ClassSession.Course.CompanyId == companyId && o.ClassSession.Course.IsDemoCourse == false));
            }
            else
            {
                data = _UserManager.Users.Include("SessionAttendees")
                    .Where(x => x.SessionAttendees.Any(o => o.IsDeleted == false) && (x.UserType == StandingOut.Data.Enums.UserRoleType.Student || x.UserType == StandingOut.Data.Enums.UserRoleType.Parent));
            }

            if (!string.IsNullOrWhiteSpace(model.Search))
            {
                string search = model.Search.ToLower();
                data = data.Where(o => (o.FirstName != null && o.FirstName.ToLower().Contains(search)) ||
                    (o.LastName != null && o.LastName.ToLower().Contains(search)) ||
                    (o.Email != null && o.Email.ToLower().Contains(search))
                );
            }

            var result = new DTO.PagedList<DTO.UserProfile>();

            System.Reflection.PropertyInfo prop = typeof(Models.User).GetProperty(model.SortType);
            if (prop != null && (model.Order == "ASC" || model.Order == "DESC") && !model.SortType.Trim().Contains(" ")) //These are checks are to reduce the likelyhood of SQL Injection
            {
                data = data.OrderBy($"{model.SortType.Trim().Replace(" ", "")} {model.Order}"); //Sames for these bits
            }
            else
            {
                //perform some manual sorting (if required, this should only be for sub-objects).
            }

            //result.Data = Mapping.Mappings.Mapper.Map<List<Models.User>, List<DTO.UserProfile>>(await data.Skip((model.Page - 1) * model.Take).Take(model.Take).ToListAsync());

            #region Code for add new register student/parent
            List<Models.RegistorationInvite> NewRegisterList = new List<Models.RegistorationInvite>();
            result.Data = Mapping.Mappings.Mapper.Map<List<Models.User>, List<DTO.UserProfile>>(await data.ToListAsync());
            if (companyId != null)
            {
                NewRegisterList = await _UnitOfWork.Repository<Models.RegistorationInvite>().Get(o => o.CompanyUserId == user.Id && o.UserId!=null);
            }
            else 
            {
                NewRegisterList = await _UnitOfWork.Repository<Models.RegistorationInvite>().Get(o => o.InviteByUserId == user.Id && o.UserId != null);
            }

            if (NewRegisterList.Count>0)
            {
                foreach (var item in NewRegisterList)
                {
                    if (!result.Data.Any(x => x.Id == item.UserId))
                    {
                        var invitedUser = await GetById(item.UserId);
                        if (invitedUser != null)
                        {
                            var newUser = Mapping.Mappings.Mapper.Map<Models.User, DTO.UserProfile>(invitedUser);
                            newUser.InviteBy = item.InviteBy == "Company" ? item.CreatedBy + " (Company)" : item.CreatedBy + " (Tutor)";
                            result.Data.Add(newUser);
                        }
                    }
                } 
            }
            result.Data = result.Data.Skip((model.Page - 1) * model.Take).Take(model.Take).ToList(); 
            #endregion

            result.Paged.Page = model.Page;
            result.Paged.Take = model.Take;
            result.Paged.TotalCount = data.Count()+NewRegisterList.Count();

            if (result.Paged.TotalCount > 0)
                result.Paged.TotalPages = (int)Math.Ceiling(Convert.ToDecimal(result.Paged.TotalCount) / Convert.ToDecimal(result.Paged.Take));
            else
                result.Paged.TotalPages = 0;

            #region New Code

            if (companyId == Guid.Empty || companyId == null)
            {
                var sessioinInvites = await _UnitOfWork.Repository<Models.SessionInvite>().Get(o => o.InviteById == user.Id);
               

                foreach (var item in result.Data)
                {
                    if (sessioinInvites.Exists(x => x.Email == item.Email))
                    {
                        item.InviteBy = user.Email;
                    }
                }
              
            }
            else
            {
                foreach (var item in result.Data)
                {
                    var sessioinInvites = await _UnitOfWork.Repository<Models.SessionInvite>().GetSingle(o => o.InviteById != user.Id && o.Email == item.Email && o.ClassSession.Course.CompanyId == companyId);
                    
                    if (sessioinInvites != null)
                    {
                        item.InviteBy = sessioinInvites.CreatedBy + " (Tutor)";
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(item.InviteBy))
                        {
                            item.InviteBy = user.Email + " (Company)";
                        }
                    }
                }
              
            }
            #endregion
            
            return result;
        }

        public async Task<DTO.PagedList<DTO.UserProfile>> GetAdminsPaged(DTO.SearchModel model)
        {
            var users = await _UserManager.GetUsersInRoleAsync("Admin");
            List<Models.User> data = users.ToList();

            if (!string.IsNullOrWhiteSpace(model.Search))
            {
                string search = model.Search.ToLower();
                data = data.Where(o => (o.FirstName != null && o.FirstName.ToLower().Contains(search)) ||
                    (o.LastName != null && o.LastName.ToLower().Contains(search)) ||
                    (o.Email != null && o.Email.ToLower().Contains(search))
                ).ToList();
            }

            var result = new DTO.PagedList<DTO.UserProfile>();

            System.Reflection.PropertyInfo prop = typeof(Models.User).GetProperty(model.SortType);
            if (prop != null && (model.Order == "ASC" || model.Order == "DESC") && !model.SortType.Trim().Contains(" ")) //These are checks are to reduce the likelyhood of SQL Injection
            {
                //data = data.OrderBy($"{model.SortType.Trim().Replace(" ", "")} {model.Order}"); //Sames for these bits
            }
            else
            {
                //perform some manual sorting (if required, this should only be for sub-objects).
            }

            result.Data = Mapping.Mappings.Mapper.Map<List<Models.User>, List<DTO.UserProfile>>(data.Skip((model.Page - 1) * model.Take).Take(model.Take).ToList());
            result.Paged.Page = model.Page;
            result.Paged.Take = model.Take;
            result.Paged.TotalCount = data.Count();

            if (result.Paged.TotalCount > 0)
                result.Paged.TotalPages = (int)Math.Ceiling(Convert.ToDecimal(result.Paged.TotalCount) / Convert.ToDecimal(result.Paged.Take));
            else
                result.Paged.TotalPages = 0;



            return result;
        }

        public async Task<Models.User> CompleteSetup(Models.User user, DTO.UserDetail model)
        {
            user.Title = model.Title;
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.DateOfBirth = model.DateOfBirth;
            user.TelephoneNumber = model.TelephoneNumber;
            user.MobileNumber = model.MobileNumber;
            user.MarketingAccepted = model.MarketingAccepted;
            user.TermsAndConditionsAccepted = model.TermsAndConditionsAccepted;
            user.IsSetupComplete = true;
            await _UserManager.UpdateAsync(user);
            await CompleteSetupEmail(user);
            await UpdateRegistrationInvite(user.Id, user.Email);
            return user;
        }
        public async Task<Models.User> CompleteSetup(Models.User user, DTO.UserGuardianDetail model)
        {
            user.Title = model.ChildTitle;
            user.FirstName = model.ChildFirstName;
            user.LastName = model.ChildLastName;
            user.DateOfBirth = model.ChildDateOfBirth;

            user.ParentTitle = model.ParentTitle;
            user.ParentFirstName = model.FirstName;
            user.ParentLastName = model.LastName;
            user.TelephoneNumber = model.TelephoneNumber;
            user.MobileNumber = model.MobileNumber;
            user.MarketingAccepted = model.MarketingAccepted;
            user.TermsAndConditionsAccepted = model.TermsAndConditionsAccepted;
            user.IsSetupComplete = true;
            user.IsParent = true;
            await _UserManager.UpdateAsync(user);

            await CompleteSetupEmail(user);
            await UpdateRegistrationInvite(user.Id, user.Email);
            return user;
        }

        public async Task UpdateRegistrationInvite(string userId, string email)
        {
            var invites = await _UnitOfWork.Repository<Models.RegistorationInvite>().GetSingle(o => o.Email == email);
            if (invites != null)
            {
                invites.UserId = userId;
                await _UnitOfWork.Repository<Models.RegistorationInvite>().Update(invites);
            }
        }

        private async Task CompleteSetupEmail(Models.User user)
        {
            try
            {
                var settings = await _UnitOfWork.Repository<Models.Setting>().GetQueryable().AsNoTracking().FirstAsync();
                await Utilities.EmailUtilities.SendTemplateEmail(settings.SendGridApi,
                        System.IO.Path.Combine(_Enviroment.ContentRootPath, "Templates\\StudentParentSignUp.html"),
                        new Dictionary<string, string>()
                        {
                        { "{{siteUrl}}", _AppSettings.MainSiteUrl },
                        { "{{userFullName}}", user.IsParent ? (user.ParentFirstName + " " + user.ParentLastName) : (user.FirstName + " " + user.LastName) },
                        { "{{findALessonQuery}}", user.DateOfBirth.HasValue && user.DateOfBirth.Value.AddYears(18) <= DateTime.UtcNow ? "" : "?under=false" },
                        }, user.ContactEmail, settings.SendGridFromEmail, $"Thank you for registering with 2utoring");
            }
            catch { }
        }

        public async Task<bool> ChangePassword(string userId, string oldpassword, string newpassword)
        {
            var user = await GetById(userId);

            var result = await _UserManager.ChangePasswordAsync(user, oldpassword, newpassword);

            user.LastPasswordChange = DateTimeOffset.Now;

            await _UserManager.UpdateAsync(user);

            return result.Succeeded;
        }

        public async Task<Models.User> Update(Models.User user)
        {
            await _UserManager.UpdateAsync(user);
            return await GetById(user.Id);
        }

        public async Task<Models.User> GenerateLinkAccountTokens(string email)
        {
            var user = await GetByEmail(email);
            var tokenOne = Guid.NewGuid().ToString();
            tokenOne = Regex.Replace(tokenOne, @"[^0-9a-zA-Z]+", "");
            var tokenTwo = Guid.NewGuid().ToString();
            tokenTwo = Regex.Replace(tokenTwo, @"[^0-9a-zA-Z]+", "");

            user.LinkAccountKeyOne = tokenOne;
            user.LinkAccountKeyTwo = tokenTwo;
            user.LinkAccountRequestDate = DateTimeOffset.UtcNow;

            user = await Update(user);
            return user;
        }
        public async Task<DTO.UserAlertViewModel> UserAlert(Models.User user, string userType)
        {
            DTO.UserAlertViewModel model = new DTO.UserAlertViewModel();
            SubscriptionFeatureSet featureSet = null;
            model.UserType = userType;
            var existingLogins = await GetUserLoginInfo(user.Id);
            #region If user is Company
            if (userType == "Company")
            {
                var settings = await _UnitOfWork.Repository<Models.Setting>().GetQueryable().AsNoTracking().FirstAsync();
                var company = await _UnitOfWork.Repository<Models.Company>().GetSingle(x => x.AdminUserId == user.Id, includeProperties: "CompanyTutors,SubjectStudyLevelSetups,CompanySubscriptions");
                if (company != null)
                {
                    model.Id = company.CompanyId;
                    model.IDVerificationStatus = company.IDVerificationtStatus;
                    model.HasStripeConnectAccount = company.StripeConnectAccountId != null ? true : false;
                    model.HasSubjectPrice = company.SubjectStudyLevelSetups.Any(x => x.CompanyId == company.CompanyId && x.IsDeleted == false);
                    model.ProfileApprovalStatus = company.ProfileApprovalStatus;
                    model.ProfileMessageRead = company.ProfileMessageRead;
                    model.CompanyHasTutors = company.CompanyTutors.Count > 0 ? true : false;
                    model.InitialRegistrationComplete = company.InitialRegistrationComplete;
                    model.SubscriptionId = company.CompanySubscriptions.Where(x => x.IsDeleted == false).FirstOrDefault().SubscriptionId;
                    if (model.SubscriptionId != Guid.Empty)
                    {
                        var subfeatures = await subscriptionFeatureService.GetSubscriptionFeatures(model.SubscriptionId);
                        featureSet = new SubscriptionFeatureSet(subfeatures);
                        model.PaymentType = featureSet.ToClassSessionFeatures().Payment_Type;
                    }
                    var stripeCard = await _StripeService.GetPaymentMethodByCustomer(user.StripeCustomerId);
                    if (stripeCard != null)
                    {
                        model.IsCardExist = true;
                    }
                }
            }
            #endregion
            #region If user is Company Tutor
            if (userType == "CompanyTutor")
            {
                var tutor = await _UnitOfWork.Repository<Models.Tutor>().GetSingle(x => x.TutorId == user.TutorId, includeProperties: "SubjectStudyLevelSetups,TutorQualifications,TutorCertificates,TutorAvailabilities,CompanyTutors.Company.CompanySubscriptions,CompanyTutors.Company.AdminUser");
                if (tutor != null)
                {
                    model.Id = tutor.TutorId;
                    model.HasSubjectPrice = tutor.SubjectStudyLevelSetups.Any(x => x.TutorId == tutor.TutorId && x.IsDeleted == false);
                    model.ProfileApprovalStatus = tutor.ProfileApprovalStatus;
                    model.DBSApprovalStatus = tutor.DbsApprovalStatus;
                    model.HasGoogleAccount = existingLogins.Any(o => o.LoginProvider == "Google");
                    model.TutorDBSCertificateFileName = tutor.DbsCertificateFileName;
                    model.TutorDBSCertificateNo = tutor.DbsCertificateNumber;
                    model.TutorHasQualifications = tutor.TutorQualifications.Any(x => x.IsDeleted == false);
                    model.TutorHasQualificationCertifications = tutor.TutorCertificates.Any(x => x.IsDeleted == false);
                    model.TutorHasAvailabilitySlots = tutor.TutorAvailabilities.Any(x => x.IsDeleted == false && x.StartTime.ToUniversalTime() > DateTime.Now.ToUniversalTime());
                    model.InitialRegistrationComplete = tutor.InitialRegistrationComplete;
                    model.DbsStatusMessageRead = tutor.DbsStatusMessageRead;
                    model.DbsApprovedMessageRead = tutor.DbsApprovedMessageRead;
                    model.DbsNotApprovedMessageRead = tutor.DbsNotApprovedMessageRead;
                    model.ProfileMessageRead = tutor.ProfileMessageRead;
                    model.ProfileUpgradeMessageRead = tutor.ProfileUpgradeMessageRead;
                    #region Get Company Subscription
                    Guid SubscriptionId = Guid.Empty;
                    if (tutor.CompanyTutors.Where(x => x.IsDeleted == false).FirstOrDefault().Company != null)
                    {
                        var company = tutor.CompanyTutors.Where(x => x.IsDeleted == false).FirstOrDefault().Company;
                        if (company.CompanySubscriptions.FirstOrDefault().SubscriptionId != null)
                        {
                            SubscriptionId = company.CompanySubscriptions.FirstOrDefault().SubscriptionId;
                            if (SubscriptionId != Guid.Empty)
                            {
                                var subfeatures = await subscriptionFeatureService.GetSubscriptionFeatures(SubscriptionId);
                                featureSet = new SubscriptionFeatureSet(subfeatures);
                                model.PaymentType = featureSet.ToClassSessionFeatures().Payment_Type;
                            }
                        }
                        if (!string.IsNullOrEmpty(company.AdminUser.StripeCustomerId))
                        {
                            var stripeCard = await _StripeService.GetPaymentMethodByCustomer(company.AdminUser.StripeCustomerId);
                            if (stripeCard != null)
                            {
                                model.IsCardExist = true;
                            }
                        }
                    }
                    #endregion
                }
            }
            #endregion
            #region If user is Non-Company Tutor
            if (userType == "Tutor")
            {
                var tutor = await _UnitOfWork.Repository<Models.Tutor>().GetSingle(x => x.TutorId == user.TutorId, includeProperties: "SubjectStudyLevelSetups,TutorQualifications,TutorAvailabilities,TutorCertificates,TutorSubscriptions");
                if (tutor != null)
                {
                    model.Id = tutor.TutorId;
                    model.IDVerificationStatus = tutor.IDVerificationtStatus;
                    model.HasStripeConnectAccount = tutor.StripeConnectAccountId != null ? true : false;
                    model.HasStripeSubscription = tutor.StripeSubscriptionId != null ? true : false;
                    model.HasSubjectPrice = tutor.SubjectStudyLevelSetups.Any(x => x.TutorId == tutor.TutorId && x.IsDeleted == false);
                    model.ProfileApprovalStatus = tutor.ProfileApprovalStatus;
                    model.DBSApprovalStatus = tutor.DbsApprovalStatus;
                    model.HasGoogleAccount = existingLogins.Any(o => o.LoginProvider == "Google");
                    model.TutorDBSCertificateFileName = tutor.DbsCertificateFileName;
                    model.TutorDBSCertificateNo = tutor.DbsCertificateNumber;
                    model.TutorHasQualifications = tutor.TutorQualifications.Any(x => x.IsDeleted == false);
                    model.TutorHasQualificationCertifications = tutor.TutorCertificates.Any(x => x.IsDeleted == false);
                    model.TutorHasAvailabilitySlots = tutor.TutorAvailabilities.Any(x => x.IsDeleted == false);
                    model.InitialRegistrationComplete = tutor.InitialRegistrationComplete;
                    model.DbsStatusMessageRead = tutor.DbsStatusMessageRead;
                    model.DbsApprovedMessageRead = tutor.DbsApprovedMessageRead;
                    model.DbsNotApprovedMessageRead = tutor.DbsNotApprovedMessageRead;
                    model.ProfileMessageRead = tutor.ProfileMessageRead;
                    model.ProfileUpgradeMessageRead = tutor.ProfileUpgradeMessageRead;
                    model.SubscriptionId = tutor.TutorSubscriptions.Where(x => x.IsDeleted == false).FirstOrDefault().SubscriptionId;
                    if (model.SubscriptionId != Guid.Empty)
                    {
                        var subfeatures = await subscriptionFeatureService.GetSubscriptionFeatures(model.SubscriptionId);
                        featureSet = new SubscriptionFeatureSet(subfeatures);
                        model.PaymentType = featureSet.ToClassSessionFeatures().Payment_Type;
                    }
                    var stripeCard = await _StripeService.GetPaymentMethodByCustomer(user.StripeCustomerId);
                    if (stripeCard != null)
                    {
                        model.IsCardExist = true;
                    }
                }
            }
            #endregion
            #region If user is Parent
            if (userType == "Parent")
            {
                model.Id = Guid.Parse(user.Id);
                model.HasGoogleAccount = existingLogins.Any(o => o.LoginProvider == "Google");
            }
            #endregion
            #region If user is Student
            if (userType == "Student")
            {
                model.Id = Guid.Parse(user.Id);
                model.HasGoogleAccount = existingLogins.Any(o => o.LoginProvider == "Google");
            }
            #endregion
            return model;
        }

        public async Task<bool> MessageStatusUpdate(DTO.UserMessageUpdateModel model)
        {
            if (model.ReferenceId != Guid.Empty)
            {
                if (!string.IsNullOrEmpty(model.UserType) && model.UserType == "Company" && model.ReferenceId != Guid.Empty)
                {
                    var company = await _UnitOfWork.Repository<Models.Company>().GetSingle(x => x.CompanyId == model.ReferenceId);
                    if (company != null)
                    {
                        company.ProfileMessageRead = model.MessageStatus;
                        int updateCount = await _UnitOfWork.Repository<Models.Company>().Update(company);
                        return updateCount > 0 ? true : false;
                    }
                }
                else
                {
                    var tutor = await _UnitOfWork.Repository<Models.Tutor>().GetSingle(x => x.TutorId == model.ReferenceId);
                    if (tutor != null)
                    {
                        switch (model.MessageColumnName)
                        {
                            case "DbsStatusMessageRead":
                                tutor.DbsStatusMessageRead = model.MessageStatus;
                                break;
                            case "DbsApprovedMessageRead":
                                tutor.DbsApprovedMessageRead = model.MessageStatus;
                                break;
                            case "DbsNotApprovedMessageRead":
                                tutor.DbsNotApprovedMessageRead = model.MessageStatus;
                                break;
                            case "ProfileMessageRead":
                                tutor.ProfileMessageRead = model.MessageStatus;
                                break;
                            case "ProfileUpgradeMessageRead":
                                tutor.ProfileUpgradeMessageRead = model.MessageStatus;
                                break;
                        }
                        int updateCount = await _UnitOfWork.Repository<Models.Tutor>().Update(tutor);
                        return updateCount > 0 ? true : false;
                    }
                }
            }
            return false;
        }

        public async Task<bool> ReadMessage(Guid msgId, Guid refId)
        {
            Models.UserNotificationMessage model = new Models.UserNotificationMessage();
            model.NotificationMessageId = msgId;
            model.UserId = refId;
            model.Show = false;
            model.IsClosed = true;
            int insertCount = await _UnitOfWork.Repository<Models.UserNotificationMessage>().Insert(model);
            return insertCount > 0 ? true : false;
        }
        public async Task<DTO.UserIntercom> UserIntercomDetail(bool IsCompany, Guid Id, string UserId)
        {
            DTO.UserIntercom model = new DTO.UserIntercom();
            List<Models.Course> CourseList = new List<Models.Course>();
            if (IsCompany)
            {
                CourseList = await _UnitOfWork.Repository<Models.Course>().Get(x => x.CompanyId == Id && x.IsDeleted == false, includeProperties: "ClassSessions");
            }
            else
            {
                CourseList = await _UnitOfWork.Repository<Models.Course>().Get(x => x.TutorId == Id && x.IsDeleted == false, includeProperties: "ClassSessions");
            }
            List<Models.ClassSession> ClassSessionList = await _UnitOfWork.Repository<Models.ClassSession>().Get(x => x.OwnerId == UserId && x.IsDeleted == false && x.Complete == true);
            if (CourseList.Count > 0)
            {
                Models.Course LastCourse = CourseList.Where(x => x.IsDemoCourse == false).OrderByDescending(x => x.CreatedDate).FirstOrDefault();
                Models.Course LastDemoCourse = CourseList.Where(x => x.IsDemoCourse == true).OrderByDescending(x => x.CreatedDate).FirstOrDefault();
                if (LastCourse != null)
                {
                    model.LastCourseCreated = LastCourse.CreatedDate.Value.ToString("dd/MM/yyyy");
                    if (!IsCompany && LastDemoCourse != null && LastDemoCourse.ClassSessions.FirstOrDefault().StartedAtDate != null)
                        model.LastDemoClassroom = LastDemoCourse.ClassSessions.FirstOrDefault().StartedAtDate.Value.ToString("dd/MM/yyyy");
                }
            }
            if (ClassSessionList.Count > 0)
            {
                model.LastClassroomSession = ClassSessionList.OrderByDescending(x => x.StartedAtDate).FirstOrDefault().StartedAtDate.Value.ToString("dd/MM/yyyy");
            }
            return model;
        }

        public async Task<bool> SendInvitesToStudent(DTO.StudentInviteModel model, bool isVleUser)
        {
            if (isVleUser)
            {
                foreach (var email in model.EmailIds)
                {
                    Models.RegistorationInvite inviteModel = new Models.RegistorationInvite();
                    inviteModel.Email = email;
                    inviteModel.InviteType = model.AgeGroup;
                    inviteModel.InviteBy = model.InviteBy;
                    inviteModel.InviteByUserId = model.InviteByUserId;
                    inviteModel.CompanyUserId = model.CompanyUserId;
                    inviteModel.InviteSent = true;
                    await _UnitOfWork.Repository<Models.RegistorationInvite>().Insert(inviteModel);

                    var settings = await _UnitOfWork.Repository<Models.Setting>().GetQueryable().AsNoTracking().FirstOrDefaultAsync();
                    await Utilities.EmailUtilities.SendTemplateEmail(settings.SendGridApi,
                        System.IO.Path.Combine(_Enviroment.ContentRootPath, "Templates\\StudentInvite.html"),
                        new Dictionary<string, string>()
                        {
                        { "{{studentEmail}}", email },
                        { "{{inviteeName}}", model.InviteeName },
                        { "{{studentSignUpUrl}}",_AppSettings.VleUrl + "/login?returnUrl=student/" + model.CompanyUserId  },
                        }, email, settings.SendGridFromEmail, model.InviteeName + $" has invited you to join 2utoring");
                }
                return true;
            }
            else
            {
                string signUpUrl = "";
                if (model.AgeGroup == "Over18")
                {
                    //signUpUrl = _AppSettings.IdentitySiteUrl + "/Account/Register?returnUrl=" + _AppSettings.MainSiteUrl + "/invite-to-register?type=1";
                    signUpUrl = _AppSettings.MainSiteUrl + "/Account/Register?returnUrl=" + _AppSettings.MainSiteUrl + "/invite-to-register?type=1";
                }
                else
                {
                    //signUpUrl = _AppSettings.IdentitySiteUrl + "/Account/Register?returnUrl=" + _AppSettings.MainSiteUrl + "/invite-to-register?type=2";
                    signUpUrl = _AppSettings.MainSiteUrl + "/Account/Register?returnUrl=" + _AppSettings.MainSiteUrl + "/invite-to-register?type=2";
                }

                foreach (var email in model.EmailIds)
                {


                    Models.RegistorationInvite inviteModel = new Models.RegistorationInvite();
                    inviteModel.Email = email;
                    inviteModel.InviteType = model.AgeGroup;
                    inviteModel.InviteBy = model.InviteBy;
                    inviteModel.InviteByUserId = model.InviteByUserId;
                    inviteModel.CompanyUserId = model.CompanyUserId;
                    inviteModel.InviteSent = true;
                    await _UnitOfWork.Repository<Models.RegistorationInvite>().Insert(inviteModel);

                    var settings = await _UnitOfWork.Repository<Models.Setting>().GetQueryable().AsNoTracking().FirstOrDefaultAsync();
                    await Utilities.EmailUtilities.SendTemplateEmail(settings.SendGridApi,
                        System.IO.Path.Combine(_Enviroment.ContentRootPath, "Templates\\StudentInvite.html"),
                        new Dictionary<string, string>()
                        {
                        { "{{studentEmail}}", email },
                        { "{{inviteeName}}", model.InviteeName },
                        { "{{studentSignUpUrl}}", signUpUrl  },
                        }, email, settings.SendGridFromEmail, model.InviteeName + $" has invited you to join 2utoring");
                }
                return true;
            }
        }
        public async Task<string> GetRedirectUriForNewInvitedRegister(string userId)
        {
            var invitedUser=  await _UnitOfWork.Repository<Models.RegistorationInvite>().GetSingle(x => x.UserId == userId);
            if (invitedUser != null)
            {
                if (invitedUser.InviteBy == "Tutor" || invitedUser.InviteBy == "CompanyTutor")
                {
                    var user = await _UserManager.FindByIdAsync(invitedUser.InviteByUserId);
                    return _AppSettings.MainSiteUrl + "/tutor/" + user.TutorId;
                }
                else if (invitedUser.InviteBy == "Company")
                {
                    var company = await _UnitOfWork.Repository<Models.Company>().GetSingle(x => x.AdminUserId == invitedUser.InviteByUserId);
                    return _AppSettings.MainSiteUrl + "/company/" + company.CompanyId;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }

        }

        public async Task<List<DTO.UserRegistrationResponse>>RegisterStudent(List<DTO.UserRegistration> model)
        {
            var duplicateEmailsInFile = model.GroupBy(x => x.Email.ToLower().Trim()).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
            var uniqueRecords = model.Where(x => !duplicateEmailsInFile.Contains(x.Email.ToLower().Trim())).ToList();
            var emails = uniqueRecords.Select(x => x.Email.ToLower()).ToList();
            var existingEmails = _UserManager.Users.Where(u => emails.Contains(u.Email.ToLower())).Select(u => u.Email.ToLower()).ToList();
            var finalUsers = uniqueRecords.Where(x => !existingEmails.Contains(x.Email.ToLower())).ToList();
            var failedUsers = new List<DTO.UserRegistrationResponse>();
            foreach (var email in duplicateEmailsInFile)
            {
                failedUsers.Add(new DTO.UserRegistrationResponse(){ Email=email, Error = "Duplicate in file not Added" });
            }
            foreach (var email in existingEmails)
            {
                failedUsers.Add(new DTO.UserRegistrationResponse() { Email=email, Error = "Already exists in DB" });
            }
            if (finalUsers.Count > 0)
            {
                List<Models.User> UserList = new List<Models.User>();
                var _context = _UnitOfWork.GetContext();
                foreach (var user in finalUsers)
                {
                    var normalizedEmail = user.Email.Trim().ToUpper();
                    
                    var dbUser = new Models.User
                    {
                        UserName = user.Email,
                        NormalizedUserName = normalizedEmail,
                        Email = user.Email,
                        NormalizedEmail = normalizedEmail,
                        EmailConfirmed = true,
                        SecurityStamp = GenerateSecurityStamp(),
                        ConcurrencyStamp = Guid.NewGuid().ToString(),
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        MobileNumber = user.MobileNumber,
                        TelephoneNumber = user.MobileNumber,
                        ContactEmail = user.Email,
                        GoogleEmail = user.Email,
                        GoogleProfilePicture = null,
                        UserType = UserRoleType.Student,
                        IsSetupComplete = true,
                        CreatedBy = "SysUpld",
                        CreatedDate = DateTime.Now,
                    };
                    UserList.Add(dbUser);
                   
                    
                }
                try
                {
                   _context.Users.AddRange(UserList);
                   _context.SaveChanges();
                    
                }
                catch (Exception ex)
                {

                    failedUsers.Add(new DTO.UserRegistrationResponse
                    {
                        Email = null,
                        Error = ex.Message
                    });
                }
            }
            
            return failedUsers;
        }

        public static string GenerateSecurityStamp(int length = 32)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();

            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        public async Task<string> GetCompanyByUserRole(Models.User user)
        {
            if (user.UserType == UserRoleType.Company)
            {
                var company = await _UnitOfWork.Repository<Models.Company>().GetSingle(x => x.AdminUserId == user.Id);
                return company != null ? company.Name : "";
            }
            if (user.UserType == UserRoleType.CompanyTutor && user.TutorId != null)
            {
                var ct = await _UnitOfWork.Repository<Models.CompanyTutor>().GetSingle(x => x.TutorId == user.TutorId, includeProperties: "Company");
                return ct.Company != null ? ct.Company.Name : "";
            }
            return "";

        }
    }
}
