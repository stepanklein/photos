using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Photos.App.Models;
using Photos.App.Services;

namespace MyApp.Namespace
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginModel loginModel)
        {
            var token = await authService.Login(loginModel);
            if (token is null)
            {
                return Unauthorized();
            }

            return Ok(token);
        }
    }
}
