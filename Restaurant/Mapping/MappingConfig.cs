
using ECommerce.Contracts.Order;
using ECommerce.Contracts.Rating;

namespace ECommerce.Mapping;

public class MappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<RegisterRequest, ApplicationUser>()
            .Map(dest => dest.UserName, src => src.Email);

        config.NewConfig<CreateUserRequest, ApplicationUser>()
            .Map(dest => dest.UserName, src => src.Email);

        config.NewConfig<(ApplicationUser user, IList<string> roles), UserResponse>()
            .Map(dest => dest, src => src.user)
            .Map(dest => dest.Roles, src => src.roles);

        config.NewConfig<UpdateUserRequest, ApplicationUser>()
            .Map(dest => dest.UserName, src => src.Email)
            .Map(dest => dest.NormalizedUserName, src => src.Email.ToUpper());

        config.NewConfig<UpdateProductRequest, Product>()
            .IgnoreNullValues(true);

        config.NewConfig<RatingRequest, Rating>()
            .IgnoreNullValues(true);

        config.NewConfig<ProductRequest, Product>()
            .IgnoreNullValues(true);

        config.NewConfig<Order, OrderResponse>()
            .Map(dest => dest.PaymentMethod, src => src.PaymentMethod.ToString())
            .Map(dest => dest.PaymentStatus, src => src.PaymentStatus.ToString())
            .Map(dest => dest.OrderStatus, src => src.OrderStatus.ToString());
    }
}