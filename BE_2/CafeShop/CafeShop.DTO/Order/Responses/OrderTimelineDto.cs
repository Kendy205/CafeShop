using System;

namespace CafeShop.DTO.Order.Responses
{
    public class OrderTimelineDto
    {
        public string Status { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;
        public DateTime ChangedAt { get; set; }
    }
}
