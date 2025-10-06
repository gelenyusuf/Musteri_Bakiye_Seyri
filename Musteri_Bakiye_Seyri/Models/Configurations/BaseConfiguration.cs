using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Musteri_Bakiye_Seyri.Models.Entities;

namespace Musteri_Bakiye_Seyri.Models.Configurations
{
    public class BaseConfiguration<T> : IEntityTypeConfiguration<T> where T :class
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
           
        }
    }
}
