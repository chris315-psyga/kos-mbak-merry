//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Nico Fajar Raja Nainggolan
//NIM : 2481023
//Mata Kuliah: Pemrograman Framework .NET
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Diagnostics;
using KosMbakMerry.Data;
using KosMbakMerry.Models;

namespace KosMbakMerry.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            List<Kamar> daftarKamar = _db.Kamar.OrderBy(k => k.NomorKamar).ToList();
            List<Penghuni> daftarPenghuni = new List<Penghuni>();
            Dictionary<int, string> namaPenghuni = new Dictionary<int, string>();

            foreach (Penghuni p in _db.Penghuni.ToList())
            {
                if (p.TanggalKeluar == null)
                {
                    p.Kamar = _db.Kamar.Find(p.KamarId);
                    daftarPenghuni.Add(p);
                    namaPenghuni[p.KamarId] = p.Nama;
                }
            }

            ViewBag.DaftarKamar = daftarKamar;
            ViewBag.NamaPenghuni = namaPenghuni;

            return View(daftarPenghuni);
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}