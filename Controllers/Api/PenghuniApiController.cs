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
    [Route("api/penghuni")]
    public class PenghuniApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public PenghuniApiController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            List<Penghuni> daftarPenghuni = _db.Penghuni.ToList();

            foreach (Penghuni p in daftarPenghuni)
            {
                p.Kamar = _db.Kamar.Find(p.KamarId);
            }

            return Ok(daftarPenghuni);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            Penghuni? penghuni = _db.Penghuni.Find(id);

            if (penghuni == null)
            {
                return NotFound(new { message = "Penghuni tidak ditemukan." });
            }

            penghuni.Kamar = _db.Kamar.Find(penghuni.KamarId);

            return Ok(penghuni);
        }
    }
}