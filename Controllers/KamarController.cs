using Microsoft.AspNetCore.Mvc;
using KosMbakMerry.Data;
using KosMbakMerry.Models;

namespace KosMbakMerry.Controllers
{
    public class KamarController : Controller
    {
        private readonly ApplicationDbContext _db;

        public KamarController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index(string cari = "", string status = "")
        {
            List<Kamar> semuaKamar = _db.Kamar.ToList();
            List<Kamar> hasil = new List<Kamar>();

            foreach (Kamar k in semuaKamar)
            {
                bool cocokNomor = true;
                bool cocokStatus = true;

                if (cari != "")
                {
                    cocokNomor = k.NomorKamar.ToUpper().Contains(cari.ToUpper());
                }

                if (status != "")
                {
                    cocokStatus = (k.Status == status);
                }

                if (cocokNomor && cocokStatus)
                {
                    hasil.Add(k);
                }
            }

            ViewBag.Cari = cari;
            ViewBag.Status = status;

            return View(hasil);
        }

        public IActionResult Detail(int id)
        {
            Kamar? kamar = _db.Kamar.Find(id);
            if (kamar == null)
            {
                return NotFound();
            }

            List<Penghuni> semuaPenghuni = _db.Penghuni.ToList();
            List<Penghuni> penghuniKamarIni = new List<Penghuni>();

            foreach (Penghuni p in semuaPenghuni)
            {
                if (p.KamarId == id)
                {
                    penghuniKamarIni.Add(p);
                }
            }

            ViewBag.DaftarPenghuni = penghuniKamarIni;

            return View(kamar);
        }
    }
}