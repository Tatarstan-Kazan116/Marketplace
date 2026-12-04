namespace MarketplaceAPI.Models.DTO
{
    public class LoginDto { public string Login { get; set; } public string Password { get; set; } }
    public class RegisterDto { public string Login { get; set; } public string Password { get; set; } public string ConfirmPassword { get; set; } }
    public class UserResponseDto { public int Id { get; set; } public string Login { get; set; } public string Role { get; set; } public string Token { get; set; } }
}