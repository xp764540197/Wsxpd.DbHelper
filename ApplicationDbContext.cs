using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace MyNativeProject.EntityFrameworkCore
{
    /// <summary>
    /// 应用程序数据库上下文基类，自动注册所有继承自 Entity 的实体
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        private readonly ApplicationDbContextOptions? _options;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="options">DbContext 选项</param>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// 构造函数（带选项）
        /// </summary>
        /// <param name="options">DbContext 选项</param>
        /// <param name="contextOptions">ApplicationDbContext 选项</param>
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            ApplicationDbContextOptions? contextOptions = null)
            : base(options)
        {
            _options = contextOptions;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            var assemblies = _options?.EntityAssemblies;
            
            // 如果没有指定程序集，使用调用程序集
            if (assemblies == null || assemblies.Length == 0)
            {
                assemblies = new[] { GetCallingAssembly() };
            }

            // 从指定的程序集中自动注册所有实体
            foreach (var assembly in assemblies.Distinct())
            {
                RegisterEntitiesFromAssembly(modelBuilder, assembly);
            }
        }

        private static void RegisterEntitiesFromAssembly(ModelBuilder modelBuilder, Assembly assembly)
        {
            try
            {
                var entityTypes = assembly
                    .GetTypes()
                    .Where(t => !t.IsAbstract
                             && t.IsSubclassOf(typeof(Entity))
                             && t != typeof(Entity)
                             && !t.IsInterface
                             && !t.IsGenericTypeDefinition);

                foreach (var type in entityTypes)
                {
                    modelBuilder.Entity(type);
                }
            }
            catch (ReflectionTypeLoadException ex)
            {
                // 记录加载失败的类型
                var loaderExceptions = ex.LoaderExceptions;
                // 可以选择记录日志或抛出异常
                throw new InvalidOperationException(
                    $"无法从程序集 {assembly.FullName} 加载实体类型。", ex);
            }
        }

        private static Assembly GetCallingAssembly()
        {
            // 获取调用 ApplicationDbContext 的程序集
            var stackTrace = new System.Diagnostics.StackTrace(skipFrames: 2);
            foreach (var frame in stackTrace.GetFrames() ?? Array.Empty<System.Diagnostics.StackFrame>())
            {
                var method = frame.GetMethod();
                if (method != null && method.DeclaringType != null)
                {
                    var assembly = method.DeclaringType.Assembly;
                    // 跳过 EntityFramework 类库本身和系统程序集
                    if (assembly != typeof(ApplicationDbContext).Assembly
                        && !assembly.FullName?.StartsWith("System.") == true
                        && !assembly.FullName?.StartsWith("Microsoft.") == true)
                    {
                        return assembly;
                    }
                }
            }
            return Assembly.GetCallingAssembly();
        }
    }
}
