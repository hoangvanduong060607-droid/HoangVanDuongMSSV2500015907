using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using VietLegacy.Models;

namespace VietLegacy.Controllers
{
    public class HomeController : Controller
    {
       
            private readonly DbVietLegacyContext _context;

            public HomeController(DbVietLegacyContext context)
            {
                _context = context;
            }

            public IActionResult Index()
            {
                List<Product> products = _context.Products.ToList();
                return View(products);
            }
        
        public IActionResult Trangchu()
        {
            List<Product> products = _context.Products.OrderByDescending(p =>p.Id).ToList();
            return View(products);
        }
        public IActionResult Chitiet(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        public IActionResult Nam()
        {
            List<Product> products = _context.Products
                .Where(p => p.Category == "Nam")
                .ToList();
            return View(products);
        }

        public IActionResult Nu()
        {
            List<Product> products = _context.Products
                .Where(p => p.Category == "Nữ")
                .ToList();
            return View(products);
        }

        public IActionResult Phukien()
        {
            List<Product> products = _context.Products
                .Where(p => p.Category == "Phụ kiện")
                .ToList();
            return View(products);
        }
        public IActionResult GioHang()
        {
            return RedirectToAction("Index", "Cart");
        }
        public IActionResult Admin()
        {
            return View("Admin");
        }

        public IActionResult DangNhap()
        {
            return View("DangNhap");
        }
        public IActionResult DangKy()
        {
            return View("DangKy");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
