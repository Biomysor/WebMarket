using BusinessLogic.Entities;
using BusinessLogic.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace WebMarket.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IUserService _userService;

        public OrderController(IOrderService orderService, IUserService userService)
        {
            _orderService = orderService;
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> MakeOrder(int[] productIds, int[] quantities)
        {
            string[] source = { "Онлайн платіж кратою", "Оплата при отриманні" };
            ViewBag.SelectItems = new SelectList(source, source[1]);
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return RedirectToAction("SignIn", "Auth");

            int userId = int.Parse(userIdClaim);
            var user = await _userService.GetUserByIdAsync(userId);

            if (user == null)
            {
                ModelState.AddModelError("", "Щось пішло не так!");
            }

            var order = new Order
            {
                UserId = userId,
                User = user
            };

            ViewData["ProductIds"] = productIds;
            ViewData["Quantities"] = quantities;

            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> AddOrder(Order order, int[] productIds, int[] quantities)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return RedirectToAction("SignIn", "Auth");

            int userId = int.Parse(userIdClaim);

            await _orderService.CreateOrderAsync(order, productIds, quantities, userId);

            return RedirectToAction("Index", "Cart");
        }

        public async Task<IActionResult> Details()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return RedirectToAction("SignIn", "Auth");

            int userId = int.Parse(userIdClaim);

            var orders = await _orderService.GetUserOrdersAsync(userId);

            return View(orders);
        }
    }
}
