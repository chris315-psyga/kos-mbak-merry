//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Nico Fajar Raja Nainggolan
//NIM : 2481023
//Mata Kuliah: Pemrograman Framework .NET
using System.ComponentModel.DataAnnotations;

namespace KosMbakMerry.Dtos;

public class KamarWriteRequest
{
    [Required, StringLength(10)]
    public string NomorKamar { get; set; } = "";

    [Range(1, 100000000)]
    public int HargaBulanan { get; set; }
}