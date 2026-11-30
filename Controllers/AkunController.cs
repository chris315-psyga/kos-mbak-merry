//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Nico Fajar Raja Nainggolan
//NIM : 2481023
//Mata Kuliah: Pemrograman Framework .NET
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using KosMbakMerry.Models;

namespace KosMbakMerry.Controllers
{
    public class AkunController : Controller
    {
        private readonly IConfiguration _config;

        public AkunController(IConfiguration config)
        {
            _config = config;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? usernameAsli = _config["Admin:Username"];
            string? passwordAsli = _config["Admin:Password"];

            if (usernameAsli == null || passwordAsli == null)
            {
                ModelState.AddModelError("", "Akun admin belum diatur di user-secrets.");
                return View(model);
            }

            if (model.Username != usernameAsli || model.Password != passwordAsli)
            {
                ModelState.AddModelError("", "Username atau password salah.");
                return View(model);
            }

            var claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.Name, model.Username));
            var identity = new ClaimsIdentity(claims, "Cookies");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("Cookies", principal);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("Cookies");
            return RedirectToAction("Login");
        }
    }
}