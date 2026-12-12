using AutoMapper;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace web_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private const int FirstPage = 1;
        private const int PageSize = 10;

        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public ProductsController(IProductService productService, IMapper mapper)
        {
            _productService = productService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<ProductsPageDTOResponse>> GetProducts()
        {
            var (products, totalCount) = await _productService.Get(FirstPage, PageSize, null, null, null, []);
            return new ProductsPageDTOResponse(_mapper.Map<List<ProductDTOResponse>>(products), totalCount);
        }
    }
}
