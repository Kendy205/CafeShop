using System;
using System.ComponentModel.DataAnnotations;

namespace CafeShop.DTO.Voucher.Requests
{
    public class AdminVoucherFilterDto
    {
        public string? Keyword { get; set; }
        public string? TargetType { get; set; }
        public string? ApplyType { get; set; }
        public string? DiscountType { get; set; }
        public bool? IsActive { get; set; }
        public string? Status { get; set; } // "ongoing", "upcoming", "expired", "exhausted"
        public DateTime? StartDateFrom { get; set; }
        public DateTime? StartDateTo { get; set; }
        public DateTime? EndDateFrom { get; set; }
        public DateTime? EndDateTo { get; set; }
        public string? SortBy { get; set; } // "newest", "oldest", "ending_soon", "discount_desc", "usage_desc"

        [Range(1, int.MaxValue)]
        public int PageNumber { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
    }
}
