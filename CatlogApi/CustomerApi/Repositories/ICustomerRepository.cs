using CatalogApi.Entities;
namespace CatalogApi.Repositories;

public interface ICustomerRepository
{
    Task<List<Customer>>GetAllAsync(CancellationToken cancellationToken);
    Task<Customer> GetByIdAsync(int id,CancellationToken cancellationToken);

    Task<bool> CreateAsync(Customer theCustomer,CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int id,Customer theCustomer,CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id,CancellationToken cancellationToken);
}