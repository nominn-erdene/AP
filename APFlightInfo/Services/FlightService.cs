using APFlightInfo.Components.Pages;
using System.Text.Json;

namespace APFlightInfo.Services
{
    public class FlightService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<FlightService> _logger;
        private readonly string _apiBaseUrl;

        public FlightService(HttpClient httpClient, ILogger<FlightService> logger, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _apiBaseUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5000/api";
        }

        public async Task<List<Flights.FlightInfo>> GetFlightsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/flights");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var apiFlights = JsonSerializer.Deserialize<List<ApiFlight>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (apiFlights != null)
                    {
                        return apiFlights.Select(ConvertToFlightInfo).ToList();
                    }
                }
                
                _logger.LogWarning("Failed to fetch flights from API, using mock data");
                return GetMockFlights();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching flights");
                return GetMockFlights();
            }
        }

        private Flights.FlightInfo ConvertToFlightInfo(ApiFlight apiFlight)
        {
            return new Flights.FlightInfo
            {
                FlightNumber = apiFlight.FlightNumber,
                Destination = apiFlight.Destination,
                Gate = apiFlight.Gate,
                DepartureTime = apiFlight.DepartureTime,
                Status = apiFlight.FlightStatus.ToString()
            };
        }

        private List<Flights.FlightInfo> GetMockFlights()
        {
            return new List<Flights.FlightInfo>
            {
                new Flights.FlightInfo
                {
                    FlightNumber = "AB123",
                    Destination = "Tokyo",
                    Gate = "A12",
                    DepartureTime = DateTime.Now.AddHours(2),
                    Status = "Boarding"
                },
                new Flights.FlightInfo
                {
                    FlightNumber = "CD456",
                    Destination = "Seoul",
                    Gate = "B15",
                    DepartureTime = DateTime.Now.AddHours(3),
                    Status = "OnTime"
                },
                new Flights.FlightInfo
                {
                    FlightNumber = "EF789",
                    Destination = "Bangkok",
                    Gate = "C08",
                    DepartureTime = DateTime.Now.AddHours(4),
                    Status = "Delayed"
                },
                new Flights.FlightInfo
                {
                    FlightNumber = "GH012",
                    Destination = "Singapore",
                    Gate = "D22",
                    DepartureTime = DateTime.Now.AddHours(5),
                    Status = "OnTime"
                },
                new Flights.FlightInfo
                {
                    FlightNumber = "IJ345",
                    Destination = "Dubai",
                    Gate = "E05",
                    DepartureTime = DateTime.Now.AddHours(6),
                    Status = "Boarding"
                },
                new Flights.FlightInfo
                {
                    FlightNumber = "KL678",
                    Destination = "London",
                    Gate = "F12",
                    DepartureTime = DateTime.Now.AddHours(7),
                    Status = "OnTime"
                }
            };
        }

        public async Task<Flights.FlightInfo?> GetFlightByIdAsync(string flightNumber)
        {
            var flights = await GetFlightsAsync();
            return flights.FirstOrDefault(f => f.FlightNumber == flightNumber);
        }
    }

    public class ApiFlight
    {
        public int FlightID { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string? Gate { get; set; }
        public DateTime DepartureTime { get; set; }
        public FlightStatus FlightStatus { get; set; }
    }

    public enum FlightStatus
    {
        OnTime,
        Delayed,
        Boarding,
        Departed,
        Cancelled
    }
}
