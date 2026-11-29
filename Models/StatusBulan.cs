//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Nico Fajar Raja Nainggolan
//NIM : 2481023
//Mata Kuliah: Pemrograman Framework .NET

namespace KosMbakMerry.Models;
public class StatusBulan
{
    public int PenghuniId { get; set; }
    public string Nama { get; set; } = "";
    public string NomorKamar { get; set; } = "";
    public string Periode { get; set; } = "";
    public int Tagihan { get; set; }
    public int Dibayar { get; set; }
    public int Sisa { get; set; }
    public string Status { get; set; } = "";

    public static StatusBulan Hitung(Penghuni penghuni, Kamar kamar, List<Pembayaran> semuaPembayaran, string periode)
    {
        int dibayar = 0;

        foreach (Pembayaran b in semuaPembayaran)
        {
            if (b.PenghuniId == penghuni.Id && b.Periode == periode)
            {
                dibayar = dibayar + b.Jumlah;
            }
        }

        int sisa = kamar.HargaBulanan - dibayar;
        if (sisa < 0)
        {
            sisa = 0;
        }

        string status = "Belum bayar";
        if (dibayar >= kamar.HargaBulanan)
        {
            status = "Lunas";
        }
        else if (dibayar > 0)
        {
            status = "Cicilan";
        }

        StatusBulan hasil = new StatusBulan();
        hasil.PenghuniId = penghuni.Id;
        hasil.Nama = penghuni.Nama;
        hasil.NomorKamar = kamar.NomorKamar;
        hasil.Periode = periode;
        hasil.Tagihan = kamar.HargaBulanan;
        hasil.Dibayar = dibayar;
        hasil.Sisa = sisa;
        hasil.Status = status;

        return hasil;
    }
}

public class RiwayatBayar
{
    public Pembayaran Data { get; set; } = new Pembayaran();
    public StatusBulan Bulan { get; set; } = new StatusBulan();
}