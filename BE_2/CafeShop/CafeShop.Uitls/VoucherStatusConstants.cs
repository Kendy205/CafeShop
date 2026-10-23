namespace CafeShop.Uitls
{
    public static class VoucherStatusConstants
    {
        public const string ONGOING = "ONGOING";       // Đang diễn ra (còn hạn và còn lượt dùng)
        public const string ACTIVE = "ACTIVE";         // Đang hoạt động
        public const string UPCOMING = "UPCOMING";     // Sắp diễn ra (chưa tới ngày bắt đầu)
        public const string EXPIRED = "EXPIRED";       // Đã hết hạn sử dụng
        public const string EXHAUSTED = "EXHAUSTED";   // Đã hết lượt sử dụng toàn hệ thống
    }
}
