namespace CafeShop.Uitls
{
    public static class VoucherSortConstants
    {
        public const string NEWEST = "NEWEST";                 // Mới nhất (theo VoucherId giảm dần)
        public const string OLDEST = "OLDEST";                 // Cũ nhất (theo VoucherId tăng dần)
        public const string ENDING_SOON = "ENDING_SOON";       // Sắp hết hạn trước (EndDate tăng dần)
        public const string DISCOUNT_DESC = "DISCOUNT_DESC";   // Mức giảm giá cao nhất (DiscountValue giảm dần)
        public const string USAGE_DESC = "USAGE_DESC";         // Lượt sử dụng nhiều nhất (UsedCount giảm dần)
    }
}
