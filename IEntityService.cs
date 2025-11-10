using System.Linq.Expressions;

namespace MyNativeProject.EntityFrameworkCore
{
    /// <summary>
    /// 实体服务接口，提供通用的 CRUD 操作
    /// </summary>
    /// <typeparam name="T">实体类型，必须继承自 Entity</typeparam>
    public interface IEntityService<T> where T : Entity
    {
        void Insert(T entity);
        Task InsertAsync(T entity);
        
        void Update(T entity);
        Task UpdateAsync(T entity);
        
        void Delete(T entity);
        Task DeleteAsync(T entity);
        
        IQueryable<T> Where(Expression<Func<T, bool>> expression);
        
        T? FirstOrDefault(Expression<Func<T, bool>> expression);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> expression);
        
        T? FirstOrDefault();
        Task<T?> FirstOrDefaultAsync();
        
        int SaveChanges();
        Task<int> SaveChangesAsync();
    }
}
