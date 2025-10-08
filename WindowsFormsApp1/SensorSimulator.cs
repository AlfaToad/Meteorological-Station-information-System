using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

public class SensorSimulator
{
    private readonly string _connectionString;
    private Timer _timer;
    private int _samplingFrequencyMs = 1000;
    private bool _isRunning = false;
    private int _currentStationId = 1;

    private Dictionary<string, int> _instrumentIds = new Dictionary<string, int>();

    private RangeSettings _temperatureRanges = new RangeSettings();
    private RangeSettings _pressureRanges = new RangeSettings();
    private RangeSettings _humidityRanges = new RangeSettings();
    private RangeSettings _windRanges = new RangeSettings();
    private RangeSettings _precipitationRanges = new RangeSettings();

    private Func<RangeSettings, double> _temperatureFunc = DefaultTemperatureFunction;
    private Func<RangeSettings, double> _pressureFunc = DefaultPressureFunction;
    private Func<RangeSettings, double> _humidityFunc = DefaultHumidityFunction;
    private Func<RangeSettings, double> _windFunc = DefaultWindFunction;
    private Func<RangeSettings, double> _precipitationFunc = DefaultPrecipitationFunction;

    public SensorSimulator(string connectionString)
    {
        _connectionString = connectionString;
        InitializeDefaultRanges();
        LoadInstrumentsForStation(_currentStationId);
    }

    private void InitializeDefaultRanges()
    {
        _temperatureRanges = new RangeSettings
        {
            AirTempMin = -30,
            AirTempMax = 50,
            SoilTempMin = -20,
            SoilTempMax = 40,
            SoilDepthMin = 0,
            SoilDepthMax = 2
        };

        _pressureRanges = new RangeSettings
        {
            PressureMin = 950,
            PressureMax = 1050
        };

        _humidityRanges = new RangeSettings
        {
            HumidityMin = 0,
            HumidityMax = 100,
            DewPointMin = -20,
            DewPointMax = 30
        };

        _windRanges = new RangeSettings
        {
            WindSpeedMin = 0,
            WindSpeedMax = 100,
            WindDirectionMin = 0,
            WindDirectionMax = 360,
            GustSpeedMin = 0,
            GustSpeedMax = 120
        };

        _precipitationRanges = new RangeSettings
        {
            AmountMin = 0,
            AmountMax = 50,
            DurationMin = 0,
            DurationMax = 360,
            SnowDepthMin = 0,
            SnowDepthMax = 100,
            WaterEquivalentMin = 0,
            WaterEquivalentMax = 50
        };
    }

    public void SetCurrentStation(int stationId)
    {
        _currentStationId = stationId;
        LoadInstrumentsForStation(stationId);
    }

    private void LoadInstrumentsForStation(int stationId)
    {
        _instrumentIds.Clear();

        using (var connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            var query = "SELECT instrument_id, type FROM instruments WHERE station_id = @stationId AND status = 'active'";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@stationId", stationId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        _instrumentIds[reader.GetString(1)] = reader.GetInt32(0);
                    }
                }
            }
        }
    }

    private void GenerateSensorData(object state)
    {
        try
        {
            if (_instrumentIds.ContainsKey("thermometer"))
                GenerateTemperatureData();

            if (_instrumentIds.ContainsKey("barometer"))
                GeneratePressureData();

            if (_instrumentIds.ContainsKey("hygrometer"))
                GenerateHumidityData();

            if (_instrumentIds.ContainsKey("anemometer"))
                GenerateWindData();

            if (_instrumentIds.ContainsKey("pluviometer"))
                GeneratePrecipitationData();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при генерации данных: {ex.Message}");
        }
    }

    public void Start()
    {
        if (_isRunning) return;

        _isRunning = true;
        _timer = new Timer(GenerateSensorData, null, 0, _samplingFrequencyMs);
    }

    public void Stop()
    {
        _isRunning = false;
        _timer?.Dispose();
    }

    public void SetSamplingFrequency(int frequencyMs)
    {
        _samplingFrequencyMs = frequencyMs;
        if (_isRunning)
        {
            _timer.Change(0, _samplingFrequencyMs);
        }
    }

    public void SetTemperatureRanges(RangeSettings ranges) => _temperatureRanges = ranges;
    public void SetPressureRanges(RangeSettings ranges) => _pressureRanges = ranges;
    public void SetHumidityRanges(RangeSettings ranges) => _humidityRanges = ranges;
    public void SetWindRanges(RangeSettings ranges) => _windRanges = ranges;
    public void SetPrecipitationRanges(RangeSettings ranges) => _precipitationRanges = ranges;

    public void SetTemperatureFunction(Func<RangeSettings, double> func) => _temperatureFunc = func;
    public void SetPressureFunction(Func<RangeSettings, double> func) => _pressureFunc = func;
    public void SetHumidityFunction(Func<RangeSettings, double> func) => _humidityFunc = func;
    public void SetWindFunction(Func<RangeSettings, double> func) => _windFunc = func;
    public void SetPrecipitationFunction(Func<RangeSettings, double> func) => _precipitationFunc = func;

    private void GenerateTemperatureData()
    {
        var airTemp = _temperatureFunc(_temperatureRanges);
        var soilTemp = _temperatureFunc(_temperatureRanges);
        var soilDepth = RandomInRange(_temperatureRanges.SoilDepthMin, _temperatureRanges.SoilDepthMax);
        var instrumentType = "thermometer";
        var instrumentId = _instrumentIds[instrumentType];

        using (var connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            var query = @"INSERT INTO temperature_measurements 
                         (instrument_id, measurement_time, air_temperature, soil_temperature, soil_depth, is_max, is_min)
                         VALUES (@instrument_id, @measurement_time, @air_temp, @soil_temp, @soil_depth, 
                         CASE WHEN @air_temp = (SELECT MAX(air_temperature) FROM temperature_measurements WHERE instrument_id = @instrument_id) THEN 1 ELSE 0 END,
                         CASE WHEN @air_temp = (SELECT MIN(air_temperature) FROM temperature_measurements WHERE instrument_id = @instrument_id) THEN 1 ELSE 0 END)";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@instrument_id", instrumentId);
                command.Parameters.AddWithValue("@measurement_time", DateTime.Now);
                command.Parameters.AddWithValue("@air_temp", airTemp);
                command.Parameters.AddWithValue("@soil_temp", soilTemp);
                command.Parameters.AddWithValue("@soil_depth", soilDepth);
                command.ExecuteNonQuery();
            }
        }
    }

    private void GeneratePressureData()
    {
        var pressure = _pressureFunc(_pressureRanges);
        var tendency = new[] { "rising", "falling", "steady", null }[new Random().Next(0, 4)];
        var instrumentType = "barometer";
        var instrumentId = _instrumentIds[instrumentType];

        using (var connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            var query = @"INSERT INTO pressure_measurements 
                         (instrument_id, measurement_time, pressure, pressure_tendency)
                         VALUES (@instrument_id, @measurement_time, @pressure, @tendency)";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@instrument_id", instrumentId);
                command.Parameters.AddWithValue("@measurement_time", DateTime.Now);
                command.Parameters.AddWithValue("@pressure", pressure);
                command.Parameters.AddWithValue("@tendency", tendency ?? (object)DBNull.Value);
                command.ExecuteNonQuery();
            }
        }
    }

    private void GenerateHumidityData()
    {
        var humidity = _humidityFunc(_humidityRanges);
        var dewPoint = RandomInRange(_humidityRanges.DewPointMin, _humidityRanges.DewPointMax);
        var instrumentType = "hygrometer";
        var instrumentId = _instrumentIds[instrumentType];

        using (var connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            var query = @"INSERT INTO humidity_measurements 
                         (instrument_id, measurement_time, humidity, dew_point)
                         VALUES (@instrument_id, @measurement_time, @humidity, @dew_point)";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@instrument_id", instrumentId);
                command.Parameters.AddWithValue("@measurement_time", DateTime.Now);
                command.Parameters.AddWithValue("@humidity", humidity);
                command.Parameters.AddWithValue("@dew_point", dewPoint);
                command.ExecuteNonQuery();
            }
        }
    }

    private void GenerateWindData()
    {
        var windSpeed = _windFunc(_windRanges);
        var windDirection = RandomInRange(_windRanges.WindDirectionMin, _windRanges.WindDirectionMax);
        var gustSpeed = windSpeed * RandomInRange(1.1, 1.5);

        var instrumentId = _instrumentIds["anemometer"];

        using (var connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            var query = @"INSERT INTO wind_measurements 
                         (instrument_id, measurement_time, wind_speed, wind_direction, gust_speed)
                         VALUES (@instrument_id, @measurement_time, @wind_speed, @wind_direction, @gust_speed)";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@instrument_id", instrumentId);
                command.Parameters.AddWithValue("@measurement_time", DateTime.Now);
                command.Parameters.AddWithValue("@wind_speed", windSpeed);
                command.Parameters.AddWithValue("@wind_direction", windDirection);
                command.Parameters.AddWithValue("@gust_speed", gustSpeed);
                command.ExecuteNonQuery();
            }
        }
    }

    private void GeneratePrecipitationData()
    {
        var amount = _precipitationFunc(_precipitationRanges);
        var duration = RandomInRange(_precipitationRanges.DurationMin, _precipitationRanges.DurationMax);
        var types = new[] { "rain", "snow", "hail", "sleet", "none" };
        var type = types[new Random().Next(0, types.Length)];
        var snowDepth = type == "snow" ? RandomInRange(0, _precipitationRanges.SnowDepthMax) : 0;
        var waterEquivalent = amount * (type == "snow" ? 0.1 : 1.0);
        var instrumentType = "pluviometer";
        var instrumentId = _instrumentIds[instrumentType];

        using (var connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            var query = @"INSERT INTO precipitation_measurements 
                         (instrument_id, measurement_time, amount, duration, type, snow_depth, water_equivalent)
                         VALUES (@instrument_id, @measurement_time, @amount, @duration, @type, @snow_depth, @water_equivalent)";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@instrument_id", instrumentId);
                command.Parameters.AddWithValue("@measurement_time", DateTime.Now);
                command.Parameters.AddWithValue("@amount", amount);
                command.Parameters.AddWithValue("@duration", duration);
                command.Parameters.AddWithValue("@type", type);
                command.Parameters.AddWithValue("@snow_depth", snowDepth);
                command.Parameters.AddWithValue("@water_equivalent", waterEquivalent);
                command.ExecuteNonQuery();
            }
        }
    }
    private static double DefaultTemperatureFunction(RangeSettings ranges)
    {
        return RandomInRange(ranges.AirTempMin, ranges.AirTempMax);
    }

    private static double DefaultPressureFunction(RangeSettings ranges)
    {
        return RandomInRange(ranges.PressureMin, ranges.PressureMax);
    }

    private static double DefaultHumidityFunction(RangeSettings ranges)
    {
        return RandomInRange(ranges.HumidityMin, ranges.HumidityMax);
    }

    private static double DefaultWindFunction(RangeSettings ranges)
    {
        return RandomInRange(ranges.WindSpeedMin, ranges.WindSpeedMax);
    }

    private static double DefaultPrecipitationFunction(RangeSettings ranges)
    {
        return RandomInRange(ranges.AmountMin, ranges.AmountMax);
    }

    private static double RandomInRange(double min, double max)
    {
        return min + (new Random().NextDouble() * (max - min));
    }
}

public class RangeSettings
{
    public double AirTempMin { get; set; }
    public double AirTempMax { get; set; }
    public double SoilTempMin { get; set; }
    public double SoilTempMax { get; set; }
    public double SoilDepthMin { get; set; }
    public double SoilDepthMax { get; set; }
    public double PressureMin { get; set; }
    public double PressureMax { get; set; }
    public double HumidityMin { get; set; }
    public double HumidityMax { get; set; }
    public double DewPointMin { get; set; }
    public double DewPointMax { get; set; }
    public double WindSpeedMin { get; set; }
    public double WindSpeedMax { get; set; }
    public double WindDirectionMin { get; set; }
    public double WindDirectionMax { get; set; }
    public double GustSpeedMin { get; set; }
    public double GustSpeedMax { get; set; }
    public double AmountMin { get; set; }
    public double AmountMax { get; set; }
    public double DurationMin { get; set; }
    public double DurationMax { get; set; }
    public double SnowDepthMin { get; set; }
    public double SnowDepthMax { get; set; }
    public double WaterEquivalentMin { get; set; }
    public double WaterEquivalentMax { get; set; }
}


