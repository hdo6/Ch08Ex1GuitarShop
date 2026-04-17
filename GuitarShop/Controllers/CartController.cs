using Microsoft.AspNetCore.Mvc;

namespace GuitarShop.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Add(string id)
        {
            // Step: Delete the ViewBag.ProductSlug statement
            // Removed: ViewBag.ProductSlug = id;

            // Step: Set TempData message for product added to cart
            TempData["message"] = $"Product has been added to your cart!";

            // Step: Update return statement to redirect to Product controller's List action
            return RedirectToAction("List", "Product");
        }
    }
}