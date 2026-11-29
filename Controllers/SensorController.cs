
using CA_3.Services;
using Microsoft.AspNetCore.Mvc;
using System;

namespace CA_3.Controllers
{
    [ApiController]
    [Route("api/sensor")]
    public class SensorController : ControllerBase
    {
        private readonly ArduinoSensorService _sensor;

        public SensorController(ArduinoSensorService sensor)
        {
            _sensor = sensor;
        }

        [HttpGet("latest")]
        public IActionResult GetLatest()
        {
            var reading = _sensor.GetLatest();

            if (reading.Temperature == null ||
                reading.Humidity == null ||
                reading.LastUpdated == null ||
                DateTimeOffset.UtcNow -
                    reading.LastUpdated.Value >
                    TimeSpan.FromSeconds(15))
            {
                return StatusCode(503, new
                {
                    message = "No recent DHT11 reading available.",
                    mode = "disconnected"
                });
            }

            return Ok(new
            {
                temperature = reading.Temperature,
                humidity = reading.Humidity,
                mode = "live",
                timestamp = reading.LastUpdated
            });
        }
    }
}
