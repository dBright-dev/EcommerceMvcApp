using EcommerceMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EcommerceMvcApp.Controllers
{
    public class HomeController : Controller
    {
        public readonly StoreService _store;
        public HomeController(StoreService store) => _store = store;

        // 1. List Products
        public IActionResult Index() => View(_store.Products);

        // 2. Add Product to Cart (Input handling)
        public IActionResult AddToCart(int id)
        {
            var product = _store.Products.Find(p => p.Id == id);
            if (product != null)
            {
                var item = _store.Cart.Find(c => c.Product.Id == id);
                if (item != null) item.Quantity++;
                else _store.Cart.Add(new CartItem { Product = product, Quantity = 1 });
            }
            return RedirectToAction("Index");
        }

        // 3. View Cart
        public IActionResult Cart()
        {
            var model = new CartViewModel { Items = _store.Cart };
            return View(model);
        }

        // 4. Checkout
        public IActionResult Checkout()
        {
            _store.Cart.Clear();
            return View(); // Shows a success page
        }
    }
}
