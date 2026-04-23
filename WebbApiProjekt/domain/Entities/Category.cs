namespace domain.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    // Relation: En kategori har många produkter
    public List<Product> Products { get; set; } = new();
}