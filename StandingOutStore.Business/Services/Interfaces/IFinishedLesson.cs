using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Models = StandingOut.Data.Models;
using DTO = StandingOut.Data.DTO;
using StandingOut.Data.Models;
using StandingOut.Data.Enums;
namespace StandingOutStore.Business.Services.Interfaces
{
   public interface IFinishedLesson :  IDisposable
    {
        Task<bool> LessonFinished(string ServiceName);
    }
}
