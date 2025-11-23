
namespace OrderProducts.ViewModels.ProductVMS
{
    public class ProductVMProfile :Profile
    {
        public ProductVMProfile() 
        {
            CreateMap<AddproductVM, AddProductDTO>().ReverseMap();

            CreateMap<DeleteProductVM, DeleteProductDTO>().ReverseMap();

            CreateMap<GetAllProductsVM, GetAllProdutsDTO>().ReverseMap();

            CreateMap<GetproductByIdVM, GetProductByIdDTO>().ReverseMap();

            CreateMap<UpdateProductVM, UpdateProductDTO>().ReverseMap();
        }
    }
}
