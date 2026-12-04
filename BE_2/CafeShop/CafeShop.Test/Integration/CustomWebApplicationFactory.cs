using System;
using System.Collections.Generic;
using System.Linq;
using CafeShop.Data;
using CafeShop.Model;
using CafeShop.Service.IService;
using CafeShop.Uitls;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using StackExchange.Redis;

namespace CafeShop.Test.Integration
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        private readonly string _dbName = $"CafeShopIntegrationDb_{Guid.NewGuid()}";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            Environment.SetEnvironmentVariable("DISABLE_HTTPS_REDIRECTION", "true");

            builder.ConfigureAppConfiguration((context, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = "IntegrationTestJwtSecretKeyMustBeAtLeast32Chars!",
                    ["Jwt:Issuer"] = "CafeShopIntegrationTest",
                    ["Jwt:Audience"] = "CafeShopIntegrationClient",
                    ["Jwt:ExpireDays"] = "7",
                    ["Redis:ConnectionString"] = "localhost:6379",
                    ["ConnectionStrings:DefaultConnection"] = "Server=localhost;Database=TestDb;",
                    ["CloudinarySettings:CloudName"] = "test-cloud",
                    ["CloudinarySettings:ApiKey"] = "123456",
                    ["CloudinarySettings:ApiSecret"] = "test-secret"
                });
            });

            builder.ConfigureServices(services =>
            {
                // Thay thế MySQL DbContext (kể cả IDbContextOptionsConfiguration của EF Core 8) bằng InMemory DB
                var dbOptionDescriptors = services
                    .Where(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>)
                             || d.ServiceType == typeof(DbContextOptions)
                             || d.ServiceType.Name.Contains("DbContextOptionsConfiguration"))
                    .ToList();
                foreach (var d in dbOptionDescriptors)
                {
                    services.Remove(d);
                }
                services.RemoveAll<ApplicationDbContext>();

                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseInMemoryDatabase(_dbName);
                });

                // Thay thế Redis bằng Mock để không phụ thuộc Redis server khi chạy CI/test
                services.RemoveAll<IConnectionMultiplexer>();
                services.AddSingleton(new Mock<IConnectionMultiplexer>().Object);

                services.RemoveAll<IRedisCacheService>();
                var mockRedis = new Mock<IRedisCacheService>();
                mockRedis.Setup(r => r.GetVersionAsync(It.IsAny<string>())).ReturnsAsync(1);
                services.AddScoped(_ => mockRedis.Object);

                // Khởi tạo dữ liệu mẫu trong InMemory DB
                using var scope = services.BuildServiceProvider().CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Database.EnsureCreated();
                SeedTestData(db);
            });
        }

        private static void SeedTestData(ApplicationDbContext db)
        {
            if (!db.Roles.Any())
            {
                db.Roles.AddRange(
                    new CafeShop.Model.Role { RoleId = 1, Name = SystemRole.User, Description = "Customer" },
                    new CafeShop.Model.Role { RoleId = 2, Name = SystemRole.Admin, Description = "Administrator" }
                );
            }

            if (!db.Categories.Any())
            {
                db.Categories.Add(new Category
                {
                    CategoryId = 1,
                    Name = "Cà phê",
                    Description = "Cà phê nguyên chất"
                });
            }

            if (!db.Products.Any())
            {
                db.Products.Add(new Product
                {
                    ProductId = 1,
                    CategoryId = 1,
                    Name = "Cà phê sữa đá",
                    BasePrice = 35000,
                    StockQuantity = 50,
                    IsAvailable = true,
                    IsDeleted = false
                });
            }

            if (!db.StoreProfiles.Any())
            {
                db.StoreProfiles.Add(new StoreProfile
                {
                    Id = 1,
                    StoreName = "CafeShop Test",
                    FullAddress = "123 Đường Test, Hà Nội",
                    Hotline = "0900000000",
                    Latitude = 21.0285,
                    Longitude = 105.8542,
                    OpenTime = new TimeSpan(7, 0, 0),
                    CloseTime = new TimeSpan(22, 0, 0)
                });
            }

            if (!db.News.Any())
            {
                db.News.Add(new News
                {
                    NewsId = 1,
                    Title = "Khai trương chi nhánh mới",
                    Slug = "khai-truong-chi-nhanh-moi",
                    Content = "Nội dung tin tức",
                    Status = NewsStatus.Published,
                    IsDeleted = false,
                    PublishedAt = DateTime.UtcNow.AddDays(-1),
                    CreatedAt = DateTime.UtcNow.AddDays(-1)
                });
            }

            db.SaveChanges();
        }
    }
}
