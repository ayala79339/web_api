using AutoMapper;
using DTO;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace web_api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private const int MinPasswordStrength = 1;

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
        public async Task Put(int id, [FromBody] UserDTORequest userDTO)
        {
            await _userService.UpdateUser(id, _mapper.Map<User>(userDTO));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTOResponse>> Get(int id)
        {
            User? user = await _userService.GetUserById(id);
            if (user == null)
                return NotFound();
            return _mapper.Map<UserDTOResponse>(user);
        }

        [HttpPost("loguppost")]
        public async Task<ActionResult<UserDTOResponse>> Post([FromBody] UserDTORequest userDTO)
        {
            if (_passwordService.GetStrength(userDTO.Password) < MinPasswordStrength)
                return BadRequest("Password is too weak");

            bool isEmailTaken = await _userService.IsEmailTaken(userDTO.Email);
            if (isEmailTaken)
                return BadRequest("Email already exist!");

            User addedUser = await _userService.AddUser(_mapper.Map<User>(userDTO));
            return CreatedAtAction(nameof(Get), new { id = addedUser.Id }, _mapper.Map<UserDTOResponse>(addedUser));
        }

        //The assignment asks controller actions to use DTOs (for example UserLogDto), not the type UserLog from the Entities project
        [HttpPost("loginpost")]
        public async Task<ActionResult<UserDTOResponse>> Post([FromBody] UserLog loginUser)
        {
            User? user = await _userService.Login(loginUser);
            if (user == null)
                return NotFound();
            if (user.Password != loginUser.Password)
                return NoContent();
            return _mapper.Map<UserDTOResponse>(user);
        }
    }
}
