using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CafeShop.Data.Repository.IRepository;
using CafeShop.Data.Repository.UnitOfWork;
using CafeShop.DTO.News.Responses;
using CafeShop.Model;
using CafeShop.Repositories.IRepository;
using CafeShop.Service.Helpers;
using CafeShop.Service.IService;
using CafeShop.Service.Service;
using CafeShop.Uitls;
using Moq;
using Xunit;

namespace CafeShop.Test.Services
{
    public class NewsServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<INewsRepository> _mockNewsRepo;
        private readonly Mock<IRedisCacheService> _mockRedisCache;
        private readonly NewsService _newsService;

        public NewsServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockNewsRepo = new Mock<INewsRepository>();
            _mockRedisCache = new Mock<IRedisCacheService>();

            _mockUnitOfWork.Setup(u => u.News).Returns(_mockNewsRepo.Object);
            _mockRedisCache.Setup(c => c.GetVersionAsync("news:ver")).ReturnsAsync(1);
            _newsService = new NewsService(_mockUnitOfWork.Object, _mockRedisCache.Object);
        }

        [Fact]
        public async Task GetPublicNewsAsync_CacheHit_ReturnsCachedData()
        {
            // Arrange
            var cacheKey = "news:list:p1s10k:v1";
            var cachedData = new PagedResult<NewsListResponseDto>
            {
                Items = new List<NewsListResponseDto> { new NewsListResponseDto { Title = "Cached News" } },
                Total = 1,
                Page = 1,
                PageSize = 10
            };

            _mockRedisCache.Setup(c => c.GetAsync<PagedResult<NewsListResponseDto>>(cacheKey))
                .ReturnsAsync(cachedData);

            // Act
            var result = await _newsService.GetPublicNewsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Single(result.Items);
            Assert.Equal("Cached News", result.Items.First().Title);
            _mockNewsRepo.Verify(r => r.GetNewsSummaryAsync(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetPublicNewsAsync_CacheMiss_ReturnsDataFromRepository()
        {
            // Arrange
            var cacheKey = "news:list:p1s10k:v1";

            _mockRedisCache.Setup(c => c.GetAsync<PagedResult<NewsListResponseDto>>(cacheKey))
                .ReturnsAsync((PagedResult<NewsListResponseDto>?)null);

            var newsList = new List<NewsSummaryModel>
            {
                new NewsSummaryModel { NewsId = 1, Title = "Repo News", Status = NewsStatus.Published }
            };

            _mockNewsRepo.Setup(r => r.CountNewsSummaryAsync(null, null, true))
                .ReturnsAsync(1);

            _mockNewsRepo.Setup(r => r.GetNewsSummaryAsync(null, null, true, 1, 10))
                .ReturnsAsync(newsList);

            // Act
            var result = await _newsService.GetPublicNewsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Single(result.Items);
            Assert.Equal("Repo News", result.Items.First().Title);
        }

        [Fact]
        public async Task GetPublicNewsAsync_CacheMiss_CachesRepositoryResult()
        {
            // Arrange
            var cacheKey = "news:list:p1s10k:v1";

            _mockRedisCache.Setup(c => c.GetAsync<PagedResult<NewsListResponseDto>>(cacheKey))
                .ReturnsAsync((PagedResult<NewsListResponseDto>?)null);

            var newsList = new List<NewsSummaryModel>
            {
                new NewsSummaryModel { NewsId = 1, Title = "Repo News", Status = NewsStatus.Published }
            };

            _mockNewsRepo.Setup(r => r.CountNewsSummaryAsync(null, null, true))
                .ReturnsAsync(1);

            _mockNewsRepo.Setup(r => r.GetNewsSummaryAsync(null, null, true, 1, 10))
                .ReturnsAsync(newsList);

            // Act
            await _newsService.GetPublicNewsAsync();

            // Assert
            _mockRedisCache.Verify(c => c.SetAsync(cacheKey, It.IsAny<PagedResult<NewsListResponseDto>>(), It.IsAny<TimeSpan>()), Times.Once);
        }
    }
}
