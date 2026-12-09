using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using SkyBookWeb.Application.Interfaces;
using SkyBookWeb.Core.Specifications;
using SkyBookWeb.Utilty;

namespace SkyBookWeb.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Constant.RoleAdmin)]
    public class UserController : Controller
    {
        private readonly IUserIdentityService _userIdentityService;
        private readonly IApplicationUserService _userService;
        public UserController(IUserIdentityService userIdentityService,
            IApplicationUserService userService)
        {
            _userIdentityService = userIdentityService;
            _userService = userService;
        }
        [HttpGet("GetAll")]
        [AllowAnonymous]
        public async Task<string> GetAll([FromQuery] UserSpecParams userSpecParams)
        {
            var users = await _userService.GetUserWithSpecification(userSpecParams);
            var serializerSettings = new JsonSerializerSettings();
            serializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();

            return JsonConvert.SerializeObject(users.ToList(), serializerSettings);
        }
    }
}
