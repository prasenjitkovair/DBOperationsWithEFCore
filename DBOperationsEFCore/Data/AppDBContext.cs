using Microsoft.EntityFrameworkCore;

namespace DBOperationsEFCore.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options): base(options)
        {

        }
    }
}
