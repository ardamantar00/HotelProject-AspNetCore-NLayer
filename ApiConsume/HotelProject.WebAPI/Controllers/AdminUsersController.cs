using HotelProject.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace HotelProject.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminUsersController : ControllerBase
    {
        private readonly IAppUserService _appUserService;

        public AdminUsersController(IAppUserService appUserService)
        {
            _appUserService = appUserService;
        }

        [HttpGet]
        public IActionResult UserListWithWorkLocation()
        {
            var values = _appUserService.TUserListWithWorkLocation()
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Surname,
                    x.UserName,
                    x.Email,
                    x.City,
                    x.ImageUrl,
                    x.WorkDepertment,
                    x.WorkLocationID,
                    WorkLocationName = x.workLocation != null ? x.workLocation.WorkLocationName : null,
                    WorkLocationCity = x.workLocation != null ? x.workLocation.WorkLocationCity : null,
                    x.LockoutEnd
                })
                .ToList();

            return Ok(values);
        }
    }
}
