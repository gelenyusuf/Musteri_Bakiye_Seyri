using Microsoft.EntityFrameworkCore;
using Musteri_Bakiye_Seyri.Models.Configurations;
using Musteri_Bakiye_Seyri.Models.Entities;

namespace Musteri_Bakiye_Seyri.Models.ContextClasses
{
    public class MyContext:DbContext
    {
        public MyContext(DbContextOptions<MyContext> opt):base(opt)
        {
                
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new musteriConfiguration());
            modelBuilder.ApplyConfiguration(new musteri_fatura_tableConfiguration());
        }

        public DbSet<musteri> musteris { get; set; }
        public DbSet<musteri_fatura_table> musteri_fatura_tables { get; set; }
    }
}
