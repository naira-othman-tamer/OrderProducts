
namespace OrderProducts.Controllers
{
    [Route("[controller]/[Action]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _ProductService;
        private readonly IMapper _mapper;
        public ProductController(ProductService ProductService, IMapper mapper)
        {
            _ProductService = ProductService;
            _mapper = mapper;
        }


        [HttpGet]
        public async Task<ResponsiveViewModel<IEnumerable<GetAllProductsVM>>> GetProducts()
        {
            IEnumerable<GetAllProdutsDTO>? ProductsListDTO = await _ProductService.GetAll();
            IEnumerable<GetAllProductsVM>? ProductsListVM = _mapper.Map<IEnumerable<GetAllProductsVM>>(ProductsListDTO);
            return new SuccessResponsiveViewModel<IEnumerable<GetAllProductsVM>>(ProductsListVM,"Done Successfully") ;
        }

        [HttpGet]
        public async Task<ResponsiveViewModel<GetproductByIdVM>> GetProductById(int id)
        {
            GetProductByIdDTO? ProductDTO=  await _ProductService.GetById(id);
            GetproductByIdVM? ProductVM = _mapper.Map<GetproductByIdVM>(ProductDTO);
            return ResponsiveViewModel<GetproductByIdVM>.Success(ProductVM);
        }

        [HttpPost]
        public async Task <ResponsiveViewModel<AddproductVM>> AddNewProduct(AddproductVM newProductVM)
        {
            AddProductDTO? ProductDTO=_mapper.Map<AddProductDTO>(newProductVM);
            await _ProductService.AddItem(ProductDTO);
            return ResponsiveViewModel<AddproductVM>.Success(newProductVM);
        }

        [HttpPut]
        public async Task <ResponsiveViewModel<UpdateProductVM>> UpdateProduct(UpdateProductVM productFromRequestVM)
        {
            UpdateProductDTO? ProductDTO = _mapper.Map<UpdateProductDTO>(productFromRequestVM);

            await _ProductService.Update(ProductDTO);
            return ResponsiveViewModel<UpdateProductVM>.Success(productFromRequestVM);
        }

        [HttpDelete]
        public async Task <ResponsiveViewModel<bool>>RemoveProduct(DeleteProductVM productFromRequest)
        {
            DeleteProductDTO? ProductDTO = _mapper.Map<DeleteProductDTO>(productFromRequest);

            await _ProductService.SoftDelete(ProductDTO);
            return ResponsiveViewModel<bool>.Success(true, "Product deleted successfully");

        }

    }
}
