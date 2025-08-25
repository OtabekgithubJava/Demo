namespace UserClaims.Domain.Models;

public class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; }
    public int Price { get; set; } = 0;
    public Guid OwnerId { get; set; }
    public User Owner { get; set; }
    public string PhotoPath { get; set; }
}