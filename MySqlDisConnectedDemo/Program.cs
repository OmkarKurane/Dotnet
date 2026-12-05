
using Transflower;
using Disconnected.Models;

public class Program
{
    public static void Main(string[] args)
    {
        DBDisconnectedDataAccess db = new DBDisconnectedDataAccess();

        // GET ALL
        db.GetAllProducts();
        Console.WriteLine("--------------------------");

        //INSERT
        Products product = new Products();
        product.ProductName = "Monitor";
        product.Description = "Dell Led Monitor";
        product.Price = 15000;
        product.Stock = 14;
        db.InsertProduct(product);
         Console.WriteLine("--------------------------");


        // UPDATE
        // Products updateProduct = new Products();
        // updateProduct.ProductId = 58;
        // updateProduct.ProductName = "Gamming Laptop";
        // updateProduct.Description = "LG Laptop";
        // updateProduct.Price = 75000;
        // updateProduct.Stock = 27;
        // db.UpdateProduct(updateProduct);
        //  Console.WriteLine("--------------------------");


        // DELETE
        // Products deleteProduct = new Products();
        // deleteProduct.ProductId = 58;
        // db.DeleteProduct(deleteProduct);
        // Console.WriteLine("--------------------------");
        // db.GetAllProducts();
    }
}
