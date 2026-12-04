using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AutoMapper;
using CafeShop.Data.Repository.UnitOfWork;
using CafeShop.DTO.Notifications;
using CafeShop.Model;
using CafeShop.Repositories.IRepository;
using CafeShop.Service.IService;
using CafeShop.Service.IService.Notifications;
using CafeShop.Service.IService.Users;
using CafeShop.Service.Service.Admin;
using CafeShop.Services.Services;
using CafeShop.Uitls;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;
using Xunit;

namespace CafeShop.Test.Services
{
    public class OrderRealtimeNotificationTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IOrderRepository> _mockOrderRepo;
        private readonly Mock<IUserRepository> _mockUserRepo;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<ISignalRService> _mockSignalRService;
        private readonly Mock<IOrderStatusHistoryService> _mockHistoryService;
        private readonly Mock<IDbContextTransaction> _mockTransaction;
        private readonly Mock<IRedisCacheService> _mockRedisCache;

        public OrderRealtimeNotificationTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockOrderRepo = new Mock<IOrderRepository>();
            _mockUserRepo = new Mock<IUserRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockSignalRService = new Mock<ISignalRService>();
            _mockHistoryService = new Mock<IOrderStatusHistoryService>();
            _mockTransaction = new Mock<IDbContextTransaction>();
            _mockRedisCache = new Mock<IRedisCacheService>();

            _mockUnitOfWork.Setup(u => u.Order).Returns(_mockOrderRepo.Object);
            _mockUnitOfWork.Setup(u => u.User).Returns(_mockUserRepo.Object);
            _mockUnitOfWork.Setup(u => u.BeginTransactionAsync()).ReturnsAsync(_mockTransaction.Object);
        }

        [Fact]
        public async Task UpdateOrderStatusAsync_TriggersRealtimeNotificationToOrderManagementGroup()
        {
            // Arrange
            int adminId = 2;
            int orderId = 101;
            string newStatus = OrderStatus.Confirmed;

            var existingOrder = new Order
            {
                OrderId = orderId,
                UserId = 5,
                CurrentStatus = OrderStatus.Pending,
                PaymentMethod = PaymentMethodConstants.COD,
                PaymentStatus = PaymentStatusConstants.Unpaid,
                TotalAmount = 50000,
                User = new User { UserId = 5, FullName = "Nguyễn Văn Khách" }
            };

            var staffUser = new User
            {
                UserId = adminId,
                FullName = "Nhân viên Pha chế A"
            };

            _mockOrderRepo.Setup(r => r.GetFirstOrDefaultAsync(
                It.IsAny<Expression<Func<Order, bool>>>(),
                It.IsAny<string>()
            )).ReturnsAsync(existingOrder);

            _mockUserRepo.Setup(r => r.GetFirstOrDefaultAsync(
                It.IsAny<Expression<Func<User, bool>>>(),
                It.IsAny<string>()
            )).ReturnsAsync(staffUser);

            var adminOrderService = new AdminOrderService(
                _mockUnitOfWork.Object,
                _mockMapper.Object,
                _mockSignalRService.Object,
                _mockHistoryService.Object,
                _mockRedisCache.Object
            );

            // Act
            await adminOrderService.UpdateOrderStatusAsync(adminId, orderId, newStatus);

            // Assert: Gửi thông báo cho khách hàng
            _mockSignalRService.Verify(s => s.NotifyOrderStatusToUserAsync(
                existingOrder.UserId,
                orderId,
                newStatus
            ), Times.Once);

            // Assert: Gửi thông báo cho nhóm OrderManagement (Admin & Staff)
            _mockSignalRService.Verify(s => s.NotifyOrderEventAsync(
                It.Is<OrderNotificationDto>(dto =>
                    dto.OrderId == orderId &&
                    dto.OrderStatus == newStatus &&
                    dto.ActionUserId == adminId &&
                    dto.ActionUserName == staffUser.FullName &&
                    dto.NotificationType == NotificationTypes.OrderStatusChanged
                )
            ), Times.Once);
        }

        [Fact]
        public void NotificationConstants_HaveCorrectExpectedValues()
        {
            Assert.Equal("ReceiveOrderNotification", NotificationEvents.OrderNotification);
            Assert.Equal("OrderManagement", NotificationEvents.OrderManagementGroup);
            Assert.Equal("NewOrder", NotificationTypes.NewOrder);
            Assert.Equal("OrderCancelled", NotificationTypes.OrderCancelled);
            Assert.Equal("PaymentSuccess", NotificationTypes.PaymentSuccess);
            Assert.Equal("OrderStatusChanged", NotificationTypes.OrderStatusChanged);
        }

        [Fact]
        public async Task CancelOrderAsync_WhenOrderIsUnpaidVnPay_DoesNotSendCancellationSignalRToStaffOrAdmin()
        {
            // Arrange
            int userId = 10;
            int orderId = 200;

            var unpaidVnPayOrder = new Order
            {
                OrderId = orderId,
                UserId = userId,
                CurrentStatus = OrderStatus.Pending,
                PaymentMethod = PaymentMethodConstants.VNPAY,
                PaymentStatus = PaymentStatusConstants.Unpaid,
                TotalAmount = 75000,
                OrderDetails = new List<OrderDetail>()
            };

            _mockOrderRepo.Setup(r => r.GetFirstOrDefaultAsync(
                It.IsAny<Expression<Func<Order, bool>>>(),
                It.IsAny<string>()
            )).ReturnsAsync(unpaidVnPayOrder);

            var mockVoucherService = new Mock<IVoucherService>();
            var mockShippingService = new Mock<IShippingService>();
            var mockVnPayService = new Mock<IVnPayService>();

            var orderService = new OrderService(
                _mockUnitOfWork.Object,
                _mockMapper.Object,
                mockVoucherService.Object,
                mockShippingService.Object,
                _mockSignalRService.Object,
                _mockHistoryService.Object,
                mockVnPayService.Object,
                _mockRedisCache.Object
            );

            // Act
            await orderService.CancelOrderAsync(userId, orderId);

            // Assert: KHÔNG gửi SignalR thông báo hủy đơn cho Admin/Staff vì đơn này chưa từng được nhận
            _mockSignalRService.Verify(s => s.NotifyOrderEventAsync(It.IsAny<OrderNotificationDto>()), Times.Never);
        }

        [Fact]
        public async Task CancelOrderAsync_WhenOrderIsCod_SendsCancellationSignalRToStaffAndAdmin()
        {
            // Arrange
            int userId = 10;
            int orderId = 201;

            var codOrder = new Order
            {
                OrderId = orderId,
                UserId = userId,
                CurrentStatus = OrderStatus.Pending,
                PaymentMethod = PaymentMethodConstants.COD,
                PaymentStatus = PaymentStatusConstants.Unpaid,
                TotalAmount = 90000,
                OrderDetails = new List<OrderDetail>()
            };

            var user = new User { UserId = userId, FullName = "Trần Khách COD" };

            _mockOrderRepo.Setup(r => r.GetFirstOrDefaultAsync(
                It.IsAny<Expression<Func<Order, bool>>>(),
                It.IsAny<string>()
            )).ReturnsAsync(codOrder);

            _mockUserRepo.Setup(r => r.GetFirstOrDefaultAsync(
                It.IsAny<Expression<Func<User, bool>>>(),
                It.IsAny<string>()
            )).ReturnsAsync(user);

            var mockVoucherService = new Mock<IVoucherService>();
            var mockShippingService = new Mock<IShippingService>();
            var mockVnPayService = new Mock<IVnPayService>();

            var orderService = new OrderService(
                _mockUnitOfWork.Object,
                _mockMapper.Object,
                mockVoucherService.Object,
                mockShippingService.Object,
                _mockSignalRService.Object,
                _mockHistoryService.Object,
                mockVnPayService.Object,
                _mockRedisCache.Object
            );

            // Act
            await orderService.CancelOrderAsync(userId, orderId);

            // Assert: Đơn COD ĐƯỢC gửi thông báo hủy cho Admin/Staff
            _mockSignalRService.Verify(s => s.NotifyOrderEventAsync(
                It.Is<OrderNotificationDto>(dto =>
                    dto.OrderId == orderId &&
                    dto.NotificationType == NotificationTypes.OrderCancelled &&
                    dto.OrderStatus == OrderStatus.Cancelled
                )
            ), Times.Once);
        }

        [Fact]
        public async Task CancelOrderAsync_WhenOrderIsPaid_ThrowsArgumentExceptionAndDirectsToHotline()
        {
            // Arrange
            int userId = 10;
            int orderId = 202;

            var paidOrder = new Order
            {
                OrderId = orderId,
                UserId = userId,
                CurrentStatus = OrderStatus.Pending,
                PaymentMethod = PaymentMethodConstants.VNPAY,
                PaymentStatus = PaymentStatusConstants.Paid,
                TotalAmount = 120000,
                OrderDetails = new List<OrderDetail>()
            };

            _mockOrderRepo.Setup(r => r.GetFirstOrDefaultAsync(
                It.IsAny<Expression<Func<Order, bool>>>(),
                It.IsAny<string>()
            )).ReturnsAsync(paidOrder);

            var mockVoucherService = new Mock<IVoucherService>();
            var mockShippingService = new Mock<IShippingService>();
            var mockVnPayService = new Mock<IVnPayService>();

            var orderService = new OrderService(
                _mockUnitOfWork.Object,
                _mockMapper.Object,
                mockVoucherService.Object,
                mockShippingService.Object,
                _mockSignalRService.Object,
                _mockHistoryService.Object,
                mockVnPayService.Object,
                _mockRedisCache.Object
            );

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ArgumentException>(() => orderService.CancelOrderAsync(userId, orderId));
            Assert.Contains("Hotline", ex.Message);
        }
    }
}
