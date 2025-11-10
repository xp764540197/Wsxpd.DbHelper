using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MyNativeProject.EntityFrameworkCore
{
    /// <summary>
    /// 工作单元扩展方法
    /// </summary>
    public static class UnitOfWorkExtensions
    {
        /// <summary>
        /// 从服务提供者创建工作单元（推荐使用）
        /// </summary>
        /// <param name="serviceProvider">服务提供者</param>
        /// <returns>工作单元实例</returns>
        public static IUnitOfWork CreateUnitOfWork(this IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            return new UnitOfWork(context);
        }

        /// <summary>
        /// 从 DbContext 创建工作单元
        /// </summary>
        /// <param name="context">数据库上下文</param>
        /// <returns>工作单元实例</returns>
        public static IUnitOfWork CreateUnitOfWork(this DbContext context)
        {
            return new UnitOfWork(context);
        }
    }
}

