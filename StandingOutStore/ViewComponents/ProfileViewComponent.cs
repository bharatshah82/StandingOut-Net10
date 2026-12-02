using StandingOutStore.Business.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Models = StandingOut.Data.Models;
using StandingOut.Data.DTO;

namespace StandingOutStore.ViewComponents
{
    public class ProfileViewComponent : ViewComponent
    {
        private readonly IUserService _UserService;

        public ProfileViewComponent(IUserService userService)
        {
            _UserService = userService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string layotType)
        {
            var model = new UserProfileHeader();

            if (!string.IsNullOrEmpty(layotType))
            {
                model.LayoutType = layotType;
            }

            if (User.Identity?.IsAuthenticated != true)
            {
                return View(model);
            }

            var email = User.Identity.Name;
            var user = await _UserService.GetByEmail(email);

            if (user == null)
            {
                // Authenticated, but no matching record: fall back to the identity name
                if (!string.IsNullOrEmpty(email))
                {
                    model.Email = email;
                    model.ShortName = email[0].ToString();
                }
                return View(model);
            }

            if (!string.IsNullOrEmpty(user.Title))
            {
                model.Title = user.Title + ".";
            }

            if (!string.IsNullOrEmpty(user.FirstName))
            {
                model.ShortName = string.Concat(
                    user.FirstName[0],
                    !string.IsNullOrEmpty(user.LastName) ? user.LastName[0].ToString() : "");
            }
            else if (!string.IsNullOrEmpty(user.Email))
            {
                model.ShortName = user.Email[0].ToString();
            }

            model.FirstName = user.FirstName;
            model.LastName = user.LastName;
            model.Email = user.Email;

            return View(model);
        }
    }
}
