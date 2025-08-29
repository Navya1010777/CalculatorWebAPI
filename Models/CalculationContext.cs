using Microsoft.EntityFrameworkCore;

namespace CalculatorWebAPI.Models
{
    public class CalculationContext : DbContext
    {
        public CalculationContext(DbContextOptions<CalculationContext> options)
            : base(options)
        {
        }
        public DbSet<Calculation> Calculations { get; set; }
    }
}
