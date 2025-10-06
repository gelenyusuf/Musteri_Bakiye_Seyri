using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Musteri_Bakiye_Seyri.Models.Entities;

namespace Musteri_Bakiye_Seyri.Models.Configurations
{
    public class musteri_fatura_tableConfiguration:BaseConfiguration<musteri_fatura_table>
    {
        public override void Configure(EntityTypeBuilder<musteri_fatura_table> builder)
        {
            base.Configure(builder);
            
        }
    }
}
