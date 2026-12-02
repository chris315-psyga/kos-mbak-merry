//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Nico Fajar Raja Nainggolan
//NIM : 2481023
//Mata Kuliah: Pemrograman Framework .NET
using System.ComponentModel.DataAnnotations;

namespace KosMbakMerry.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Username wajib diisi.")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Password wajib diisi.")]
    public string Password { get; set; } = "";
}