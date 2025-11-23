
namespace OrderProducts.Service
{
    public class ProductService : GeneralService<Product , AddProductDTO , DeleteProductDTO , GetAllProdutsDTO , GetProductByIdDTO ,UpdateProductDTO>
    {
        private readonly ProductRepository _productRepository;
        private readonly IMapper _mapper;

        public ProductService(ProductRepository productRepository, IMapper mapper) : base(productRepository, mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }
    }
}
