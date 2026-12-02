using StandingOut.Business.Services.Interfaces;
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
using Newtonsoft.Json;
using System.IO;
using StandingOut.Shared.Helpers.AzureFileHelper;
using Mapping = StandingOut.Shared.Mapping;
using StandingOut.Shared.Helpers.GoogleHelper;
using Stripe.Checkout;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using Newtonsoft.Json;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using StandingOut.Shared.Mapping;

namespace StandingOut.Business.Services
{
    public class SessionWhiteBoardService : ISessionWhiteBoardService
    {
        private readonly IUnitOfWork _UnitOfWork;
        private readonly IHostingEnvironment _Enviroment;
        private readonly IHttpContextAccessor _HttpContext;
        private readonly IAzureFileHelper _AzureFileHelper;
        private readonly IGoogleHelper _GoogleHelper;
        private readonly string hostName;
        private bool _Disposed;

        public SessionWhiteBoardService(IUnitOfWork unitOfWork, IHostingEnvironment hosting,
            IHttpContextAccessor httpContext, IAzureFileHelper azureFileHelper,
            IGoogleHelper googleHelper)
        {
            _UnitOfWork = unitOfWork;
            _Enviroment = hosting;
            _HttpContext = httpContext;
            _AzureFileHelper = azureFileHelper;
            _GoogleHelper = googleHelper;
            hostName = httpContext.HttpContext.Request.Host.Host;


        }

        public SessionWhiteBoardService(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }

        public void Dispose()
        {
            if (!_Disposed)
            {
                GC.Collect();
            }
        }

        public async Task<Models.SessionGroup> Create(Models.SessionGroup sessionGroup)
        {
            // Attempt to get a whiteboard to size up this one appropriately
            var templateWhiteboard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>()
                .GetQueryable(x => x.ClassSessionId == sessionGroup.ClassSessionId && x.SessionGroupId == null && x.UserId == null)
                .AsNoTracking()
                .Select(x => new { SizeX = x.SizeX, SizeY = x.SizeY })
                .FirstOrDefaultAsync();
            // Create the whiteboard
            var groupWhiteBoard = new Models.SessionWhiteBoard()
            {
                ClassSessionId = sessionGroup.ClassSessionId,
                SessionGroupId = sessionGroup.SessionGroupId,
                Name = sessionGroup.Name,
                SizeX = templateWhiteboard == null ? 3000 : templateWhiteboard.SizeX,
                SizeY = templateWhiteboard == null ? 3000 : templateWhiteboard.SizeY
            };
            sessionGroup.SessionWhiteBoards.Add(groupWhiteBoard);
            await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Insert(groupWhiteBoard);
            return sessionGroup;
        }

        public async Task<List<DTO.SessionWhiteBoard>> GetMyWhiteBoards(Guid classSessionId, Models.User user, int sizeX, int sizeY)
        {
            //Get Inactive whiteboard id form inactivewhiteboards table
            var inActiveWhiteboard = await _UnitOfWork.Repository<Models.InActiveWhiteboard>().Get(o => o.ClassSessionId == classSessionId && o.UserId == user.Id);
            var inactiveWhiteboardIds = inActiveWhiteboard.Select(x => x.SessionWhiteBoardId).ToHashSet();
            // Ensures the whiteboard has size - if not sets default 300x300
            if (sizeX < 1)
                sizeX = 300;
            if (sizeY < 1)
                sizeY = 300;

            var results = new List<DTO.SessionWhiteBoard>();
            // var user = await _UnitOfWork.GetContext().Users.FirstOrDefaultAsync(o => o.Email.ToLower().Trim() == _HttpContext.HttpContext.User.Identity.Name.ToLower().Trim() && o.IsDeleted == false);

            var sessionAttendee = await _UnitOfWork.Repository<Models.SessionAttendee>().GetSingle(o => o.ClassSessionId == classSessionId && o.UserId == user.Id);

            // session whiteboard
            var sessionWhiteBoard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(o => o.ClassSessionId == classSessionId && string.IsNullOrEmpty(o.UserId) && o.SessionGroupId == null && o.IsInactive == false, includeProperties: "History");

            if (sessionWhiteBoard != null)
            {
                //By Wizcraft Bharat on 24-06-2021
                sessionWhiteBoard.History = sessionWhiteBoard.History.Where(x => x.IsDeleted == false).ToList();
            }

            if (sessionWhiteBoard == null)
            {
                sessionWhiteBoard = new Models.SessionWhiteBoard() { ClassSessionId = classSessionId, Name = "All", SizeX = sizeX, SizeY = sizeY, IsActivePage = true };
                await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Insert(sessionWhiteBoard);
            }
            results.Add(Mapping.Mappings.MapWhiteBoard(sessionWhiteBoard));
            results[results.Count - 1].WriteDisabled = user.TutorId.HasValue ? false : !sessionAttendee.AllWhiteboardActive;

            if (user.TutorId.HasValue == false && sessionAttendee.SessionGroupId.HasValue)
            {
                // group whiteboard
                var groupWhiteBoard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(o => o.SessionGroupId == sessionAttendee.SessionGroupId && o.IsInactive == false, includeProperties: "History");
                if (groupWhiteBoard == null)
                {
                    var group = await _UnitOfWork.Repository<Models.SessionGroup>().GetSingle(x => x.SessionGroupId == sessionAttendee.SessionGroupId);
                    groupWhiteBoard = new Models.SessionWhiteBoard() { ClassSessionId = classSessionId, SessionGroupId = sessionAttendee.SessionGroupId, Name = group.Name, SizeX = sizeX, SizeY = sizeY, IsActivePage = true };
                    await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Insert(groupWhiteBoard);
                }
                results.Add(Mapping.Mappings.MapWhiteBoard(groupWhiteBoard));
                results[results.Count - 1].WriteDisabled = user.TutorId.HasValue ? false : !sessionAttendee.GroupWhiteboardActive;
            }

            // individual boards
            //var individualWhiteBoards = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Get(o => o.ClassSessionId == classSessionId && o.UserId == user.Id && o.IsInactive == false && o.FileType == null, includeProperties: "History");
            var individualWhiteBoards = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Get(o => o.ClassSessionId == classSessionId && o.UserId == user.Id && o.IsInactive == false && o.IsActivePage == true, includeProperties: "History");
            individualWhiteBoards = individualWhiteBoards.OrderBy(x => x.CreatedDate).ToList();
            if (individualWhiteBoards == null || individualWhiteBoards.Count == 0)
            {
                var individualWhiteBoard = new Models.SessionWhiteBoard() { ClassSessionId = classSessionId, UserId = user.Id, Name = "Individual", SizeX = sizeX, SizeY = sizeY, IsActivePage = true };
                await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Insert(individualWhiteBoard);
                results.Add(Mapping.Mappings.MapWhiteBoard(individualWhiteBoard));
            }
            else
            {
                individualWhiteBoards = individualWhiteBoards.Where(x => !inActiveWhiteboard.Any(y => y.SessionWhiteBoardId == x.SessionWhiteBoardId || y.SessionWhiteBoardId == x.ParentWhiteboardId)).ToList();
                results.AddRange(Mapping.Mappings.MapWhiteBoard(individualWhiteBoards));
            }
            if (user.TutorId.HasValue)
            {
                var collabratedWhiteBoards = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Get(o => o.ClassSessionId == classSessionId && o.IsInactive == false && o.CollabrateBy == Guid.Parse(user.Id) && o.IsActivePage == true, includeProperties: "History,User");
                foreach (var item in collabratedWhiteBoards)
                {
                    if (!results.Any(x => x.SessionWhiteBoardId == item.SessionWhiteBoardId))
                    {
                        var mappedItem = Mapping.Mappings.MapWhiteBoard(item);
                        //if(item.Name == "Individual")
                        //{
                        //    mappedItem.SharedWith.Add(item.User.FullName);
                        //}
                        //else if(item.CollabrateBy.ToString()==user.Id)
                        //{
                        //    mappedItem.SharedWith.Add(item.User.FullName);
                        //}
                        results.Add(mappedItem);

                    }
                }

            }
            // shared boards
            // Shared boards
            var sharedWhiteBoards = await _UnitOfWork.Repository<Models.SessionWhiteBoardShare>()
                .Get(o => o.UserId == user.Id
                    && o.SessionWhiteBoard.SessionGroupId == null
                    && o.SessionWhiteBoard.IsInactive == false
                    && o.ClassSessionId == classSessionId,
                    includeProperties: "SessionWhiteBoard, SessionWhiteBoard.History, User");

            // Filter inactive whiteboards in memory, not inside the EF Core query
            sharedWhiteBoards = sharedWhiteBoards
                .Where(x => !inactiveWhiteboardIds.Contains(x.SessionWhiteBoardId))
                .ToList();

            for (var i = sharedWhiteBoards.Count - 1; i >= 0; i--)
            {
                if (sharedWhiteBoards[i].SessionWhiteBoard.UserId == user.Id)
                {
                    for (var j = 0; j < results.Count; j++)
                    {
                        if (results[j].SessionWhiteBoardId == sharedWhiteBoards[i].SessionWhiteBoardId
                            || results[j].ParentWhiteboardId == sharedWhiteBoards[i].SessionWhiteBoard.ParentWhiteboardId)
                        {
                            results[j].WriteDisabled = !sharedWhiteBoards[i].WritePermissions;
                            sharedWhiteBoards.RemoveAt(i);
                            break;
                        }
                    }
                }
            }
            //var sharedWhiteBoards = await _UnitOfWork.Repository<Models.SessionWhiteBoardShare>()
            //    .Get(o => o.UserId == user.Id && o.SessionWhiteBoard.SessionGroupId == null
            //    && !inActiveWhiteboard.Any(x => x.SessionWhiteBoardId == o.SessionWhiteBoardId)
            //    && o.SessionWhiteBoard.IsInactive == false && o.ClassSessionId == classSessionId
            //    , includeProperties: "SessionWhiteBoard, SessionWhiteBoard.History, User");

            //for (var i = sharedWhiteBoards.Count - 1; i >= 0; i--)
            //{
            //    if (sharedWhiteBoards[i].SessionWhiteBoard.UserId == user.Id)
            //    {
            //        for (var j = 0; j < results.Count; j++)
            //        {
            //            if (results[j].SessionWhiteBoardId == sharedWhiteBoards[i].SessionWhiteBoardId || results[j].ParentWhiteboardId == sharedWhiteBoards[i].SessionWhiteBoard.ParentWhiteboardId)
            //            {
            //                results[j].WriteDisabled = !sharedWhiteBoards[i].WritePermissions;
            //                sharedWhiteBoards.RemoveAt(i);
            //                break;
            //            }
            //        }
            //    }

            //}

            for (var i = sharedWhiteBoards.Count - 1; i >= 0; i--)
            {
                if (!sharedWhiteBoards[i].SessionWhiteBoard.IsActivePage)
                {
                    sharedWhiteBoards[i].SessionWhiteBoard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(o => o.ParentWhiteboardId == sharedWhiteBoards[i].SessionWhiteBoardId && o.IsActivePage, includeProperties: "History,User");
                }
            }

            var sharedDto = Mapping.Mappings.MapWhiteBoard(sharedWhiteBoards.Select(x => x.SessionWhiteBoard));
            for (int i = 0; i < sharedDto.Count; i++)
            {
                sharedDto[i].WriteDisabled = !sharedWhiteBoards[i].WritePermissions;
                //sharedDto[i].SharedWith = await GetSharedUserList(sharedWhiteBoards[i].SessionWhiteBoardId, user.Id);
            }

            results = results.Concat(sharedDto).ToList();

            foreach (var item in results)
            {
                //if (item.ParentWhiteboardId == item.SessionWhiteBoardId && item.PageNo == 0)
                if (item.ParentWhiteboardId != null)
                {
                    int totalPages = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetCount(o => o.ParentWhiteboardId == item.ParentWhiteboardId);
                    item.TotalPages = totalPages - 1;
                    if (item.IsGroupPDF)
                    {
                        var GroupPDF = await _UnitOfWork.Repository<Models.SessionGroup>().GetSingle(o => o.ParentWhiteboardId == item.ParentWhiteboardId);
                        if (GroupPDF != null)
                        {
                            item.SessionGroupId = GroupPDF.SessionGroupId;
                        }
                    }
                    item.SharedWith = await GetSharedUserList(Guid.Parse(item.ParentWhiteboardId.ToString()), user.Id);
                }
                else if (item.SessionGroupId != null)
                {
                    var groupUser = await GetGroupUser(Guid.Parse(item.SessionGroupId.ToString()), null);
                    item.SharedWith = groupUser.Select(x => x.Name).ToList();
                }
                else
                {
                    item.SharedWith = await GetSharedUserList(item.SessionWhiteBoardId, user.Id);
                }
            }


            return results;
        }
        public async Task<List<string>> GetSharedUserList(Guid SessionWhiteBoardId, string userId)
        {
            var sharedBoard = await _UnitOfWork.Repository<Models.SessionWhiteBoardShare>().Get(x => (x.SessionWhiteBoardId == SessionWhiteBoardId) && x.IsDeleted == false, includeProperties: "SessionWhiteBoard.User,User");
            List<string> SharedWith = sharedBoard.Select(x => x.User.FullName).ToList();
            if (sharedBoard.Count > 0)
            {
                if (sharedBoard.FirstOrDefault().SessionWhiteBoard.User != null && sharedBoard.FirstOrDefault().SessionWhiteBoard.User.TutorId == null && sharedBoard.FirstOrDefault().SessionWhiteBoard.User.Id != userId)
                    SharedWith.Add(sharedBoard.FirstOrDefault().SessionWhiteBoard.User.FullName);
            }
            else 
            {
                var individualBoard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(x => (x.SessionWhiteBoardId == SessionWhiteBoardId) && x.IsDeleted == false, includeProperties: "User");
                if (individualBoard.User != null && individualBoard.User.Id != userId)
                {
                    SharedWith.Add(individualBoard.User.FullName);
                }

            }
            return SharedWith;
        }
        public async Task<Models.SessionWhiteBoard> GetFullWhiteBoard(Guid id)
        {
            return await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(o => o.SessionWhiteBoardId == id, includeProperties: "History");
        }

        public async Task<Models.SessionWhiteBoard> GetWhiteBoard(Guid id)
        {
            return await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(o => o.SessionWhiteBoardId == id);
        }

        //public async Task<DTO.SessionWhiteBoard> GetPDFChildPageWhiteBoard(Guid id, int pageno)
        //{

        //    DTO.SessionWhiteBoard sessionWhiteBoard = new DTO.SessionWhiteBoard();

        //    int totalPages = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetCount(o => o.ParentWhiteboardId == id);
        //    var result = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(o => o.ParentWhiteboardId == id && o.PageNo == pageno, includeProperties: "History");
        //    if (result != null)
        //    {
        //        if (result.History.Count > 0)
        //        {
        //            if (totalPages > 1)
        //            {
        //                if (!result.IsUpdated)
        //                {
        //                    var firstPageWhiteboard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(o => o.ParentWhiteboardId == id && o.PageNo == 0, includeProperties: "History");
        //                    var firstImageData = firstPageWhiteboard.History.Where(x => x.HistoryType == "image").FirstOrDefault();
        //                    if (firstImageData != null)
        //                    {
        //                        var imageHistory = result.History.Where(x => x.HistoryType == "image").FirstOrDefault();
        //                        if (imageHistory != null)
        //                        {
        //                            var firstJsonData = JsonConvert.DeserializeObject<DTO.WhiteBoardDataAutoImage>(firstPageWhiteboard.History.Where(x => x.HistoryType == "image").FirstOrDefault().JsonData);
        //                            var nextPageJsonData = JsonConvert.DeserializeObject<DTO.WhiteBoardDataAutoImage>(result.History.Where(x => x.HistoryType == "image").FirstOrDefault().JsonData);
        //                            string firstJsonStringData = firstPageWhiteboard.History.Where(x => x.HistoryType == "image").FirstOrDefault().JsonData;
        //                            firstJsonStringData = firstJsonStringData.Replace(firstJsonData.src.ToString(), nextPageJsonData.src.ToString());
        //                            imageHistory.JsonData = firstJsonStringData;
        //                            await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Update(imageHistory);

        //                            result.IsUpdated = true;
        //                            await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(result);
        //                        }
        //                    }
        //                }
        //                //result = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(o => o.ParentWhiteboardId == id && o.PageNo == pageno, includeProperties: "History");
        //            }

        //            //sessionWhiteBoard = Mappings.Mapper.Map<Models.SessionWhiteBoard, DTO.SessionWhiteBoard>(result);
        //            sessionWhiteBoard = Mapping.Mappings.MapWhiteBoard(result);
        //            //sessionWhiteBoard.History = Mappings.Mapper.Map<List<Models.SessionWhiteBoardHistory>, List<DTO.SessionWhiteBoardHistory>>(result.History);
        //            //foreach (var item in sessionWhiteBoard.History)
        //            //{
        //            //    sessionWhiteBoard.CanvasData.Add(item.CanvasData);
        //            //}
        //        }
        //        sessionWhiteBoard.TotalPages = totalPages - 1;
        //        return sessionWhiteBoard;
        //    }
        //    return null;
        //}

        //public async Task<Models.SessionWhiteBoardHistory> AddCommand(Guid classSessionId, DTO.SessionWhiteBoardHistory model)
        //{
        //    var user = await _UnitOfWork.GetContext().Users.FirstOrDefaultAsync(o => o.Email.ToLower().Trim() == _HttpContext.HttpContext.User.Identity.Name.ToLower().Trim() && o.IsDeleted == false);
        //    var toAdd = new Models.SessionWhiteBoardHistory() { SessionWhiteBoardId = model.SessionWhiteBoardId, UserId = user.Id, HistoryType = model.HistoryType, JsonData = model.JsonData, LogDate = DateTime.Now };
        //    await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Insert(toAdd);
        //    return toAdd;
        //}
        public async Task<Models.SessionWhiteBoardHistory> AddCommand(Guid classSessionId, DTO.SessionWhiteBoardHistory model)
        {
            var user = await _UnitOfWork.GetContext().Users.FirstOrDefaultAsync(o => o.Email.ToLower().Trim() == _HttpContext.HttpContext.User.Identity.Name.ToLower().Trim() && o.IsDeleted == false);
            var toAdd = new Models.SessionWhiteBoardHistory() { SessionWhiteBoardId = model.SessionWhiteBoardId, UserId = user.Id, HistoryType = model.HistoryType, JsonData = model.JsonData, LogDate = DateTime.Now };
            await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Insert(toAdd);
            List<Models.SessionWhiteBoard> allPages = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Get(o => o.ParentWhiteboardId == model.SessionWhiteBoardId, includeProperties: "History");
            #region For PDF pages
            if (allPages.Count > 1)
            {
                foreach (var pageItem in allPages.Where(x => x.PageNo > 0).ToList())
                {
                    if (!pageItem.IsUpdated)
                    {
                        var imageHistory = pageItem.History.Where(x => x.HistoryType == "image").FirstOrDefault();
                        if (imageHistory != null)
                        {
                            var imageJsonData = JsonConvert.DeserializeObject<DTO.WhiteBoardDataAutoImage>(imageHistory.JsonData);
                            var parentPageJsonData = JsonConvert.DeserializeObject<DTO.WhiteBoardDataAutoImage>(model.JsonData);
                            //imageHistory.JsonData = model.JsonData.Replace(parentPageJsonData.src.ToString(), imageJsonData.src.ToString());
                            //await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Update(imageHistory);
                            //pageItem.IsUpdated = true;
                            //await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(pageItem);
                            if (imageJsonData?.src != null && parentPageJsonData?.src != null && !string.IsNullOrEmpty(model.JsonData))
                            {
                                imageHistory.JsonData = model.JsonData.Replace(parentPageJsonData.src, imageJsonData.src);
                                await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Update(imageHistory);
                                pageItem.IsUpdated = true;
                                await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(pageItem);
                            }
                        }
                    }
                }
            }
            #endregion
            return toAdd;
        }
        public async Task<DTO.SessionWhiteBoard> GetPDFChildPageWhiteBoard(Guid id, int pageno, string userId, bool isTutor)
        {

            var AllPdfPage = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Get(o => o.ParentWhiteboardId == id, includeProperties: "History");
            if (AllPdfPage.Count > 0)
            {
                var result = AllPdfPage.FirstOrDefault(x => x.PageNo == pageno);
                if (result == null)
                {
                    return null;
                }
                foreach (var item in AllPdfPage)
                {
                    if (item.SessionWhiteBoardId == result.SessionWhiteBoardId)
                    {
                        item.IsActivePage = true;
                    }
                    else
                    {
                        item.IsActivePage = false;
                    }
                }
                await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(AllPdfPage);
                DTO.SessionWhiteBoard sessionWhiteBoard = Mapping.Mappings.MapWhiteBoard(result);
                sessionWhiteBoard.TotalPages = AllPdfPage.Count - 1;
                result.IsActivePage = true;
                var GroupPDF = await _UnitOfWork.Repository<Models.SessionGroup>().GetSingle(o => o.ParentWhiteboardId == id);
                if (GroupPDF != null)
                {
                    sessionWhiteBoard.SessionGroupId = GroupPDF.SessionGroupId;
                }
                //if (!isTutor)
                //{
                var sharedBoard = await _UnitOfWork.Repository<Models.SessionWhiteBoardShare>().Get(x => x.SessionWhiteBoardId == id && x.IsDeleted == false, includeProperties: "User");
                if (sharedBoard.Count > 0)
                {
                    sessionWhiteBoard.IsSharedPDF = true;
                    sessionWhiteBoard.NoOfSharedCount = sharedBoard.Count;
                    var studentShare = sharedBoard.FirstOrDefault(x => x.SessionWhiteBoardId == result.ParentWhiteboardId && x.UserId == userId);
                    if (studentShare != null)
                    {
                        sessionWhiteBoard.WriteDisabled = !studentShare.WritePermissions;
                    }
                    sessionWhiteBoard.SharedWith = await GetSharedUserList(id, userId);
                }
                else
                {
                    sessionWhiteBoard.SharedWith = await GetSharedUserList(id, userId);
                }
                //}



                return sessionWhiteBoard;
            }
            return null;


            //int totalPages = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetCount(o => o.ParentWhiteboardId == id);
            //var result = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(o => o.ParentWhiteboardId == id && o.PageNo == pageno, includeProperties: "History");
            //if (result != null)
            //{
            //    DTO.SessionWhiteBoard sessionWhiteBoard = Mapping.Mappings.MapWhiteBoard(result);
            //    sessionWhiteBoard.TotalPages = totalPages - 1;
            //    result.IsActivePage = true;
            //    var GroupPDF = await _UnitOfWork.Repository<Models.SessionGroup>().GetSingle(o => o.ParentWhiteboardId == id);
            //     if(GroupPDF!=null)
            //    {
            //        sessionWhiteBoard.SessionGroupId = GroupPDF.SessionGroupId;
            //    }
            //    var AllPdfPage = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Get(o => o.ParentWhiteboardId == id);
            //    if(AllPdfPage.Count>0)
            //    {
            //        foreach (var item in AllPdfPage)
            //        {
            //            if(item.SessionWhiteBoardId==result.SessionWhiteBoardId)
            //            {
            //                item.IsActivePage = true;
            //            }
            //            else
            //            {
            //                item.IsActivePage = false;
            //            }
            //        }

            //    }
            //    int NoOfSharedCount = await _UnitOfWork.Repository<Models.SessionWhiteBoardShare>().GetCount(x => x.SessionWhiteBoardId == id && x.IsDeleted==false);
            //    if(NoOfSharedCount>0)
            //    {
            //        sessionWhiteBoard.IsSharedPDF = true;
            //        sessionWhiteBoard.NoOfSharedCount = NoOfSharedCount;
            //    }
            //    await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(AllPdfPage);
            //    return sessionWhiteBoard;
            //}
            //return null;
        }


        public async Task<List<Models.SessionWhiteBoardHistory>> AddLoadCommand(Guid classSessionId, Guid sessionWhiteBoardId, string userId, DTO.LoadCommand model)
        {
            var sessionWhiteBoardSave = await _UnitOfWork.Repository<Models.SessionWhiteBoardSave>().GetQueryable().AsNoTracking()
                .FirstOrDefaultAsync(x => x.SessionWhiteBoardSaveId == model.SessionWhiteBoardSaveId);

            List<Models.SessionWhiteBoardHistory> listHistory = new List<Models.SessionWhiteBoardHistory>();
            var historyResize = new Models.SessionWhiteBoardHistory()
            {
                JsonData = JsonConvert.SerializeObject(new DTO.WhiteBoardDataAutoResize()
                {
                    Type = "resize",
                    Cords = new List<DTO.WhiteboardDataCordsAutoResize>()
                    {
                        new DTO.WhiteboardDataCordsAutoResize()
                        {
                            Last_mousex = model.SizeX,
                            Last_mousey = model.SizeY,
                            Mousex = sessionWhiteBoardSave.SizeX,
                            Mousey = sessionWhiteBoardSave.SizeY
                        }
                    }
                }),
                HistoryType = "resize",
                UserId = userId,
                SessionWhiteBoardId = sessionWhiteBoardId,
                LogDate = DateTime.Now
            };
            var historyImage = new Models.SessionWhiteBoardHistory()
            {
                JsonData = JsonConvert.SerializeObject(new DTO.WhiteBoardDataAutoImage()
                {
                    Type = "load",
                    src = sessionWhiteBoardSave.FileLocation,
                    Cords = new List<DTO.WhiteboardDataCordsAutoImage>()
                            {
                                new DTO.WhiteboardDataCordsAutoImage()
                                {
                                    Last_mousex = 0,
                                    Last_mousey = 0,
                                    Mousex = sessionWhiteBoardSave.SizeX,
                                    Mousey = sessionWhiteBoardSave.SizeY
                                }
                            }
                }),
                HistoryType = "load",
                UserId = userId,
                SessionWhiteBoardId = sessionWhiteBoardId,
                LogDate = DateTime.Now
            };

            await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Insert(historyResize);
            await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Insert(historyImage);
            return new List<Models.SessionWhiteBoardHistory>()
            {
                historyResize,
                historyImage
            };
        }

        public async Task<Models.SessionWhiteBoard> Create(Models.SessionWhiteBoard model)
        {
            model.IsActivePage = true;
            await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Insert(model);
            if (model.Name == "PDF")
            {
                model.ParentWhiteboardId = model.SessionWhiteBoardId;
                model.PageNo = 0;
                await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(model);
            }

            return model;
        }

        public async Task<Models.SessionWhiteBoardHistory> UpdateSizes(Guid classSessionId, Guid sessionWhiteBoardId, string userId, string jsonData, int sizeX, int sizeY)
        {
            var toAdd = new Models.SessionWhiteBoardHistory() { SessionWhiteBoardId = sessionWhiteBoardId, HistoryType = "resize", UserId = userId, JsonData = jsonData, LogDate = DateTime.Now };
            await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Insert(toAdd);
            return toAdd;
        }

        public async Task ToggleLock(Guid classSessionId, Guid sessionWhiteBoardId, DTO.SessionWhiteBoardLock model)
        {
            var whiteBoard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(x => x.SessionWhiteBoardId == sessionWhiteBoardId && x.ClassSessionId == classSessionId);
            if (whiteBoard.Locked != model.Locked)
            {
                whiteBoard.Locked = model.Locked;
                await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(whiteBoard);
            }
            return;
        }

        public async Task<DTO.SessionWhiteBoard> Open(Guid classSessionId, Guid sessionWhiteBoardSaveId)
        {
            var oldWhiteBoardSave = await _UnitOfWork.Repository<Models.SessionWhiteBoardSave>().GetByID(sessionWhiteBoardSaveId);

            var model = new Models.SessionWhiteBoard()
            {
                ClassSessionId = classSessionId,
                Name = oldWhiteBoardSave.Name,
                SizeX = oldWhiteBoardSave.SizeX,
                SizeY = oldWhiteBoardSave.SizeY,
                UserId = oldWhiteBoardSave.UserId
            };

            model = await Create(model);

            var loadHistory = new Models.SessionWhiteBoardHistory()
            {
                SessionWhiteBoardId = model.SessionWhiteBoardId,
                HistoryType = "load",
                UserId = oldWhiteBoardSave.UserId,
                JsonData = JsonConvert.SerializeObject(new DTO.WhiteboardData()
                {
                    CreatedDate = DateTime.Now,
                    SessionWhiteBoardId = model.SessionWhiteBoardId,
                    Type = "load",
                    Src = oldWhiteBoardSave.FileLocation,
                    Cords = new List<DTO.WhiteboardDataCords>()
                    {
                        new DTO.WhiteboardDataCords()
                        {
                            Last_mousex = 0,
                            Last_mousey = 0
                        }
                    }
                })
            };
            model.History.Add(loadHistory);
            await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Insert(model.History[0]);
            return Mapping.Mappings.MapWhiteBoard(model);
        }

        public async Task<DTO.SessionWhiteBoard> OpenInactiveBoard(Guid classSessionId, string userId, Guid sessionWhiteBoardId)
        {
            var model = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(o => o.ClassSessionId == classSessionId && (o.SessionWhiteBoardId == sessionWhiteBoardId || o.ParentWhiteboardId == sessionWhiteBoardId) && o.IsActivePage == true && o.UserId == userId, includeProperties: "History");
            if (model != null)
            {
                var returnModel = Mapping.Mappings.MapWhiteBoard(model);
                if (returnModel.ParentWhiteboardId != null)
                {
                    int totalPages = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetCount(o => o.ParentWhiteboardId == model.ParentWhiteboardId);
                    returnModel.TotalPages = totalPages - 1;

                }
                var deleteModel = await _UnitOfWork.Repository<Models.InActiveWhiteboard>().GetSingle(o => o.ClassSessionId == classSessionId && o.UserId == userId && o.SessionWhiteBoardId == sessionWhiteBoardId);
                if (deleteModel != null)
                {
                    await _UnitOfWork.Repository<Models.InActiveWhiteboard>().Delete(deleteModel);
                }
                return returnModel;

            }
            else
            {

                return Mapping.Mappings.MapWhiteBoard(model);
            }

            #region Old Code
            //var model = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(o => o.ClassSessionId == classSessionId && o.SessionWhiteBoardId == sessionWhiteBoardId && o.UserId == userId, includeProperties: "History");
            //if (model != null)
            //{
            //    model.IsInactive = false;
            //    await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(model);
            //}
            //return Mapping.Mappings.MapWhiteBoard(model); 
            #endregion
        }

        public async Task<Models.SessionWhiteBoardHistory> Undo(Guid classSessionId, Guid sessionWhiteBoardId, Guid sessionWhiteBoardHistoryId)
        {
            var sessionWhiteBoardHistory = await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().GetSingle(o => o.SessionWhiteBoardHistoryId == sessionWhiteBoardHistoryId);
            sessionWhiteBoardHistory.UnDone = true;
            sessionWhiteBoardHistory.UnDoneDate = DateTime.Now;

            await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Update(sessionWhiteBoardHistory);
            return sessionWhiteBoardHistory;
        }

        public async Task<Models.SessionWhiteBoardHistory> Redo(Guid classSessionId, Guid sessionWhiteBoardId, Guid sessionWhiteBoardHistoryId)
        {
            var sessionWhiteBoardHistory = await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().GetSingle(o => o.SessionWhiteBoardHistoryId == sessionWhiteBoardHistoryId);
            if (sessionWhiteBoardHistory != null)
            {
                Models.SessionWhiteBoardHistory redoEntry = new Models.SessionWhiteBoardHistory()
                {
                    JsonData = sessionWhiteBoardHistory.JsonData,
                    LogDate = DateTime.Now,
                    ReDone = true,
                    SessionWhiteBoardId = sessionWhiteBoardHistory.SessionWhiteBoardId,
                    UnDone = false,
                    UnDoneDate = null,
                    HistoryType = sessionWhiteBoardHistory.HistoryType,
                    UserId = sessionWhiteBoardHistory.UserId,
                    ReDoneId = sessionWhiteBoardHistory.ReDone ? sessionWhiteBoardHistory.ReDoneId : sessionWhiteBoardHistoryId
                };

                await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Insert(redoEntry);
                return redoEntry;
            }
            else
                return null;
        }

        public async Task<Models.SessionWhiteBoardHistory> Clear(Guid classSessionId, Guid sessionWhiteBoardId)
        {
            #region Remove History
            //By Wizcraft Bharat on 24-06-2021
            var whiteboardHistory = await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Get(x => x.SessionWhiteBoardId == sessionWhiteBoardId);
            //foreach (var item in whiteboardHistory)
            //{
            //    item.IsDeleted = true;
            //}
            //await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Update(whiteboardHistory);
            await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Delete(whiteboardHistory);
            #endregion

            //No need to set clear command in db because after removing all history for given sessionWhitboardId

            //var user = await _UnitOfWork.GetContext().Users.FirstOrDefaultAsync(o => o.Email.ToLower().Trim() == _HttpContext.HttpContext.User.Identity.Name.ToLower().Trim() && o.IsDeleted == false);
            //var toAdd = new Models.SessionWhiteBoardHistory() { SessionWhiteBoardId = sessionWhiteBoardId, UserId = user.Id, HistoryType = "clear", JsonData = JsonConvert.SerializeObject(new DTO.WhiteboardData() { Type = "clear" }), LogDate = DateTime.Now };
            //await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Insert(toAdd);
            //return toAdd;


            return new Models.SessionWhiteBoardHistory();
        }

        public async Task<List<DTO.SessionWhiteBoardSaveResult>> GetSavedWhiteBoards(Guid classSessionId)
        {
            var user = await _UnitOfWork.GetContext().Users.FirstOrDefaultAsync(o => o.Email.ToLower().Trim() == _HttpContext.HttpContext.User.Identity.Name.ToLower().Trim() && o.IsDeleted == false);
            return await _UnitOfWork.Repository<Models.SessionWhiteBoardSave>().GetQueryable()
                .Where(x => x.UserId == user.Id && x.ClassSessionId == classSessionId)
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new DTO.SessionWhiteBoardSaveResult()
                {
                    SessionWhiteBoardSaveId = x.SessionWhiteBoardSaveId,
                    CreatedAt = x.CreatedDate ?? DateTime.Now,
                    Name = x.Name
                })
                .ToListAsync();
        }

        public async Task DeleteSessionWhiteBoardSave(Guid sessionWhiteBoardSaveId)
        {
            var user = await _UnitOfWork.GetContext().Users.FirstOrDefaultAsync(o => o.Email.ToLower().Trim() == _HttpContext.HttpContext.User.Identity.Name.ToLower().Trim() && o.IsDeleted == false);
            var whiteboardSave = await _UnitOfWork.Repository<Models.SessionWhiteBoardSave>().GetSingle(x => x.SessionWhiteBoardSaveId == sessionWhiteBoardSaveId && x.UserId == user.Id);


            whiteboardSave.IsDeleted = true;
            await _UnitOfWork.Repository<Models.SessionWhiteBoardSave>().Update(whiteboardSave);
            return;
        }

        public async Task<Models.SessionWhiteBoardSave> Save(Guid classSessionId, Guid sessionWhiteBoardId, string userId, DTO.SessionWhiteBoardSaveImage imageInfo)
        {
            var dbModel = new Models.SessionWhiteBoardSave()
            {
                ClassSessionId = classSessionId,
                UserId = userId,
                Name = imageInfo.Name,
                SizeX = imageInfo.SizeX,
                SizeY = imageInfo.SizeY
            };
            if (string.IsNullOrWhiteSpace(dbModel.Name))
                dbModel.Name = "Individual";


            var bytes = Convert.FromBase64String(imageInfo.ImageData);
            using (var contents = new MemoryStream(bytes))
            {
                //var fileSrc = Guid.NewGuid() + ".png";
                //using System.Drawing.Image image = System.Drawing.Image.FromStream(contents);
                //image.Save(Path.Combine(@"C:\PDFSplit", fileSrc));
                //dbModel.FileLocation = Path.Combine(@"C:\PDFSplit", fileSrc);
                dbModel.FileLocation = await _AzureFileHelper.UploadBlob(contents, Guid.NewGuid() + ".png", $"whiteboards-{classSessionId.ToString().ToLower()}");

            }

            await _UnitOfWork.Repository<Models.SessionWhiteBoardSave>().Insert(dbModel);

            //var currentWhiteboard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(o => o.ClassSessionId == classSessionId && o.SessionWhiteBoardId == sessionWhiteBoardId);
            //currentWhiteboard.Name = dbModel.Name;
            //await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(currentWhiteboard);


            return dbModel;
        }

        private async Task<List<DTO.WhiteboardData>> GetLoadData(Guid sessionWhiteBoardId, DateTime createdAt)
        {
            var whiteBoardData = await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().GetQueryable()
                .Where(x => x.SessionWhiteBoardId == sessionWhiteBoardId && x.CreatedDate < createdAt && (!x.UnDone || x.UnDoneDate > createdAt) && !(x.ReDone && x.UnDone))
                .OrderBy(x => x.CreatedDate)
                .Select(x => Mapping.Mappings.GetWhiteBoardDataJson(x))
                .ToListAsync();

            int loadPoint = whiteBoardData.FindLastIndex(x => x.Type == "load");

            if (loadPoint >= 0)
            {
                if (loadPoint == 0)
                    whiteBoardData = (await GetLoadData(whiteBoardData[loadPoint].SessionWhiteBoardId, whiteBoardData[loadPoint].CreatedDate)).Concat(whiteBoardData).ToList();
                else
                    whiteBoardData = (await GetLoadData(whiteBoardData[loadPoint].SessionWhiteBoardId, whiteBoardData[loadPoint].CreatedDate)).Concat(whiteBoardData.Skip(loadPoint)).ToList();
            }

            return whiteBoardData;
        }

        public async Task<List<DTO.WhiteboardData>> GetLoadData(DTO.SessionWhiteBoardSaveResult model)
        {
            return await GetLoadData(new Guid(), model.CreatedAt);
        }

        public async Task SetInactive(Guid classSessionId, Guid sessionWhiteBoardId, string userId)
        {
            var whiteBoard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(x => x.SessionWhiteBoardId == sessionWhiteBoardId);
            if (whiteBoard != null)
            {
                Models.InActiveWhiteboard inActiveWhiteboard = new Models.InActiveWhiteboard();
                inActiveWhiteboard.ClassSessionId = classSessionId;
                inActiveWhiteboard.SessionWhiteBoardId = whiteBoard.ParentWhiteboardId != null ? Guid.Parse(whiteBoard.ParentWhiteboardId.ToString()) : sessionWhiteBoardId;
                inActiveWhiteboard.UserId = userId;
                await _UnitOfWork.Repository<Models.InActiveWhiteboard>().Insert(inActiveWhiteboard);
            }

            #region Old Code
            //var whiteBoard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(x => x.SessionWhiteBoardId == sessionWhiteBoardId);
            //if (whiteBoard != null)
            //{
            //    if (whiteBoard.ParentWhiteboardId != null)
            //    {
            //        List<Models.SessionWhiteBoard> whiteBoardList = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Get(x => x.ParentWhiteboardId == whiteBoard.ParentWhiteboardId);
            //        foreach (var item in whiteBoardList)
            //        {
            //            item.IsInactive = true;
            //        }
            //        await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(whiteBoardList);
            //    }
            //    else
            //    {
            //        whiteBoard.IsInactive = true;
            //        await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(whiteBoard);
            //    }
            //}

            #endregion
        }

        public async Task<List<DTO.SessionWhiteBoardShare>> GetUsersForShare(Guid classSessionId, Guid sessionWhiteBoardId, string userId, bool individual, string whiteBoardUserId)
        {
            List<DTO.SessionWhiteBoardShare> currentShares = null;

            if (individual)
            {
                var users = await _UnitOfWork.Repository<Models.SessionAttendee>().GetQueryable(x => x.ClassSessionId == classSessionId && x.UserId != userId && x.Removed == false)
               .Select(x => new DTO.SessionWhiteBoardShare()
               {
                   UserId = x.UserId,
                   Name = x.FirstName + " " + x.LastName
               })
               .ToListAsync();

                currentShares = await _UnitOfWork.Repository<Models.SessionWhiteBoardShare>().GetQueryable(x => x.SessionWhiteBoardId == sessionWhiteBoardId)
                    .Select(x => new DTO.SessionWhiteBoardShare()
                    {
                        UserId = x.UserId,
                        Read = true,
                        Write = x.WritePermissions,
                        PreviousRead = true,
                        PreviousWrite = x.WritePermissions
                    })
                    .ToListAsync();

                for (int i = 0; i < users.Count; i++)
                {
                    int index = currentShares.FindIndex(x => x.UserId == users[i].UserId);
                    if (index >= 0)
                        currentShares[index].Name = users[i].Name;
                    else
                    {
                        if (users[i].UserId == whiteBoardUserId)
                        {
                            users[i].Write = true;
                            users[i].Read = true;
                            users[i].PreviousRead = true;
                            users[i].PreviousWrite = true;
                        }
                        currentShares.Add(users[i]);
                    }
                }

                return currentShares.OrderBy(x => x.Name).ToList();
            }
            else
            {
                var whiteBoard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(x => x.SessionWhiteBoardId == sessionWhiteBoardId);

                if (whiteBoard.SessionGroupId.HasValue)
                {
                    currentShares = await _UnitOfWork.Repository<Models.SessionAttendee>().GetQueryable(x => x.SessionGroupId == whiteBoard.SessionGroupId && x.UserId != userId && x.Removed == false)
                        .Select(x => new DTO.SessionWhiteBoardShare()
                        {
                            UserId = x.UserId,
                            Name = x.FirstName + " " + x.LastName,
                            Read = true,
                            Write = x.GroupWhiteboardActive,
                            PreviousRead = true,
                            PreviousWrite = x.GroupWhiteboardActive
                        }).ToListAsync();
                }
                else if (whiteBoard.Name == "PDF")
                {

                    var group = await _UnitOfWork.Repository<Models.SessionGroup>().GetSingle(x => x.ParentWhiteboardId == whiteBoard.ParentWhiteboardId);
                    if (group != null)
                    {

                        var attendee = await _UnitOfWork.Repository<Models.SessionAttendee>().Get(x => x.SessionGroupId == group.ParentGroupId && x.UserId != userId && x.Removed == false);
                        var sessionWhiteBoardShare = await _UnitOfWork.Repository<Models.SessionWhiteBoardShare>().Get(x => x.SessionWhiteBoardId == group.ParentWhiteboardId && x.IsDeleted == false);
                        currentShares = new List<DTO.SessionWhiteBoardShare>();
                        foreach (var item in attendee)
                        {
                            var shared = sessionWhiteBoardShare.FirstOrDefault(x => x.UserId == item.UserId && x.ClassSessionId == item.ClassSessionId && x.SessionWhiteBoardId == group.ParentWhiteboardId);
                            if (shared != null)
                            {
                                currentShares.Add(new DTO.SessionWhiteBoardShare
                                {
                                    UserId = item.UserId,
                                    Name = item.FirstName + " " + item.LastName,
                                    Read = true,
                                    Write = shared.WritePermissions,
                                    PreviousRead = true,
                                    PreviousWrite = shared.WritePermissions

                                });
                            }
                            else
                            {
                                currentShares.Add(new DTO.SessionWhiteBoardShare
                                {
                                    UserId = item.UserId,
                                    Name = item.FirstName + " " + item.LastName,
                                    Read = false,
                                    Write = false,
                                    PreviousRead = false,
                                    PreviousWrite = false
                                });

                            }
                        }

                    }


                }
                else
                {
                    currentShares = await _UnitOfWork.Repository<Models.SessionAttendee>().GetQueryable(x => x.ClassSessionId == whiteBoard.ClassSessionId && x.UserId != userId && x.Removed == false)
                        .Select(x => new DTO.SessionWhiteBoardShare()
                        {
                            UserId = x.UserId,
                            Name = x.FirstName + " " + x.LastName,
                            Read = true,
                            Write = x.AllWhiteboardActive,
                            PreviousRead = true,
                            PreviousWrite = x.AllWhiteboardActive
                        }).ToListAsync();
                }

                return currentShares;
            }
        }
        public async Task<List<DTO.SessionWhiteBoardShare>> GetGroupUser(Guid sessionGroupId, string userId)
        {
            List<DTO.SessionWhiteBoardShare> currentShares = null;
            currentShares = await _UnitOfWork.Repository<Models.SessionAttendee>().GetQueryable(x => x.SessionGroupId == sessionGroupId && x.UserId != userId && x.Removed == false)
                       .Select(x => new DTO.SessionWhiteBoardShare()
                       {
                           UserId = x.UserId,
                           Name = x.FirstName + " " + x.LastName,
                           Read = true,
                           Write = true,
                           PreviousRead = false,
                           PreviousWrite = false,
                       }).AsNoTracking().ToListAsync();
            return currentShares;
        }
        public async Task<List<DTO.SessionWhiteBoardShare>> Share(Guid classSessionId, Guid sessionWhiteBoardId, bool individual, string whiteBoardUserId, List<DTO.SessionWhiteBoardShare> shares)
        {
            if (individual)
            {
                List<DTO.SessionWhiteBoardShare> shareToAdd = new List<DTO.SessionWhiteBoardShare>();
                List<DTO.SessionWhiteBoardShare> shareToModify = new List<DTO.SessionWhiteBoardShare>();

                for (int i = 0; i < shares.Count; i++)
                {
                    if (shares[i].UserId != whiteBoardUserId)
                    {
                        if (!shares[i].PreviousRead && !shares[i].PreviousWrite)
                        {
                            if (shares[i].Read || shares[i].Write)
                                shareToAdd.Add(shares[i]);
                        }
                        else if (shares[i].PreviousWrite != shares[i].Write || shares[i].PreviousRead != shares[i].Read)
                        {
                            shareToModify.Add(shares[i]);
                        }
                    }
                    else
                    {
                        if (!shares[i].Write && shares[i].PreviousWrite)
                        {
                            shareToAdd.Add(shares[i]);
                        }
                        else if (shares[i].PreviousWrite != shares[i].Write)
                        {
                            shareToModify.Add(shares[i]);
                        }
                    }
                }

                if (shareToModify.Count > 0)
                {
                    var modelsToModify = await _UnitOfWork.Repository<Models.SessionWhiteBoardShare>().Get(x => x.SessionWhiteBoardId == sessionWhiteBoardId && shareToModify.Any(y => y.UserId == x.UserId));
                    for (int i = 0; i < modelsToModify.Count; i++)
                    {
                        int index = shareToModify.FindIndex(x => x.UserId == modelsToModify[i].UserId);
                        if (index >= 0)
                        {
                            if (shareToModify[index].UserId != whiteBoardUserId)
                            {
                                if (!shareToModify[index].Read)
                                    modelsToModify[i].IsDeleted = true;
                                else
                                    modelsToModify[i].WritePermissions = shareToModify[index].Write;
                            }
                            else
                            {
                                if (shareToModify[index].Write)
                                    modelsToModify[i].IsDeleted = true;
                                else
                                    modelsToModify[i].WritePermissions = shareToModify[index].Write;
                            }
                        }
                    }

                    await _UnitOfWork.Repository<Models.SessionWhiteBoardShare>().Update(modelsToModify);
                }

                if (shareToAdd.Count > 0)
                    await _UnitOfWork.Repository<Models.SessionWhiteBoardShare>().Insert(shareToAdd.Select(x => new Models.SessionWhiteBoardShare()
                    {
                        ClassSessionId = classSessionId,
                        SessionWhiteBoardId = sessionWhiteBoardId,
                        UserId = x.UserId,
                        WritePermissions = x.Write
                    }).ToList());

                return shareToAdd.Concat(shareToModify).ToList();
            }
            else
            {
                List<DTO.SessionWhiteBoardShare> shareToModify = new List<DTO.SessionWhiteBoardShare>();

                for (int i = 0; i < shares.Count; i++)
                {
                    shares[i].PreviousRead = true;
                    shares[i].Read = true;
                    if (shares[i].PreviousWrite != shares[i].Write)
                        shareToModify.Add(shares[i]);
                }

                var whiteBoard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(x => x.SessionWhiteBoardId == sessionWhiteBoardId);
                List<Models.SessionAttendee> attendees = null;
                if (whiteBoard.SessionGroupId.HasValue)
                {
                    attendees = await _UnitOfWork.Repository<Models.SessionAttendee>().Get(x => x.SessionGroupId == whiteBoard.SessionGroupId && shareToModify.Select(y => y.UserId).Contains(x.UserId));
                    for (int i = attendees.Count - 1; i >= 0; i--)
                    {
                        var thisShare = shareToModify.FirstOrDefault(x => x.UserId == attendees[i].UserId);
                        if (thisShare != null)
                            attendees[i].GroupWhiteboardActive = thisShare.Write;
                        else
                            attendees.RemoveAt(i);
                    }
                }
                else
                {
                    attendees = await _UnitOfWork.Repository<Models.SessionAttendee>().Get(x => x.ClassSessionId == whiteBoard.ClassSessionId && shareToModify.Select(y => y.UserId).Contains(x.UserId));
                    for (int i = attendees.Count - 1; i >= 0; i--)
                    {
                        var thisShare = shareToModify.FirstOrDefault(x => x.UserId == attendees[i].UserId);
                        if (thisShare != null)
                            attendees[i].AllWhiteboardActive = thisShare.Write;
                        else
                            attendees.RemoveAt(i);
                    }
                }

                await _UnitOfWork.Repository<Models.SessionAttendee>().Update(attendees);

                return shareToModify;
            }
        }

        public async Task<DTO.SessionWhiteBoard> GetSharedBoard(Guid classSessionId, Guid sessionWhiteBoardId, string userId)
        {
            var individualWhiteBoard = await _UnitOfWork.Repository<Models.SessionWhiteBoardShare>().GetSingle(o => o.SessionWhiteBoardId == sessionWhiteBoardId && o.UserId == userId && o.SessionWhiteBoard.SessionGroupId == null && o.SessionWhiteBoard.IsInactive == false, includeProperties: "SessionWhiteBoard, SessionWhiteBoard.History, User");
            var mapped = Mapping.Mappings.MapWhiteBoard(individualWhiteBoard.SessionWhiteBoard);
            mapped.WriteDisabled = !individualWhiteBoard.WritePermissions;

            if (mapped.ParentWhiteboardId != null)
            {
                var activeWhiteboard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(x => x.ParentWhiteboardId == mapped.ParentWhiteboardId && x.IsActivePage == true, includeProperties: "History, User");
                mapped = Mapping.Mappings.MapWhiteBoard(activeWhiteboard);
                int totalPages = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetCount(o => o.ParentWhiteboardId == mapped.ParentWhiteboardId);
                mapped.TotalPages = totalPages - 1;
                mapped.WriteDisabled = !individualWhiteBoard.WritePermissions;
                int NoOfSharedCount = await _UnitOfWork.Repository<Models.SessionWhiteBoardShare>().GetCount(x => x.SessionWhiteBoardId == sessionWhiteBoardId && x.IsDeleted == false);
                if (NoOfSharedCount > 0)
                {
                    mapped.IsSharedPDF = true;
                    mapped.NoOfSharedCount = NoOfSharedCount;

                }
            }
            var deleteModel = await _UnitOfWork.Repository<Models.InActiveWhiteboard>().GetSingle(o => o.ClassSessionId == classSessionId && o.UserId == userId && o.SessionWhiteBoardId == sessionWhiteBoardId);
            if (deleteModel != null)
            {
                await _UnitOfWork.Repository<Models.InActiveWhiteboard>().Delete(deleteModel);
            }
            mapped.SharedWith = await GetSharedUserList(sessionWhiteBoardId, userId);
            return mapped;

            //var individualWhiteBoard = await _UnitOfWork.Repository<Models.SessionWhiteBoardShare>().GetSingle(o => o.SessionWhiteBoardId == sessionWhiteBoardId && o.UserId == userId && o.SessionWhiteBoard.SessionGroupId == null && o.SessionWhiteBoard.IsInactive == false, includeProperties: "SessionWhiteBoard, SessionWhiteBoard.History, User");
            //var mapped = Mapping.Mappings.MapWhiteBoard(individualWhiteBoard.SessionWhiteBoard);
            //mapped.WriteDisabled = !individualWhiteBoard.WritePermissions;
            //if (mapped.ParentWhiteboardId != null)
            //{
            //    int totalPages = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetCount(o => o.ParentWhiteboardId == sessionWhiteBoardId);
            //    mapped.TotalPages = totalPages - 1;
            //}
            //return mapped;
        }

        public async Task<List<DTO.SessionWhiteBoardShareLoad>> GetSharedWhiteBoards(Guid classSessionId, string userId)
        {
            List<DTO.SessionWhiteBoardShareLoad> list = new List<DTO.SessionWhiteBoardShareLoad>();
            var InActiveWhiteboard = await _UnitOfWork.Repository<Models.InActiveWhiteboard>().GetQueryable(x => x.ClassSessionId == classSessionId && x.UserId == userId).ToListAsync();
            List<Models.SessionWhiteBoardShare> sharedBoard = await _UnitOfWork.Repository<Models.SessionWhiteBoardShare>().GetQueryable(x => x.ClassSessionId == classSessionId && x.IsDeleted == false && x.UserId == userId && !x.SessionWhiteBoard.IsInactive && x.SessionWhiteBoard.UserId != userId && InActiveWhiteboard.Any(y => y.SessionWhiteBoardId == x.SessionWhiteBoardId), includeProperties: "SessionWhiteBoard.User")
             .OrderByDescending(x => x.CreatedDate).ToListAsync();
            foreach (var item in sharedBoard)
            {
                int totalPages = 0;
                int noOfShareCount = 0;
                if (item.SessionWhiteBoard.ParentWhiteboardId != null)
                {
                    totalPages = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetCount(o => o.ParentWhiteboardId == item.SessionWhiteBoardId);
                }
                noOfShareCount = await _UnitOfWork.Repository<Models.SessionWhiteBoardShare>().GetCount(o => o.SessionWhiteBoardId == item.SessionWhiteBoardId && o.IsDeleted == false);
                list.Add(new DTO.SessionWhiteBoardShareLoad()
                {
                    SessionWhiteBoardId = item.SessionWhiteBoardId,
                    SharedDate = item.CreatedDate ?? DateTime.Now,
                    Name = (item.CreatedDate.HasValue ? (item.CreatedDate.Value.ToString("HH:mm:ss") + " - ") : "") + item.SessionWhiteBoard.User.FullName + " - " + (item.SessionWhiteBoard.Name == "PDF" ? item.SessionWhiteBoard.FileName : item.SessionWhiteBoard.Name),
                    SharedBy = item.SessionWhiteBoard.User.FullName,
                    TotalPages = totalPages,
                    NoOfShareCount = noOfShareCount,
                    GroupName = item.SessionWhiteBoard.ParentGroupName
                });
            }

            return list;

            //return await _UnitOfWork.Repository<Models.SessionWhiteBoardShare>().GetQueryable(x => x.ClassSessionId == classSessionId && x.UserId == userId && !x.SessionWhiteBoard.IsInactive && x.SessionWhiteBoard.UserId != userId)
            //    .OrderByDescending(x => x.CreatedDate)
            //    .Select(x => new DTO.SessionWhiteBoardShareLoad()
            //    {
            //        SessionWhiteBoardId = x.SessionWhiteBoardId,
            //        SharedDate = x.CreatedDate ?? DateTime.Now,
            //        Name = (x.CreatedDate.HasValue ? (x.CreatedDate.Value.ToString("HH:mm:ss") + " - ") : "") + x.SessionWhiteBoard.User.FullName + " - " + x.SessionWhiteBoard.Name
            //    }).ToListAsync();
        }

        public async Task<List<DTO.SessionWhiteBoardShareLoad>> GetMyInactiveWhiteboards(Guid classSessionId, string userId)
        {
            List<DTO.SessionWhiteBoardShareLoad> list = new List<DTO.SessionWhiteBoardShareLoad>();
            var InActiveWhiteboard = await _UnitOfWork.Repository<Models.InActiveWhiteboard>().GetQueryable(x => x.ClassSessionId == classSessionId && x.UserId == userId).ToListAsync();
            List<Models.SessionWhiteBoard> inactiveWhiteboardList = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetQueryable(x => x.ClassSessionId == classSessionId && x.UserId == userId && InActiveWhiteboard.Any(y => y.SessionWhiteBoardId == x.SessionWhiteBoardId), includeProperties: "SessionWhiteBoardShares.User").OrderByDescending(x => x.CreatedDate).ToListAsync();
            foreach (var inwb in inactiveWhiteboardList)
            {
                int totalPages = 0;
                string groupName = null;
                if (inwb.ParentWhiteboardId != null)
                {
                    totalPages = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetCount(o => o.ParentWhiteboardId == inwb.ParentWhiteboardId);

                }

                list.Add(new DTO.SessionWhiteBoardShareLoad()
                {
                    SessionWhiteBoardId = inwb.SessionWhiteBoardId,
                    SharedDate = inwb.CreatedDate ?? DateTime.Now,
                    Name = inwb.Name == "PDF" ? inwb.FileName + "(" + totalPages + ")" : inwb.Name,
                    SharedBy = inwb.User.FullName,
                    SharedWith = inwb.SessionWhiteBoardShares.Where(x => x.IsDeleted == false).Select(y => y.User.FullName).ToList(),
                    TotalPages = totalPages,
                    NoOfShareCount = inwb.SessionWhiteBoardShares.Count(x => x.IsDeleted == false),
                    GroupName = inwb.ParentGroupName
                });
            }
            return list;
            //return await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetQueryable(x => x.ClassSessionId == classSessionId && x.UserId == userId && x.IsInactive == true)
            //    .OrderByDescending(x => x.CreatedDate)
            //    .Select(x => new DTO.SessionWhiteBoardShareLoad()
            //    {
            //        SessionWhiteBoardId = x.SessionWhiteBoardId,
            //        SharedDate = x.CreatedDate ?? DateTime.Now,
            //        Name = x.Name
            //    }).ToListAsync();
        }

        public async Task<DTO.SessionWhiteBoardCollaborateOverall> GetWhiteBoardsForCollaborate(Guid classSessionId, string userId)
        {
            //return new DTO.SessionWhiteBoardCollaborateOverall
            //{
            //    Users = await _UnitOfWork.Repository<Models.SessionAttendee>().GetQueryable(x => x.ClassSessionId == classSessionId && x.UserId != userId && x.Removed == false)
            //        .Select(x => new DTO.SessionWhiteBoardCollaborateGrouping()
            //        {
            //            Name = x.User.FullName,
            //            UserId = x.UserId,
            //            Whiteboards = x.User.SessionWhiteBoards
            //                .Where(y => y.ClassSessionId == classSessionId && !y.IsInactive && (y.PageNo==0 || y.PageNo==null))
            //                .Select(y => new DTO.SessionWhiteBoardCollaborate()
            //                {
            //                    Name = y.Name=="PDF"?y.FileName:y.Name,
            //                    SessionWhiteBoardId = y.SessionWhiteBoardId,
            //                    ParentWhiteBoardId=y.ParentWhiteboardId,
            //                    TotalPageCount= x.User.SessionWhiteBoards.Count(z=>z.ParentWhiteboardId==y.ParentWhiteboardId && z.ParentWhiteboardId!=null)
            //                }).ToList()
            //        }).ToListAsync(),

            //    Groups = await _UnitOfWork.Repository<Models.SessionGroup>().GetQueryable(x => x.ClassSessionId == classSessionId && x.SessionAttendees.Any())
            //        .Select(x => new DTO.SessionWhiteBoardCollaborateGrouping()
            //        {
            //            Name = x.Name,
            //            GroupId = x.SessionGroupId,
            //            Whiteboards = x.SessionWhiteBoards
            //                .Where(y => y.ClassSessionId == classSessionId && !y.IsInactive)
            //                .Select(y => new DTO.SessionWhiteBoardCollaborate()
            //                {
            //                    Name = y.Name!="PDF"?y.Name:x.SessionWhiteBoards.FirstOrDefault().FileName,
            //                    SessionWhiteBoardId = y.SessionWhiteBoardId,
            //                    ParentWhiteBoardId = y.ParentWhiteboardId
            //                }).ToList()
            //        }).ToListAsync()
            //};
            DTO.SessionWhiteBoardCollaborateOverall CollaborateOverall = new DTO.SessionWhiteBoardCollaborateOverall();
            CollaborateOverall = new DTO.SessionWhiteBoardCollaborateOverall
            {
                Users = await _UnitOfWork.Repository<Models.SessionAttendee>().GetQueryable(x => x.ClassSessionId == classSessionId && x.UserId != userId && x.Removed == false)
                   .Select(x => new DTO.SessionWhiteBoardCollaborateGrouping()
                   {
                       Name = x.User.FullName,
                       UserId = x.UserId,
                       Whiteboards = x.User.SessionWhiteBoards
                           .Where(y => y.ClassSessionId == classSessionId && !y.IsInactive && (y.PageNo == 0 || y.PageNo == null) && !y.IsGroupPDF)
                           .Select(y => new DTO.SessionWhiteBoardCollaborate()
                           {
                               Name = y.Name == "PDF" ? y.FileName : y.Name,
                               SessionWhiteBoardId = y.SessionWhiteBoardId,
                               ParentWhiteBoardId = y.ParentWhiteboardId,
                               TotalPageCount = x.User.SessionWhiteBoards.Count(z => z.ParentWhiteboardId == y.ParentWhiteboardId && z.ParentWhiteboardId != null)
                           }).ToList()
                   }).ToListAsync(),

                Groups = await _UnitOfWork.Repository<Models.SessionGroup>().GetQueryable(x => x.ClassSessionId == classSessionId && x.SessionAttendees.Any())
                   .Select(x => new DTO.SessionWhiteBoardCollaborateGrouping()
                   {
                       Name = x.Name,
                       GroupId = x.SessionGroupId,
                       Whiteboards = x.SessionWhiteBoards
                           .Where(y => y.ClassSessionId == classSessionId && !y.IsInactive)
                           .Select(y => new DTO.SessionWhiteBoardCollaborate()
                           {
                               Name = y.Name != "PDF" ? y.Name : x.SessionWhiteBoards.FirstOrDefault().FileName,
                               SessionWhiteBoardId = y.SessionWhiteBoardId,
                               ParentWhiteBoardId = y.ParentWhiteboardId
                           }).ToList()
                   }).ToListAsync()
            };

            var PdfGroups = await _UnitOfWork.Repository<Models.SessionGroup>().Get(x => x.ClassSessionId == classSessionId && x.ParentWhiteboardId != null);
            foreach (var pGroup in CollaborateOverall.Groups)
            {
                foreach (var cGroup in PdfGroups)
                {
                    if (pGroup.GroupId == cGroup.ParentGroupId)
                    {
                        var whiteBoards = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Get(x => x.ClassSessionId == classSessionId && x.ParentWhiteboardId == cGroup.ParentWhiteboardId && !x.IsInactive && x.User.TutorId == null);
                        if (whiteBoards.Count > 0)
                        {

                            pGroup.Whiteboards.Add(new DTO.SessionWhiteBoardCollaborate
                            {
                                Name = whiteBoards.FirstOrDefault().FileName,
                                SessionWhiteBoardId = whiteBoards.FirstOrDefault(x => x.IsActivePage).SessionWhiteBoardId,
                                ParentWhiteBoardId = whiteBoards.FirstOrDefault(x => x.IsActivePage).ParentWhiteboardId,
                                TotalPageCount = whiteBoards.Count
                            });
                        }
                    }
                }
            }


            //if (PdfGroups.Count>0)
            //{
            //    foreach (var item in PdfGroups)
            //    {
            //        var whiteBoards = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Get(x => x.ClassSessionId == classSessionId && x.ParentWhiteboardId == item.ParentWhiteboardId && !x.IsInactive);
            //        if (whiteBoards.Count > 0)
            //        {
            //            DTO.SessionWhiteBoardCollaborateGrouping objCollaborateGrouping = new DTO.SessionWhiteBoardCollaborateGrouping();
            //            objCollaborateGrouping.GroupId = item.SessionGroupId;
            //            objCollaborateGrouping.Name = item.Name;
            //            objCollaborateGrouping.Whiteboards.Add(
            //                new DTO.SessionWhiteBoardCollaborate
            //                {
            //                    Name = whiteBoards.FirstOrDefault().Name,
            //                    SessionWhiteBoardId = whiteBoards.FirstOrDefault(x=>x.IsActivePage).SessionWhiteBoardId,
            //                    ParentWhiteBoardId = whiteBoards.FirstOrDefault(x => x.IsActivePage).ParentWhiteboardId,
            //                    TotalPageCount = whiteBoards.Count
            //                });


            //            CollaborateOverall.Groups.Add(objCollaborateGrouping);
            //        }

            //    } 
            //}
            return CollaborateOverall;
        }

        public async Task<DTO.SessionWhiteBoard> GetWhiteBoardForCollaboration(Guid classSessionId, Guid? sessionWhiteBoardId, Guid? groupId, string userId, Guid? parentWhiteboardId, Models.User tutorUser)
        {
            DTO.SessionWhiteBoard board = null;
            if (sessionWhiteBoardId.HasValue)
            {
                if (parentWhiteboardId.HasValue)
                {
                    board = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetQueryable(x => x.ParentWhiteboardId == parentWhiteboardId && x.IsActivePage == true && !x.IsInactive, includeProperties: "History, User")
                               .Select(x => Mapping.Mappings.MapWhiteBoard(x))
                               .FirstOrDefaultAsync();
                    board.SharedWith = await GetSharedUserList(Guid.Parse(board.ParentWhiteboardId.ToString()), userId);

                }
                else
                {
                    // Has come from the collaborate modal
                    board = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetQueryable(x => x.SessionWhiteBoardId == sessionWhiteBoardId && !x.IsInactive, includeProperties: "History, User")
                                    .Select(x => Mapping.Mappings.MapWhiteBoard(x))
                                    .FirstOrDefaultAsync();
                    if (board.ParentWhiteboardId != null)
                    {
                        board.SharedWith = await GetSharedUserList(Guid.Parse(board.ParentWhiteboardId.ToString()), userId);
                    }
                    else
                    {
                        //board.SharedWith = await GetSharedUserList(board.SessionWhiteBoardId, board.UserId);
                    }

                }

            }
            else
            {
                // Has come from tutor command - Must try to find a valid whiteboard

                if (groupId.HasValue)
                {
                    // Only 1 board per group thus gets this
                    board = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetQueryable(x => x.SessionGroupId == groupId.Value && !x.IsInactive, includeProperties: "History, User")
                        .Select(x => Mapping.Mappings.MapWhiteBoard(x))
                        .FirstOrDefaultAsync();
                }
                else if (!string.IsNullOrEmpty(userId))
                {
                    // Gets the whiteboard last had history added to for the user
                    board = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetQueryable(x => x.UserId == userId && !x.IsInactive, includeProperties: "History, User")
                        .OrderByDescending(x => x.History.Max(y => y.CreatedDate))
                        .Select(x => Mapping.Mappings.MapWhiteBoard(x))
                        .FirstOrDefaultAsync();
                }
                else
                    throw new Exception("No information to find whiteboard");


            }
            if (board != null && board.ParentWhiteboardId.HasValue)
            {
                int totalPages = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetCount(o => o.ParentWhiteboardId == board.ParentWhiteboardId);
                board.TotalPages = totalPages - 1;
            }

            if (tutorUser != null)
            {
                //var whiteBoard=  await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(x => x.SessionWhiteBoardId == board.SessionWhiteBoardId);
                // whiteBoard.CollabrateBy = Guid.Parse(tutorUser.Id);
                // await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(whiteBoard);
                // board.CollabrateBy = Guid.Parse(tutorUser.Id);



                var whiteBoard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(x => x.SessionWhiteBoardId == sessionWhiteBoardId, includeProperties: "User");
                if (whiteBoard != null)
                {
                    if (whiteBoard.ParentWhiteboardId != null)
                    {
                        List<Models.SessionWhiteBoard> whiteBoardList = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Get(x => x.ParentWhiteboardId == whiteBoard.ParentWhiteboardId);
                        foreach (var item in whiteBoardList)
                        {
                            item.CollabrateBy = Guid.Parse(tutorUser.Id);
                        }
                        await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(whiteBoardList);
                    }
                    else
                    {
                        whiteBoard.CollabrateBy = Guid.Parse(tutorUser.Id);
                        await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(whiteBoard);

                    }
                    if (board.SharedWith.Count == 0 && whiteBoard.User!=null)
                    {
                        board.SharedWith.Add(whiteBoard.User.FullName);
                    }
                }


            }

            if (board != null && board.SessionGroupId != null)
            {
                var groupUser = await GetGroupUser(Guid.Parse(board.SessionGroupId.ToString()), userId);
                board.SharedWith = groupUser.Select(x => x.Name).ToList();
            }

            return board;
        }

        public async Task<DTO.FileData> UploadImage(Guid classSessionId, Guid sessionWhiteBoardId, Models.User user, IFormFile file, int sizeX, int sizeY)
        {
            if (file.ContentType == "application/pdf")
            {
                using var pdfStream = file.OpenReadStream();
                return await ProcessPdfImport(classSessionId, sessionWhiteBoardId, user, pdfStream, sizeX, sizeY, file.FileName);
            }
            else if (file.ContentType == "image/png" || file.ContentType == "image/jpg" || file.ContentType == "image/jpeg" || file.ContentType == "image/bmp")
            {
                using var imageStream = file.OpenReadStream();
                return await ProcessImageImport(classSessionId, sessionWhiteBoardId, user, imageStream, file.ContentType, sizeX, sizeY);
            }
            else
                throw new Exception("Invalid file mime-type for whiteboard import");
        }

        public async Task<DTO.FileData> ImportFromDrive(Guid classSessionId, Guid sessionWhiteBoardId, Models.User user, string fileId, int sizeX, int sizeY)
        {
            // First get info for the file to make sure it is the correct type - and what type
            var fileInfo = await _GoogleHelper.GetFile(user, fileId);
            if (fileInfo.MimeType == "application/pdf")
            {
                using var pdfStream = await _GoogleHelper.Download(user, fileId);
                if (pdfStream.Length == 0)
                    throw new Exception("File doesn't exist");
                pdfStream.Seek(0, SeekOrigin.Begin);
                return await ProcessPdfImport(classSessionId, sessionWhiteBoardId, user, pdfStream, sizeX, sizeY, fileInfo.Name);
            }
            else if (fileInfo.MimeType == "image/png" || fileInfo.MimeType == "image/jpg" || fileInfo.MimeType == "image/jpeg" || fileInfo.MimeType == "image/bmp")
            {
                using var imageStream = await _GoogleHelper.Download(user, fileId);
                if (imageStream.Length == 0)
                    throw new Exception("File doesn't exist");
                imageStream.Seek(0, SeekOrigin.Begin);
                return await ProcessImageImport(classSessionId, sessionWhiteBoardId, user, imageStream, fileInfo.MimeType, sizeX, sizeY);
            }
            else
                throw new Exception("Invalid file mime-type for whiteboard import");
        }

        private async Task<DTO.FileData> ProcessPdfImport(Guid classSessionId, Guid sessionWhiteBoardId, Models.User user, Stream pdfStream, int sizeX, int sizeY, string fileName)
        {
            var parentWhiteboard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(x => x.SessionWhiteBoardId == sessionWhiteBoardId);
            string uploadedFileName = Path.GetFileNameWithoutExtension(fileName);
            DTO.FileData fileData = new DTO.FileData();
            PdfDocument PDFFile = PdfReader.Open(pdfStream, PdfDocumentOpenMode.Import);
            var NoOfPages = PDFFile.PageCount;
            Guid CurrentWhiteBoardId = sessionWhiteBoardId;
            string firstPage = string.Empty;
            for (int i = 0; i < NoOfPages; i++)

            {
                #region Process PDF to Image
                Guid SessionWhiteBoardHistoryId = Guid.Empty;
                PdfDocument outputPDFDocument = new PdfDocument();
                outputPDFDocument.AddPage(PDFFile.Pages[i]);
                MemoryStream stream = new MemoryStream();
                outputPDFDocument.Save(stream, false);
                MemoryStream imageStream = new MemoryStream();
                var pdfToImg = new NReco.PdfRenderer.PdfToImageConverter();
                pdfToImg.GenerateImage(stream, 1, NReco.PdfRenderer.ImageFormat.Jpeg, imageStream);
                imageStream.Seek(0, SeekOrigin.Begin);

                string fileSrc = null;
                if (hostName.ToLower() == "localhost")
                {
                    // Local Store
                    fileSrc = Guid.NewGuid() + ".jpg";
                    using System.Drawing.Image image = System.Drawing.Image.FromStream(imageStream);
                    image.Save(Path.Combine(@"C:\PDFSplit", fileSrc));
                }
                else
                {
                    // Server Store
                    fileSrc = await _AzureFileHelper.UploadBlob(imageStream, Guid.NewGuid() + ".jpg", $"whiteboards-{classSessionId.ToString().ToLower()}");
                }
                #endregion
               

                if (CurrentWhiteBoardId == Guid.Empty)
                {
                    // Create the whiteboard
                    #region Create Whiteboard Tab
                    var whiteBoard = new Models.SessionWhiteBoard()
                    {
                        ClassSessionId = classSessionId,
                        Name = "PDF",
                        SizeX = sizeX,
                        SizeY = sizeY,
                        UserId = parentWhiteboard != null ? parentWhiteboard.UserId : user.Id,
                        FileType = "PDF",
                        ParentWhiteboardId = sessionWhiteBoardId,
                        PageNo = i,
                        IsUpdated = false,
                        FileName = uploadedFileName,
                        IsActivePage = false,
                        IsGroupPDF = parentWhiteboard.IsGroupPDF,
                        ParentGroupName = parentWhiteboard.ParentGroupName
                    };
                    await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Insert(whiteBoard);
                    CurrentWhiteBoardId = whiteBoard.SessionWhiteBoardId;
                    #endregion

                    #region Create Whiteboard History
                    var historyImage = new Models.SessionWhiteBoardHistory()
                    {
                        JsonData = JsonConvert.SerializeObject(new DTO.WhiteBoardDataAutoImage()
                        {
                            Type = "image",
                            src = fileSrc,
                            Cords = new List<DTO.WhiteboardDataCordsAutoImage>()
                            {
                                new DTO.WhiteboardDataCordsAutoImage()
                                {
                                    Last_mousex = 0,
                                    Last_mousey = 0,
                                    Mousex = 0,
                                    Mousey = 0
                                }
                            }
                        }),
                        HistoryType = "image",
                        UserId = user.Id,
                        SessionWhiteBoardId = CurrentWhiteBoardId,
                        LogDate = DateTime.Now
                    };
                    await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Insert(historyImage);
                    SessionWhiteBoardHistoryId = historyImage.SessionWhiteBoardHistoryId;

                    #endregion
                }
                else
                {
                    var sessionwhiteboard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(o => o.SessionWhiteBoardId == CurrentWhiteBoardId);
                    sessionwhiteboard.ParentWhiteboardId = CurrentWhiteBoardId;
                    sessionwhiteboard.PageNo = 0;
                    sessionwhiteboard.IsUpdated = true;
                    sessionwhiteboard.IsActivePage = true;
                    sessionwhiteboard.FileName = uploadedFileName;
                    firstPage = fileSrc;
                    await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(sessionwhiteboard);

                }

                CurrentWhiteBoardId = Guid.Empty;
            }
            fileData.OriginalFilename = uploadedFileName;
            fileData.FileName = firstPage;
            fileData.NoOfPages = NoOfPages - 1;
            fileData.FileType = "PDF";
            return fileData;

        }

        private async Task<DTO.FileData> ProcessImageImport(Guid classSessionId, Guid sessionWhiteBoardId, Models.User user, Stream imageStream, string mimeType, int sizeX, int sizeY)
        {
            DTO.FileData fileData = new DTO.FileData();
            var fileExt = mimeType.Split("/")[1];
            string fileName = string.Empty;
            if (hostName.ToLower()==  "localhost")
            {
                // Local Store
                fileName = Guid.NewGuid() + ".jpg";
                using System.Drawing.Image image = System.Drawing.Image.FromStream(imageStream);
                image.Save(Path.Combine(@"C:\PDFSplit", fileName));
               
            }
            else
            {
                // Server Store
                fileName = await _AzureFileHelper.UploadBlob(imageStream, Guid.NewGuid() + "." + (fileExt == "jpeg" ? "jpg" : fileExt), $"whiteboards-{classSessionId.ToString().ToLower()}");
            }
            

          
            fileData.FileName = fileName;
            fileData.NoOfPages = 0;
            fileData.FileType = "IMG";
            return fileData;
        }

        private async Task<List<Models.SessionWhiteBoardHistory>> ResizeWhiteboardToImage(Guid sessionWhiteBoardId, string userId, string imageDirectory, Stream imageStream, int sizeX, int sizeY)
        {
            imageStream.Seek(0, SeekOrigin.Begin);
            using System.Drawing.Image image = System.Drawing.Image.FromStream(imageStream);
            List<Models.SessionWhiteBoardHistory> listHistory = new List<Models.SessionWhiteBoardHistory>();



            //if (image.Height > sizeY || image.Width > sizeX || (image.Height + 10 > sizeY && image.Width + 10 > sizeX))
            //{
            //    var historyImage = new Models.SessionWhiteBoardHistory()
            //    {
            //        JsonData = JsonConvert.SerializeObject(new DTO.WhiteBoardDataAutoImage()
            //        {
            //            Type = "image",
            //            src =  imageDirectory,
            //            Cords = new List<DTO.WhiteboardDataCordsAutoImage>()
            //                {
            //                    new DTO.WhiteboardDataCordsAutoImage()
            //                    {
            //                        Last_mousex = 0,
            //                        Last_mousey = 0,
            //                        Mousex = sizeX,
            //                        Mousey = sizeY
            //                    }
            //                }
            //        }),
            //        HistoryType = "image",
            //        UserId = userId,
            //        SessionWhiteBoardId = sessionWhiteBoardId,
            //        LogDate = DateTime.Now
            //    };
            //    await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Insert(historyImage);
            //listHistory.Add(historyImage);
            //}

            //ML: removed it seems to cause issues on retrieving whiteboards, this was above type "Image" but it breaks either way
            //if (image.Height > sizeY || image.Width > sizeX)
            //{
            //    var historyResize = new Models.SessionWhiteBoardHistory()
            //    {
            //        JsonData = JsonConvert.SerializeObject(new DTO.WhiteBoardDataAutoResize()
            //        {
            //            Type = "resize",
            //            Cords = new List<DTO.WhiteboardDataCordsAutoResize>()
            //                {
            //                    new DTO.WhiteboardDataCordsAutoResize()
            //                    {
            //                        Last_mousex = 0,
            //                        Last_mousey = 0,
            //                        Mousex = image.Width > sizeX ? image.Width : sizeX,
            //                        Mousey = image.Height > sizeY ? image.Height : sizeY
            //                    }
            //                }
            //        }),
            //        HistoryType = "resize",
            //        UserId = userId,
            //        SessionWhiteBoardId = sessionWhiteBoardId,
            //        LogDate = DateTime.Now
            //    };
            //    await _UnitOfWork.Repository<Models.SessionWhiteBoardHistory>().Insert(historyResize);
            //    listHistory.Add(historyResize);
            //}

            return listHistory;

        }

        public async Task<DTO.SessionWhiteBoard> GetGroupWhiteBoard(Guid classSessionId, Guid sessionGroupId)
        {
            var user = await _UnitOfWork.GetContext().Users.FirstOrDefaultAsync(o => o.Email.ToLower().Trim() == _HttpContext.HttpContext.User.Identity.Name.ToLower().Trim() && o.IsDeleted == false);

            return Mapping.Mappings.MapWhiteBoard(await _UnitOfWork.Repository<Models.SessionWhiteBoard>()
                .GetQueryable(x => x.SessionGroupId == sessionGroupId && !x.IsInactive && x.SessionGroup.SessionAttendees.Any(y => y.UserId == user.Id)
                    , includeProperties: "History, User")
                .FirstOrDefaultAsync());
        }

        public async Task<byte[]> GetImage(Guid classSessionId, string fileName)
        {
            Stream file = null;
            if (hostName.ToLower() == "localhost")
            {
                // Local Store
                file = System.IO.File.OpenRead(Path.Combine(@"C:\PDFSplit\" + fileName));
            }
            else
            {
                // Server Store
                 file = await _AzureFileHelper.DownloadBlob(fileName, $"whiteboards-{classSessionId.ToString().ToLower()}");
            }
           
            file.Position = 0;
            using var mStream = new MemoryStream();
            file.CopyTo(mStream);
            return mStream.ToArray();
        }

        public async Task InactiveByGroup(Guid classSessionId, Guid sessionGroupId)
        {
            var whiteBoard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>()
                .GetSingle(x => x.SessionGroupId == sessionGroupId && x.ClassSessionId == classSessionId && !x.IsInactive);
            if (whiteBoard != null)
            {
                whiteBoard.IsInactive = true;
                await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(whiteBoard);
            }
        }

        public async Task ChangeName(Guid classSessionId, Guid sessionWhiteBoardId, Models.User user, string name, bool isTutor)
        {
            var whiteboard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(o => o.ClassSessionId == classSessionId && o.SessionWhiteBoardId == sessionWhiteBoardId);

            if (whiteboard == null || (!isTutor && whiteboard.UserId != user.Id))
                throw new Exception("Access Denied");

            whiteboard.Name = name;
            await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(whiteboard);

        }

        public async Task SetBackground(Guid classSessionId, Guid sessionWhiteBoardId, string backgroundType)
        {
            var whiteboard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(o => o.ClassSessionId == classSessionId && o.SessionWhiteBoardId == sessionWhiteBoardId);
            if (whiteboard!= null)
            {
                whiteboard.BackgroundType = backgroundType;
                await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(whiteboard);
            }
        }
        public MemoryStream MergeImages(List<Image> images)
        {
            int outputImageWidth = 0;
            int outputImageHeight = 1;
            foreach (Image image in images)
            {
                outputImageHeight += image.Height;
                if (image.Width > outputImageWidth)
                {
                    outputImageWidth = image.Width;
                }
            }

            Bitmap outputImage = new Bitmap(outputImageWidth, outputImageHeight, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (Graphics graphics = Graphics.FromImage(outputImage))
            {
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                //graphics.CompositingQuality = CompositingQuality.HighQuality;
                //graphics.SmoothingMode = SmoothingMode.HighQuality;
                //graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.TextContrast = 0;
                graphics.Clear(Color.White);
                int localHight = 0;
                for (int i = 0; i < images.Count(); i++)
                {
                    //localHight = 1665*i;

                    if (i == 0)
                    {
                        graphics.DrawImage(images[i], new Rectangle(new Point(), images[i].Size), new Rectangle(new Point(), images[i].Size), GraphicsUnit.Pixel);
                    }
                    else
                    {
                        localHight = localHight + images[i - 1].Height;
                        graphics.DrawImage(images[i], new Rectangle(new Point(0, localHight), images[i].Size), new Rectangle(new Point(), images[i].Size), GraphicsUnit.Pixel);
                    }
                }
            }
            MemoryStream imageStream = new MemoryStream();
            if (outputImageHeight > 15000)
            {
                //double widthRatio = 0.5;// (double)outputImage.Width / (double)850;
                //double heightRatio = (double)outputImage.Height / (double)15000;
                //double ratio = Math.Max(widthRatio, heightRatio);
                //int newWidth = (int)(outputImage.Width / ratio);
                //int newHeight = (int)(outputImage.Height / ratio);
                Bitmap bitmap = new Bitmap(outputImage, new Size(850, 15000));

                //Bitmap bitmap = new Bitmap(outputImage, ResizeKeepAspect(outputImage.Size,1200,15000,false));
                bitmap.SetResolution(300, 300);
                bitmap.Save(imageStream, ImageFormat.Jpeg);
            }
            else
            {
                outputImage.Save(imageStream, ImageFormat.Jpeg);
            }

            //outputImage.Save(imageStream, ImageFormat.Jpeg);

            return imageStream;
        }

        public Size ResizeKeepAspect(Size src, int maxWidth, int maxHeight, bool enlarge = false)
        {
            maxWidth = enlarge ? maxWidth : Math.Min(maxWidth, src.Width);
            maxHeight = enlarge ? maxHeight : Math.Min(maxHeight, src.Height);

            decimal rnd = Math.Min(maxWidth / (decimal)src.Width, maxHeight / (decimal)src.Height);
            return new Size((int)Math.Round(src.Width * rnd), (int)Math.Round(src.Height * rnd));
        }

        public async Task<bool> RemoveWhiteBoard(Guid sessionWhiteBoardId)
        {
            var whiteboard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(o => o.SessionWhiteBoardId == sessionWhiteBoardId);
            if (whiteboard != null)
            {
                await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Delete(whiteboard);
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task StopWhiteBoardCollaboration(Guid sessionWhiteBoardId)
        {
            var whiteBoard = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().GetSingle(x => x.SessionWhiteBoardId == sessionWhiteBoardId);
            if (whiteBoard != null)
            {
                if (whiteBoard.ParentWhiteboardId != null)
                {
                    List<Models.SessionWhiteBoard> whiteBoardList = await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Get(x => x.ParentWhiteboardId == whiteBoard.ParentWhiteboardId);
                    foreach (var item in whiteBoardList)
                    {
                        item.CollabrateBy = null;
                    }
                    await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(whiteBoardList);
                }
                else
                {
                    whiteBoard.CollabrateBy = null;
                    await _UnitOfWork.Repository<Models.SessionWhiteBoard>().Update(whiteBoard);
                }
            }
        }
    }
}

