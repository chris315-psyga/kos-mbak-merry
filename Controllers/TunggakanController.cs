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
    public class TunggakanController : Controller
    {
        private readonly ApplicationDbContext _db;

        public TunggakanController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            List<Penghuni> semuaPenghuni = _db.Penghuni.ToList();
            List<TunggakanViewModel> daftarTunggakan = new List<TunggakanViewModel>();
            int totalTunggakan = 0;

            foreach (Penghuni p in semuaPenghuni)
            {

                Kamar? kamar = _db.Kamar.Find(p.KamarId);

                if (kamar != null)
                {
                    int tunggakan = kamar.HargaBulanan - p.Pembayaran;

                    if (tunggakan > 0)
                    {
                        TunggakanViewModel baris = new TunggakanViewModel();
                        baris.Nama = p.Nama;
                        baris.NomorKamar = kamar.NomorKamar;
                        baris.HargaBulanan = kamar.HargaBulanan;
                        baris.Pembayaran = p.Pembayaran;
                        baris.Tunggakan = tunggakan;

                        daftarTunggakan.Add(baris);
                        totalTunggakan = totalTunggakan + tunggakan;
                    }
                }
            }

            ViewBag.TotalTunggakan = totalTunggakan;

            return View(daftarTunggakan);
        }
    }
}