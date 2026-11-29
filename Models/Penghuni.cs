//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Nico Fajar Raja Nainggolan
//NIM : 2481023
//Mata Kuliah : Pemrograman Framework .NET
using System.ComponentModel.DataAnnotations;

namespace KosMbakMerry.Models
{
    public class Penghuni
    {
        public int Id {get; set; }

        [Required, StringLength(100)]
        public String Nama {get; set; } ="";

        [Required, StringLength(20)]
        public String NoHp {get; set; } ="";

        public DateTime TanggalMasuk {get; set; } = DateTime.Today;

        public DateTime? TanggalKeluar { get; set; } 

        [Range(0, 100000000)]
        public int Pembayaran {get; set; }

        [Range(1, int.MaxValue)]
        public int KamarId {get; set;}
        
        public Kamar? Kamar {get; set; }
    }
}