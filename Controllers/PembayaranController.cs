//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Nico Fajar Raja Nainggolan
//NIM : 2481023
//Mata Kuliah: Pemrograman Framework .NET
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Globalization;
using KosMbakMerry.Data;
using KosMbakMerry.Models;

namespace KosMbakMerry.Controllers
{
    [Authorize]
    public class PembayaranController : Controller
    {
        private readonly ApplicationDbContext _db;

        public PembayaranController(ApplicationDbContext db)
        {
            _db = db;
        }

        private string BulanAman(string? bulan)
        {
            if (bulan == null || bulan.Length != 7)
            {
                return DateTime.Today.ToString("yyyy-MM");
            }

            return bulan;
        }

        private void IsiHalaman(string bulan)
        {
            List<Pembayaran> semuaPembayaran = _db.Pembayaran.ToList();

            List<Penghuni> aktif = new List<Penghuni>();
            foreach (Penghuni p in _db.Penghuni.ToList())
            {
                if (p.TanggalKeluar == null)
                {
                    p.Kamar = _db.Kamar.Find(p.KamarId);
                    aktif.Add(p);
                }
            }

            List<StatusBulan> daftarStatus = new List<StatusBulan>();
            foreach (Penghuni p in aktif)
            {
                bool sudahMasuk = p.TanggalMasuk.ToString("yyyy-MM").CompareTo(bulan) <= 0;

                if (p.Kamar != null && sudahMasuk)
                {
                    daftarStatus.Add(StatusBulan.Hitung(p, p.Kamar, semuaPembayaran, bulan));
                }
            }

            List<RiwayatBayar> daftar = new List<RiwayatBayar>();
            foreach (Pembayaran b in semuaPembayaran)
            {
                Penghuni? penghuni = _db.Penghuni.Find(b.PenghuniId);
                if (penghuni != null)
                {
                    Kamar? kamar = _db.Kamar.Find(penghuni.KamarId);
                    if (kamar != null)
                    {
                        RiwayatBayar baris = new RiwayatBayar();
                        baris.Data = b;
                        baris.Data.Penghuni = penghuni;
                        baris.Bulan = StatusBulan.Hitung(penghuni, kamar, semuaPembayaran, b.Periode);
                        daftar.Add(baris);
                    }
                }
            }
            daftar = daftar.OrderByDescending(r => r.Data.TanggalBayar).ThenByDescending(r => r.Data.Id).ToList();

            ViewBag.Bulan = bulan;
            ViewBag.DaftarPenghuni = aktif;
            ViewBag.Status = daftarStatus;
            ViewBag.Daftar = daftar;
        }

        public IActionResult Index(string? bulan)
        {
            bulan = BulanAman(bulan);
            IsiHalaman(bulan);

            Pembayaran form = new Pembayaran();
            form.Periode = bulan;

            return View(form);
        }

        [HttpPost]
        public IActionResult Create(Pembayaran pembayaran)
        {
            if (ModelState.IsValid)
            {
                Penghuni? penghuni = _db.Penghuni.Find(pembayaran.PenghuniId);
                if (penghuni == null || penghuni.TanggalKeluar != null)
                {
                    ModelState.AddModelError("PenghuniId", "Penghuni tidak ditemukan.");
                }

                DateTime tes;
                bool formatBenar = DateTime.TryParseExact(pembayaran.Periode + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out tes);
                if (!formatBenar)
                {
                    ModelState.AddModelError("Periode", "Bulan harus berformat tahun-bulan, contoh 2026-12.");
                }
            }

            if (!ModelState.IsValid)
            {
                IsiHalaman(BulanAman(pembayaran.Periode));
                return View("Index", pembayaran);
            }

            pembayaran.Id = 0;
            _db.Pembayaran.Add(pembayaran);
            _db.SaveChanges();

            return RedirectToAction("Index", new { bulan = pembayaran.Periode });
        }

        [HttpPost]
        public IActionResult Delete(int id, string? bulan)
        {
            Pembayaran? pembayaran = _db.Pembayaran.Find(id);
            if (pembayaran == null)
            {
                return NotFound();
            }

            _db.Pembayaran.Remove(pembayaran);
            _db.SaveChanges();

            return RedirectToAction("Index", new { bulan = BulanAman(bulan) });
        }
    }
}