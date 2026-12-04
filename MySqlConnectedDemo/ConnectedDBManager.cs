
namespace Transflower;

using Transflower.Models;
using MySql.Data.MySqlClient;

public class ConnectedDBManager
{
    string connectionString = "Server=localhost;Port=3306;Database=product;User=root;Password=password;";

    public List<Products> GetAll()
    {
        List<Products> products = new List<Products>();
        MySqlConnection connection = new MySqlConnection();
        connection.ConnectionString = connectionString;
        try
        {
            connection.Open();
            string selectSql = "SELECT * FROM products";
            MySqlCommand selectCommand = new MySqlCommand();
            selectCommand.Connection = connection;
            selectCommand.CommandText = selectSql;
            MySqlDataReader reader = selectCommand.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"ID: {reader["product_id"]}, Name: {reader["product_name"]}, Description: {reader["description"]}, Price: {reader["price"]}, Stock: {reader["stock"]}");
            }
            reader.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            connection.Close();
            Console.WriteLine("Connection Closed!");
        }

        return products;
    }

    public bool Insert(Products product)
    {
        bool status=false;
        MySqlConnection connection = new MySqlConnection();
        connection.ConnectionString = connectionString;
        try
        {
            connection.Open();
            Console.WriteLine("Connected to MySQL!");
            string insertSql = "INSERT INTO products (product_name, description, price, stock) VALUES (@product_name, @description, @price, @stock)";
            MySqlCommand insertCommand = new MySqlCommand();
            insertCommand.Connection = connection;
            insertCommand.CommandText = insertSql;
            insertCommand.Parameters.AddWithValue("@product_name", product.ProductName);
            insertCommand.Parameters.AddWithValue("@description", product.Description);
            insertCommand.Parameters.AddWithValue("@price", product.Price);
            insertCommand.Parameters.AddWithValue("@stock", product.Stock);
            insertCommand.ExecuteNonQuery();
            Console.WriteLine("Data Inserted!");
            status=true;
        }

        catch (Exception ex)
        {
            
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            connection.Close();
            Console.WriteLine("Connection Closed!");
        }
        return status;
    }

    public bool Update(Products product)
    {
        bool status=false;
        MySqlConnection connection = new MySqlConnection();
        connection.ConnectionString = connectionString;
        try
        {
            connection.Open();
            Console.WriteLine("Connected to MySQL!");
            string updateSql = "UPDATE products SET product_name = @product_name, description = @description, price = @price, stock = @stock WHERE product_id = @product_id";
            MySqlCommand updateCommand = new MySqlCommand();
            updateCommand.Connection = connection;
            updateCommand.CommandText = updateSql;
            updateCommand.Parameters.AddWithValue("@product_id", product.ProductId);
            updateCommand.Parameters.AddWithValue("@product_name", product.ProductName);
            updateCommand.Parameters.AddWithValue("@description", product.Description);
            updateCommand.Parameters.AddWithValue("@price", product.Price);
            updateCommand.Parameters.AddWithValue("@stock", product.Stock);
    
            updateCommand.ExecuteNonQuery();
            Console.WriteLine("Data Updated!");
            status= true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            
            connection.Close();
            Console.WriteLine("Connection Closed!");
        }
        return status;
    }

    public bool Delete(Products product)
    {
        bool status=false;
        MySqlConnection connection = new MySqlConnection();
        connection.ConnectionString = connectionString;
        try
        {
            connection.Open();
            Console.WriteLine("Connected to MySQL!");
            string deleteSql = "DELETE FROM products WHERE product_id = @product_id";
            MySqlCommand deleteCommand = new MySqlCommand();
            deleteCommand.Connection = connection;
            deleteCommand.CommandText = deleteSql;
            deleteCommand.Parameters.AddWithValue("@product_id", product.ProductId);
            deleteCommand.ExecuteNonQuery();
            Console.WriteLine("Data Deleted!");
            status=true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            connection.Close();
            Console.WriteLine("Connection Closed!");
        }
        return false;
        
    }
}
