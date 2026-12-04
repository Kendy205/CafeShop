using CafeShop.Model;
using CafeShop.Repositories.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeShop.Data.Repository.IRepository
{
    public interface IFeedbackRepository: IRepository<Feedback>
    {
        Task<(int TotalReviews, double AverageRating, int Five, int Four, int Three, int Two, int One)> GetFeedbackSummaryForProductAsync(int productId);
        Task<bool> ExistsByOrderDetailIdAsync(int orderDetailId);
        Task<(IEnumerable<Feedback> Feedbacks, int TotalCount)> GetAdminFeedbacksWithPagingAsync(
            int? productId,
            int? rating,
            bool? isVisible,
            bool? hasImages,
            bool? isReplied,
            string? sortBy,
            int pageNumber,
            int pageSize);
        Task<Feedback?> GetFeedbackWithDetailsAsync(int feedbackId);
    }
}
