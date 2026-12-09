using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using SkyBookWeb.Application.Interfaces;
using SkyBookWeb.Core.Specifications;
using SkyBookWeb.Utilty;
using SkyBookWeb.Application.Implements;
using SkyBookWeb.Infrastructure.Services;

namespace SkyBookWeb.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Constant.RoleAdmin)]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IUserIdentityService _userIdentityService;
        public OrderController(IOrderService orderService, IUserIdentityService userIdentityService)
        {
            _orderService = orderService;
            _userIdentityService = userIdentityService;
        }
        [HttpGet("GetAll")]
        [AllowAnonymous]
        public async Task<string> GetAll([FromQuery] OrderSpecParams orderSpecParams)
        {
            var userId = _userIdentityService.GetUserId();

            orderSpecParams.IncludeUser = true;
            orderSpecParams.IncludeDetails = true;
            
            if(!User.IsInRole(Utilty.Constant.RoleAdmin))
            {
                orderSpecParams.UserId = userId;
            }

            var products = await _orderService.GetAllOrderAsync(orderSpecParams);
            var serializerSettings = new JsonSerializerSettings();
            serializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();

            return JsonConvert.SerializeObject(products.ToList(), serializerSettings);
        }
    }
}
