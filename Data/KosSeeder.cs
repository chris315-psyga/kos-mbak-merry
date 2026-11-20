using System.Data.Common;
using System.Runtime.Intrinsics.X86;
using KosMbakMerry.Models;
namespace KosMbakMerry.Data
{
    public static class KosSeeder
    {
        public static void Isi(ApplicationDbContext db)
        {
            if (db.Kamar.Any())
        {
            return;
        }

        Kamar a1 = new Kamar { NomorKamar = "A1", HargaBulanan = 750000, Status = "Terisi"};
        Kamar a2 = new Kamar { NomorKamar = "A2", HargaBulanan = 750000, Status = "Terisi"};
        Kamar a3 = new Kamar { NomorKamar = "A3", HargaBulanan = 750000, Status = "Terisi"};
        Kamar a4 = new Kamar { NomorKamar = "A4", HargaBulanan = 750000, Status = "Terisi"};
        Kamar a5 = new Kamar { NomorKamar = "A5", HargaBulanan = 750000, Status = "Terisi"};
        Kamar a6 = new Kamar { NomorKamar = "A6", HargaBulanan = 750000, Status = "Terisi"};
        Kamar a7 = new Kamar { NomorKamar = "A7", HargaBulanan = 750000, Status = "Kosong"};
        Kamar a8 = new Kamar { NomorKamar = "A8", HargaBulanan = 750000, Status = "Kosong"};

        db.Kamar.AddRange(a1, a2, a3, a4, a5, a6, a7, a8);
        db.SaveChanges();

        db.Penghuni.AddRange(
            new Penghuni
            {
                Nama = "Prabowo",
                NoHp = "081234567801",
                TanggalMasuk = new DateTime(2026, 8, 1),
                Pembayaran = 750000,
                KamarId = a1.Id
            },
            new Penghuni
            {
                Nama = "Gibran",
                NoHp = "082256782412",
                TanggalMasuk = new DateTime(2026, 9, 1),
                Pembayaran = 500000,
                KamarId = a2.Id
            },
            new Penghuni
            {
                Nama = "Teddy",
                NoHp = "082364992056",
                TanggalMasuk = new DateTime(2026, 7, 15),
                Pembayaran = 750000,
                KamarId = a3.Id
            },
            new Penghuni
            {
                Nama = "Bahlil",
                NoHp = "081256001023",
                TanggalMasuk = new DateTime(2026, 10, 1),
                Pembayaran = 750000,
                KamarId = a4.Id
            },
            new Penghuni
            {
                Nama = "Dadan",
                NoHp = "081396774560",
                TanggalMasuk = new DateTime(2026, 10, 1),
                Pembayaran = 750000,
                KamarId = a5.Id
            },
            new Penghuni
            {
                Nama = "Raffi",
                NoHp = "081234002948",
                TanggalMasuk = new DateTime(2026, 10, 1),
                Pembayaran = 750000,
                KamarId = a6.Id
            }
            );
            db.SaveChanges();
        }
    }
}