using System.Reflection;

namespace MyNativeProject.EntityFrameworkCore
{
    /// <summary>
    /// ApplicationDbContext 选项
    /// </summary>
    public class ApplicationDbContextOptions
    {
        /// <summary>
        /// 包含实体类型的程序集数组
        /// </summary>
        public Assembly[]? EntityAssemblies { get; set; }
    }
}
