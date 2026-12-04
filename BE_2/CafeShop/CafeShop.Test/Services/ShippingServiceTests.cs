using System;
using System.Linq.Expressions;
using System.Threading.Tasks;
using CafeShop.Data.Repository.IRepository;
using CafeShop.Data.Repository.UnitOfWork;
using CafeShop.Model;
using CafeShop.Service.Service;
using Moq;
using Xunit;

namespace CafeShop.Test.Services
{
    public class ShippingServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IShippingConfigRepository> _mockShippingRepo;
        private readonly ShippingService _shippingService;

        public ShippingServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockShippingRepo = new Mock<IShippingConfigRepository>();
            _mockUnitOfWork.Setup(u => u.ShippingConfig).Returns(_mockShippingRepo.Object);
            _shippingService = new ShippingService(_mockUnitOfWork.Object);
        }

        private static ShippingConfig CreateConfig() => new()
        {
            BaseDistanceKm = 2,
            BaseFee = 15000,
            ExtraFeePerKm = 5000,
            MaxDistanceKm = 15,
            IsFreeShippingEnabled = true,
            FreeShippingThreshold = 200000,
            NightHourStart = 22,
            NightHourEnd = 6,
            NightSurcharge = 0,
            PeakHourStart = 11,
            PeakHourEnd = 13,
            PeakHourSurcharge = 0,
            WeekendSurcharge = 0
        };

        [Fact]
        public async Task CalculateFeeAsync_NoConfig_ThrowsException()
        {
            _mockShippingRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<ShippingConfig, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync((ShippingConfig?)null);

            await Assert.ThrowsAsync<Exception>(() => _shippingService.CalculateFeeAsync(3));
        }

        [Fact]
        public async Task CalculateFeeAsync_ExceedsMaxDistance_ThrowsArgumentException()
        {
            var config = CreateConfig();
            _mockShippingRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<ShippingConfig, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(config);

            await Assert.ThrowsAsync<ArgumentException>(() => _shippingService.CalculateFeeAsync(20));
        }

        [Fact]
        public async Task CalculateFeeAsync_OrderAboveFreeShippingThreshold_ReturnsZero()
        {
            var config = CreateConfig();
            _mockShippingRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<ShippingConfig, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(config);

            var fee = await _shippingService.CalculateFeeAsync(5, 250000);

            Assert.Equal(0m, fee);
        }

        [Fact]
        public async Task CalculateFeeAsync_WithinBaseDistance_ReturnsBaseFee()
        {
            var config = CreateConfig();
            _mockShippingRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<ShippingConfig, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(config);

            var fee = await _shippingService.CalculateFeeAsync(1.5, 50000);

            Assert.Equal(15000m, fee);
        }

        [Fact]
        public async Task CalculateFeeAsync_BeyondBaseDistance_AddsRoundedExtraKmFee()
        {
            var config = CreateConfig();
            _mockShippingRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<ShippingConfig, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(config);

            // 3.2 km -> vượt 1.2 km -> làm tròn lên 2 km * 5000 = 10000 + 15000 = 25000
            var fee = await _shippingService.CalculateFeeAsync(3.2, 50000);

            Assert.Equal(25000m, fee);
        }
    }
}
