using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Domain;
using DAL.UnitOfWork;

namespace DAL.Repositories;

public interface IUserRepository : IBaseRepository<User>
{
}

public class UserRepository : BaseRepository<User>, IUserRepository
{
    private readonly Task_Team_ManagementContext _context;
    public UserRepository(Task_Team_ManagementContext context) : base(context)
    {
        _context = context;
    }
}