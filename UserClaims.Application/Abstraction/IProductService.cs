using UserClaims.Domain.DTOs;
using UserClaims.Domain.Models;

namespace UserClaims.Application.Abstraction;

public interface IProductService
{
    public Task<string> Create(Guid id, ProductDTO model);
    public Task<string> Delete(Guid id);
    public Task<List<Product>> GetAll();
}