//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Fajar Raja Nico Nainggolan
//NIM : 2481023
//Mata Kuliah : Pemrograman Framework .NET
using System.ComponentModel.DataAnnotations;

namespace KosMbakMerry.Models
{
    public class Kamar
    {
        public int Id {get;set; }

        [Required, StringLength(10)]
        public String NomorKamar {get; set; } ="";

        [Range(1, 100000000)]
        public int HargaBulanan {get; set; }

        [Required, StringLength(10)]
        public String Status {get; set; } ="Kosong";
    }
}