using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using CafeShop.Data.Repository.IRepository;
using CafeShop.Data.Repository.UnitOfWork;
using CafeShop.Repositories.IRepository;
using CafeShop.Model;
using CafeShop.Service.Helpers;
using CafeShop.Service.IService.Notifications;
using CafeShop.Service.IService.Users;
using CafeShop.Service.Service;
using CafeShop.Uitls;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Moq;
using Xunit;

namespace CafeShop.Test.Services
{
    public class VnPayServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IOrderRepository> _mockOrderRepo;
        private readonly Mock<IOrderStatusHistoryService> _mockHistoryService;
        private readonly Mock<ISignalRService> _mockSignalRService;
        private readonly Mock<ILogger<VnPayService>> _mockLogger;
        private readonly VnPaySettings _settings;
        private readonly VnPayService _vnPayService;

        public VnPayServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockOrderRepo = new Mock<IOrderRepository>();
            _mockHistoryService = new Mock<IOrderStatusHistoryService>();
            _mockSignalRService = new Mock<ISignalRService>();
            _mockLogger = new Mock<ILogger<VnPayService>>();

            _mockUnitOfWork.Setup(u => u.Order).Returns(_mockOrderRepo.Object);

            _settings = new VnPaySettings
            {
                TmnCode = "TESTCODE",
                HashSecret = "ABCDEFGHIJKLMNOPQRSTUVWXYZ123456",
                BaseUrl = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html",
                ReturnUrl = "https://cafeshop.test/payment/vnpay-callback",
                Version = "2.1.0",
                Command = "pay",
                CurrCode = "VND",
                Locale = "vn"
            };

            _vnPayService = new VnPayService(
                _mockUnitOfWork.Object,
                Options.Create(_settings),
                _mockHistoryService.Object,
                _mockSignalRService.Object,
                _mockLogger.Object);
        }

        [Fact]
        public void CreatePaymentUrl_ValidOrder_GeneratesSignedVnPayUrl()
        {
            var order = new Order { OrderId = 42, TotalAmount = 125000 };

            var url = _vnPayService.CreatePaymentUrl(order, "127.0.0.1");

            Assert.StartsWith(_settings.BaseUrl, url);
            Assert.Contains("vnp_TmnCode=TESTCODE", url);
            Assert.Contains("vnp_Amount=12500000", url); // 125000 * 100
            Assert.Contains("vnp_TxnRef=42_", url);
            Assert.Contains("vnp_SecureHash=", url);
        }

        [Fact]
        public async Task CreatePaymentUrlAsync_OtherUsersOrder_ThrowsUnauthorizedAccessException()
        {
            var order = new Order { OrderId = 1, UserId = 99, PaymentStatus = PaymentStatusConstants.Unpaid };
            _mockOrderRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(order);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                _vnPayService.CreatePaymentUrlAsync(1, userId: 1, ipAddress: "127.0.0.1"));
        }

        [Fact]
        public async Task CreatePaymentUrlAsync_AlreadyPaidOrder_ThrowsInvalidOperationException()
        {
            var order = new Order { OrderId = 1, UserId = 5, PaymentStatus = PaymentStatusConstants.Paid };
            _mockOrderRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(order);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _vnPayService.CreatePaymentUrlAsync(1, userId: 5, ipAddress: "127.0.0.1"));
        }

        [Fact]
        public async Task ProcessReturnCallbackAsync_InvalidSignature_ReturnsFailure()
        {
            var query = new QueryCollection(new Dictionary<string, StringValues>
            {
                ["vnp_TxnRef"] = "10_20261204100000",
                ["vnp_ResponseCode"] = "00",
                ["vnp_TransactionStatus"] = "00",
                ["vnp_Amount"] = "5000000",
                ["vnp_SecureHash"] = "INVALID_FAKE_SIGNATURE"
            });

            var result = await _vnPayService.ProcessReturnCallbackAsync(query);

            Assert.False(result.Success);
            Assert.Equal("Chữ ký giao dịch không hợp lệ!", result.Message);
        }

        [Fact]
        public async Task ProcessIpnCallbackAsync_InvalidSignature_ReturnsCode97()
        {
            var query = new QueryCollection(new Dictionary<string, StringValues>
            {
                ["vnp_TxnRef"] = "10_20261204100000",
                ["vnp_ResponseCode"] = "00",
                ["vnp_TransactionStatus"] = "00",
                ["vnp_Amount"] = "5000000",
                ["vnp_SecureHash"] = "TAMPERED_HASH"
            });

            var result = await _vnPayService.ProcessIpnCallbackAsync(query);

            Assert.Equal("97", result.RspCode);
        }
    }
}
