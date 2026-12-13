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

            if (partsQuery.MinPrice.HasValue)
                query = query.Where(p => p.Price >= partsQuery.MinPrice.Value);

            if (partsQuery.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= partsQuery.MaxPrice.Value);

            if (partsQuery.CategoryIds.Any() )
            {
                query = query.Where(p => p.Categories.Any(c => partsQuery.CategoryIds.Contains(c.Id) || (c.ParentCategoryId.HasValue && partsQuery.CategoryIds.Contains(c.ParentCategoryId.Value))));
            }

            var total = await query.CountAsync();

            query = partsQuery.SortType switch
            {
                SortType.SortDesc => query.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
                SortType.SortAsc => query.OrderBy(p => p.Price).ThenBy(p => p.Id),
                _ => query.OrderBy(p => p.Id)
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
            return Ok(new { items, total });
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
                    Cars = p.Cars
                        .ToList()
                })
                .FirstOrDefaultAsync();
            if (part is null) return NotFound();
            return Ok(part);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> EditById(long id, PartRequest request) 
        {
            var part = await _db.Parts
                .Include(p => p.Cars)
                .Include(p => p.Categories)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (part == null) return NotFound();

            part.Price = request.Price;
            part.Quantity = request.Quantity;
            part.Images = !request.Images.Any() == true ? part.Images : request.Images;
            part.Name = request.Name;
            part.Description = request.Description;
            part.Position = request.Position ?? part.Position;
            part.Categories = !request.Categories.Any() == true ? part.Categories : request.Categories;
            part.Cars = !request.Cars.Any() == true ? part.Cars : request.Cars;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> CreatePart(PartRequest request)
        {
            var part = new Part
            {
                Price = request.Price,
                Name = request.Name,
                Quantity = request.Quantity,
                Description = request.Description,
                Position = request.Position,
                Cars = request.Cars,
                Categories = request.Categories,
                Images = request.Images
            };

            _db.Parts.Add(part);
            await _db.SaveChangesAsync();
            return Ok(new { id = part.Id });
        }
    }
}
