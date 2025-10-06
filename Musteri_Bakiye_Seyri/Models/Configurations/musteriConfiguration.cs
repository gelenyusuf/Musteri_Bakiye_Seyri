using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Musteri_Bakiye_Seyri.Models.Entities;

namespace Musteri_Bakiye_Seyri.Models.Configurations
{
    public class musteriConfiguration:BaseConfiguration<musteri>
    {
        public override void Configure(EntityTypeBuilder<musteri> builder)
        {
            base.Configure(builder);
        }
    }
}
