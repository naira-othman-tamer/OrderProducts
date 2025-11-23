
namespace OrderProducts.DTOS.OrderDTOS
{
    public class OrderDTOProfile :Profile
    {
        public OrderDTOProfile()
        {
            #region Order To AddOrderDTO

            CreateMap<Order, AddOrderDTO>()
                    .ForMember(dest => dest.Amount,
                    opt => opt.MapFrom(src => src.TotalAmount))

                    .ForMember(dest => dest.Products,
                    opt => opt.MapFrom(src => src.ProductsList))

                    .ForMember(dest => dest.CustomerId,
                    opt => opt.MapFrom(src => src.CustomerId))
                    .ReverseMap();

            #endregion


            #region Order TO UpdateOrderDTO
            CreateMap<Order, UpdateOrderDTO>()
                  .ForMember(dist => dist.Products,
                  opt => opt.MapFrom(src => src.ProductsList))

                  .ForMember(dist => dist.Amount,
                  opt => opt.MapFrom(src => src.TotalAmount))
                  .ReverseMap();
            #endregion


            #region Order TO DeleteOrderDTO
            CreateMap<Order, DeleteOrderDTO>()
                    .ForMember(dist => dist.Id,
                    opt => opt.MapFrom(src => src.Id))
                    .ReverseMap(); 
            #endregion


            #region Order To GetAllOrdersDTO
            CreateMap<Order, GetAllOrdersDTO>()
                   .ForMember(dist => dist.CustomerId,
                   opt => opt.MapFrom(src => src.CustomerId))

                   .ForMember(dist => dist.OrderDate,
                   opt => opt.MapFrom(src => src.OrderDate))

                   .ForMember(dist => dist.Products,
                   opt => opt.MapFrom(src => src.ProductsList))

                   .ForMember(dist => dist.Amount,
                   opt => opt.MapFrom(src => src.TotalAmount))
                   .ReverseMap(); 
            #endregion


            #region 0rder To GetOrderByIdDTO
            CreateMap<Order, GetOrderByIdDTO>()
                   .ForMember(dest => dest.OrderDate,
                   opt => opt.MapFrom(src => src.OrderDate))

                   .ForMember(dest => dest.OrderId,
                   opt => opt.MapFrom(src => src.Id))

                   .ForMember(dest => dest.CustomerId,
                   opt => opt.MapFrom(src => src.CustomerId))

                   .ForMember(dest => dest.Products,
                   opt => opt.MapFrom(src => src.ProductsList))

                   .ForMember(dest => dest.Amount,
                   opt => opt.MapFrom(src => src.TotalAmount))
                   .ReverseMap();
            #endregion

            #region Product TO ProductInOrderDTO
            CreateMap<Product, ProductInOrderDTO>()
                   .ForMember(dist => dist.ProductId,
                   opt => opt.MapFrom(src => src.Id))

                   .ForMember(dist => dist.PrdouctName,
                   opt => opt.MapFrom(src => src.Name))


               .ForMember(dist => dist.ProductPrice,
               opt => opt.MapFrom(src => src.Price));

            #endregion

        }
    }
}
