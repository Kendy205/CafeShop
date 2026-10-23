using CafeShop.Data.Repository.IRepository;
using CafeShop.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeShop.Data.Repository.IMP
{
    public class FeedbackRepository : Repository<Feedback>, IFeedbackRepository
    {
        private readonly ApplicationDbContext _context;
        public FeedbackRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<(int TotalReviews, double AverageRating, int Five, int Four, int Three, int Two, int One)> GetFeedbackSummaryForProductAsync(int productId)
        {
            var query = dbSet.Where(f => f.ProductId == productId && f.IsVisible);
            
            var totalReviews = await query.CountAsync();
            if (totalReviews == 0) return (0, 0, 0, 0, 0, 0, 0);

            var avgRating = await query.AverageAsync(f => (double)f.Rating);
            
            var groups = await query
                .GroupBy(f => f.Rating)
                .Select(g => new { Rating = g.Key, Count = g.Count() })
                .ToListAsync();

            int five = groups.FirstOrDefault(g => g.Rating == 5)?.Count ?? 0;
            int four = groups.FirstOrDefault(g => g.Rating == 4)?.Count ?? 0;
            int three = groups.FirstOrDefault(g => g.Rating == 3)?.Count ?? 0;
            int two = groups.FirstOrDefault(g => g.Rating == 2)?.Count ?? 0;
            int one = groups.FirstOrDefault(g => g.Rating == 1)?.Count ?? 0;

            return (totalReviews, avgRating, five, four, three, two, one);
        }

        public async Task<bool> ExistsByOrderDetailIdAsync(int orderDetailId)
        {
            return await dbSet.AnyAsync(f => f.OrderDetailId == orderDetailId);
        }

        public async Task<(IEnumerable<Feedback> Feedbacks, int TotalCount)> GetAdminFeedbacksWithPagingAsync(
            int? productId,
            int? rating,
            bool? isVisible,
            bool? hasImages,
            bool? isReplied,
            string? sortBy,
            int pageNumber,
            int pageSize)
        {
            var query = dbSet.AsNoTracking()
                .Include(f => f.Product)
                .Include(f => f.User)
                .Include(f => f.OrderDetail)
                    .ThenInclude(od => od!.Size)
                .Include(f => f.FeedbackImages)
                .Include(f => f.FeedbackReply)
                .AsQueryable();

            if (productId.HasValue)
                query = query.Where(f => f.ProductId == productId.Value);

            if (rating.HasValue)
                query = query.Where(f => f.Rating == rating.Value);

            if (isVisible.HasValue)
                query = query.Where(f => f.IsVisible == isVisible.Value);

            if (hasImages.HasValue)
            {
                if (hasImages.Value)
                    query = query.Where(f => f.FeedbackImages != null && f.FeedbackImages.Any());
                else
                    query = query.Where(f => f.FeedbackImages == null || !f.FeedbackImages.Any());
            }

            if (isReplied.HasValue)
            {
                if (isReplied.Value)
                    query = query.Where(f => f.FeedbackReply != null);
                else
                    query = query.Where(f => f.FeedbackReply == null);
            }

            query = sortBy?.ToLower() switch
            {
                "oldest" => query.OrderBy(f => f.CreatedAt),
                "highest" => query.OrderByDescending(f => f.Rating).ThenByDescending(f => f.CreatedAt),
                "lowest" => query.OrderBy(f => f.Rating).ThenByDescending(f => f.CreatedAt),
                _ => query.OrderByDescending(f => f.CreatedAt)
            };

            int totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Feedback?> GetFeedbackWithDetailsAsync(int feedbackId)
        {
            return await dbSet.AsNoTracking()
                .Include(f => f.Product)
                .Include(f => f.User)
                .Include(f => f.OrderDetail)
                    .ThenInclude(od => od!.Size)
                .Include(f => f.FeedbackImages)
                .Include(f => f.FeedbackReply)
                    .ThenInclude(r => r!.AdminUser)
                .FirstOrDefaultAsync(f => f.FeedbackId == feedbackId);
        }
    }
}
