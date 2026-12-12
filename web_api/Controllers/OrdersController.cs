using AutoMapper;
using DTO;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace web_api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;

        public OrdersController(IOrderService orderService, IMapper mapper)
        {
            _orderService = orderService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTOResponse>> Get(int id)
        {
            Order? order = await _orderService.GetById(id);
            if (order == null)
                return NotFound();
            return _mapper.Map<OrderDTOResponse>(order);
        }

        [HttpPost]
        public async Task<ActionResult<OrderDTOResponse>> Post([FromBody] OrderDTORequest orderDTORequest)
        {
            Order addedOrder = await _orderService.Add(_mapper.Map<Order>(orderDTORequest));

            // Read the order again so that the user and product names are loaded for the response.
            Order? savedOrder = await _orderService.GetById(addedOrder.Id);
            return CreatedAtAction(nameof(Get), new { id = addedOrder.Id }, _mapper.Map<OrderDTOResponse>(savedOrder));
        }
    }
}
