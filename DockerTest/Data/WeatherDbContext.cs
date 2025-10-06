using Microsoft.EntityFrameworkCore;

namespace DockerTest.Data
{

    public class WeatherDbContext : DbContext
    {
        public WeatherDbContext(DbContextOptions<WeatherDbContext> options) : base(options) { }
        public DbSet<WeatherForecastModel> WeatherForecasts { get; set; }
    }

}
