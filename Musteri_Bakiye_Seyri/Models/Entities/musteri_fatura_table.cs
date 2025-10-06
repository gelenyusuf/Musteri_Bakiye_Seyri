
namespace Musteri_Bakiye_Seyri.Models.Entities
{
    public class musteri_fatura_table
    {
        public int ID { get; set; }

        public DateTime FATURA_TARIHI { get; set; }

        public decimal FATURA_TUTARI { get; set; }

        public DateTime ODEME_TARIHI { get; set; }

        public int? musteri_ID { get; set; }

        //Relational Properties

        public virtual musteri musteri_tanım_table { get; set; }

    }
}
