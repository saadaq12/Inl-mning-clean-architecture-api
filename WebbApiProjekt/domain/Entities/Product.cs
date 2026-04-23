namespace domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    
    // Kopplingen (Foreign Key)
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}