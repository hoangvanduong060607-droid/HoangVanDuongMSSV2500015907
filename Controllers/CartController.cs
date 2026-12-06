using Microsoft.AspNetCore.Mvc;
using VietLegacy.Helpers;
using VietLegacy.Models;
using VietLegacy.ViewModels;

namespace VietLegacy.Controllers
{
    public class CartController : Controller
    {
        private const string CartKey = "Cart";
        private readonly DbVietLegacyContext _context;

        public CartController(DbVietLegacyContext context)
        {
            _context = context;
        }

        private List<CartItem> GetCart()
        {
            return HttpContext.Session.GetObject<List<CartItem>>(CartKey) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetObject(CartKey, cart);
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View("Giohang", GetCart());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int id, string? size = null, int quantity = 1, string? returnUrl = null)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            if (quantity < 1) quantity = 1;

            // Sản phẩm có size thì bắt buộc chọn đúng một size trong danh sách
            var sizes = (product.Sizes ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            size = (size ?? string.Empty).Trim();

            if (sizes.Length > 0)
            {
                if (!sizes.Contains(size, StringComparer.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Chitiet", "Home", new { id });
                }
            }
            else
            {
                size = string.Empty;
            }

            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id && c.Size == size);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name ?? string.Empty,
                    Image = product.Image ?? string.Empty,
                    Size = size,
                    Price = product.Price ?? 0,
                    Quantity = quantity
                });
            }
            else
            {
                item.Quantity += quantity;
            }

            SaveCart(cart);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(int id, string? size, int quantity)
        {
            size ??= string.Empty;
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id && c.Size == size);

            if (item != null)
            {
                if (quantity < 1)
                    cart.Remove(item);
                else
                    item.Quantity = quantity;

                SaveCart(cart);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id, string? size)
        {
            size ??= string.Empty;
            var cart = GetCart();
            cart.RemoveAll(c => c.ProductId == id && c.Size == size);
            SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            SaveCart(new List<CartItem>());
            return RedirectToAction(nameof(Index));
        }
    }
}