using Microsoft.AspNetCore.Mvc; 
using Services;
using AutoMapper;
using DTO;
using Entities;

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
           Order order = await _orderService.GetById(id);
            if (order == null)
                return NotFound();

           OrderDTOResponse orderDTOResponses= _mapper.Map<Order,OrderDTOResponse>(order);
            return orderDTOResponses ;
        }

        [HttpPost]
        public async Task<ActionResult<OrderDTOResponse>> Post([FromBody] OrderDTORequest orderDTORequest)
        {
            Order order = _mapper.Map< Order>(orderDTORequest);
            Order addedOrder = await _orderService.Add(order);
            if(addedOrder == null)
                return BadRequest();
            OrderDTOResponse orderDTOResponse = _mapper.Map<Order, OrderDTOResponse>(addedOrder);
            return CreatedAtAction(nameof(Get), new { id = addedOrder.Id }, orderDTOResponse);
        }
    }
}
 
   
 
