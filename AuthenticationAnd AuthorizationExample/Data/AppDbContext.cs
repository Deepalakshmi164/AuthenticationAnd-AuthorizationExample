using AuthenticationAnd_AuthorizationExample.Model;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationAnd_AuthorizationExample.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options): base(options) { }

        public DbSet<UserModel> users { get; set; }
    }
}
