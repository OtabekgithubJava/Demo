using Microsoft.EntityFrameworkCore;
using UserClaims.Application.Abstraction;
using UserClaims.Domain.DTOs;
using UserClaims.Domain.Models;
using UserClaims.Infrastructure.Persistance;

namespace UserClaims.Application.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _db;

    public UserService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<string> Create(UserDTO model)
    {
        var newUser = new User
        {
            Fullname = model.Fullname,
            Email = model.Email,
            Password = BCrypt.Net.BCrypt.EnhancedHashPassword(model.Password)
        };

        await _db.Users.AddAsync(newUser);
        await _db.SaveChangesAsync();

        return "User Created Successfully!";
    }

    public async Task<string> Delete(Guid id)
    {
        var user = await _db.Users.FindAsync(id);

        if (user == null)
        {
            return null;
        }

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();

        return "User Deleted Successfully";
    }

    public async Task<List<User>> GetAll()
    {
        return await _db.Users
            .Include(u => u.Products)
            .ToListAsync();
    }
}