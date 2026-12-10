using RightWheel.Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace RightWheel.Application.DTO.Request
{
    public class PartsQuery : IValidatableObject
    {
        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        [Range(20, 300)]
        public int PageSize { get; set; } = 100;

        public string? Name { get; set; }

        public string? Model { get; set; }

        public string? Brand { get; set; }

        public List<long> CategoryIds { get; set; } = new List<long>();

        public SortType SortType { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (MinPrice < 0 || MaxPrice < 0)
                yield return new ValidationResult("MinPrice и MaxPrice не могут быть отрицательными", new[] {nameof(MinPrice), nameof(MaxPrice)});
            if (MinPrice > MaxPrice)
                yield return new ValidationResult("MinPrice не может быть больше MaxPrice", new[] { nameof(MinPrice), nameof(MaxPrice) });
        }
    }
}
