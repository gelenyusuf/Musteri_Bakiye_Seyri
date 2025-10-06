using Microsoft.AspNetCore.Mvc.Rendering;
using Musteri_Bakiye_Seyri.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace Musteri_Bakiye_Seyri.Models.ViewModel
{
    public class MusteriFaturaFiltreViewModel
    {
        public int? SecilenMusteriId { get; set; }

        [Display(Name = "Başlangıç Tarihi")]
        [DataType(DataType.Date)]
        public DateTime? BaslangicTarihi { get; set; }

        [Display(Name = "Bitiş Tarihi")]
        [DataType(DataType.Date)]
        public DateTime? BitisTarihi { get; set; }

        public List<SelectListItem> MusteriListesi { get; set; }

        public List<musteri_fatura_table> Faturalar { get; set; }

        public DateTime? EnYuksekOdemeTarihi { get; set; }
        public decimal? EnYuksekOdemeTutari { get; set; }
    }
}
