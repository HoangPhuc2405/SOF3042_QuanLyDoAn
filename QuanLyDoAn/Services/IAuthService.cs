namespace QuanLyDoAn.Services
{
    public interface IAuthService
    {
        Task<bool> ValidateLoginAsync(string email, string password);
        Task<(bool success, string[] errors)> RegisterUserAsync(Models.ViewModels.RegisterViewModel model);
        Task<(bool success, string[] errors, bool shouldLogout)> EditUserAsync(Models.ViewModels.AccountViewModel model);
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
    }
}