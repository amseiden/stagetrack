using System.Threading.Tasks;

namespace Stagetrack.SharedKernel.Interfaces;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
} 