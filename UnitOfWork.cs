using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace MyNativeProject.EntityFrameworkCore
{
    /// <summary>
    /// 工作单元实现，提供事务管理功能
    /// 使用 using 语法时，如果调用了 Complete() 或 CompleteAsync()，则提交事务；否则回滚事务
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private static IServiceProvider? _serviceProvider;
        private readonly DbContext _context;
        private IDbContextTransaction? _transaction;
        private bool _completed;
        private bool _disposed;

        /// <summary>
        /// 设置全局 ServiceProvider（在应用启动时调用）
        /// </summary>
        /// <param name="serviceProvider">服务提供者</param>
        public static void SetServiceProvider(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        /// <summary>
        /// 无参构造函数，自动从 ServiceProvider 获取 DbContext
        /// </summary>
        public UnitOfWork()
        {
            if (_serviceProvider == null)
            {
                throw new InvalidOperationException(
                    "ServiceProvider 未设置。请确保在应用启动时调用了 UnitOfWork.SetServiceProvider()，或在服务注册时已正确配置。");
            }

            _context = _serviceProvider.GetRequiredService<ApplicationDbContext>();
            _transaction = _context.Database.BeginTransaction();
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">数据库上下文</param>
        public UnitOfWork(DbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _transaction = _context.Database.BeginTransaction();
        }

        /// <summary>
        /// 获取关联的 DbContext
        /// </summary>
        public DbContext Context => _context;

        /// <summary>
        /// 标记工作单元为已完成，将在 Dispose 时提交事务
        /// </summary>
        public void Complete()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(UnitOfWork));

            _completed = true;
        }

        /// <summary>
        /// 异步标记工作单元为已完成，将在 Dispose 时提交事务
        /// </summary>
        /// <param name="cancellationToken">取消令牌</param>
        public Task CompleteAsync(CancellationToken cancellationToken = default)
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(UnitOfWork));

            _completed = true;
            return Task.CompletedTask;
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
                return;

            try
            {
                if (_transaction != null)
                {
                    if (_completed)
                    {
                        _context.SaveChanges();
                        _transaction.Commit();
                    }
                    else
                    {
                        _transaction.Rollback();
                    }
                    _transaction.Dispose();
                    _transaction = null;
                }
            }
            catch
            {
                // 如果提交失败，尝试回滚
                try
                {
                    _transaction?.Rollback();
                }
                catch
                {
                    // 忽略回滚异常
                }
                throw;
            }
            finally
            {
                _disposed = true;
            }
        }

        /// <summary>
        /// 异步释放资源
        /// </summary>
        public async ValueTask DisposeAsync()
        {
            if (_disposed)
                return;

            try
            {
                if (_transaction != null)
                {
                    if (_completed)
                    {
                        await _context.SaveChangesAsync();
                        await _transaction.CommitAsync();
                    }
                    else
                    {
                        await _transaction.RollbackAsync();
                    }
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
            catch
            {
                // 如果提交失败，尝试回滚
                try
                {
                    if (_transaction != null)
                    {
                        await _transaction.RollbackAsync();
                    }
                }
                catch
                {
                    // 忽略回滚异常
                }
                throw;
            }
            finally
            {
                _disposed = true;
            }
        }
    }
}

