using Microsoft.EntityFrameworkCore;

namespace WepApiFirstProject.Entities;

[Index(nameof(Name), IsUnique = true)]

public class Product
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; }

    public string Name { get; set; }
    public decimal Price { get; set; }
}
