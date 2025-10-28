using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDoAn.Data;
using QuanLyDoAn.Models.ViewModels;
using System.Security.Claims;

namespace QuanLyDoAn.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
    
        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }
    
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var cart = await _context.Carts
                .Include(c => c.CartItems).ThenInclude(ci => ci.Item)
                .Include(c => c.CartPackages).ThenInclude(cp => cp.Package)
                    .ThenInclude(p => p.PackageItems).ThenInclude(pi => pi.Item)
                .FirstOrDefaultAsync(c => c.UserId == userId);
    
            if (cart == null)
                return View(new CartViewModel { Items = new List<CartItemViewModel>(), Packages = new List<CartPackageViewModel>() });
    
            var viewModel = new CartViewModel
            {
                Items = cart.CartItems.Select(ci => new CartItemViewModel
                {
                    ItemId = ci.ItemId,
                    Name = ci.Item.Name,
                    Price = ci.Item.BasePrice,
                    Quantity = ci.Quantity
                }).ToList(),
    
                Packages = cart.CartPackages.Select(cp => new CartPackageViewModel
                {
                    PackageId = cp.PackageId,
                    Name = cp.Package.Name,
                    Quantity = cp.Quantity,
                    DiscountPercentage = cp.Package.DiscountPercentage,
                    Items = cp.Package.PackageItems.Select(pi => new CartPackageItemViewModel
                    {
                        Name = pi.Item.Name,
                        Price = pi.Item.BasePrice,
                        Quantity = pi.Quantity,
                        IndividualDiscount = pi.IndividualDiscount
                    }).ToList()
                }).ToList()
            };
    
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int itemId, int quantity, bool isPackage)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
                return Json(new { success = false });

            if (isPackage)
            {
                var cartPackage = await _context.CartPackages
                    .FirstOrDefaultAsync(cp => cp.CartId == cart.Id && cp.PackageId == itemId);
                if (cartPackage != null)
                {
                    if (quantity <= 0)
                        _context.CartPackages.Remove(cartPackage);
                    else
                        cartPackage.Quantity = quantity;
                }
            }
            else
            {
                var cartItem = await _context.CartItems
                    .FirstOrDefaultAsync(ci => ci.CartId == cart.Id && ci.ItemId == itemId);
                if (cartItem != null)
                {
                    if (quantity <= 0)
                        _context.CartItems.Remove(cartItem);
                    else
                        cartItem.Quantity = quantity;
                }
            }

            await _context.SaveChangesAsync();
            // return Json(new { success = true });
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var cart = await _context.Carts
                .Include(c => c.CartItems).ThenInclude(ci => ci.Item)
                .Include(c => c.CartPackages).ThenInclude(cp => cp.Package)
                    .ThenInclude(p => p.PackageItems).ThenInclude(pi => pi.Item)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || (!cart.CartItems.Any() && !cart.CartPackages.Any()))
            {
                TempData["Error"] = "Giỏ của bạn đang trống!";
                return RedirectToAction(nameof(Index));
            }

            // Create new order
            var order = new Models.Order
            {
                UserId = userId,
                CreatedAt = DateTime.Now,
                IsActive = true,
                Status = "Chờ xử lý"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Add order items
            foreach (var cartItem in cart.CartItems)
            {
                var orderItem = new Models.OrderItem
                {
                    OrderId = order.Id,
                    ItemId = cartItem.ItemId,
                    Quantity = cartItem.Quantity,
                    PriceAtTime = cartItem.Item.BasePrice,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };
                _context.OrderItems.Add(orderItem);
            }

            // Add order packages
            foreach (var cartPackage in cart.CartPackages)
            {
                var orderPackage = new Models.OrderPackage
                {
                    OrderId = order.Id,
                    PackageId = cartPackage.PackageId,
                    Quantity = cartPackage.Quantity,
                    PriceAtTime = cartPackage.Package.PackageItems.Sum(items => items.Item.BasePrice),
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };
                _context.OrderPackages.Add(orderPackage);
            }

            // Clear cart
            _context.CartItems.RemoveRange(cart.CartItems);
            _context.CartPackages.RemoveRange(cart.CartPackages);
    
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã đặt thành công!";
            return RedirectToAction("Orders", "Account");
        }

        [HttpPost]
        public async Task<IActionResult> Add(int itemId, bool isPackage)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            // Get or create cart
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId == userId);
            if (cart == null)
            {
                cart = new Models.Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            if (isPackage)
            {
                var existingPackage = await _context.CartPackages
                    .FirstOrDefaultAsync(cp => cp.CartId == cart.Id && cp.PackageId == itemId);

                if (existingPackage != null)
                {
                    existingPackage.Quantity += 1;
                }
                else
                {
                    _context.CartPackages.Add(new Models.CartPackage
                    {
                        CartId = cart.Id,
                        PackageId = itemId,
                        Quantity = 1,
                        CreatedAt = DateTime.Now,
                        IsActive = true
                    });
                }
            }
            else
            {
                var existingItem = await _context.CartItems
                    .FirstOrDefaultAsync(ci => ci.CartId == cart.Id && ci.ItemId == itemId);

                if (existingItem != null)
                {
                    existingItem.Quantity += 1;
                }
                else
                {
                    _context.CartItems.Add(new Models.CartItem
                    {
                        CartId = cart.Id,
                        ItemId = itemId,
                        Quantity = 1,
                        CreatedAt = DateTime.Now,
                        IsActive = true
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã thêm sản phẩm vào giỏ!";
            return RedirectToAction(nameof(Index));
            // RedirectToAction("Index");
        }
    }
}