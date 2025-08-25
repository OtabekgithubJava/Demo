using Microsoft.AspNet.Http;

namespace UserClaims.Domain.DTOs;

public class ProductDTO
{
    public string Name { get; set; }
    public int Price { get; set; } = 0;
    public IFormFile Photo { get; set; }
}