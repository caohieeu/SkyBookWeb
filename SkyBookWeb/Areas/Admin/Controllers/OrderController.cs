using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkyBookWeb.Application.Interfaces;
using SkyBookWeb.Core.Entities;
using SkyBookWeb.Core.Specifications;
using SkyBookWeb.Utilty;

namespace SkyBookWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [BindProperty]
        public OrderHeader OrderHeader { get; set; }

        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }
        [AllowAnonymous]
        public async Task<IActionResult> Details(int orderId)
        {
            OrderSpecParams orderSpec = new OrderSpecParams
            {
                Id = orderId,
                IncludeUser = true,
                IncludeDetails = true,
            };
            OrderHeader = await _orderService.GetOrdersByIdAsync(orderSpec);
            return View(OrderHeader);
        }
        [HttpPost]
        [Authorize(Roles = Constant.RoleAdmin + "," + Constant.RoleEmployee)]
        public async Task<IActionResult> UpdateAsync()
        {
            await _orderService.UpdateAsync(OrderHeader);
            return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
        }
        [HttpPost]
        [Authorize(Roles = Constant.RoleAdmin + "," + Constant.RoleEmployee)]
        public async Task<IActionResult> UpdateStatusOrder(string status)
        {
            var order = await _orderService.GetOrdersByIdAsync(new OrderSpecParams { Id = OrderHeader.Id });

            if(order == null)
            {
                TempData["error"] = "Order not found";
                return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
            }

            string successMessage = "";
            switch(status)
            {
                case Constant.StatusInProcess:
                    await _orderService.UpdateStatus(OrderHeader.Id, status);
                    successMessage = "Order process successfully.";
                    break;
                case Constant.StatusCancelled:
                    await _orderService.UpdateStatus(OrderHeader.Id, status);
                    successMessage = "Order cacelled successfully.";
                    break;
                case Constant.StatusRefunded:
                    await _orderService.UpdateStatus(OrderHeader.Id, status);
                    successMessage = "Order refunded successfully.";
                    break;
                case Constant.StatusShipped:
                    if(string.IsNullOrEmpty(OrderHeader.Carrier) || string.IsNullOrEmpty(OrderHeader.TrackingNumber))
                    {
                        TempData["error"] = "Please provide both carrier and tracking number";
                        return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
                    }

                    await _orderService.UpdateStatus(OrderHeader.Id, status, OrderHeader.Carrier, OrderHeader.TrackingNumber);
                    successMessage = "Order shipped successfully.";
                    break;
                default:
                    TempData["error"] = "Invalid status update";
                    return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
            }
            TempData["Success"] = successMessage;
            return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
        }
    }
}
