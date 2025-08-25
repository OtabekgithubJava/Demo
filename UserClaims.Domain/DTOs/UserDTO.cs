using Microsoft.AspNet.Http;

namespace UserClaims.Domain.DTOs;

public class UserDTO
{
    public string Fullname { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public IFormFile Photo { get; set; }
}