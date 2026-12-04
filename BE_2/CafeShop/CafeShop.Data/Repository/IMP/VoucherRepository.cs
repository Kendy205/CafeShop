using CafeShop.Data;
using CafeShop.Data.Repository.IMP;
using CafeShop.Model;
using CafeShop.Repositories.IRepository;
using CafeShop.Uitls;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CafeShop.Repositories.Repository
{
    public class VoucherRepository : Repository<Voucher>, IVoucherRepository
    {
        public VoucherRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<(IEnumerable<Voucher> Vouchers, int TotalCount)> GetAdminVouchersWithPagingAsync(
            string? keyword,
            string? targetType,
            string? applyType,
            string? discountType,
            bool? isActive,
            string? status,
            DateTime? startDateFrom,
            DateTime? startDateTo,
            DateTime? endDateFrom,
            DateTime? endDateTo,
            string? sortBy,
            int pageNumber,
            int pageSize)
        {
            var query = dbSet.AsNoTracking()
                .Include(v => v.UserVouchers)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                query = query.Where(v =>
                    (v.Code != null && v.Code.ToLower().Contains(kw)) ||
                    (v.Description != null && v.Description.ToLower().Contains(kw))
                );
            }

            // 1. Lọc theo đối tượng áp dụng (PUBLIC: Toàn shop / USER: Khách hàng chỉ định)
            if (!string.IsNullOrWhiteSpace(targetType))
            {
                if (VoucherTypeTarget.IsUser(targetType))
                {
                    query = query.Where(v => v.TargetType == VoucherTypeTarget.USER);
                }
                else if (VoucherTypeTarget.IsPublic(targetType))
                {
                    query = query.Where(v => v.TargetType == VoucherTypeTarget.PUBLIC);
                }
            }

            // 2. Lọc theo loại áp dụng (ORDER: Giảm giá đơn hàng / SHIPPING: Giảm phí vận chuyển)
            if (!string.IsNullOrWhiteSpace(applyType))
            {
                var normApply = applyType.Trim().ToUpper();
                if (normApply == VoucherApplyType.ORDER)
                {
                    query = query.Where(v => v.ApplyType == VoucherApplyType.ORDER);
                }
                else if (normApply == VoucherApplyType.SHIPPING)
                {
                    query = query.Where(v => v.ApplyType == VoucherApplyType.SHIPPING);
                }
            }

            // 3. Lọc theo hình thức giảm giá (PERCENTAGE: Theo phần trăm / FIXED: Số tiền cố định)
            if (!string.IsNullOrWhiteSpace(discountType))
            {
                var normDiscount = discountType.Trim().ToUpper();
                if (normDiscount == DiscountApplyType.PERCENTAGE)
                {
                    query = query.Where(v => v.DiscountType == DiscountApplyType.PERCENTAGE);
                }
                else if (normDiscount == DiscountApplyType.FIXED)
                {
                    query = query.Where(v => v.DiscountType == DiscountApplyType.FIXED);
                }
            }

            // 4. Lọc theo trạng thái kích hoạt (true: Đang bật / false: Tạm dừng)
            if (isActive.HasValue)
            {
                query = query.Where(v => v.IsActive == isActive.Value);
            }

            // 5. Lọc theo khoảng ngày bắt đầu
            if (startDateFrom.HasValue)
            {
                query = query.Where(v => v.StartDate >= startDateFrom.Value);
            }

            if (startDateTo.HasValue)
            {
                var stTo = startDateTo.Value.TimeOfDay == TimeSpan.Zero
                    ? startDateTo.Value.Date.AddDays(1).AddTicks(-1)
                    : startDateTo.Value;
                query = query.Where(v => v.StartDate <= stTo);
            }

            // 6. Lọc theo khoảng ngày kết thúc
            if (endDateFrom.HasValue)
            {
                query = query.Where(v => v.EndDate >= endDateFrom.Value);
            }

            if (endDateTo.HasValue)
            {
                var etTo = endDateTo.Value.TimeOfDay == TimeSpan.Zero
                    ? endDateTo.Value.Date.AddDays(1).AddTicks(-1)
                    : endDateTo.Value;
                query = query.Where(v => v.EndDate <= etTo);
            }

            // 7. Lọc theo trạng thái hiệu lực của voucher
            if (!string.IsNullOrWhiteSpace(status))
            {
                var now = DateTimeHelper.VietnamNow;
                var normStatus = status.Trim().ToUpper();

                switch (normStatus)
                {
                    case VoucherStatusConstants.ONGOING:   // Đang diễn ra (còn hạn và còn lượt dùng)
                    case VoucherStatusConstants.ACTIVE:    // Đang hoạt động
                        query = query.Where(v => v.StartDate <= now && v.EndDate >= now && (v.UsageLimit == 0 || v.UsedCount < v.UsageLimit));
                        break;
                    case VoucherStatusConstants.UPCOMING:  // Sắp diễn ra (chưa đến ngày bắt đầu)
                        query = query.Where(v => v.StartDate > now);
                        break;
                    case VoucherStatusConstants.EXPIRED:   // Đã hết hạn sử dụng
                        query = query.Where(v => v.EndDate < now);
                        break;
                    case VoucherStatusConstants.EXHAUSTED: // Đã hết lượt dùng toàn hệ thống
                        query = query.Where(v => v.UsageLimit > 0 && v.UsedCount >= v.UsageLimit);
                        break;
                }
            }

            // 8. Sắp xếp danh sách voucher
            var normSort = sortBy?.Trim().ToUpper();
            query = normSort switch
            {
                VoucherSortConstants.OLDEST => query.OrderBy(v => v.VoucherId),                 // Cũ nhất
                VoucherSortConstants.ENDING_SOON => query.OrderBy(v => v.EndDate),             // Sắp hết hạn trước
                VoucherSortConstants.DISCOUNT_DESC => query.OrderByDescending(v => v.DiscountValue), // Mức giảm giá cao nhất
                VoucherSortConstants.USAGE_DESC => query.OrderByDescending(v => v.UsedCount),       // Lượt dùng nhiều nhất
                _ => query.OrderByDescending(v => v.VoucherId)                                 // Mặc định: Mới nhất (NEWEST)
            };

            var totalCount = await query.CountAsync();
            var vouchers = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (vouchers, totalCount);
        }
    }
}

