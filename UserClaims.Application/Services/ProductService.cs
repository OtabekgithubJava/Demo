using Microsoft.EntityFrameworkCore;
using UserClaims.Application.Abstraction;
using UserClaims.Domain.DTOs;
using UserClaims.Domain.Models;
using UserClaims.Infrastructure.Persistance;

namespace UserClaims.Application.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _db;

    public ProductService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<string> Create(Guid id, ProductDTO model)
    {
        var newProduct = new Product
        {
            Name = model.Name,
            Price = model.Price,
            OwnerId = id
        };

        await _db.Products.AddAsync(newProduct);
        await _db.SaveChangesAsync();

        return "Product Created Successfully!";
    }

    public async Task<string> Delete(Guid id)
    {
        var product = await _db.Products.FindAsync(id);

        if (product == null)
        {
            return null;
        }

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();

        return "Product Deleted Successfully!";
    }

    public async Task<List<Product>> GetAll()
    {
        return await _db.Products
            .Include(p => p.Owner)
            .ToListAsync();
    }
}