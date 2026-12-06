namespace WeatherApi.Models;
public class WeatherData
{
    // THIS MIMIC THE WEATHER .JASON STRUCTURE
    //COUNTRY CITY AND MONTHS
    public static readonly 
    Dictionary<string, Dictionary<string, Dictionary<string, double>>> Data = new()
    {
        {
            "USA", new Dictionary<string, Dictionary<string, double>>
            {
                { "New York", new Dictionary<string, double> { { "January", 0.0 }, { "February", 1.0 } } },
                { "Los Angeles", new Dictionary<string, double> { { "January", 15.0 }, { "February", 16.0 } } }
            }
        },
        {
            "Canada", new Dictionary<string, Dictionary<string, double>>
            {
                { "Toronto", new Dictionary<string, double> { { "January", -5.0 }, { "February", -3.0 } } },
                { "Vancouver", new Dictionary<string, double> { { "January", 5.0 }, { "February", 6.0 } } }
            }
        }
    };
}