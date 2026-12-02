namespace PortalApp.Services;
using PortalApp.Models;

public interface IRegisterServices
{
    Task<List<Register>>GetAllRegisterAsync(CancellationToken cancellationToken);
Task<Register> GetByUserNameRegisterAsync(string username, CancellationToken cancellationToken);
    Task <bool>CreateAsync(Register model, CancellationToken cancellationToken);

    
}