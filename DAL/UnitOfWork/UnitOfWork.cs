using DAL.Domain;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DAL.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    IUserRepository UserRepository { get; }

    System.Threading.Tasks.Task BeginTransaction();
    System.Threading.Tasks.Task CommitTransaction();
    System.Threading.Tasks.Task RollbackTransaction();
    Task<int> CompleteAsync();
    void ResetContextState();
}
public class UnitOfWork : IUnitOfWork
{
    private readonly Task_Team_ManagementContext _context;

    public IUserRepository UserRepository{ get; }
    
    public UnitOfWork(
        IUserRepository userRepository,
        Task_Team_ManagementContext context
       )
    {
        this.UserRepository = userRepository;
     
        _context = context;
    }
    public async Task<int> CompleteAsync()
    {
        return await _context.SaveChangesAsync();
    }
    public void ResetContextState() => _context.ChangeTracker.Entries()
       .Where(e => e.Entity != null).ToList()
       .ForEach(e => e.State = EntityState.Detached);

    public async void Dispose()
    {
        await Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual async System.Threading.Tasks.Task Dispose(bool disposing)
    {
        if (disposing)
        {
            await _context.DisposeAsync();
        }
    }

    // Begain Transaction
    //applying do evrything and do nothing principle
    // ref : https://dotnettutorials.net/lesson/unit-of-work-csharp-mvc/
    public async System.Threading.Tasks.Task BeginTransaction()
    {
        await _context.Database.BeginTransactionAsync();
    }
    //method to Save the changes permanently in the database

    public async System.Threading.Tasks.Task CommitTransaction()
    {
        await _context.Database.CommitTransactionAsync();
    }

    public async System.Threading.Tasks.Task RollbackTransaction()
    {
        await _context.Database.RollbackTransactionAsync();
        await _context.DisposeAsync();
    }
}
