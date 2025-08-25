namespace UserClaims.Domain.Models;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Fullname { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }

    public List<Product> Products { get; set; } = new List<Product>();
    public string PhotoPath { get; set; }
}