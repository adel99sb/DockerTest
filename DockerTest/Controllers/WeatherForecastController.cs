using DockerTest;
using DockerTest.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WeatherApiTest.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly WeatherDbContext _context;

        public WeatherForecastController(WeatherDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IEnumerable<WeatherForecastModel>> Get()
        {
            return await _context.WeatherForecasts.ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> Post(WeatherForecastModel forecast)
        {
            _context.WeatherForecasts.Add(forecast);
            await _context.SaveChangesAsync();
            return Ok(forecast);
        }
    }
}