using CatalogApi.Entities;
using CatalogApi.Repositories;
namespace CatalogApi.Services;

public class CustomerServices : ICustomerServices
{
    private ICustomerRepository _repository;

    public CustomerServices(ICustomerRepository repo)
    {
        this._repository=repo;
    }

    public async Task<List<Customer>> GetAllCustomersAsync(CancellationToken cancellationToken)
    {
        List<Customer> customers= await _repository.GetAllAsync(cancellationToken);
        return customers;
    }

    public async Task<Customer>  GetCustomerByIdAsync(int id,CancellationToken cancellationToken)
    {
        Customer customer=await _repository.GetByIdAsync(id,cancellationToken);
        return customer;
    }

    public async Task<bool> CreateAsync(Customer customer,CancellationToken cancellationToken)
    {
        bool status=await this._repository.CreateAsync(customer,cancellationToken);
        return status;
    }

    public async Task<bool> UpdateAsync(int id,Customer customer,CancellationToken cancellationToken)
    {
        if(id != customer.CustomerId)
        {
            return false;
        }
        bool status=await this._repository.UpdateAsync(id,customer,cancellationToken);
        return status;
    }

    public async Task<bool> DeleteAsync(int id,CancellationToken cancellationToken)
    {
        return await this._repository.DeleteAsync(id,cancellationToken);
        
    }

}