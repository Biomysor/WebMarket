using BusinessLogic.Entities;
using BusinessLogic.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebMarket.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);
            var cartProducts = await _cartService.GetProductsFromCartAsync(userId);
            return View(cartProducts);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddToCart(int productId)
        {

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);

            var cartItem = new ShoppingCart
            {
                ProductId = productId,
                UserId = userId,
                Quantity = 1,
                AddedAt = DateTime.UtcNow
            };

            var added = await _cartService.AddToCartAsync(cartItem);

            if (added)
                return RedirectToAction("Index", "Cart");

            return BadRequest("Не вдалося додати товар до кошика.");
        }
    }
}
