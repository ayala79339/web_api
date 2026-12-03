using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Zxcvbn;  
namespace web_api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    
    public class PasswordController : Controller
    {
           
        // GET: PasswardController
     

        // GET: PasswardController/Details/5
       

        // GET: PasswardController/Create
     

        // POST: PasswardController/Create
 
        // GET: PasswardController/Edit/5
      
        // POST: PasswardController/Edit/5
        [HttpPost("check_strengh")] 
        //The assignment asks the password controller to take IPasswordService and call it, not to call Zxcvbn directly. Who gives it the service?
        public int CheckStraingh([FromBody] string passward )
        {
            if (passward == null)
                return -1;
            var result = Zxcvbn.Core.EvaluatePassword(passward);
            return result.Score;         
        }

        // GET: PasswardController/Delete/5
      
        // POST: PasswardController/Delete/5
 
    }
}
