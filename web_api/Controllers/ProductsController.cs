using AutoMapper;
using Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services;
using DTO;

namespace web_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;
        //Who gives the controller an IProductService? The assignment asks to register it in Program.cs (AddScoped)
        public ProductsController(IProductService productService, IMapper mapper)
        {
            _productService = productService;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<(List<ProductDTOResponse> Items, int TotalCount)> GetProducts()
        {
            int position = 0;
            int skip = 10;
            var products = await _productService.Get(position,skip,null,null,null,null);
            IEnumerable<ProductDTOResponse> productDTOResponses = _mapper.Map<IEnumerable<Product>, IEnumerable<ProductDTOResponse>>(products.Items);
            
            return (productDTOResponses.ToList(), products.TotalCount); 
        }
    }
}
