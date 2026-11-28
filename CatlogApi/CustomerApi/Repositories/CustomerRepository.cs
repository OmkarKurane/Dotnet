using CatalogApi.Helpers;
using CatalogApi.Entities;
namespace CatalogApi.Repositories;

public class CustomerRepository:ICustomerRepository
{
    string filepath = @"F:\TAP\dotnet\TryOut\CatlogApi\CustomerApi\Data\customers.json";

    public async Task<List<Customer>> GetAllAsync(CancellationToken cancellationToken)
    {
        List<Customer> allCustomers = await PresistManager.LoadAsync(filepath);
        return allCustomers;
    }

    public async Task<Customer> GetByIdAsync(int id,CancellationToken cancellationToken)
    {
        List<Customer> allCustomers = await GetAllAsync(cancellationToken);
        Customer theCustomer = null;

        for (int i = 0; i < allCustomers.Count; i++)
        {
            if (allCustomers[i].CustomerId == id)
            {
                theCustomer = allCustomers[i];
                return theCustomer;
            }
        }
        return theCustomer;

    }

    public async Task <bool> CreateAsync(Customer theCustomer,CancellationToken cancellationToken)
    {
        bool status = false;
        List<Customer> allCustomer = await GetAllAsync(cancellationToken);
        allCustomer.Add(theCustomer);
        PresistManager.DumpAsync(filepath, allCustomer);
        status = true;
        return status;
    }

    public async Task <bool> UpdateAsync(int id, Customer customerUpdate,CancellationToken cancellationToken)
    {
        bool status = false;
        List<Customer> allCustomer = await GetAllAsync(cancellationToken);
        for(int i=0;i<allCustomer.Count;i++)
        {
            if(allCustomer[i].CustomerId== customerUpdate.CustomerId)
            {
                allCustomer[i]=customerUpdate;
                status=true;
            }
            PresistManager.DumpAsync(filepath,allCustomer);
        }
       
        return status;
    }

    public async Task<bool> DeleteAsync(int id,CancellationToken cancellationToken)
    {
        List<Customer> allCustomer = await GetAllAsync(cancellationToken);
        Customer exisitingCustomer = allCustomer.FirstOrDefault(c=> c.CustomerId ==id);
        if (exisitingCustomer == null)
        {
            return false;
        }
        allCustomer.Remove(exisitingCustomer);
        PresistManager.DumpAsync(filepath,allCustomer);
        return true;
    }
}