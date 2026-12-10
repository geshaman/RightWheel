using System.ComponentModel.DataAnnotations;

namespace RightWheel.Application.DTO.Request
{
    public class OrderItemRequest
    {
        public long PartId { get; set; }

        [Range(1, int.MaxValue)]
        public int PartQuantity { get; set; }
    }
}
