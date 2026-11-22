//Nama : Chris Maruli Siagian
//NIM : 2481004
//Mata Kuliah: Pemrograman Framework .NET
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using KosMbakMerry.Data;
using KosMbakMerry.Models;

namespace KosMbakMerry.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Halaman Dashboard
        public IActionResult Index()
        {
            Dashboard model = new Dashboard();

            List<Kamar> semuaKamar = _db.Kamar.ToList();
            List<Penghuni> semuaPenghuni = _db.Penghuni.ToList();

            model.TotalKamar = semuaKamar.Count;
            model.TotalPenghuni = semuaPenghuni.Count;

            foreach (Kamar k in semuaKamar)
            {
                if (k.Status == "Terisi")
                {
                    model.KamarTerisi = model.KamarTerisi + 1;
                }
                else if (k.Status == "Kosong")
                {
                    model.KamarKosong = model.KamarKosong + 1;
                }
            }

            int total = 0;
            foreach (Penghuni p in semuaPenghuni)
            {
                Kamar? kamar = _db.Kamar.Find(p.KamarId);
                if (kamar != null)
                {
                    int tunggakan = kamar.HargaBulanan - p.Pembayaran;
                    if (tunggakan > 0)
                    {
                        total = total + tunggakan;
                    }
                }
            }
            model.TotalTunggakan = total;

            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}