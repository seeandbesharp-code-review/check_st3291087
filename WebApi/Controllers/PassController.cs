using Microsoft.AspNetCore.Mvc;
using Entity;
using Repository;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PassController : ControllerBase
    {
        IPassService passService;
        public PassController(IPassService passService)
        {
            this.passService = passService;
        }
       
      

        [HttpPost("ValidPass")]
        public IActionResult Post([FromBody] string pass)
        {
            return Ok(passService.Post(pass));
        }
       
    
    }
}
