using Microsoft.EntityFrameworkCore.Storage;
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
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 开始数据库事务
        /// </summary>
        /// <returns>数据库事务对象</returns>
        IDbContextTransaction BeginTransaction();

        /// <summary>
        /// 异步开始数据库事务
        /// </summary>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>数据库事务对象</returns>
        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 在事务中执行操作
        /// </summary>
        /// <param name="action">要执行的操作</param>
        void ExecuteInTransaction(Action action);

        /// <summary>
        /// 在事务中异步执行操作
        /// </summary>
        /// <param name="action">要执行的异步操作</param>
        /// <param name="cancellationToken">取消令牌</param>
        Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default);

        /// <summary>
        /// 在事务中执行操作并返回结果
        /// </summary>
        /// <typeparam name="TResult">返回结果类型</typeparam>
        /// <param name="func">要执行的操作</param>
        /// <returns>操作结果</returns>
        TResult ExecuteInTransaction<TResult>(Func<TResult> func);

        /// <summary>
        /// 在事务中异步执行操作并返回结果
        /// </summary>
        /// <typeparam name="TResult">返回结果类型</typeparam>
        /// <param name="func">要执行的异步操作</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>操作结果</returns>
        Task<TResult> ExecuteInTransactionAsync<TResult>(Func<Task<TResult>> func, CancellationToken cancellationToken = default);
    }
}
