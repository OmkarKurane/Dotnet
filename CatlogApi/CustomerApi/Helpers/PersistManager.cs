using CatalogApi.Entities;
using System.Text.Json;
using System.Collections.Generic;
namespace CatalogApi.Helpers;

public class PresistManager
{
    public static async Task<List<Customer>>LoadAsync(string filepath)
    {
          List<Customer>customers=new List<Customer>();
          if(File.Exists(filepath))
        {
             string json= await File.ReadAllTextAsync(filepath);
             customers=JsonSerializer.Deserialize<List<Customer>>(json);
        }
        return customers;
    }

    public static async Task<bool> DumpAsync(string filepath,List<Customer>customers)
    {
        Boolean status=false;
        try
        {
            string json= JsonSerializer.Serialize(customers,JsonSerializerOptions.Default);
            await File.WriteAllTextAsync(filepath,json);
            status=true;
        }
        catch(Exception exp)
        {
            
        }
        finally
        {
            
        }
        return status;
    }
  
}