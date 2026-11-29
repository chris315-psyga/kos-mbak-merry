//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Nico Fajar Raja Nainggolan
//NIM : 2481023
//Mata kuliah : Pemrograman Framework.Net
using System.ComponentModel.DataAnnotations;
namespace KosMbakMerry.Models;
    public class Pembayaran
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int PenghuniId { get; set; }

        public Penghuni? Penghuni { get; set; }

        [Required, StringLength(7)]
        public string Periode { get; set; } = "";

        public DateTime TanggalBayar { get; set; } = DateTime.Today;

        [Range(1, 100000000)]
        public int Jumlah {  get; set; }
    }
