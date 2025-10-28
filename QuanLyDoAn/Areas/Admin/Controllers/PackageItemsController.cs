using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyDoAn.Data;
using QuanLyDoAn.Models;

namespace QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PackageItemsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PackageItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/PackageItems
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.PackageItems.Include(p => p.Item).Include(p => p.Package);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Admin/PackageItems/Details/5
        public async Task<IActionResult> Details(int? packageId, int? itemId)
        {
            if (packageId == null || itemId == null)
            {
                return NotFound();
            }

            var packageItem = await _context.PackageItems
                .Include(p => p.Item)
                .Include(p => p.Package)
                .FirstOrDefaultAsync(m => m.PackageId == packageId && m.ItemId == itemId);
            if (packageItem == null)
            {
                return NotFound();
            }

            return View(packageItem);
        }

        // GET: Admin/PackageItems/Create
        public IActionResult Create()
        {
            ViewData["ItemId"] = new SelectList(_context.Items.Select(i => new
            {
                Id = i.Id,
                ItemName = $"{i.Id} - {i.Name}"
            }), "Id", "ItemName");
            ViewData["PackageId"] = new SelectList(_context.Packages.Select(i => new
            {
                Id = i.Id,
                PackageName = $"{i.Id} - {i.Name}"
            }), "Id", "PackageName");
            return View();
        }

        // POST: Admin/PackageItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PackageId,ItemId,Quantity,IndividualDiscount")] PackageItem packageItem)
        {
            if (ModelState.IsValid)
            {
                // Check if this package-item combination already exists
                var piExists = await _context.PackageItems
                    .AnyAsync(pi => pi.PackageId == packageItem.PackageId && 
                                pi.ItemId == packageItem.ItemId);

                if (piExists)
                {
                    ModelState.AddModelError("", "Sản phẩm này đã được kết nối.");
                    ViewData["ItemId"] = new SelectList(_context.Items.Where(i => i.IsActive), "Id", "Name", packageItem.ItemId);
                    ViewData["PackageId"] = new SelectList(_context.Packages.Where(p => p.IsActive), "Id", "Name", packageItem.PackageId);
                    return View(packageItem);
                }

                try
                {
                    packageItem.CreatedAt = DateTime.Now;
                    packageItem.IsActive = true;
                    _context.Add(packageItem);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "Không thể lưu thay đổi. Nếu vấn đề này tiếp tục xảy ra, hãy liên lạc Đạt");
                }
            }

            ViewData["ItemId"] = new SelectList(_context.Items.Where(i => i.IsActive), "Id", "Name", packageItem.ItemId);
            ViewData["PackageId"] = new SelectList(_context.Packages.Where(p => p.IsActive), "Id", "Name", packageItem.PackageId);
            return View(packageItem);
        }

        // GET: Admin/PackageItems/Edit/5
        public async Task<IActionResult> Edit(int? packageId, int? itemId)
        {
            if (packageId == null || itemId == null)
            {
                return NotFound();
            }

            var packageItem = await _context.PackageItems
                .FirstOrDefaultAsync(m => m.PackageId == packageId && m.ItemId == itemId);
            if (packageItem == null)
            {
                return NotFound();
            }

            ViewData["ItemId"] = new SelectList(_context.Items.Select(i => new
            {
                Id = i.Id,
                ItemName = $"{i.Id} - {i.Name}"
            }), "Id", "ItemName", packageItem.ItemId);
            ViewData["PackageId"] = new SelectList(_context.Packages.Select(i => new
            {
                Id = i.Id,
                PackageName = $"{i.Id} - {i.Name}"
            }), "Id", "PackageName", packageItem.PackageId);
            return View(packageItem);
        }

        // POST: Admin/PackageItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int packageId, int itemId, PackageItem packageItem)
        {
            if (packageId != packageItem.PackageId || itemId != packageItem.ItemId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    packageItem.ModifiedAt = DateTime.Now;
                    _context.Update(packageItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PackageItemExists(packageId, itemId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["ItemId"] = new SelectList(_context.Items.Select(i => new
            {
                Id = i.Id,
                ItemName = $"{i.Id} - {i.Name}"
            }), "Id", "ItemName", packageItem.ItemId);
            ViewData["PackageId"] = new SelectList(_context.Packages.Select(i => new
            {
                Id = i.Id,
                PackageName = $"{i.Id} - {i.Name}"
            }), "Id", "PackageName", packageItem.PackageId);
            return View(packageItem);
        }

        // GET: Admin/PackageItems/Delete/5
        public async Task<IActionResult> Delete(int? packageId, int? itemId)
        {
            if (packageId == null || itemId == null)
            {
                return NotFound();
            }

            var packageItem = await _context.PackageItems
                .Include(p => p.Item)
                .Include(p => p.Package)
                .FirstOrDefaultAsync(m => m.PackageId == packageId && m.ItemId == itemId);
            if (packageItem == null)
            {
                return NotFound();
            }

            return View(packageItem);
        }

        // POST: Admin/PackageItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int packageId, int itemId)
        {
            var packageItem = await _context.PackageItems
                .FirstOrDefaultAsync(m => m.PackageId == packageId && m.ItemId == itemId);
            if (packageItem != null)
            {
                _context.PackageItems.Remove(packageItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool PackageItemExists(int packageId, int itemId)
        {
            return _context.PackageItems.Any(e => e.PackageId == packageId && e.ItemId == itemId);
        }
    }
}
