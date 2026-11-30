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
    public class PenghuniController : Controller
    {
        private readonly ApplicationDbContext _db;

        public PenghuniController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Mengisi daftar kamar Kosong untuk pilihan di form Tambah
        private void IsiKamarKosong()
        {
            List<Kamar> kosong = new List<Kamar>();

            foreach (Kamar k in _db.Kamar.ToList())
            {
                if (k.Status == "Kosong")
                {
                    kosong.Add(k);
                }
            }

            ViewBag.KamarKosong = kosong;
        }

        public IActionResult Create()
        {
            IsiKamarKosong();
            return View("Form", new Penghuni());
        }

        [HttpPost]
        public IActionResult Create(Penghuni penghuni)
        {
            Kamar? kamar = _db.Kamar.Find(penghuni.KamarId);

            if (ModelState.IsValid)
            {
                if (kamar == null || kamar.Status != "Kosong")
                {
                    ModelState.AddModelError("KamarId", "Kamar tidak tersedia.");
                }
            }

            if (!ModelState.IsValid || kamar == null)
            {
                IsiKamarKosong();
                return View("Form", penghuni);
            }

            penghuni.Id = 0;
            penghuni.TanggalKeluar = null;
            kamar.Status = "Terisi";
            _db.Penghuni.Add(penghuni);
            _db.SaveChanges();

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Edit(int id)
        {
            Penghuni? penghuni = _db.Penghuni.Find(id);
            if (penghuni == null || penghuni.TanggalKeluar != null)
            {
                return NotFound();
            }

            Kamar? kamar = _db.Kamar.Find(penghuni.KamarId);
            ViewBag.NomorKamar = kamar?.NomorKamar;

            return View("Form", penghuni);
        }

        [HttpPost]
        public IActionResult Edit(int id, Penghuni penghuni)
        {
            Penghuni? penghuniLama = _db.Penghuni.Find(id);
            if (penghuniLama == null || penghuniLama.TanggalKeluar != null)
            {
                return NotFound();
            }

            ModelState.Remove("KamarId");

            if (!ModelState.IsValid)
            {
                Kamar? kamar = _db.Kamar.Find(penghuniLama.KamarId);
                ViewBag.NomorKamar = kamar?.NomorKamar;
                return View("Form", penghuni);
            }

            penghuniLama.Nama = penghuni.Nama;
            penghuniLama.NoHp = penghuni.NoHp;
            penghuniLama.TanggalMasuk = penghuni.TanggalMasuk;
            _db.SaveChanges();

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult Keluar(int id)
        {
            Penghuni? penghuni = _db.Penghuni.Find(id);
            if (penghuni == null || penghuni.TanggalKeluar != null)
            {
                return NotFound();
            }

            Kamar? kamar = _db.Kamar.Find(penghuni.KamarId);
            if (kamar != null)
            {
                kamar.Status = "Kosong";
            }

            penghuni.TanggalKeluar = DateTime.Today;
            _db.SaveChanges();

            return RedirectToAction("Index", "Home");
        }
    }
}