using BusinessLogic.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebMarket.Controllers
{
    public class CatalogController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public CatalogController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Catalog()
        {
            var products = await _productService.GetAllProducts();
            ViewBag.Categories = await _categoryService.GetAllAsync();

            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetProductDetailsAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        public async Task<IActionResult> FilterByCategory(int id)
        {
            var filteredProducts = await _categoryService.GetProductsByCategoryAsync(id);
            ViewBag.Categories = await _categoryService.GetAllAsync();
            return View("Catalog", filteredProducts);
        }

        public async Task<IActionResult> SelectByFilter(string filter)
        {
            var filteredProducts = await _productService.SelectByFilter(filter);
            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.CurrentFilter = filter;
            return View("Catalog", filteredProducts);
        }
    }
}
