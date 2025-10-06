using Microsoft.AspNetCore.Mvc.Rendering;

namespace Musteri_Bakiye_Seyri.Models.PageVM
{
    public class MusteriFaturaPageVM
    {
        public MusteriFatura MusteriFatura { get; set; } = new MusteriFatura();

        public List<SelectListItem> MusteriListesi { get; set; }
    }
}
