using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using CafeShop.Data.Repository.IRepository;
using CafeShop.Data.Repository.UnitOfWork;
using CafeShop.DTO.Auth.Requests;
using CafeShop.DTO.Auth.Responses;
using CafeShop.Model;
using CafeShop.Repositories.IRepository;
using CafeShop.Services.Services;
using CafeShop.Uitls;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace CafeShop.Test.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IUserRepository> _mockUserRepo;
        private readonly Mock<ICartRepository> _mockCartRepo;
        private readonly Mock<IRoleRepository> _mockRoleRepo;
        private readonly Mock<IUserRoleRepository> _mockUserRoleRepo;
        private readonly IConfiguration _config;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockUserRepo = new Mock<IUserRepository>();
            _mockCartRepo = new Mock<ICartRepository>();
            _mockRoleRepo = new Mock<IRoleRepository>();
            _mockUserRoleRepo = new Mock<IUserRoleRepository>();

            _mockUnitOfWork.Setup(u => u.User).Returns(_mockUserRepo.Object);
            _mockUnitOfWork.Setup(u => u.Cart).Returns(_mockCartRepo.Object);
            _mockUnitOfWork.Setup(u => u.Role).Returns(_mockRoleRepo.Object);
            _mockUnitOfWork.Setup(u => u.UserRole).Returns(_mockUserRoleRepo.Object);

            var inMemorySettings = new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "SuperSecretTestKeyForCafeShopUnitTests123456!",
                ["Jwt:Issuer"] = "CafeShopTest",
                ["Jwt:Audience"] = "CafeShopTestClient",
                ["Jwt:ExpireDays"] = "7"
            };
            _config = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings).Build();

            _authService = new AuthService(_mockUnitOfWork.Object, _config);
        }

        [Fact]
        public async Task RegisterAsync_ValidRequest_CreatesUserCartAndRole()
        {
            // Arrange
            var dto = new RegisterRequestDto
            {
                Username = "newuser",
                Password = "Password123!",
                FullName = "Nguyen Van A"
            };

            _mockUserRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync((User?)null);
            _mockRoleRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<Role, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(new Role { RoleId = 1, Name = SystemRole.User });

            // Act
            var result = await _authService.RegisterAsync(dto);

            // Assert
            Assert.Equal("Đăng ký thành công!", result);
            _mockUserRepo.Verify(r => r.AddAsync(It.Is<User>(u => u.Username == "newuser" && u.IsActive)), Times.Once);
            _mockCartRepo.Verify(r => r.AddAsync(It.Is<Cart>(c => c.Status == CartStatus.Active)), Times.Once);
            _mockUserRoleRepo.Verify(r => r.AddAsync(It.Is<UserRole>(ur => ur.RoleId == 1)), Times.Once);
            _mockUnitOfWork.Verify(u => u.SaveAsync(), Times.Exactly(2));
        }

        [Fact]
        public async Task RegisterAsync_DuplicateUsername_ThrowsArgumentException()
        {
            // Arrange
            var dto = new RegisterRequestDto { Username = "existing", Password = "Password123!" };
            _mockUserRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(new User { UserId = 1, Username = "existing" });

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _authService.RegisterAsync(dto));
        }

        [Fact]
        public async Task LoginAsync_ValidCredentials_ReturnsTokensAndUserInfo()
        {
            // Arrange
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("Password123!");
            var user = new User
            {
                UserId = 10,
                Username = "khach01",
                PasswordHash = passwordHash,
                FullName = "Khach Hang",
                IsActive = true,
                UserRoles = new List<UserRole>
                {
                    new UserRole
                    {
                        Role = new Role
                        {
                            Name = SystemRole.User,
                            RolePermissions = new List<RolePermission>()
                        }
                    }
                }
            };

            _mockUserRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(user);

            // Act
            var result = await _authService.LoginAsync(new LoginRequestDto { Username = "khach01", Password = "Password123!" });

            // Assert
            Assert.NotNull(result);
            Assert.False(string.IsNullOrWhiteSpace(result.AccessToken));
            Assert.False(string.IsNullOrWhiteSpace(result.RefreshToken));
        }

        [Fact]
        public async Task LoginAsync_WrongPassword_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var user = new User
            {
                UserId = 10,
                Username = "khach01",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("CorrectPassword!"),
                IsActive = true
            };

            _mockUserRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(user);

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                _authService.LoginAsync(new LoginRequestDto { Username = "khach01", Password = "WrongPassword!" }));
        }

        [Fact]
        public async Task LoginAsync_InactiveUser_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var user = new User
            {
                UserId = 10,
                Username = "locked_user",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
                IsActive = false
            };

            _mockUserRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<string?>()))
                .ReturnsAsync(user);

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                _authService.LoginAsync(new LoginRequestDto { Username = "locked_user", Password = "Password123!" }));
        }
    }
}
