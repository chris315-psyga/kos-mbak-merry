//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Nico Fajar Raja Nainggolan
//NIM : 2481023
//Mata Kuliah : Pemrograman Framework .NET
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using KosMbakMerry.Data;
using KosMbakMerry.Dtos;
using KosMbakMerry.Models;

namespace KosMbakMerry.Controllers;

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
        public async Task<ActionResult<List<Kamar>>> GetAll()
        {
            return Ok (await _db.Kamar.AsNoTracking()
            .OrderBy(k => k.NomorKamar).ToListAsync());
        }

        //GET /api/kamar/{nomorKamar}
        [HttpGet("{nomorKamar}")]
        public async Task <ActionResult<Kamar>> GetByNomor(string nomorKamar)
        {
            var kamar = await _db.Kamar.AsNoTracking()
                .FirstOrDefaultAsync(k => k.NomorKamar == nomorKamar);
            return kamar is null
                ? NotFound(new { message = "Kamar tidak ditemukan." })
                : Ok(kamar);
        }

        // POST /api/kamar
        [HttpPost]
        public async Task<ActionResult<Kamar>> Create(
            KamarWriteRequest request)
        {
            if (await _db.Kamar.AnyAsync(k => k.NomorKamar == request.NomorKamar))
            return Conflict(new { message = "Nomor kamar sudah ada." });
            
            var kamar = new Kamar
            {
                NomorKamar = request.NomorKamar,
                HargaBulanan = request.HargaBulanan
            };
            
            _db.Kamar.Add(kamar);
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (IsDuplicateKey(ex))
            {
                return Conflict(new { message = "Nomor kamar sudah ada." });
            }
            
            return CreatedAtAction(nameof(GetByNomor),
            new { nomorKamar = kamar.NomorKamar }, kamar);
        }

    [HttpPut("{nomorKamar}")]
    public async Task<IActionResult> Update(
        string nomorKamar, KamarWriteRequest request)
    {
        if (nomorKamar != request.NomorKamar)
            return BadRequest(new
            {
                message = "Nomor kamar di alamat harus sama dengan di data."
            });

        var kamar = await _db.Kamar
            .FirstOrDefaultAsync(k => k.NomorKamar == nomorKamar);
        if (kamar is null)
            return NotFound(new { message = "Kamar tidak ditemukan." });

        kamar.HargaBulanan = request.HargaBulanan;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/kamar/{nomorKamar}
    [HttpDelete("{nomorKamar}")]
    public async Task<IActionResult> Delete(string nomorKamar)
    {
        var kamar = await _db.Kamar
            .FirstOrDefaultAsync(k => k.NomorKamar == nomorKamar);
        if (kamar is null)
            return NotFound(new { message = "Kamar tidak ditemukan." });

        if (await _db.Penghuni.AnyAsync(p => p.KamarId == kamar.Id))
            return Conflict(new { message = "Kamar masih ditempati penghuni." });

        _db.Kamar.Remove(kamar);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static bool IsDuplicateKey(DbUpdateException ex) =>
        ex.InnerException is MySqlException mysql &&
        mysql.Number == 1062;
}