using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkyBookWeb.Application.Interfaces;
using SkyBookWeb.Core.Entities;
using SkyBookWeb.Models.ViewModels;

namespace SkyBookWeb.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
    public class CartController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IUserIdentityService _userIdentityService;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IOrderService _orderService;
        public CartController(ILogger<HomeController> logger,
            IShoppingCartService shoppingCartService,
            IUserIdentityService userIdentityService,
            IApplicationUserService applicationUserService,
            IOrderService orderService)
        {
            _logger = logger;
            _shoppingCartService = shoppingCartService;
            _userIdentityService = userIdentityService;
            _applicationUserService = applicationUserService;
            _orderService = orderService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userIdentityService.GetUserId();
            var cartItems = await _shoppingCartService.GetUserCartItemsAsync(userId);
            var user = await _applicationUserService.GetUserByIdAsync(userId);

            ShoppingCartVM shoppingCartVM = new ShoppingCartVM
            {
                ShoppingCartList = cartItems,
                OrderHeader = new()
            };

            if (user != null && !string.IsNullOrEmpty(userId))
            {
                shoppingCartVM.OrderHeader = new OrderHeader
                {
                    ApplicationUser = user,
                    ApplicationUserId = userId,
                    PhoneNumber = user.PhoneNumber,
                    StreetAddress = user.StreetAddress,
                    City = user.City,
                    State = user.State,
                    PostalCode = user.PostalCode,
                    Name = user.Name
                };
            }

            return View(shoppingCartVM);
        }
        [HttpPost]
        public async Task<IActionResult> Index(ShoppingCartVM shoppingCartVM)
        {
            var userId = _userIdentityService.GetUserId();
            var cartItems = await _shoppingCartService.GetUserCartItemsAsync(userId);

            shoppingCartVM.OrderHeader.ApplicationUserId = userId;
            shoppingCartVM.ShoppingCartList = cartItems;
            shoppingCartVM.OrderHeader.OrderDate = DateTime.UtcNow;
            shoppingCartVM.OrderHeader.OrderTotal = shoppingCartVM.GetTotalPrice();
            shoppingCartVM.OrderHeader.OrderStatus = Utilty.Constant.StatusApproved;
            shoppingCartVM.OrderHeader.OrderDetails = shoppingCartVM.ShoppingCartList.Select(x => new OrderDetail
            {
                ProductId = x.ProductId,
                Price = x.Price,
                Count = x.Count
            }).ToList();

            //create order
            await _orderService.CreateOrderAsync(shoppingCartVM.OrderHeader);

            return RedirectToAction(nameof(OrderConfirmation), new { orderId = shoppingCartVM.OrderHeader.Id });
        }

        public IActionResult OrderConfirmation(int orderId)
        {
            return View(orderId);
        }

        public async Task<IActionResult> Plus(int cartId)   
        {
            var cart = await _shoppingCartService.GetCartByIdAsync(cartId);

            if(cart != null)
            {
                cart.Count++;
                await _shoppingCartService.UpdateCartAsync(cart);
            }

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Minus(int cartId)
        {
            var cart = await _shoppingCartService.GetCartByIdAsync(cartId);

            if (cart != null)
            {
                cart.Count--;
                await _shoppingCartService.UpdateCartAsync(cart);
            }

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Remove(int cartId)
        {
            var cart = await _shoppingCartService.GetCartByIdAsync(cartId);

            if (cartId != 0)
            {
                cart.Count = 0;
                await _shoppingCartService.UpdateCartAsync(cart);
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Update(int cartId, int count)
        {
            var cart = await _shoppingCartService.GetCartByIdAsync(cartId);
            if(cart == null)
            {
                return NotFound();
            }

            await _shoppingCartService.UpdateCartAsync(cart);

            return RedirectToAction(nameof(Index));
        }
    }
}
