using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using CafeShop.Data.Repository.UnitOfWork;
using CafeShop.DTO.Voucher.Requests;
using CafeShop.DTO.Voucher.Responses;
using CafeShop.Model;
using CafeShop.Repositories.IRepository;
using CafeShop.Service.Service.Admin;
using CafeShop.Uitls;
using Moq;
using Xunit;

namespace CafeShop.Test.Services
{
    public class AdminVoucherServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IVoucherRepository> _mockVoucherRepo;
        private readonly Mock<IMapper> _mockMapper;
        private readonly AdminVoucherService _adminVoucherService;

        public AdminVoucherServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockVoucherRepo = new Mock<IVoucherRepository>();
            _mockMapper = new Mock<IMapper>();

            _mockUnitOfWork.Setup(u => u.Voucher).Returns(_mockVoucherRepo.Object);
            _adminVoucherService = new AdminVoucherService(_mockUnitOfWork.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetAllVouchersAsync_ShouldPassFilterToRepository_AndReturnPagedResult()
        {
            // Arrange
            var filter = new AdminVoucherFilterDto
            {
                Keyword = "SUMMER",
                TargetType = VoucherTypeTarget.PUBLIC,
                PageNumber = 1,
                PageSize = 10
            };

            var vouchers = new List<Voucher>
            {
                new Voucher
                {
                    VoucherId = 1,
                    Code = "SUMMER2026",
                    Description = "Giảm giá mùa hè",
                    TargetType = VoucherTypeTarget.PUBLIC,
                    ApplyType = VoucherApplyType.ORDER,
                    DiscountType = DiscountApplyType.FIXED,
                    DiscountValue = 10000,
                    IsActive = true
                }
            };

            _mockVoucherRepo.Setup(r => r.GetAdminVouchersWithPagingAsync(
                filter.Keyword,
                filter.TargetType,
                filter.ApplyType,
                filter.DiscountType,
                filter.IsActive,
                filter.Status,
                filter.StartDateFrom,
                filter.StartDateTo,
                filter.EndDateFrom,
                filter.EndDateTo,
                filter.SortBy,
                filter.PageNumber,
                filter.PageSize
            )).ReturnsAsync((vouchers, 1));

            _mockMapper.Setup(m => m.Map<VoucherDto>(It.IsAny<Voucher>()))
                .Returns<Voucher>(v => new VoucherDto
                {
                    VoucherId = v.VoucherId,
                    Code = v.Code ?? "",
                    Description = v.Description,
                    TargetType = v.TargetType,
                    IsActive = v.IsActive
                });

            // Act
            var result = await _adminVoucherService.GetAllVouchersAsync(filter);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Total);
            Assert.Equal(1, result.Page);
            Assert.Equal(10, result.PageSize);
            Assert.Single(result.Items);
            _mockVoucherRepo.Verify(r => r.GetAdminVouchersWithPagingAsync(
                "SUMMER",
                VoucherTypeTarget.PUBLIC,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                1,
                10
            ), Times.Once);
        }
    }
}
