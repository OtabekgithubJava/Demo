using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserClaims.Application.Abstraction;
using UserClaims.Application.Services;
using UserClaims.Domain.DTOs;
using UserClaims.Infrastructure.Persistance;

namespace UserClaims.API.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class LoginController : Controller
{
    private readonly JwtService _service;
    private readonly ApplicationDbContext _db;

    public LoginController(JwtService service, IUserService userService, ApplicationDbContext db)
    {
        _service = service;
        _db = db;
    }


    [HttpPost]
    public async Task<ActionResult<string>> Login([FromForm] LoginDTO model)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == model.Email);


        if (user == null)
        {
            return BadRequest("Not Found!");
        }

        var result = BCrypt.Net.BCrypt.EnhancedVerify(model.Password, user.Password);

        if (result == false)
        {
            return BadRequest("Parol xato!");
        }

        var newIdentityUser = new IdentityUser
        {
            Email = user.Email,
            PasswordHash = user.Password,
            Id = Convert.ToString(user.Id) ?? string.Empty,
            UserName = user.Fullname
        };

        return _service.GenerateToken(newIdentityUser);
    }
}