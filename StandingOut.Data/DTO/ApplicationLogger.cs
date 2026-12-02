using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace StandingOut.Data.DTO
{

    public interface IApplicationLogger
    {
        Task LogApplicationErrorInDB(string message, HttpContext context);
    }
  public  class ApplicationLogger: IApplicationLogger
    {
        private readonly IUnitOfWork _UnitOfWork;
        private bool _Disposed;
        public ApplicationLogger(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }
      
        public void Dispose()
        {
            if (!_Disposed)
            {
                _Disposed = true;
            }
        }

        public async Task LogApplicationErrorInDB(string message,HttpContext context)
        {


            var err = new Models.ErrorLog()
            {
                Message = message,
                LogDate = DateTime.Now,
                Path = context.Request.Path.HasValue ? context.Request.Path.Value : "Unknown",
            };

            await _UnitOfWork.Repository<Models.ErrorLog>().Insert(err);
        }
       
    }
}
