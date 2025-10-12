using dotnet_crud_api.Data;
using dotnet_crud_api.Models.DTOs;
using dotnet_crud_api.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using dotnet_crud_api.Data;
using dotnet_crud_api.Models.DTOs;
using dotnet_crud_api.Models.Entities;

namespace dotnet_crud_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdukController : Controller
    {
        private readonly AplikasiDbContext _dbContext;
        public ProdukController(AplikasiDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        // 1. CREATE (POST)
        [HttpPost]
        public async Task<IActionResult> CreateProduk([FromBody] ProdukCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Cek Kategori
            var kategoriEntity = await _dbContext.Kategori.FindAsync(dto.KategoriId);
            if (kategoriEntity == null)
                return BadRequest(new { Message = $"Kategori ID {dto.KategoriId} tidak ditemukan." });

            // DTO → Entity
            var produkEntity = new Produk
            {
                Nama = dto.Nama,
                Harga = dto.Harga,
                KategoriId = dto.KategoriId,
                TanggalDibuat = DateTime.UtcNow // pastikan field ini ada
            };

            try
            {
                _dbContext.Produk.Add(produkEntity);
                await _dbContext.SaveChangesAsync();

                // Entity → DTO Output
                var produkReadDto = new ProdukReadDto
                {
                    Id = produkEntity.Id,
                    Nama = produkEntity.Nama,
                    Harga = produkEntity.Harga,
                    KategoriNama = kategoriEntity.Nama
                };

                return CreatedAtAction(nameof(GetProdukById), new { id = produkReadDto.Id }, produkReadDto);
            }
            catch (DbUpdateException)
            {
                return StatusCode(500, new { Message = "\"Gagal menyimpan produk karena kesalahan d\r\n atabase." });
            }
        }
        //2. READ (GET all)
        [HttpGet]
        public async Task<IActionResult> GetAllProduk()
        {
            var produkList = await _dbContext.Produk
                .Include(p => p.Kategori) // Eager loading untuk mendapatkan data Kategori
                .Select(p => new ProdukReadDto
                {
                    Id = p.Id,
                    Nama = p.Nama,
                    Harga = p.Harga,
                    KategoriNama = p.Kategori.Nama
                })
                .ToListAsync();
            return Ok(produkList);
        }
        //3. READ (GET by ID)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProdukById(int id)
        {
            var produkEntity = await _dbContext.Produk
                .Include(p => p.Kategori) // Eager loading untuk mendapatkan data Kategori
                .FirstOrDefaultAsync(p => p.Id == id);
            if (produkEntity == null)
                return NotFound(new { Message = $"Produk dengan ID {id} tidak ditemukan." });
            var produkReadDto = new ProdukReadDto
            {
                Id = produkEntity.Id,
                Nama = produkEntity.Nama,
                Harga = produkEntity.Harga,
                KategoriNama = produkEntity.Kategori.Nama
            };
            return Ok(produkReadDto);
        }
        //4. UPDATE (PUT)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduk(int id, [FromBody] ProdukCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var produkEntity = await _dbContext.Produk.FindAsync(id);
            if (produkEntity == null)
                return NotFound(new { Message = $"Produk dengan ID {id} tidak ditemukan." });
            // Cek Kategori
            var kategoriEntity = await _dbContext.Kategori.FindAsync(dto.KategoriId);
            if (kategoriEntity == null)
                return BadRequest(new { Message = $"Kategori ID {dto.KategoriId} tidak ditemukan." });
            // Update fields
            produkEntity.Nama = dto.Nama;
            produkEntity.Harga = dto.Harga;
            produkEntity.KategoriId = dto.KategoriId;
            try
            {
                await _dbContext.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateException)
            {
                return StatusCode(500, new { Message = "Gagal memperbarui produk karena kesalahan database." });
            }
        }
        //5. DELETE (DELETE)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduk(int id)
        {
            var produkEntity = await _dbContext.Produk.FindAsync(id);
            if (produkEntity == null)
                return NotFound(new { Message = $"Produk dengan ID {id} tidak ditemukan." });
            _dbContext.Produk.Remove(produkEntity);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
        }
}
