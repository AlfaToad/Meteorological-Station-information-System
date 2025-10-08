using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;


namespace WeatherStationApp
{
    public partial class StationDataForm : Form
    {
        private readonly string _connectionString;
        private readonly int stationId;
        private readonly string startTime = System.Data.SqlTypes.SqlDateTime.MinValue.Value.ToString("yyyy-MM-dd HH:mm:ss");

        public StationDataForm(int stationId, string ConnectionString)
        {
            InitializeComponent();
            _connectionString = ConnectionString;
            timePeriodComboBox.SelectedIndex = 0;
            this.stationId = stationId;
            LoadStationInfo();
            LoadTemperatureData(startTime);

        }

        private void LoadStationInfo()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(
                    "SELECT name, latitude, longitude, altitude FROM stations WHERE station_id = @stationId",
                    connection);
                command.Parameters.AddWithValue("@stationId", stationId);

                connection.Open();
                var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    stationNameLabel.Text = reader["name"].ToString();
                    coordinatesLabel.Text = $"{reader["latitude"]}, {reader["longitude"]}";
                    altitudeLabel.Text = $"{reader["altitude"]} м";
                }
            }
        }

        private void LoadSpecialPhenomenaData(string fromDate)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(
                    "SELECT observation_time, phenomenon_type, intensity, duration, thickness, visibility, cloud_base, solar_hours, evaporation_amount " +
                    "FROM special_phenomena as sp " +
                    "JOIN stations s ON sp.station_id = s.station_id " +
                    "WHERE s.station_id = @stationId " +
                    "AND observation_time >= @fromDate " +
                    "ORDER BY sp.observation_time DESC",
                    connection);
                command.Parameters.AddWithValue("@stationId", stationId);
                command.Parameters.AddWithValue("@fromDate", fromDate);

                var adapter = new SqlDataAdapter(command);
                var table = new DataTable();

                adapter.Fill(table);

                specialPhenomenaDataGridView.DataSource = table;
            }
        }

        private void LoadTemperatureData(string fromDate)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(
                    "SELECT measurement_time, air_temperature, soil_temperature " +
                    "FROM temperature_measurements tm " +
                    "JOIN instruments i ON tm.instrument_id = i.instrument_id " +
                    "WHERE i.station_id = @stationId AND i.type = 'thermometer' " +
                    "AND measurement_time >= @fromDate " +
                    "ORDER BY tm.measurement_time DESC",
                    connection);
                command.Parameters.AddWithValue("@stationId", stationId);
                command.Parameters.AddWithValue("@fromDate", fromDate);

                var adapter = new SqlDataAdapter(command);
                var table = new DataTable();

                adapter.Fill(table);

                temperatureDataGridView.DataSource = table;
            }
        }
        private void LoadPressureData(string fromDate)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(
                    "SELECT measurement_time, pressure, pressure_tendency " +
                    "FROM pressure_measurements pm " +
                    "JOIN instruments i ON pm.instrument_id = i.instrument_id " +
                    "WHERE i.station_id = @stationId AND i.type = 'barometer' " +
                    "AND measurement_time >= @fromDate " +
                    "ORDER BY pm.measurement_time DESC",
                    connection);
                command.Parameters.AddWithValue("@stationId", stationId);
                command.Parameters.AddWithValue("@fromDate", fromDate);

                var adapter = new SqlDataAdapter(command);
                var table = new DataTable();

                adapter.Fill(table);

                pressureDataGridView.DataSource = table;
            }
        }

        private void LoadHumidityData(string fromDate)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(
                    "SELECT measurement_time, humidity, dew_point " +
                    "FROM humidity_measurements hm " +
                    "JOIN instruments i ON hm.instrument_id = i.instrument_id " +
                    "WHERE i.station_id = @stationId AND i.type = 'hygrometer' " +
                    "AND measurement_time >= @fromDate " +
                    "ORDER BY hm.measurement_time DESC",
                    connection);
                command.Parameters.AddWithValue("@stationId", stationId);
                command.Parameters.AddWithValue("@fromDate", fromDate);

                var adapter = new SqlDataAdapter(command);
                var table = new DataTable();

                adapter.Fill(table);

                humidityDataGridView.DataSource = table;
            }
        }

        private void LoadWindData(string fromDate)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(
                    "SELECT measurement_time, wind_speed, wind_direction, gust_speed " +
                    "FROM wind_measurements wm " +
                    "JOIN instruments i ON wm.instrument_id = i.instrument_id " +
                    "WHERE i.station_id = @stationId AND i.type = 'anemometer' " +
                    "AND measurement_time >= @fromDate " +
                    "ORDER BY wm.measurement_time DESC",
                    connection);
                command.Parameters.AddWithValue("@stationId", stationId);
                command.Parameters.AddWithValue("@fromDate", fromDate);

                var adapter = new SqlDataAdapter(command);
                var table = new DataTable();

                adapter.Fill(table);

                windDataGridView.DataSource = table;
            }
        }

        private void LoadPrecipitationData(string fromDate)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(
                    "SELECT measurement_time, amount, duration, pm.[type], snow_depth, water_equivalent " +
                    "FROM precipitation_measurements pm " +
                    "JOIN instruments i ON pm.instrument_id = i.instrument_id " +
                    "WHERE i.station_id = @stationId AND i.type = 'pluviometer' " +
                    "AND measurement_time >= @fromDate " +
                    "ORDER BY pm.measurement_time DESC",
                    connection);
                command.Parameters.AddWithValue("@stationId", stationId);
                command.Parameters.AddWithValue("@fromDate", fromDate);

                var adapter = new SqlDataAdapter(command);
                var table = new DataTable();

                adapter.Fill(table);

                precipitationDataGridView.DataSource = table;
            }
        }

        private void timePeriodComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime fromDate = DateTime.Now;
            Debug.WriteLine(DateTime.MinValue.ToString("yyyy-MM-dd HH:mm:ss"));

            switch (timePeriodComboBox.SelectedIndex)
            {
                case 0: fromDate = DateTime.Parse(startTime); break;
                case 1: fromDate = DateTime.Now.AddDays(-1); break;
                case 2: fromDate = DateTime.Now.AddDays(-7); break;
                case 3: fromDate = DateTime.Now.AddMonths(-1); break;
            }

            if (mainTabControl.SelectedIndex == 0)
            {
                LoadTemperatureData(fromDate.ToString("yyyy-MM-dd HH:mm:ss"));
            }
            else if (mainTabControl.SelectedIndex == 1)
            {
                LoadPressureData(fromDate.ToString("yyyy-MM-dd HH:mm:ss"));
            }
            else if (mainTabControl.SelectedIndex == 2)
            {
                LoadHumidityData(fromDate.ToString("yyyy-MM-dd HH:mm:ss"));
            }
            else if (mainTabControl.SelectedIndex == 3)
            {
                LoadWindData(fromDate.ToString("yyyy-MM-dd HH:mm:ss"));
            }
            else if (mainTabControl.SelectedIndex == 4)
            {
                LoadPrecipitationData(fromDate.ToString("yyyy-MM-dd HH:mm:ss"));
            }
            else { LoadSpecialPhenomenaData(fromDate.ToString("yyyy-MM-dd HH:mm:ss")); }

            
        }

        private void ToCSV(DataGridView dataGridView)
        {
            if (dataGridView.Rows.Count > 0)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV (*.csv)|*.csv";
                sfd.FileName = "Output.csv";
                bool fileError = false;
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    if (File.Exists(sfd.FileName))
                    {
                        try
                        {
                            File.Delete(sfd.FileName);
                        }
                        catch (IOException ex)
                        {
                            fileError = true;
                            MessageBox.Show("Записать данные на диск не удалось." + ex.Message);
                        }
                    }
                    if (!fileError)
                    {
                        try
                        {
                            int columnCount = dataGridView.Columns.Count;
                            string columnNames = "";
                            string[] outputCsv = new string[dataGridView.Rows.Count + 1];
                            for (int i = 0; i < columnCount; i++)
                            {
                                columnNames += dataGridView.Columns[i].HeaderText.ToString() + ",";
                            }
                            outputCsv[0] += columnNames;

                            for (int i = 1; (i - 1) < dataGridView.Rows.Count; i++)
                            {
                                for (int j = 0; j < columnCount; j++)
                                {
                                    outputCsv[i] += dataGridView.Rows[i - 1].Cells[j].Value.ToString() + ",";
                                }
                            }

                            File.WriteAllLines(sfd.FileName, outputCsv, Encoding.UTF8);
                            MessageBox.Show("Данные успешно экспортированы !!!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Ошибка :" + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Нет Записей Для Экспорта !!!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void exportButton_Click(object sender, EventArgs e)
        {
            if (mainTabControl.SelectedIndex == 0)
            {
                ToCSV(temperatureDataGridView);
            }
            else if (mainTabControl.SelectedIndex == 1)
            {
                ToCSV(pressureDataGridView);
            }
            else if (mainTabControl.SelectedIndex == 2)
            {
                ToCSV(humidityDataGridView);
            }
            else if (mainTabControl.SelectedIndex == 3)
            {
                ToCSV(windDataGridView);
            }
            else if (mainTabControl.SelectedIndex == 4)
            {
                ToCSV(precipitationDataGridView);
            }
            else { ToCSV(specialPhenomenaDataGridView); }
        }

        private void mainTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (mainTabControl.SelectedIndex == 0)
            {
                LoadTemperatureData(startTime);
                timePeriodComboBox.SelectedIndex = 0;
            }
            else if (mainTabControl.SelectedIndex == 1)
            {
                LoadPressureData(startTime);
                timePeriodComboBox.SelectedIndex = 0;
            }
            else if (mainTabControl.SelectedIndex == 2)
            {
                LoadHumidityData(startTime);
                timePeriodComboBox.SelectedIndex = 0;
            }
            else if (mainTabControl.SelectedIndex == 3)
            {
                LoadWindData(startTime);
                timePeriodComboBox.SelectedIndex = 0;
            }
            else if (mainTabControl.SelectedIndex == 4)
            {
                LoadPrecipitationData(startTime);
                timePeriodComboBox.SelectedIndex = 0;
            }
            else { LoadSpecialPhenomenaData(startTime); timePeriodComboBox.SelectedIndex = 0; }
        }
    }
}