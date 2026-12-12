using Microsoft.AspNetCore.Mvc;
using Services;

namespace web_api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PasswordController : ControllerBase
    {
        private readonly IPasswordService _passwordService;

        public PasswordController(IPasswordService passwordService)
        {
            _passwordService = passwordService;
        }

        [HttpPost("check_strengh")]
        public int CheckStrength([FromBody] string password)
        {
            return _passwordService.GetStrength(password);
        }
    }
}
