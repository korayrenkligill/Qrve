namespace Qrve.Application.Interfaces.Common;
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
}
