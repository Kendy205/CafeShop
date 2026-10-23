using CafeShop.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CafeShop.Repositories.IRepository
{
    public interface IVoucherRepository : IRepository<Voucher>
    {
        Task<(IEnumerable<Voucher> Vouchers, int TotalCount)> GetAdminVouchersWithPagingAsync(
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
            int pageSize);
    }
}

