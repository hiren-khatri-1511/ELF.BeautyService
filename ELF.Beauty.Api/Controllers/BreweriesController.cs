using ELF.Beauty.Application.Requests;
using ELF.Beauty.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace ELF.Beauty.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class BreweriesController : ControllerBase
    {
        private readonly IBreweryService _breweryService;
        public BreweriesController(IBreweryService breweryService)
        {
            _breweryService = breweryService;
        }

        [HttpGet]
        [ServiceFilter(typeof(AuthenticationFilter))]
        public async Task<IActionResult> Get([FromQuery] GetBreweriesRequest request)
        {
            try
            {
                var result = await _breweryService.GetBreweriesAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Problem("An error occurred: " + ex.Message);
            }
        }
    }
}
