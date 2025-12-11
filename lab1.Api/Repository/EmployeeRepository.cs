using lab1.Api.Data;
using lab1.Api.Models;
using lab1.Api.Repository.IRepository;

namespace lab1.Api.Repository;

public class EmpolyeeRepository : Repository<Employee>, IEmployeeRepository
{
    private readonly ApplicationDbContext dbContext;
    public EmpolyeeRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
        this.dbContext = dbContext;
    }
    //any additional logic
}