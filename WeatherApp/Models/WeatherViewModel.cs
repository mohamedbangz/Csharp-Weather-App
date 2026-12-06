namespace WeatherApp.Models;

public class WeatherViewModel
{
    public string? Country{get; set; } 
    public string? City { get; set; }
    public string? Month { get; set; }
    public string? AverageTemp{ get; set; }
    public string? ErrorMessage{ get; set; }
}