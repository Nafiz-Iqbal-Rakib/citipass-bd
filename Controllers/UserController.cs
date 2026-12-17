using Microsoft.AspNetCore.Mvc;
using citipassBD.BLL.Services.Interfaces;

namespace citipassBD.Controllers
{
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

       
    }


}
