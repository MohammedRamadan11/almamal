using System.Linq.Expressions;

namespace lab1.Api.Repository.IRepository;

public interface IRepository<T> where T : class
{
    Task<List<T>> GetAll(Expression<Func<T, object>>[]? inculdeProp = null, Expression<Func<T, bool>>? expression = null, bool tracked = true);


    Task<T?> GetOne(Expression<Func<T, object>>[]? inculdeProp = null, Expression<Func<T, bool>>? expression = null, bool tracked = true);

    Task Add(T entity);

    void Edit(T entity);

    void Delete(T entity);

    Task Commit();
}
