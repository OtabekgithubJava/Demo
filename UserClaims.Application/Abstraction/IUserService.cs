using UserClaims.Domain.DTOs;
using UserClaims.Domain.Models;

namespace UserClaims.Application.Abstraction;

public interface IUserService
{
    public Task<string> Create(UserDTO model);
    public Task<string> Delete(Guid id);
    public Task<List<User>> GetAll();
}