using Musteri_Bakiye_Seyri.Models.Enums;

namespace Musteri_Bakiye_Seyri.Models.Entities
{
    public class musteri
    {

        public int ID { get; set; }

        public string UNVAN { get; set; }

        

        //Relational Properties

        //1 müşterinin 1 den fazla faturası olabilir.1 fatura 1 müşteriye aittir. 1 -  n ilişki

        
        public virtual ICollection<musteri_fatura_table> musteri_fatura_tables { get; set; }
    }
}
