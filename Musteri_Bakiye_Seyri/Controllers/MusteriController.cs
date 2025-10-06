using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Musteri_Bakiye_Seyri.Models.ContextClasses;
using Musteri_Bakiye_Seyri.Models.Entities;
using Musteri_Bakiye_Seyri.Models.PageVM;
using Musteri_Bakiye_Seyri.Models.ViewModel;

namespace Musteri_Bakiye_Seyri.Controllers
{
    public class MusteriController : Controller
    {

        MyContext _db;
        public MusteriController(MyContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            
            var viewModel = new MusteriFaturaPageVM
            {
                MusteriListesi = _db.musteris
          .Select(m => new SelectListItem
          {
              Value = m.ID.ToString(),
              Text = m.UNVAN
          }).ToList()
            };

            return View(viewModel);

        }
        public IActionResult FaturaFiltre()
        {
            var model = new MusteriFaturaFiltreViewModel
            {
                MusteriListesi = _db.musteris
                    .Select(m => new SelectListItem
                    {
                        Value = m.ID.ToString(),
                        Text = m.UNVAN
                    }).ToList(),

                Faturalar = new List<musteri_fatura_table>() 
            };

            return View(model);
        }
        [HttpPost]
        public IActionResult FaturaFiltre(MusteriFaturaFiltreViewModel model)
        {
            model.MusteriListesi = _db.musteris
                .Select(m => new SelectListItem
                {
                    Value = m.ID.ToString(),
                    Text = m.UNVAN
                }).ToList();

            var query = _db.musteri_fatura_tables
                .Include(f => f.musteri_tanım_table)
                .AsQueryable();

            if (model.SecilenMusteriId.HasValue)
            {
                query = query.Where(f => f.musteri_ID == model.SecilenMusteriId.Value);
            }

            if (model.BaslangicTarihi.HasValue)
            {
                query = query.Where(f => f.FATURA_TARIHI >= model.BaslangicTarihi.Value);
            }

            if (model.BitisTarihi.HasValue)
            {
                query = query.Where(f => f.FATURA_TARIHI <= model.BitisTarihi.Value);
            }
            
            model.Faturalar = query.ToList();
            var maxOdeme = model.Faturalar
    .GroupBy(f => f.ODEME_TARIHI.Date)
    .Select(g => new
    {
        Tarih = g.Key,
        ToplamOdeme = g.Sum(f => f.FATURA_TUTARI)
    })
    .OrderByDescending(x => x.ToplamOdeme)
    .FirstOrDefault();

            if (maxOdeme != null)
            {
                model.EnYuksekOdemeTarihi = maxOdeme.Tarih;
                model.EnYuksekOdemeTutari = maxOdeme.ToplamOdeme;
            }

            return View(model);
        }

    }
}
