using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Domain;
using DAL.UnitOfWork;

namespace DAL.Repositories;

public interface ITaskRepository : IBaseRepository<Domain.Task>
{
}

public class TaskRepository : BaseRepository<Domain.Task>, ITaskRepository
{
    private readonly Task_Team_ManagementContext _context;
    public TaskRepository(Task_Team_ManagementContext context) : base(context)
    {
        _context = context;
    }
}