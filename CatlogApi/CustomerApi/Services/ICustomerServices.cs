using CatalogApi.Entities;
namespace CatalogApi.Services;

public interface ICustomerServices
{
    Task<List<Customer>> GetAllCustomersAsync(CancellationToken cancellationToken);
    Task<Customer> GetCustomerByIdAsync(int id,CancellationToken cancellationToken);
    Task <bool> CreateAsync(Customer customer,CancellationToken cancellationToken);
    Task <bool> UpdateAsync(int id,Customer customer,CancellationToken cancellationToken);
    Task <bool> DeleteAsync(int id,CancellationToken cancellationToken);
}