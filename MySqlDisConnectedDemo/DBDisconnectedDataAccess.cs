
namespace Transflower;
using Disconnected.Models;
using MySql.Data.MySqlClient;
using System.Data;

public class DBDisconnectedDataAccess
{
    private string connectionString = "Server=localhost;Port=3306;Database=product;User=root;Password=password;";

    private MySqlDataAdapter GetDataAdapter(MySqlConnection connection)
    {
        string selectSql = "SELECT * FROM products";
        MySqlDataAdapter adapter = new MySqlDataAdapter(selectSql, connection);
        MySqlCommandBuilder builder = new MySqlCommandBuilder(adapter);
        return adapter;
    }

    // 1. GET ALL PRODUCTS
    public void GetAllProducts()
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                MySqlDataAdapter adapter = GetDataAdapter(connection);
                DataSet ds = new DataSet();
                adapter.Fill(ds, "Products");
                foreach (DataRow row in ds.Tables["Products"].Rows)
                {
                    Console.WriteLine($"ID: {row["product_id"]}, Name: {row["product_name"]}, Description: {row["description"]}, Price: {row["price"]}, Stock: {row["stock"]}");
                }
                Console.WriteLine("Total Products: " + ds.Tables["Products"].Rows.Count);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    // 2. INSERT PRODUCT
    public void InsertProduct(Products product)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                MySqlDataAdapter adapter = GetDataAdapter(connection);
                DataSet ds = new DataSet();
                adapter.Fill(ds, "Products");
                DataTable table = ds.Tables["Products"];
                DataRow row = table.NewRow();
                row["product_name"] = product.ProductName;
                row["description"] = product.Description;
                row["price"] = product.Price;
                row["stock"] = product.Stock;
                table.Rows.Add(row);
                adapter.Update(ds, "Products");
                Console.WriteLine("Product Inserted Successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    // 3. UPDATE PRODUCT
    public void UpdateProduct(Products product)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                MySqlDataAdapter adapter = GetDataAdapter(connection);
                DataSet ds = new DataSet();
                adapter.Fill(ds, "Products");
                DataTable table = ds.Tables["Products"];
                DataRow[] rows = table.Select("product_id = " + product.ProductId);
                if (rows.Length > 0)
                {
                    rows[0]["product_name"] = product.ProductName;
                    rows[0]["description"] = product.Description;
                    rows[0]["price"] = product.Price;
                    rows[0]["stock"] = product.Stock;
                    adapter.Update(ds, "Products");
                    Console.WriteLine("Product Updated Successfully!");
                }
                else
                {
                    Console.WriteLine("Product Not Found!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    // 4. DELETE PRODUCT
    public void DeleteProduct(Products product)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                MySqlDataAdapter adapter = GetDataAdapter(connection);
                DataSet ds = new DataSet();
                adapter.Fill(ds, "Products");
                DataTable table = ds.Tables["Products"];
                DataRow[] rows = table.Select("product_id = " + product.ProductId);
                if (rows.Length > 0)
                {
                    rows[0].Delete();
                    adapter.Update(ds, "Products");
                    Console.WriteLine("Product Deleted Successfully!");
                }
                else
                {
                    Console.WriteLine("Product Not Found!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
