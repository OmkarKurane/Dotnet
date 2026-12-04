using Transflower;
using Transflower.Models;

public class Program
{
    public static void Main(string[] args)
    {
        ConnectedDBManager dBManager = new ConnectedDBManager();

        dBManager.GetAll();

        // Products product = new Products();
        // product.ProductName = "headphone";
        // product.Description = "samsung";
        // product.Price = 15000;
        // product.Stock = 140;
        // dBManager.Insert(product);

        // Products updateProduct = new Products();
        // updateProduct.ProductId = 57;
        // updateProduct.ProductName = "Watch";
        // updateProduct.Description = "Rolex";
        // updateProduct.Price=150000;
        // updateProduct.Stock = 24;
        // dBManager.Update(updateProduct);

        Products deleteProduct = new Products();
        deleteProduct.ProductId = 57;
        dBManager.Delete(deleteProduct);
    }
}