using BusinessLogic.Entities;
using BusinessLogic.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize]
public class ReviewController : Controller
{
    private readonly IReviewService _reviewService;


    public ReviewController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpPost]
    public async Task<IActionResult> AddReview(ReviewCreateModel model)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction("Details", "Catalog", new { id = model.ProductId });
        }

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null)
            return RedirectToAction("SignIn", "Auth");

        int userId = int.Parse(userIdClaim);

        await _reviewService.AddReviewAsync(new Review
        {
            ProductId = model.ProductId,
            UserId = userId,
            Review1 = model.ReviewText,
            Rating = model.Rating,
            CreatedAt = DateTime.Now
        });

        return RedirectToAction("Details", "Catalog", new { id = model.ProductId });
    }
}

