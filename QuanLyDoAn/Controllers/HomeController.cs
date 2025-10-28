using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDoAn.Data;
using QuanLyDoAn.Models;
using QuanLyDoAn.Models.ViewModels;
using System.Diagnostics;

namespace QuanLyDoAn.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _context.Items.Where(i => i.IsActive).ToListAsync();
            var packages = await _context.Packages
                .Where(p => p.IsActive)
                .Include(p => p.PackageItems)
                .ThenInclude(pi => pi.Item)
                .ToListAsync();

            var viewModel = new HomeViewModel
            {
                Items = items,
                Packages = packages.Select(p => new PackageWithItems
                {
                    Package = p,
                    Items = p.PackageItems.Select(pi => (pi.Item, pi.Quantity, pi.IndividualDiscount)).ToList()
                }).ToList()
            };

            return View(viewModel);
        }

        public IActionResult About()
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
