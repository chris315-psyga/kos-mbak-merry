//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Nico Fajar Raja Nainggolan
//NIM : 2481023
//Mata Kuliah: Pemrograman Framework .NET
using Microsoft.AspNetCore.Mvc;
using KosMbakMerry.Data;
using KosMbakMerry.Models;

namespace KosMbakMerry.Controllers
{
    public class PenghuniController : Controller
    {
        private readonly ApplicationDbContext _db;

        public PenghuniController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index(string cari = "")
        {
            List<Penghuni> semuaPenghuni = _db.Penghuni.ToList();
            List<Penghuni> hasil = new List<Penghuni>();

            foreach (Penghuni p in semuaPenghuni)
            {
                bool cocok = true;

                if (cari != "")
                {
                    cocok = p.Nama.ToUpper().Contains(cari.ToUpper());
                }

                if (cocok)
                {
                    p.Kamar = _db.Kamar.Find(p.KamarId);
                    hasil.Add(p);
                }
            }

            ViewBag.Cari = cari;

            return View(hasil);
        }
    }
}