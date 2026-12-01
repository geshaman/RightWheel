using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RightWheel.Application.DTO.Request;
using RightWheel.Domain.Models;
using RightWheel.Infrastructure;

namespace RightWheel.API.Controllers
{
    [ApiController]
    [Route("api/parts")]
    public class PartsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public PartsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PartsQuery partsQuery)
        {
            var query = _db.Parts
                .AsNoTracking()
                .Where(p => p.Quantity > 0);
            if (!string.IsNullOrWhiteSpace(partsQuery.Name))
            {
                query = query.Where(p => EF.Functions.ILike(p.Name, $"%{partsQuery.Name}%"));
            }

            if (!string.IsNullOrWhiteSpace(partsQuery.Brand) || !string.IsNullOrWhiteSpace(partsQuery.Model))
            {
                query = query.Where(p => p.Cars.Any(c =>
                    (string.IsNullOrWhiteSpace(partsQuery.Brand) || c.Brand == partsQuery.Brand) &&
                    (string.IsNullOrWhiteSpace(partsQuery.Model) || c.Model == partsQuery.Model)));
            }

            if (partsQuery.CategoryId != null)
            {
                query = query.Where(p => p.Categories.Any(c => c.Id == partsQuery.CategoryId || c.ParentCategoryId == partsQuery.CategoryId));
            }

            var total = await query.CountAsync();

            query = partsQuery.SortType switch
            {
                SortType.SortDesc => query.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
                _ => query.OrderBy(p => p.Price).ThenBy(p => p.Id)
            };

            var items = await query
                .Skip((partsQuery.Page - 1) * partsQuery.PageSize)
                .Take(partsQuery.PageSize)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.Quantity,
                    p.Description,
                    p.Position,
                    Images = p.Images
                        .Select(i => i.ImageUrl)
                        .ToList(),
                    Categories = p.Categories
                        .Select(c => new 
                        {
                            c.Id,
                            c.Name,
                            c.ParentCategoryId
                        })
                        .ToList(),
                    Cars = p.Cars
                        .Select(c => new
                        {
                            c.Id,
                            c.Brand,
                            c.Model,
                            c.Engine,
                        })
                        .ToList()
                })
                .ToListAsync();
            return Ok(new {items, total});
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            var part = await _db.Parts
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.Quantity,
                    p.Description,
                    p.Position,
                    Images = p.Images
                        .Select(i => i.ImageUrl)
                        .ToList(),
                    Categories = p.Categories
                        .Select(c => new
                        {
                            c.Id,
                            c.Name,
                            c.ParentCategoryId
                        })
                        .ToList(),
                })
                .FirstOrDefaultAsync();
            if (part is null) return NotFound();
            return Ok(part);
        }
    }
}
