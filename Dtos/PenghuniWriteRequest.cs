//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Nico Fajar Raja Nainggolan
//NIM : 2481023
//Mata Kuliah: Pemrograman Framework .NET
using System.ComponentModel.DataAnnotations;

namespace KosMbakMerry.Dtos;

public class PenghuniWriteRequest
{
    [Required, StringLength(100)]
    public string Nama { get; set; } = "";

    [Required, StringLength(20)]
    public string NoHp { get; set; } = "";

    public DateTime TanggalMasuk { get; set; } = DateTime.Today;

    [Range(0, 100000000)]
    public int Pembayaran { get; set; }

    [Range(1, int.MaxValue)]
    public int KamarId { get; set; }
}