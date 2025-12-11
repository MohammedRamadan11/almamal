using lab1.Api.Data;
using lab1.Api.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;

namespace lab1.Api.Repository;

public class Repository<T> : IRepository<T> where T : class
{
    ApplicationDbContext dbContext; /*= new ApplicationDbContext()*/
    DbSet<T> dbSet;
    public Repository(ApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
        dbSet = dbContext.Set<T>();
    }

    // CRUD
   

    public async Task<List<T>> GetAll(Expression<Func<T, object>>[]? inculdeProp = null,Expression<Func<T, bool>>? expression = null,bool tracked = true)
    {
        IQueryable<T> query = dbSet;

        if (inculdeProp != null)
        {
            foreach (var item in inculdeProp)
            {
                query = query.Include(item);
            }
        }

        if (expression != null)
        {
            query = query.Where(expression);
        }

        if (!tracked)
        {
            query = query.AsNoTracking();
        }

        return await query.ToListAsync();
    }


    public async Task<T?> GetOne(Expression<Func<T, object>>[]? includeProp = null,Expression<Func<T, bool>>? expression = null,bool tracked = true)
    {
        IQueryable<T> query = dbSet;

        if (includeProp != null)
        {
            foreach (var item in includeProp)
            {
                query = query.Include(item);
            }
        }

        if (expression != null)
        {
            query = query.Where(expression);
        }

        if (!tracked)
        {
            query = query.AsNoTracking();
        }

        return await query.FirstOrDefaultAsync();
    }

    public async Task Add(T entity)
    {
        await dbSet.AddAsync(entity);
    }
    public void Edit(T entity)
    {
        dbSet.Update(entity);
    }
    public void Delete(T entity)
    {
        dbSet.Remove(entity);
    }
    public async Task Commit()
    {
        await dbContext.SaveChangesAsync();
    }
}