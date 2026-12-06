using Microsoft.AspNetCore.Mvc;
using WeatherApp.Models;
using System.Text.Json;

namespace WeatherApp.Controllers;

public class HomeController : Controller
{
    private readonly HttpClient _httpClient;
    public HomeController()
    {
        // CREATE an http client to talk to our 
        // our weather API
        _httpClient = new HttpClient();

    }
    //this loads visit the blank
    // the blank form when user first visits the page

    public IActionResult Index() 
    {
        return View(new WeatherViewModel());
    }
    // this handles the form submission when user posts data    

    [HttpPost]
    public async Task<IActionResult> Index(string country, string city, string month)
    {
       

        // Call your API using _httpClient and populate the model with the response

        var viewModel = new WeatherViewModel
        {
            Country = country,
            City = city,
            Month = month
        };
        try
        {
            // notice the port 8080 and the path to 
            //api!
            var response = await _httpClient.GetAsync($"https://127.0.0.1:8080/api/weather/countries/{country}/{city}/{month}");
            if(response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonString);
                //since your view model uses a string, we use getstring()
                // make sure the JSON property matches the view model property name 

                viewModel.AverageTemp = doc.RootElement.GetProperty("AverageTemp").ToString();
            }
            else
            {
                viewModel.ErrorMessage = "Could not find data in that location ";

            }
        }
        catch(Exception ex)
        {
            viewModel.ErrorMessage = "error connecting to the API. It is running?" + ex.Message;


        }
        // return the view with the populated view model    
        return View(viewModel);
    }
}