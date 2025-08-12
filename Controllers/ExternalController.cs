using Microsoft.AspNetCore.Mvc;
using MiPrimerAPI.Services;

namespace MiPrimerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExternalController : ControllerBase
    {
        private readonly ExternalApiService _api;
        public ExternalController(ExternalApiService api) => _api = api;

   
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var json = await _api.GetUsersRawAsync(); 
            return Ok(json);
        }
    }
}
