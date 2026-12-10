using RightWheel.Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace RightWheel.Application.DTO.Request
{
    public class PartRequest
    {
        [RegularExpression(@"^\d+([.,]\d{1,2})?$", ErrorMessage = "Максимум 2 знака после запятой")]
        public decimal Price { get; set; }

        public List<Category> Categories { get; set; } = new List<Category>();

        public List<Car> Cars { get; set; } = new List<Car>();

        [Required]
        public string Name { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public string? Description { get; set; }

        public List<PartImage> Images { get; set; } = new List<PartImage>();

        public Position? Position { get; set; }
    }
}
