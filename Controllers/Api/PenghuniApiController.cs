//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Nico Fajar Raja Nainggolan
//NIM : 2481023
//Mata Kuliah : Pemrograman Framework .NET
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KosMbakMerry.Data;
using KosMbakMerry.Dtos;
using KosMbakMerry.Models;

namespace KosMbakMerry.Controllers;

[ApiController]
[Route("api/penghuni")]
public class PenghuniApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public PenghuniApiController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET /api/penghuni
    [HttpGet]
    public async Task<ActionResult<List<Penghuni>>> GetAll()
    {
        return Ok(await _db.Penghuni.AsNoTracking()
            .Include(p => p.Kamar)
            .OrderBy(p => p.Id).ToListAsync());
    }

    // GET /api/penghuni/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Penghuni>> GetById(int id)
    {
        var penghuni = await _db.Penghuni.AsNoTracking()
            .Include(p => p.Kamar)
            .FirstOrDefaultAsync(p => p.Id == id);
        return penghuni is null
            ? NotFound(new { message = "Penghuni tidak ditemukan." })
            : Ok(penghuni);
    }

    // POST /api/penghuni
    [HttpPost]
    public async Task<ActionResult<Penghuni>> Create(
        PenghuniWriteRequest request)
    {
        var kamar = await _db.Kamar
            .FirstOrDefaultAsync(k => k.Id == request.KamarId);
        if (kamar is null)
            return BadRequest(new { message = "Kamar tidak ditemukan." });

        if (kamar.Status == "Terisi")
            return Conflict(new { message = "Kamar sudah terisi." });

        var penghuni = new Penghuni
        {
            Nama = request.Nama,
            NoHp = request.NoHp,
            TanggalMasuk = request.TanggalMasuk,
            Pembayaran = request.Pembayaran,
            KamarId = request.KamarId
        };

        kamar.Status = "Terisi";
        _db.Penghuni.Add(penghuni);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById),
            new { id = penghuni.Id }, penghuni);
    }

    // PUT /api/penghuni/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id, PenghuniWriteRequest request)
    {
        var penghuni = await _db.Penghuni
            .FirstOrDefaultAsync(p => p.Id == id);
        if (penghuni is null)
            return NotFound(new { message = "Penghuni tidak ditemukan." });

        if (penghuni.KamarId != request.KamarId)
            return BadRequest(new
            {
                message = "Kamar penghuni tidak bisa diubah lewat PUT."
            });

        penghuni.Nama = request.Nama;
        penghuni.NoHp = request.NoHp;
        penghuni.TanggalMasuk = request.TanggalMasuk;
        penghuni.Pembayaran = request.Pembayaran;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/penghuni/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var penghuni = await _db.Penghuni
            .FirstOrDefaultAsync(p => p.Id == id);
        if (penghuni is null)
            return NotFound(new { message = "Penghuni tidak ditemukan." });

        var kamar = await _db.Kamar
            .FirstOrDefaultAsync(k => k.Id == penghuni.KamarId);
        if (kamar is not null)
            kamar.Status = "Kosong";

        _db.Penghuni.Remove(penghuni);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}