using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AutoMapper;
using CafeShop.Data.Repository.IRepository;
using CafeShop.Data.Repository.UnitOfWork;
using CafeShop.DTO.Voucher.Requests;
using CafeShop.DTO.Voucher.Responses;
using CafeShop.Model;
using CafeShop.Repositories.IRepository;
using CafeShop.Service.IService;
using CafeShop.Service.IService.Users;
using CafeShop.Services.Services;
using CafeShop.Uitls;
using Moq;
using Xunit;

namespace CafeShop.Test.Services
{
    public class VoucherServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<ICartRepository> _mockCartRepo;
        private readonly Mock<IVoucherRepository> _mockVoucherRepo;
        private readonly Mock<IUserVoucherRepository> _mockUserVoucherRepo;
        private readonly Mock<IUserVoucherService> _mockUserVoucherService;
        private readonly Mock<IShippingService> _mockShippingService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly VoucherService _voucherService;

        public VoucherServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockCartRepo = new Mock<ICartRepository>();
            _mockVoucherRepo = new Mock<IVoucherRepository>();
            _mockUserVoucherRepo = new Mock<IUserVoucherRepository>();
            _mockUserVoucherService = new Mock<IUserVoucherService>();
            _mockShippingService = new Mock<IShippingService>();
            _mockMapper = new Mock<IMapper>();

            _mockUnitOfWork.Setup(u => u.Cart).Returns(_mockCartRepo.Object);
            _mockUnitOfWork.Setup(u => u.Voucher).Returns(_mockVoucherRepo.Object);
            _mockUnitOfWork.Setup(u => u.UserVoucher).Returns(_mockUserVoucherRepo.Object);

            _voucherService = new VoucherService(
                _mockUnitOfWork.Object,
                _mockMapper.Object,
                _mockUserVoucherService.Object,
                _mockShippingService.Object);
        }

        [Fact]
        public async Task CheckVoucherAsync_EmptyCart_ThrowsArgumentException()
        {
            _mockCartRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<Cart, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync((Cart?)null);

            var request = new CheckVoucherRequestDto { VoucherCode = "GIAM10", IsBuyNow = false };

            await Assert.ThrowsAsync<ArgumentException>(() => _voucherService.CheckVoucherAsync(1, request));
        }

        [Fact]
        public async Task CheckVoucherAsync_VoucherBelowMinOrder_ReturnsInvalidResponse()
        {
            var cart = new Cart
            {
                UserId = 1,
                Status = CartStatus.Active,
                CartItems = new List<CartItem> { new CartItem { UnitPrice = 40000, Quantity = 1 } }
            };
            var now = DateTimeHelper.VietnamNow;
            var voucher = new Voucher
            {
                VoucherId = 1,
                Code = "GIAM20",
                IsActive = true,
                TargetType = VoucherTypeTarget.PUBLIC,
                ApplyType = VoucherApplyType.ORDER,
                DiscountType = DiscountApplyType.FIXED,
                DiscountValue = 20000,
                MinOrderValue = 100000,
                StartDate = now.AddDays(-1),
                EndDate = now.AddDays(5),
                UsageLimit = 100,
                UsedCount = 0
            };

            _mockCartRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<Cart, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(cart);
            _mockVoucherRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<Voucher, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(voucher);

            await Assert.ThrowsAsync<ArgumentException>(() =>
                _voucherService.CheckVoucherAsync(1, new CheckVoucherRequestDto { VoucherCode = "GIAM20", IsBuyNow = false }));
        }

        [Fact]
        public async Task CheckVoucherAsync_ValidPercentOrderVoucher_RespectsMaxDiscountCap()
        {
            var cart = new Cart
            {
                UserId = 1,
                Status = CartStatus.Active,
                CartItems = new List<CartItem> { new CartItem { UnitPrice = 200000, Quantity = 1 } }
            };
            var now = DateTimeHelper.VietnamNow;
            var voucher = new Voucher
            {
                VoucherId = 2,
                Code = "SALE20",
                IsActive = true,
                TargetType = VoucherTypeTarget.PUBLIC,
                ApplyType = VoucherApplyType.ORDER,
                DiscountType = DiscountApplyType.PERCENTAGE,
                DiscountValue = 20, // 20% của 200k = 40k, nhưng MaxDiscountAmount = 30k
                MaxDiscountAmount = 30000,
                MinOrderValue = 50000,
                StartDate = now.AddDays(-1),
                EndDate = now.AddDays(5),
                UsageLimit = 100,
                UsedCount = 0
            };

            _mockCartRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<Cart, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(cart);
            _mockVoucherRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<Voucher, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(voucher);

            _mockShippingService.Setup(s => s.CalculateFeeAsync(2, 200000))
                .ReturnsAsync(15000m);

            var result = await _voucherService.CheckVoucherAsync(1, new CheckVoucherRequestDto { VoucherCode = "SALE20", IsBuyNow = false, DistanceKm = 2 });

            Assert.Equal("SALE20", result.Code);
            Assert.Equal(30000m, result.DiscountAmount);
            Assert.Equal(170000m, result.FinalOrderAmount);
            Assert.Equal(15000m, result.FinalShippingFee);
            Assert.Equal(185000m, result.FinalTotal);
        }
    }
}
