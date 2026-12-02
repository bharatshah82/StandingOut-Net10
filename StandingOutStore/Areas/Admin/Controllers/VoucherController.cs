using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTO = StandingOut.Data.DTO;
using Models = StandingOut.Data.Models;
using System.Threading.Tasks;
using StandingOutStore.Business.Services.Interfaces;
using StandingOutStore.Extensions;

namespace StandingOutStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Super Admin")]
    public class VoucherController : Controller
    {
        private readonly IVoucherCodeService _voucherCodeService;


        public VoucherController(IVoucherCodeService voucherCodeService)
        {
            _voucherCodeService = voucherCodeService;

        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        //public async Task<IActionResult> Create()
        //{
        //    return View();
        //}

        //[HttpPost]
        //public async Task<IActionResult> Create(DTO.VoucherCode model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //       var newModel = await _voucherCodeService.Create(model);
        //        return RedirectToAction("Index");
        //    }
          
        //    return View(model);
        //}

        //public async Task<IActionResult> Edit(Guid id)
        //{
        //    var model = await _voucherCodeService.GetById(id);
          
        //    return View(model);
        //}

        //[HttpPost]
        //public async Task<IActionResult> Edit(Models.Subject model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        await _voucherCodeService.Update(model);
        //        return RedirectToAction("Index");
        //    }

          
        //    return View(model);
        //}

        //public async Task<IActionResult> Delete(Guid id)
        //{
        //    var voucher = await _voucherCodeService.Delete(id);
        //    return View(subjects);
        //}

        //[HttpPost, ActionName("Delete")]
        //public async Task<IActionResult> DeleteConfirmed(Guid id)
        //{
        //    await _voucherCodeService.Delete(id);
        //    return RedirectToAction("Index");
        //}


    }
}
