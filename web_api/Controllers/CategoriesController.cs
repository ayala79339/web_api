using Entities;
using Services;
using Microsoft.AspNetCore.Mvc;
using DTO;
using AutoMapper;

namespace web_api.Controllers
{
    [Route("api/[controller]")]
        [ApiController]
    public class CategoriesController : Controller
    {
        
        private readonly ICategoryService _service;
        private readonly IMapper _mapper;

        //Who gives the controller an ICategoryService? The assignment asks to register it in Program.cs (AddScoped)
        public CategoriesController(ICategoryService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<List<CategoryDTOResponse>>> Get()
        {
           var categories = await _service.Get();
           IEnumerable<CategoryDTOResponse> categoryDTOResponses = _mapper.Map<IEnumerable<Category>, IEnumerable<CategoryDTOResponse>>(categories);
           return categoryDTOResponses.ToList();
        }
    }
}
