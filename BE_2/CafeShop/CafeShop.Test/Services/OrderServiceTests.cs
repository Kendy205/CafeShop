using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AutoMapper;
using CafeShop.Data.Repository.IRepository;
using CafeShop.Data.Repository.UnitOfWork;
using CafeShop.DTO.Notifications;
using CafeShop.Model;
using CafeShop.Repositories.IRepository;
using CafeShop.Service.IService;
using CafeShop.Service.IService.Notifications;
using CafeShop.Service.IService.Users;
using CafeShop.Services.IServices;
using CafeShop.Services.Services;
using CafeShop.Uitls;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;
using Xunit;

namespace CafeShop.Test.Services
{
    public class OrderServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IOrderRepository> _mockOrderRepo;
        private readonly Mock<IProductRepository> _mockProductRepo;
        private readonly Mock<IProductSizeRepository> _mockProductSizeRepo;
        private readonly Mock<IUserRepository> _mockUserRepo;
        private readonly Mock<IOrderStatusHistoryService> _mockHistoryService;
        private readonly Mock<ISignalRService> _mockSignalRService;
        private readonly Mock<IRedisCacheService> _mockRedisCache;
        private readonly Mock<IDbContextTransaction> _mockTransaction;
        private readonly OrderService _orderService;

        public OrderServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockOrderRepo = new Mock<IOrderRepository>();
            _mockProductRepo = new Mock<IProductRepository>();
            _mockProductSizeRepo = new Mock<IProductSizeRepository>();
            _mockUserRepo = new Mock<IUserRepository>();
            _mockHistoryService = new Mock<IOrderStatusHistoryService>();
            _mockSignalRService = new Mock<ISignalRService>();
            _mockRedisCache = new Mock<IRedisCacheService>();
            _mockTransaction = new Mock<IDbContextTransaction>();

            _mockUnitOfWork.Setup(u => u.Order).Returns(_mockOrderRepo.Object);
            _mockUnitOfWork.Setup(u => u.Product).Returns(_mockProductRepo.Object);
            _mockUnitOfWork.Setup(u => u.ProductSize).Returns(_mockProductSizeRepo.Object);
            _mockUnitOfWork.Setup(u => u.User).Returns(_mockUserRepo.Object);
            _mockUnitOfWork.Setup(u => u.BeginTransactionAsync()).ReturnsAsync(_mockTransaction.Object);

            _orderService = new OrderService(
                _mockUnitOfWork.Object,
                new Mock<IMapper>().Object,
                new Mock<IVoucherService>().Object,
                new Mock<IShippingService>().Object,
                _mockSignalRService.Object,
                _mockHistoryService.Object,
                new Mock<IVnPayService>().Object,
                _mockRedisCache.Object);
        }

        [Fact]
        public async Task CancelOrderAsync_OrderNotFound_ThrowsArgumentException()
        {
            _mockOrderRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync((Order?)null);

            await Assert.ThrowsAsync<ArgumentException>(() => _orderService.CancelOrderAsync(userId: 1, orderId: 99));
            _mockTransaction.Verify(t => t.RollbackAsync(default), Times.Once);
        }

        [Fact]
        public async Task CancelOrderAsync_AlreadyCancelled_ThrowsArgumentException()
        {
            var order = new Order
            {
                OrderId = 10,
                UserId = 1,
                CurrentStatus = OrderStatus.Cancelled,
                OrderDetails = new List<OrderDetail>()
            };
            _mockOrderRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(order);

            await Assert.ThrowsAsync<ArgumentException>(() => _orderService.CancelOrderAsync(userId: 1, orderId: 10));
            _mockTransaction.Verify(t => t.RollbackAsync(default), Times.Once);
        }

        [Fact]
        public async Task CancelOrderAsync_PendingOrder_RestoresStockAndCommits()
        {
            var product = new Product { ProductId = 7, StockQuantity = 10 };
            var order = new Order
            {
                OrderId = 15,
                UserId = 1,
                CurrentStatus = OrderStatus.Pending,
                PaymentMethod = PaymentMethodConstants.COD,
                PaymentStatus = PaymentStatusConstants.Unpaid,
                OrderDetails = new List<OrderDetail>
                {
                    new OrderDetail
                    {
                        ProductId = 7,
                        SizeId = null,
                        Quantity = 3,
                        OrderDetailToppings = new List<OrderDetailTopping>()
                    }
                }
            };

            _mockOrderRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(order);
            _mockProductRepo.Setup(r => r.GetAllAsync(
                    It.IsAny<Expression<Func<Product, bool>>>(),
                    It.IsAny<string?>(),
                    It.IsAny<int?>(),
                    It.IsAny<int?>(),
                    It.IsAny<Func<System.Linq.IQueryable<Product>, System.Linq.IOrderedQueryable<Product>>>()))
                .ReturnsAsync(new List<Product> { product });

            await _orderService.CancelOrderAsync(userId: 1, orderId: 15);

            Assert.Equal(OrderStatus.Cancelled, order.CurrentStatus);
            Assert.Equal(13, product.StockQuantity);
            _mockOrderRepo.Verify(r => r.Update(order), Times.Once);
            _mockTransaction.Verify(t => t.CommitAsync(default), Times.Once);
            _mockSignalRService.Verify(s => s.NotifyOrderEventAsync(It.Is<OrderNotificationDto>(n =>
                n.OrderId == 15 && n.OrderStatus == OrderStatus.Cancelled)), Times.Once);
        }
    }
}
