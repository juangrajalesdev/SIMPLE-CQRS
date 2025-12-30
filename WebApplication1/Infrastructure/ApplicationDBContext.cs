using Microsoft.EntityFrameworkCore;
using WebApplication1.Domain;

namespace WebApplication1.Infrastructure
{
    public class ApplicationDBContext: DbContext
    {
        public DbSet<TaskItem> TaskItems { get; set; }
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
            : base(options){ }
    }
}
