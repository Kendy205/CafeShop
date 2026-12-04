using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using CafeShop.Data.Repository.IRepository;
using CafeShop.Data.Repository.UnitOfWork;
using CafeShop.DTO.Cart.Requests;
using CafeShop.Model;
using CafeShop.Repositories.IRepository;
using CafeShop.Service.Service;
using CafeShop.Uitls;
using Moq;
using Xunit;

namespace CafeShop.Test.Services
{
    public class CartServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<ICartRepository> _mockCartRepo;
        private readonly Mock<ICartItemRepository> _mockCartItemRepo;
        private readonly Mock<IProductRepository> _mockProductRepo;
        private readonly Mock<IProductSizeRepository> _mockProductSizeRepo;
        private readonly Mock<IToppingRepository> _mockToppingRepo;
        private readonly CartService _cartService;

        public CartServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockCartRepo = new Mock<ICartRepository>();
            _mockCartItemRepo = new Mock<ICartItemRepository>();
            _mockProductRepo = new Mock<IProductRepository>();
            _mockProductSizeRepo = new Mock<IProductSizeRepository>();
            _mockToppingRepo = new Mock<IToppingRepository>();

            _mockUnitOfWork.Setup(u => u.Cart).Returns(_mockCartRepo.Object);
            _mockUnitOfWork.Setup(u => u.CartItem).Returns(_mockCartItemRepo.Object);
            _mockUnitOfWork.Setup(u => u.Product).Returns(_mockProductRepo.Object);
            _mockUnitOfWork.Setup(u => u.ProductSize).Returns(_mockProductSizeRepo.Object);
            _mockUnitOfWork.Setup(u => u.Topping).Returns(_mockToppingRepo.Object);

            _cartService = new CartService(_mockUnitOfWork.Object);
        }

        [Fact]
        public async Task GetCartAsync_NoActiveCart_CreatesNewCart()
        {
            _mockCartRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<Cart, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync((Cart?)null);

            var result = await _cartService.GetCartAsync(userId: 5);

            Assert.NotNull(result);
            Assert.Equal(CartStatus.Active, result.Status);
            Assert.Empty(result.Items);
            _mockCartRepo.Verify(r => r.AddAsync(It.Is<Cart>(c => c.UserId == 5 && c.Status == CartStatus.Active)), Times.Once);
            _mockUnitOfWork.Verify(u => u.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task AddToCartAsync_UnavailableProduct_ThrowsArgumentException()
        {
            _mockProductRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync((Product?)null);

            var request = new AddToCartRequestDto { ProductId = 999, Quantity = 1 };

            await Assert.ThrowsAsync<ArgumentException>(() => _cartService.AddToCartAsync(1, request));
        }

        [Fact]
        public async Task AddToCartAsync_InvalidSizeForProduct_ThrowsArgumentException()
        {
            var product = new Product
            {
                ProductId = 1,
                Name = "Cà phê sữa",
                IsAvailable = true,
                StockQuantity = 10,
                BasePrice = 30000,
                IsDeleted = false
            };

            _mockProductRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(product);
            _mockCartRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<Cart, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(new Cart { CartId = 1, UserId = 1, Status = CartStatus.Active, CartItems = new List<CartItem>() });
            _mockProductSizeRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<ProductSize, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync((ProductSize?)null);

            var request = new AddToCartRequestDto { ProductId = 1, SizeId = 99, Quantity = 1 };

            await Assert.ThrowsAsync<ArgumentException>(() => _cartService.AddToCartAsync(1, request));
        }
    }
}
