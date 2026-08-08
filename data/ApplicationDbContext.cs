using crud_task.Models.Entities.crud_task.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace crud_task.data
{
    public class ApplicationDbContext  : DbContext
    {
                        
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        
        
        public DbSet<crud_task.Models.Entities.Student> Students { get; set; }
        public DbSet<Admin> Admins { get; set; }




    }
}
