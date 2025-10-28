using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace QuanLyDoAn.Models
{
    public class User : BaseEntity
    {
        [Display(Name = "Tên biệt danh")]
        public string Username { get; set; } = string.Empty;

        [Display(Name = "Tên biệt danh")]
        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        [Display(Name = "Tên")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Họ")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Số điện thoại")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Display(Name = "Địa chỉ")]
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Vai trò")]
        public string Role { get; set; } = string.Empty;

        [ValidateNever]
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        [ValidateNever]
        public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();
    }
}