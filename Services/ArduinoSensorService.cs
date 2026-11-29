
using System;
using System.Globalization;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;

namespace CA_3.Services
{
    public class ArduinoSensorService : BackgroundService
    {
        private readonly object _sync = new();

        private double? _temperature;
        private double? _humidity;
        private DateTimeOffset? _lastUpdated;

        public (double? Temperature, double? Humidity,
            DateTimeOffset? LastUpdated) GetLatest()
        {
            lock (_sync)
            {
                return (_temperature, _humidity, _lastUpdated);
            }
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var port = new SerialPort("COM6", 9600)
                    {
                        NewLine = "\n",
                        ReadTimeout = 1500
                    };

                    port.Open();

                    while (!stoppingToken.IsCancellationRequested)
                    {
                        string line;

                        try
                        {
                            line = port.ReadLine().Trim();
                        }
                        catch (TimeoutException)
                        {
                            continue;
                        }

                        string[] values = line.Split(',');

                        if (values.Length != 2)
                            continue;

                        bool validTemperature = double.TryParse(
                            values[0],
                            NumberStyles.Float,
                            CultureInfo.InvariantCulture,
                            out double temperature);

                        bool validHumidity = double.TryParse(
                            values[1],
                            NumberStyles.Float,
                            CultureInfo.InvariantCulture,
                            out double humidity);

                        if (!validTemperature || !validHumidity)
                            continue;

                        if (temperature < -10 || temperature > 60 ||
                            humidity < 0 || humidity > 100)
                            continue;

                        lock (_sync)
                        {
                            _temperature = temperature;
                            _humidity = humidity;
                            _lastUpdated = DateTimeOffset.UtcNow;
                        }
                    }
                }
                catch (Exception ex) when (
                    ex is IOException ||
                    ex is UnauthorizedAccessException ||
                    ex is InvalidOperationException)
                {
                    // Port disconnected, unavailable, or already in use.
                    // Retry after a short delay.
                }

                try
                {
                    await Task.Delay(2000, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }
}
