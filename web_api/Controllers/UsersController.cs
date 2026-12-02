using Microsoft.AspNetCore.Mvc; 
using Entities;
using Services;
using AutoMapper;
using DTO;

namespace web_api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IPasswordService _passwordService;
        private readonly IMapper _mapper;

        public UsersController(IUserService userService, IPasswordService passwordService, IMapper mapper)
        {
            _userService = userService;
            _passwordService = passwordService;
            _mapper = mapper;
        }

        [HttpPut("{id}")]
        //The assignment asks PUT to return Ok(): change Task to Task<IActionResult> and return Ok() at the end
        //Where is the password strength check in PUT? The assignment asks to return 400 for a weak password here too
        public async Task Put(int id, [FromBody] UserDTORequest userDTOToUpdate)
        {
            User  userToUpdate=_mapper.Map<UserDTORequest, User>(userDTOToUpdate);
            await _userService.UpdateUser(id,userToUpdate);           
        }

  

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTOResponse>> Get(int id )
        {
            var user = await _userService.GetUserById(id);
            if (user == null)
                return NotFound();
            UserDTOResponse userDTOResponse = _mapper.Map<User, UserDTOResponse>(user);
            return userDTOResponse;   
        }

        
        [HttpPost("loguppost")]
        
       public async Task<ActionResult<UserDTOResponse>> Post([FromBody] UserDTORequest userDTO)
        { 
            int strengh = _passwordService.GetStrength(userDTO.Password);
            //The assignment asks to keep the password strength threshold in appsettings and read it with IConfiguration, not to write the number in the code
            if (strengh < 1)
            {
                return BadRequest("Password is too weak");
            }
           bool degel=await _userService.IsEmailExist(userDTO.Email);
            if (degel)
                return BadRequest("Email already exist!");

            User user = _mapper.Map<UserDTORequest, User>(userDTO);
            var addedUser = await _userService.AddUser(user);
            if (addedUser == null)
                return BadRequest();
            UserDTOResponse userDTOResponse = _mapper.Map<User, UserDTOResponse>(addedUser);
            return CreatedAtAction(nameof(Get), new { id = addedUser.Id }, userDTOResponse);
        }

        [HttpPost("loginpost")]
        public async Task<ActionResult<UserDTOResponse>> Post([FromBody] UserLog loginUser )
        {            
            var user = await _userService.Login(loginUser);
            if (user == null)
                return NotFound();
            
            UserDTOResponse userDTOResponse = _mapper.Map<User, UserDTOResponse>(user);
            return userDTOResponse;
        }
    } 
     
    }
