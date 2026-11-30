//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Nico Fajar Raja Nainggolan
//NIM : 2481023
//Mata Kuliah: Pemrograman Framework .NET
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using KosMbakMerry.Data;
using KosMbakMerry.Models;

namespace KosMbakMerry.Controllers
{
    [Authorize] 
    public class KamarController : Controller
    {
        private readonly ApplicationDbContext _db;

        public KamarController(ApplicationDbContext db)
        {
            _db = db;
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
                foreach (Kamar k in _db.Kamar.ToList())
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

            return RedirectToAction("Index", "Home");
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

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            Kamar? kamar = _db.Kamar.Find(id);
            if (kamar == null)
            {
                return NotFound();
            }

            bool masihDihuni = false;
            bool punyaRiwayat = false;

            foreach (Penghuni p in _db.Penghuni.ToList())
            {
                if (p.KamarId == id)
                {
                    if (p.TanggalKeluar == null)
                    {
                        masihDihuni = true;
                    }
                    else
                    {
                        punyaRiwayat = true;
                    }
                }
            }

            if (masihDihuni)
            {
                TempData["Error"] = "Kamar ini tidak bisa dihapus karena masih ada penghuninya.";
                return RedirectToAction("Index", "Home");
            }

            if (punyaRiwayat)
            {
                TempData["Error"] = "Kamar ini punya riwayat penghuni, tidak bisa dihapus.";
                return RedirectToAction("Index", "Home");
            }

            _db.Kamar.Remove(kamar);
            _db.SaveChanges();

            return RedirectToAction("Index", "Home");
        }
    }
}