```markdown
# C# Full-Stack Weather Application

A complete full-stack application built with C# and ASP.NET Core. It consists of a RESTful Web API backend and an MVC frontend that consumes the API to display weather data.

## 🏗️ Architecture

This project is divided into two separate applications:

1. **WeatherApi (Backend):** An ASP.NET Core Web API that serves weather data from an in-memory data dictionary. It handles routing, JSON serialization, and error handling.
2. **WeatherApp (Frontend):** An ASP.NET Core MVC application that provides a user interface. It uses `HttpClient` to send requests to the Web API and displays the results using Razor Views.

## 🚀 How to Run Locally

You will need the [.NET SDK](https://dotnet.microsoft.com/download) installed on your machine.

### 1. Start the API (Backend)
Open a terminal, navigate to the `WeatherApi` folder, and run:
```bash
cd WeatherApi
dotnet run --urls "http://127.0.0.1:8080"
```

The API will run on port 8080.

2. Start the MVC App (Frontend)

Open a second terminal, navigate to the WeatherApp folder, and run:

```bash
cd WeatherApp
dotnet run
```

The website will start on a local port (e.g., http://localhost:5188). Open this URL in your browser.

🧪 Testing

Once both apps are running, enter a valid Country, City, and Month into the web form (e.g., USA, Los Angeles, October) to see the weather data returned from the API.

🛠️ Tech Stack

· C#
· ASP.NET Core 10 (Web API & MVC)
· HTML/CSS (Bootstrap)
· Git & GitHub
