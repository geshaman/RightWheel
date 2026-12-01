using RightWheel.Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace RightWheel.Application.DTO.Request
{
    public class PartsQuery
    {
        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        [Range(20, 300)]
        public int PageSize { get; set; } = 200;

        public string? Name { get; set; }

        public string? Model { get; set; }

        public string? Brand { get; set; }

        public int? CategoryId { get; set; }

        public SortType SortType { get; set; }
    }
}
