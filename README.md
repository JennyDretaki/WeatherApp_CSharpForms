# Weather App

A desktop weather application built with **C# and Windows Forms** that retrieves current weather information for a searched location.

The application uses the **Open-Meteo API** for geocoding and weather data.

---

## Overview

The user enters a city or location, and the application:

1. Converts the location into latitude and longitude.
2. Requests the latest weather conditions.
3. Displays the result in the interface.

---

## Features

- Search weather by city or location
- Current temperature
- Feels-like temperature
- Relative humidity
- Wind speed
- Precipitation
- Current weather condition
- Manual refresh
- Automatic refresh every 5 minutes
- Error handling for failed API requests
- Animated weather conditions
- Dark interface
- Search using the Enter key
- Last update timestamp

---

## Technologies

| Technology | Purpose |
|---|---|
| C# | Application logic |
| .NET | Application framework |
| Windows Forms | Desktop UI |
| HttpClient | HTTP requests |
| System.Text.Json | JSON parsing |
| Open-Meteo Geocoding API | Location search |
| Open-Meteo Weather API | Weather data |
| async / await | Asynchronous operations |
| Timer | Auto refresh and animations |

---

## How It Works

### Step 1: Geocoding

The user enters a location:

```text
Athens
```

The application requests geographic coordinates:

```text
Latitude: 37.98
Longitude: 23.72
```

### Step 2: Weather Request

The coordinates are used to request current weather data.

The response includes values such as:

```text
Temperature
Feels-like temperature
Humidity
Wind speed
Precipitation
Weather code
```

---

## JSON Parsing

The API response is converted into C# objects using:

```csharp
JsonSerializer.Deserialize<T>()
```

Property mapping is handled with:

```csharp
[JsonPropertyName("temperature_2m")]
```

---

## Weather Animations

| Condition | UI Behavior |
|---|---|
| Sunny | Pulsing sun |
| Cloudy | Horizontal movement |
| Rain | Vertical movement |
| Snow | Subtle falling movement |
| Thunderstorm | Flashing icon |

---

## Project Structure

```text
WeatherApp
├── Program.cs
├── Form1.cs
└── Form1.Designer.cs
```

---

## How to Run

1. Open the project in Visual Studio.
2. Make sure an internet connection is available.
3. Press **F5**.
4. Enter a city or location.
5. Click **Search** or press **Enter**.
6. Use **Refresh** for a manual update.
7. Enable **Auto Refresh** for automatic updates.

---

## What I Practiced

- REST API requests
- HTTP communication
- JSON parsing
- `async / await`
- API error handling
- Timers
- Event-driven programming
- Dynamic UI updates

---

## Possible Improvements

- Multi-day forecast
- Temperature unit selection
- Saved favorite locations
- Search history
- Weather maps
- More advanced animations
