using System;
using System.Linq;
using AutoMapper;
using CafeShop.DTO.Address;
using CafeShop.DTO.Auth.Requests;
using CafeShop.DTO.Auth.Responses;
using CafeShop.DTO.Cart.Requests;
using CafeShop.DTO.Cart.Responses;
using CafeShop.DTO.Feedback;
using CafeShop.DTO.Order.Requests;
using CafeShop.DTO.Order.Responses;
using CafeShop.DTO.Product.Requests;
using CafeShop.DTO.Product.Responses;
using CafeShop.DTO.Size;
using CafeShop.DTO.Topping;
using CafeShop.DTO.User;
using CafeShop.DTO.Role.Requests;
using CafeShop.DTO.Role.Responses;
using CafeShop.DTO.Dashboard.Requests;
using CafeShop.DTO.Dashboard.Responses;
using CafeShop.DTO.News.Requests;
using CafeShop.DTO.News.Responses;
using CafeShop.DTO.Voucher.Requests;
using CafeShop.DTO.Voucher.Responses;
using CafeShop.DTO.Category.Requests;
using CafeShop.DTO.Category.Responses;
using CafeShop.DTO.Product.Requests;
using CafeShop.DTO.Product.Responses;
using CafeShop.DTO.User;
using CafeShop.DTO.Order.Requests;
using CafeShop.DTO.Order.Responses;
using CafeShop.DTO.Shipping;
using CafeShop.DTO.Dashboard.Requests;
using CafeShop.DTO.Dashboard.Responses;
using CafeShop.Model;
using CafeShop.Uitls;

namespace CafeShop.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ==========================================
            // 1. PRODUCT & PRODUCT SIZE
            // ==========================================
            CreateMap<Product, ProductResponseDto>()
                .ForMember(dest => dest.ProductSizes, opt => opt.MapFrom(src => src.ProductSizes))
                .ForMember(dest => dest.ProductToppings, opt => opt.MapFrom(src => src.ProductToppings != null ? src.ProductToppings.Where(pt => pt.Topping == null || !pt.Topping.IsDeleted) : null))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : ""))
                .ForMember(dest => dest.StockQuantity, opt => opt.MapFrom(src => src.ProductSizes != null && src.ProductSizes.Any() ? (int?)null : src.StockQuantity))
                .ForMember(dest => dest.TotalFeedbacks, opt => opt.MapFrom(src => src.Feedbacks != null ? src.Feedbacks.Count(f => f.IsVisible) : 0))
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => src.Feedbacks != null && src.Feedbacks.Any(f => f.IsVisible) ? Math.Round(src.Feedbacks.Where(f => f.IsVisible).Average(f => (double)f.Rating), 1) : 0));
            //Ánh xạ bảng trung gian ProductSize sang DTO
            CreateMap<ProductSize, ProductSizeDto>()
            .ForMember(dest => dest.SizeName, opt => opt.MapFrom(src => src.Size != null ? src.Size.Name : ""))
            // Logic mới: Nếu Price có giá trị thì lấy Price, nếu null thì lấy BasePrice
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src =>
                src.Price.HasValue ? src.Price.Value : (src.Product != null ? src.Product.BasePrice : 0)));
                
            CreateMap<ProductTopping, ProductToppingDto>()
                .ForMember(dest => dest.ToppingName, opt => opt.MapFrom(src => src.Topping != null ? src.Topping.Name : ""))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Topping != null ? src.Topping.Price ?? 0 : 0))
                .ForMember(dest => dest.Unit, opt => opt.MapFrom(src => src.Topping != null ? src.Topping.Unit : ""))
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Topping != null ? src.Topping.ImageUrl : ""));
                
            CreateMap<CreateProductDto, Product>();

            // ==========================================
            // 2. USER
            // ==========================================
            CreateMap<User, UserResponseDto>();
            CreateMap<User, UserProfileDto>().ReverseMap();
            CreateMap<User, AdminUserDto>()
                .ForMember(dest => dest.Roles, opt => opt.MapFrom(src => src.UserRoles != null ? src.UserRoles.Where(ur => ur.Role != null).Select(ur => ur.Role.Name).ToList() : new List<string>()))
                .ForMember(dest => dest.RoleIds, opt => opt.MapFrom(src => src.UserRoles != null ? src.UserRoles.Select(ur => ur.RoleId).ToList() : new List<int>()));

            // ==========================================
            // ==========================================
            // 3. ROLE & PERMISSION
            // ==========================================
            CreateMap<Permission, PermissionDto>();
            CreateMap<Role, RoleDto>()
                .ForMember(dest => dest.Permissions, opt => opt.MapFrom(src => src.RolePermissions != null ? src.RolePermissions.Where(rp => rp.Permission != null).Select(rp => rp.Permission).ToList() : new List<Permission>()));

            // 4. ORDER
            // ==========================================
            CreateMap<Order, OrderResponseDto>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderDetails))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.RecipientName) ? src.RecipientName : (src.User != null ? src.User.FullName : "")))
                .ForMember(dest => dest.UserPhone, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.Phone) ? src.Phone : (src.User != null ? src.User.PhoneNumber : "")))
                .ForMember(dest => dest.ShippingAddress, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.FullAddress) ? src.FullAddress : (src.Address != null ? src.Address.FullAddress : "")))
                .ForMember(dest => dest.PaidAt, opt => opt.MapFrom(src =>
                    src.Payments != null && src.Payments.Any(p => p.PaidAt.HasValue)
                        ? src.Payments.Where(p => p.PaidAt.HasValue).OrderByDescending(p => p.PaidAt).Select(p => p.PaidAt).FirstOrDefault()
                        : null))
                .ForMember(dest => dest.Timeline, opt => opt.MapFrom(src =>
                    src.StatusHistories != null
                        ? src.StatusHistories.OrderBy(h => h.ChangedAt).Select(h => new OrderTimelineDto
                        {
                            Status = h.Status ?? string.Empty,
                            StatusName = OrderStatus.ToVietnamese(h.Status ?? string.Empty),
                            ChangedAt = h.ChangedAt
                        }).ToList()
                        : new List<OrderTimelineDto>()));
            CreateMap<OrderDetail, OrderDetailDto>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product != null ? src.Product.Name : ""))
                // Ánh xạ ImageUrl từ Product sang
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Product != null ? src.Product.ImageUrl : ""))
                // Nếu SizeId lưu trong DB = 0 
                .ForMember(dest => dest.SizeId, opt => opt.MapFrom(src => src.SizeId == 0 ? (int?)null : src.SizeId))
                .ForMember(dest => dest.SizeName, opt => opt.MapFrom(src => src.Size != null ? src.Size.Name : null))
                .ForMember(dest => dest.Toppings, opt => opt.MapFrom(src => src.OrderDetailToppings))
                .ForMember(dest => dest.IsReviewed, opt => opt.MapFrom(src =>
                    src.Feedbacks != null && src.Feedbacks.Any(f => f.OrderDetailId == src.OrderDetailId)));
            CreateMap<OrderDetailTopping, OrderItemToppingDto>()
                .ForMember(dest => dest.ToppingId, opt => opt.MapFrom(src => src.ToppingId))
                .ForMember(dest => dest.ToppingName, opt => opt.MapFrom(src => src.Topping != null ? src.Topping.Name : ""))
                .ForMember(dest => dest.Unit, opt => opt.MapFrom(src => src.Topping != null ? src.Topping.Unit : ""))
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Topping != null ? src.Topping.ImageUrl : ""))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice));

            // ==========================================
            // 5. ADDRESS, SIZE, TOPPING
            // ==========================================
            CreateMap<Address, AddressResponseDto>();
            CreateMap<CreateAddressDto, Address>();
            CreateMap<UpdateAddressDto, Address>();
            CreateMap<Size, SizeDto>();
            CreateMap<CreateUpdateSizeDto, Size>();
            CreateMap<Topping, ToppingDto>();
            CreateMap<CreateUpdateToppingDto, Topping>();
            // ==========================================
            // 6. VOUCHER
            // ==========================================
            CreateMap<Voucher, VoucherDto>()
                .ForMember(dest => dest.TargetType, opt => opt.MapFrom(src => src.TargetType.ToString()))
                .ForMember(dest => dest.ApplyType, opt => opt.MapFrom(src => src.ApplyType.ToString()))
                .ForMember(dest => dest.DiscountType, opt => opt.MapFrom(src => src.DiscountType.ToString()));
            CreateMap<CreateVoucherDto, Voucher>();
            CreateMap<UpdateVoucherDto, Voucher>();

            // ==========================================
            // 7. Feedback
            // ==========================================
            // CreateMap<Feedback, FeedbackResponseDto>()
            //    .ForMember(dest => dest.UserName, opt => opt.MapFrom(src =>
            //        src.User != null ? src.User.FullName : "Người dùng ẩn danh"));

            // ==========================================
            // 8. ShippingConfig
            // ==========================================
            CreateMap<ShippingConfig, ShippingConfigDto>().ReverseMap();
            CreateMap<UpdateShippingConfigDto, ShippingConfig>();

            // ==========================================
            // 9. StoreProfile
            // ==========================================
            CreateMap<StoreProfile, CafeShop.DTO.StoreProfile.StoreProfileDto>();
            CreateMap<CafeShop.DTO.StoreProfile.UpdateStoreProfileDto, StoreProfile>();

            // ==========================================
            // 10. Category
            // ==========================================
            CreateMap<Category, CafeShop.DTO.Category.Responses.CategoryDto>().ReverseMap();
        }
    }
}