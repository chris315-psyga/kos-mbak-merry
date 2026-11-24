//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Fajar Raja Nico Nainggolan
//NIM: 2481023
//Mata Kuliah: Pemrograman Framework .NET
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

        
        public IActionResult Create()
        {
            return View("Form", new Kamar());
        }

        
        [HttpPost]
        public IActionResult Create(Kamar kamar)
        {
            
            if (ModelState.IsValid)
            {
                List<Kamar> semuaKamar = _db.Kamar.ToList();

                foreach (Kamar k in semuaKamar)
                {
                    if (k.NomorKamar.ToUpper() == kamar.NomorKamar.ToUpper())
                    {
                        ModelState.AddModelError("NomorKamar", "Nomor kamar sudah ada.");
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                return View("Form", kamar);
            }

            kamar.Id = 0;
            kamar.Status = "Kosong";

            _db.Kamar.Add(kamar);
            _db.SaveChanges();

            TempData["Sukses"] = "Kamar berhasil ditambahkan.";
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            Kamar? kamar = _db.Kamar.Find(id);

            if (kamar == null)
            {
                return NotFound();
            }

            return View("Form", kamar);
        }

        [HttpPost]
        public IActionResult Edit(int id, Kamar kamar)
        {
            Kamar? kamarLama = _db.Kamar.Find(id);

            if (kamarLama == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View("Form", kamar);
            }

            kamarLama.HargaBulanan = kamar.HargaBulanan;
            _db.SaveChanges();

            TempData["Sukses"] = "Kamar berhasil diubah.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            Kamar? kamar = _db.Kamar.Find(id);

            if (kamar == null)
            {
                return NotFound();
            }

            List<Penghuni> semuaPenghuni = _db.Penghuni.ToList();

            foreach (Penghuni p in semuaPenghuni)
            {
                if (p.KamarId == id)
                {
                    TempData["Error"] = "Kamar masih ditempati penghuni, tidak bisa dihapus.";
                    return RedirectToAction("Index");
                }
            }

            _db.Kamar.Remove(kamar);
            _db.SaveChanges();

            TempData["Sukses"] = "Kamar berhasil dihapus.";
            return RedirectToAction("Index");
        }
    }
}