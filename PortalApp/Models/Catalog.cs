namespace PortalApp.Models;

public class Catalog
{
   public List<Product> products =new List<Product>();

   public Catalog()
    {
        this.products.Add(new Product { Id = 1, Title = "Laptop", UnitPrice = 1000, Stock = 10 });
        this.products.Add(new Product { Id = 2, Title = "Smartphone", UnitPrice = 500, Stock = 20 });
        this.products.Add(new Product { Id = 3, Title = "Tablet", UnitPrice = 300, Stock = 15 });
    }

    public Product this[int index]
    {
        get{return products[index];}
        set{products[index] = value;}
    }

}
