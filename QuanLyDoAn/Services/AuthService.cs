using Microsoft.EntityFrameworkCore;
using QuanLyDoAn.Data;
using QuanLyDoAn.Models.ViewModels;
using System.Security.Cryptography;
using System.Text;

namespace QuanLyDoAn.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;

        public AuthService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ValidateLoginAsync(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email && u.IsActive == true);
            if (user == null) return false;
            return VerifyPassword(password, user.PasswordHash);
        }

        public async Task<(bool success, string[] errors)> RegisterUserAsync(RegisterViewModel model)
        {
            var errors = new List<string>();

            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
                errors.Add("Email đã tồn tại");

            if (await _context.Users.AnyAsync(u => u.Username == model.Username))
                errors.Add("Tên người dùng đã tồn tại");

            if (errors.Any())
                return (false, errors.ToArray());

            var user = new Models.User
            {
                Email = model.Email,
                Username = model.Username,
                PasswordHash = HashPassword(model.Password),
                FirstName = model.FirstName,
                LastName = model.LastName,
                PhoneNumber = model.PhoneNumber,
                Address = model.Address,
                Role = "User",
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return (true, Array.Empty<string>());
        }

        public async Task<(bool success, string[] errors, bool shouldLogout)> EditUserAsync(AccountViewModel model)
        {
            var errors = new List<string>();
            //var userId = _context.Users.FirstOrDefault(u => u.Email == model.Email)?.Id;
            bool shouldLogout = false;
            
            if (model.Id == null)
            {
                errors.Add("Không tìm thấy người dùng: Mã không hợp lệ");
                return (false, errors.ToArray(), shouldLogout);
            }

            var existingUser = await _context.Users.FindAsync(model.Id);
            if (existingUser == null)
            {
                errors.Add("Không tìm thấy người dùng: Người dùng không tồn tại");
                return (false, errors.ToArray(), shouldLogout);
            }

            // Kiểm tra email đã được đổi và có mail nào trùng chưa
            if (existingUser.Email != model.Email && await _context.Users.AnyAsync(u => u.Email == model.Email))
            {
                errors.Add("Email đã tồn tại");
            }

            // Kiểm tra user đã được đổi và có tên user nào trùng chưa
            if (existingUser.Username != model.Username && await _context.Users.AnyAsync(u => u.Username == model.Username))
            {
                errors.Add("Tên người dùng đã tồn tại");
            }

            if (errors.Any())
                return (false, errors.ToArray(), shouldLogout);

            // Cập nhật
            existingUser.Email = model.Email;
            existingUser.Username = model.Username;
            existingUser.FirstName = model.FirstName;
            existingUser.LastName = model.LastName;
            existingUser.ModifiedAt = DateTime.Now;
            existingUser.PhoneNumber = model.PhoneNumber;
            existingUser.Address = model.Address;

            // Chỉ cập nhật mk khi được nhập
            if (!string.IsNullOrEmpty(model.Password))
            {
                existingUser.PasswordHash = HashPassword(model.Password);
                shouldLogout = true; // Set logout flag when password is changed
            }

            _context.Update(existingUser);
            await _context.SaveChangesAsync();

            return (true, Array.Empty<string>(), shouldLogout);
        }


        public string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        public bool VerifyPassword(string password, string hash)
        {
            return HashPassword(password) == hash;
        }
    }
}