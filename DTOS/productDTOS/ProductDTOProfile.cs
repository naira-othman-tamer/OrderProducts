namespace OrderProducts.DTOS.productDTOS
{
    public class ProductDTOProfile :Profile
    {
        public ProductDTOProfile()
        {

            #region Product TO AddProductDTO
            CreateMap<Product, AddProductDTO>()
                    .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Name ))

                    .ForMember(dest => dest.Price,
                    opt => opt.MapFrom(src => src.Price ))

                    .ForMember(dest => dest.Description,
                    opt => opt.MapFrom(src => src.Description))
                    .ReverseMap();
            #endregion

            #region Product TO UpdateProductDTO
            CreateMap<Product, UpdateProductDTO>()
                   .ForMember(dist => dist.ProductName,
                   opt => opt.MapFrom(src => src.Name))

                   .ForMember(dist => dist.Price,
                   opt => opt.MapFrom(src => src.Price))

                   .ForMember(dist => dist.Stock,
                   opt => opt.MapFrom(src => src.Stock ))
                   
                   .ForMember(dist => dist.Description,
                   opt => opt.MapFrom(src => src.Description ))
                   .ReverseMap();

            #endregion

            #region Product , DeleteProductDTO
            CreateMap<Product, DeleteProductDTO>().ReverseMap();

            #endregion

            #region Product TO GetAllProdutsDTO
            CreateMap<Product, GetAllProdutsDTO>()
                 .ForMember(dist => dist.Productid,
                   opt => opt.MapFrom(src => src.Id))

                   .ForMember(dist => dist.ProductName,
                   opt => opt.MapFrom(src => src.Name ))

                   .ForMember(dist => dist.Price,
                   opt => opt.MapFrom(src => src.Price ))

                   .ForMember(dist => dist.Description,
                   opt => opt.MapFrom(src => src.Description))

                   .ForMember(dist => dist.Stock,
                   opt => opt.MapFrom(src => src.Stock))
                   .ReverseMap();

            #endregion

            #region Product TO GetProductByIdDTO
            CreateMap<Product, GetProductByIdDTO>()
                    .ForMember(dist => dist.ProductName,
                      opt => opt.MapFrom(src => src.Name))

                      .ForMember(dist => dist.Price,
                      opt => opt.MapFrom(src => src.Price))

                      .ForMember(dist => dist.Description,
                      opt => opt.MapFrom(src => src.Description))

                      .ForMember(dist => dist.Stock,
                      opt => opt.MapFrom(src => src.Stock))
                      .ReverseMap();  
            #endregion
        }
    }
}
