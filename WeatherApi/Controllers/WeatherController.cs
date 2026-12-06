using Microsoft.AspNetCore.Mvc;
//using System.Collections.Generic;
using System.Linq;
using WeatherApi.Models;

namespace WeatherApi.Controllers;

    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : ControllerBase
    {
        
        // GET: api/weather/countries
        [HttpGet("countries")]
        public IActionResult GetCountries()
        {
            return Ok(WeatherData
            .Data.Keys.ToList());

        }

        // GET: api/weather/countries/{country}/cities
        [HttpGet("countries/{country}/cities")]
        public IActionResult GetCities(string country)
        {
            var actualCountry= WeatherData.Data.Keys
            .FirstOrDefault(k => k.Equals(country, StringComparison
            .OrdinalIgnoreCase));
            if (actualCountry == null)
            
                return NotFound( new { Message = $"Country '{country}' not found." });
            
            return Ok(WeatherData.Data[actualCountry].Keys.ToList());

        }

        // GET: api/weather/countries/{country}/{city}/{month}
        [HttpGet("countries/{country}/{city}/{month}")]
        public IActionResult GetWeather(string country, string city, string month)
        {
            var actualCountry = WeatherData
            .Data.Keys.FirstOrDefault(k => k.Equals(country, StringComparison.OrdinalIgnoreCase));
            if (actualCountry == null)
            
                return NotFound(new { Message = $"Country '{country}' not found." });
            
            var actualCity = WeatherData.Data[actualCountry].Keys
                .FirstOrDefault(k => k.Equals(city, StringComparison.OrdinalIgnoreCase));
            if (actualCity == null)
            
                return NotFound(new { Message = $"City '{city}' not found in country '{country}'." });
            
            var actualMonth = WeatherData.Data[actualCountry][actualCity]
            .Keys.FirstOrDefault(k => k.Equals(month, StringComparison.OrdinalIgnoreCase));
            if (actualMonth == null)
                return NotFound(new { Message = $"Weather data for month '{month}' not found in city '{city}', country '{country}'." });
            return Ok(WeatherData.Data[actualCountry][actualCity][actualMonth]);

            var temp = WeatherData.Data[actualCountry][actualCity][actualMonth];
            return Ok(new { country = actualCountry, city = actualCity, month = actualMonth, AverageTemperature = temp });

    
        }

    }

    




