using Microsoft.AspNetCore.Mvc;
using U1_W2_D5_Epick_Weekly_Project_Back.ProductRepository;
using U1_W2_D5_Epick_Weekly_Project_Back.Models;

namespace U1_W2_D5_Epick_Weekly_Project_Back.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            var products = ProductsRepository.Products;
            return View(products);
        }

        [HttpGet]
        public IActionResult Dettagli(string id)
        {
            var product = ProductsRepository.Products
                .Find(x => x.Id.ToString() == id);

            if (product == null)
                return NotFound();

            return View(product);
        }
    }
}
