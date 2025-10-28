using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using QuanLyDoAn.Data;
using QuanLyDoAn.Models;
using QuanLyDoAn.Models.ViewModels;
using QuanLyDoAn.Services;

namespace QuanLyDoAn.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ApplicationDbContext _context;

        public AccountController(IAuthService authService, ApplicationDbContext context)
        {
            _authService = authService;
            _context = context;
        }

        // GET: Account
        public async Task<IActionResult> Index()
        {
            //return View();
            return NotFound();
        }

        public async Task<IActionResult> Orders()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var orders = await _context.Orders
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Item)
                .Include(o => o.OrderPackages).ThenInclude(op => op.Package)
                    .ThenInclude(p => p.PackageItems).ThenInclude(pi => pi.Item)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return View(orders);
        }

        // GET: Account/Edit
        public async Task<IActionResult> Edit()
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id))
            {
                return NotFound();
            }

            var userContext = await _context.Users.FindAsync(id);
            if (userContext == null)
            {
                return NotFound();
            }
            AccountViewModel userModel = new AccountViewModel
            {
                Username = userContext.Username,
                Email = userContext.Email,
                FirstName = userContext.FirstName,
                LastName = userContext.LastName,
                PhoneNumber = userContext.PhoneNumber,
                Address = userContext.Address,
            };
            return View(userModel);
        }

        // POST: Admin/Users/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AccountViewModel model)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id))
            {
                return NotFound();
            }

            model.Id = id;

            // Gỡ kiểm tra mật khẩu nếu không cần đổi (trống)
            if (string.IsNullOrEmpty(model.Password))
            {
                ModelState.Remove("Password");
                ModelState.Remove("ConfirmPassword");
            }

            // Kiểm tra mọi trường hợp lệ
            if (!ModelState.IsValid)
                return View(model);

            var (success, errors, shouldLogout) = await _authService.EditUserAsync(model);
            if (!success)
            {
                foreach (var error in errors)
                    ModelState.AddModelError("", error);
                return View(model);
            }

            if (shouldLogout)
            {
                await HttpContext.SignOutAsync();
                return RedirectToAction("Login", "Auth");
            }

            return RedirectToAction("Index", "Home");
        }

        //// GET: Admin/Users/Delete/5
        //public async Task<IActionResult> Delete(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var user = await _context.Users
        //        .FirstOrDefaultAsync(m => m.Id == id);
        //    if (user == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(user);
        //}

        //// POST: Account/Delete
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(int id)
        //{
        //    var user = await _context.Users.FindAsync(id);
        //    if (user != null)
        //    {
        //        _context.Users.Remove(user);
        //    }

        //    await _context.SaveChangesAsync();
        //    return RedirectToAction(nameof(Index));
        //}

        //private bool UserExists(int id)
        //{
        //    return _context.Users.Any(e => e.Id == id);
        //}
    }
}
