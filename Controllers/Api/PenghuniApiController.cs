//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Nico Fajar Raja Nainggolan
//NIM : 2481023
//Mata Kuliah: Pemrograman Framework .NET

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

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var daftar = await _db.Penghuni
            .AsNoTracking()
            .Include(p => p.Kamar)
            .Where(p => p.TanggalKeluar == null)
            .OrderBy(p => p.Id)
            .ToListAsync();

        return Ok(daftar);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var penghuni = await _db.Penghuni
            .AsNoTracking()
            .Include(p => p.Kamar)
            .FirstOrDefaultAsync(p => p.Id == id && p.TanggalKeluar == null);

        if (penghuni == null)
        {
            return NotFound("Penghuni tidak ditemukan.");
        }

        return Ok(penghuni);
    }

    [HttpPost]
    public async Task<IActionResult> Create(PenghuniWriteRequest request)
    {
        var kamar = await _db.Kamar.FirstOrDefaultAsync(k => k.Id == request.KamarId);

        if (kamar == null)
        {
            return BadRequest("Kamar tidak ditemukan.");
        }

        if (kamar.Status == "Terisi")
        {
            return Conflict("Kamar sudah terisi.");
        }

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

        return CreatedAtAction(nameof(GetById), new { id = penghuni.Id }, penghuni);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, PenghuniWriteRequest request)
    {
        var penghuni = await _db.Penghuni
            .FirstOrDefaultAsync(p => p.Id == id && p.TanggalKeluar == null);

        if (penghuni == null)
        {
            return NotFound("Penghuni tidak ditemukan.");
        }

        if (penghuni.KamarId != request.KamarId)
        {
            return BadRequest("Kamar penghuni tidak bisa diubah.");
        }

        penghuni.Nama = request.Nama;
        penghuni.NoHp = request.NoHp;
        penghuni.TanggalMasuk = request.TanggalMasuk;
        penghuni.Pembayaran = request.Pembayaran;

        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var penghuni = await _db.Penghuni
            .FirstOrDefaultAsync(p => p.Id == id && p.TanggalKeluar == null);

        if (penghuni == null)
        {
            return NotFound("Penghuni tidak ditemukan.");
        }

        var kamar = await _db.Kamar.FirstOrDefaultAsync(k => k.Id == penghuni.KamarId);

        if (kamar != null)
        {
            kamar.Status = "Kosong";
        }

        penghuni.TanggalKeluar = DateTime.Today;

        await _db.SaveChangesAsync();

        return NoContent();
    }
}