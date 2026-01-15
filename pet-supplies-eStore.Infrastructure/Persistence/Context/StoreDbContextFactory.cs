using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace pet_supplies_eStore.Infrastructure.Persistence.Context
{
    public sealed class StoreDbContextFactory : IDesignTimeDbContextFactory<StoreDbContext>
    {
        public StoreDbContext CreateDbContext(string[] args)
        {
            var cs = Environment.GetEnvironmentVariable("DefaultConnection")
                     ?? throw new InvalidOperationException(
                         "Set DefaultConnection environment variable for migrations.");

            var options = new DbContextOptionsBuilder<StoreDbContext>()
                .UseSqlServer(cs)
                .Options;

            return new StoreDbContext(options);
        }
    }
}
