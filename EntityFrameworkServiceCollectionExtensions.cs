using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace MyNativeProject.EntityFrameworkCore
{
    /// <summary>
    /// EntityFramework 服务集合扩展方法
    /// </summary>
    public static class EntityFrameworkServiceCollectionExtensions
    {
        /// <summary>
        /// 添加 ApplicationDbContext 和 EntityService 服务
        /// 用户只需要提供连接字符串名称即可
        /// </summary>
        /// <param name="services">服务集合</param>
        /// <param name="configuration">配置对象</param>
        /// <param name="connectionStringName">连接字符串名称，默认为 "DefaultConnection"</param>
        /// <param name="configureOptions">可选的 DbContext 配置选项</param>
        /// <returns>服务集合，支持链式调用</returns>
        public static IServiceCollection AddEntityFrameworkServices(
            this IServiceCollection services,
            IConfiguration configuration,
            string connectionStringName = "DefaultConnection",
            Action<DbContextOptionsBuilder>? configureOptions = null)
        {
            var connectionString = configuration.GetConnectionString(connectionStringName);
            
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new ArgumentException(
                    $"连接字符串 '{connectionStringName}' 未找到。请确保在 appsettings.json 中配置了连接字符串。",
                    nameof(connectionStringName));
            }

            // 获取调用程序集（用户的项目程序集）
            var callingAssembly = GetCallingAssembly();

            // 创建选项对象
            var contextOptions = new ApplicationDbContextOptions
            {
                EntityAssemblies = new[] { callingAssembly }
            };

            // 注册选项
            services.AddSingleton(contextOptions);

            // 注册 DbContext
            services.AddDbContext<ApplicationDbContext>((sp, options) =>
            {
                options.UseSqlServer(connectionString);
                configureOptions?.Invoke(options);
            }, ServiceLifetime.Scoped);

            // 使用工厂模式传递选项
            services.AddScoped<ApplicationDbContext>(sp =>
            {
                var options = sp.GetRequiredService<DbContextOptions<ApplicationDbContext>>();
                var contextOptions = sp.GetRequiredService<ApplicationDbContextOptions>();
                return new ApplicationDbContext(options, contextOptions);
            });

            // 注册 EntityService
            services.AddScoped(typeof(IEntityService<>), typeof(EntityService<>));

            return services;
        }

        /// <summary>
        /// 添加 ApplicationDbContext 和 EntityService 服务（指定实体程序集）
        /// </summary>
        /// <param name="services">服务集合</param>
        /// <param name="configuration">配置对象</param>
        /// <param name="connectionStringName">连接字符串名称</param>
        /// <param name="entityAssemblies">包含实体类型的程序集数组</param>
        /// <param name="configureOptions">可选的 DbContext 配置选项</param>
        /// <returns>服务集合，支持链式调用</returns>
        public static IServiceCollection AddEntityFrameworkServices(
            this IServiceCollection services,
            IConfiguration configuration,
            string connectionStringName,
            Assembly[] entityAssemblies,
            Action<DbContextOptionsBuilder>? configureOptions = null)
        {
            var connectionString = configuration.GetConnectionString(connectionStringName);
            
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new ArgumentException(
                    $"连接字符串 '{connectionStringName}' 未找到。请确保在 appsettings.json 中配置了连接字符串。",
                    nameof(connectionStringName));
            }

            // 创建选项对象
            var contextOptions = new ApplicationDbContextOptions
            {
                EntityAssemblies = entityAssemblies
            };

            // 注册选项
            services.AddSingleton(contextOptions);

            // 注册 DbContext
            services.AddDbContext<ApplicationDbContext>((sp, options) =>
            {
                options.UseSqlServer(connectionString);
                configureOptions?.Invoke(options);
            }, ServiceLifetime.Scoped);

            // 使用工厂模式传递选项
            services.AddScoped<ApplicationDbContext>(sp =>
            {
                var options = sp.GetRequiredService<DbContextOptions<ApplicationDbContext>>();
                var contextOptions = sp.GetRequiredService<ApplicationDbContextOptions>();
                return new ApplicationDbContext(options, contextOptions);
            });

            // 注册 EntityService
            services.AddScoped(typeof(IEntityService<>), typeof(EntityService<>));

            return services;
        }

        /// <summary>
        /// 初始化 UnitOfWork（在构建 ServiceProvider 后调用）
        /// </summary>
        /// <param name="serviceProvider">服务提供者</param>
        public static void InitializeUnitOfWork(this IServiceProvider serviceProvider)
        {
            UnitOfWork.SetServiceProvider(serviceProvider);
        }

        /// <summary>
        /// 仅添加 EntityService 服务（当用户使用自定义 DbContext 时）
        /// </summary>
        /// <param name="services">服务集合</param>
        /// <returns>服务集合，支持链式调用</returns>
        public static IServiceCollection AddEntityServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(IEntityService<>), typeof(EntityService<>));
            return services;
        }

        private static Assembly GetCallingAssembly()
        {
            // 获取调用扩展方法的程序集（用户的项目程序集）
            var stackTrace = new System.Diagnostics.StackTrace(skipFrames: 2);
            foreach (var frame in stackTrace.GetFrames() ?? Array.Empty<System.Diagnostics.StackFrame>())
            {
                var method = frame.GetMethod();
                if (method != null && method.DeclaringType != null)
                {
                    var assembly = method.DeclaringType.Assembly;
                    // 跳过 EntityFramework 类库本身和系统程序集
                    if (assembly != typeof(EntityFrameworkServiceCollectionExtensions).Assembly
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
