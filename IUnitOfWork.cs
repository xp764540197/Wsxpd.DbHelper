namespace MyNativeProject.EntityFrameworkCore
{
    /// <summary>
    /// 工作单元接口，用于管理数据库事务
    /// </summary>
    public interface IUnitOfWork : IDisposable, IAsyncDisposable
    {
        /// <summary>
        /// 标记工作单元为已完成，将在 Dispose 时提交事务
        /// </summary>
        void Complete();

        /// <summary>
        /// 异步标记工作单元为已完成，将在 Dispose 时提交事务
        /// </summary>
        /// <param name="cancellationToken">取消令牌</param>
        Task CompleteAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取关联的 DbContext
        /// </summary>
        Microsoft.EntityFrameworkCore.DbContext Context { get; }
    }
}

