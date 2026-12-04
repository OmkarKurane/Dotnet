namespace Transflower;
using MySql.Data.MySqlClient;
using System.Data;



public class DBDisconnectedDataAccess
{
    string connectionString = "Server=localhost;Port=3306;Database=product;User=root;Password=password;";

    
    public void GetAllProducts()
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                string selectSql = "SELECT * FROM products";
                MySqlDataAdapter da = new MySqlDataAdapter(selectSql, connection);
                DataSet ds = new DataSet();
                da.Fill(ds);

                Console.WriteLine("\nProduct Details:");
                Console.WriteLine("----------------------------");
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    Console.WriteLine("Product ID: " + row["product_id"]);
                    Console.WriteLine("Product Name: " + row["product_name"]);
                    Console.WriteLine("Description: " + row["description"]);
                    Console.WriteLine("----------------------------");
                }

                Console.WriteLine("Total Products: " + ds.Tables[0].Rows.Count);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    // 2. INSERT - Add Product
    public void InsertProduct(int id, string name, string description)
    {
        
    }

    // 3. UPDATE - Update Product
    public void UpdateProduct(int id, string name, string description)
    {
         
    }

    // 4. DELETE - Delete Product
    public void DeleteProduct(int id)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                string deleteSql = "DELETE FROM products WHERE product_id=@id";

                MySqlDataAdapter da = new MySqlDataAdapter();

                da.DeleteCommand = new MySqlCommand(deleteSql, connection);

                da.DeleteCommand.Parameters.AddWithValue("@id", id);

                connection.Open();

                int result = da.DeleteCommand.ExecuteNonQuery();

                Console.WriteLine(result > 0 ? "Product Deleted Successfully!" : "Product Not Found");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}




    
 