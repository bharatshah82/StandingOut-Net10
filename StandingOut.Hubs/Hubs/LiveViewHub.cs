using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using StandingOut.Business.Services.Interfaces;
using System;
using System.Threading.Tasks;
using Models = StandingOut.Data.Models;
using DTO = StandingOut.Data.DTO;
using System.Linq;
using System.Collections.Generic;
using StandingOut.Shared.Mapping;

namespace StandingOut.Hubs.Hubs
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class LiveViewHub : BaseHub
    {
        private readonly IClassSessionService _ClassSessionService;
        public LiveViewHub(UserManager<Models.User> userManager,  IClassSessionService classSessionService)
           : base(userManager)
        {
            _ClassSessionService = classSessionService;
        }

        public Task Ping()
        {
            return Clients.Caller.SendAsync("pingLiveView");
        }
        public async Task<Task> LiveViewAction(Guid classSessionId,string action, string userId)
        {
            await _ClassSessionService.SetLiveViewMode(classSessionId, action, userId);
            return Clients.All.SendAsync("setLiveViewAction", action,userId);
        }
        public async Task<Task> GetLiveView(Guid classSessionId, string userId,string sender)
        {
            return Clients.All.SendAsync("setLiveView", userId, sender);
        }
        public async Task<Task> GetOne2OneChat(bool IsSetOne2One, string tId, string sId)
        {
            return Clients.All.SendAsync("setOne2OneChat", IsSetOne2One, tId, sId);
        }
        public async Task<Task> SetFullScreen(string roomId, string senderId, string screenType)
        {
            return Clients.All.SendAsync("getFullScreen", roomId, senderId, screenType);
        }
        //public async Task<Task> SetStudentOpenFileRequest(string fileId, string fileExtension, string mimeType)
        //{
        //    return Clients.All.SendAsync("getStudentOpenFileRequest", fileId, fileExtension, mimeType);
        //}
        public async Task<Task> SendStudentRequest(string action, object data)
        {
            return Clients.All.SendAsync("receivedStudentRequest", action, data);
        }

    }
}
