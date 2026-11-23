//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Nico Fajar Raja Nainggolan
//NIM : 2481023
using Microsoft.AspNetCore.Mvc;
using KosMbakMerry.Data;
using KosMbakMerry.Models;

namespace KosMbakMerry.Controllers
{
    [ApiController]
    [Route("api/kamar")]
    public class KamarApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public KamarApiController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET api/kamar
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Kamar> daftarKamar = _db.Kamar.ToList();

            return Ok(daftarKamar);
        }

        [HttpGet("{nomorKamar}")]
        public IActionResult GetByNomor(string nomorKamar)
        {
            List<Kamar> daftarKamar = _db.Kamar.ToList();
            foreach (Kamar k in daftarKamar)
            {
                if (k.NomorKamar.ToUpper() == nomorKamar.ToUpper())
                {
                    return Ok(k);
                }    
            }
            return NotFound(new { message = "Kamar tidak ditemukan." });
        }
    }
}