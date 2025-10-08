using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WeatherStationApp
{
    public partial class SensorSimulatorForm : Form
    {
        private SensorSimulator _simulator;
        private bool _isRunning = false;
        private readonly string _connectionString;


        public SensorSimulatorForm(string ConnectionString)
        {
            InitializeComponent();
            _connectionString = ConnectionString;
            txtConnectionString.Text = _connectionString;
            InitializeControls();
        }

        private void InitializeControls()
        {
            cmbStations.DisplayMember = "name";
            cmbStations.ValueMember = "station_id";
            timerUI.Interval = 1000;
            timerUI.Tick += TimerUI_Tick;
            LoadStations();
        }

        private void LoadStations()
        {
            try
            {
                using (var connection = new SqlConnection(txtConnectionString.Text))
                {
                    connection.Open();
                    var query = "SELECT station_id, name FROM stations";
                    var adapter = new SqlDataAdapter(query, connection);
                    var table = new DataTable();
                    adapter.Fill(table);

                    cmbStations.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки станций: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TimerUI_Tick(object sender, EventArgs e)
        {
            if (_isRunning)
            {
                lblStatus.Text = "Симуляция запущена";
                lblStatus.ForeColor = Color.Green;
                lblLastUpdate.Text = $"Последнее обновление: {DateTime.Now:HH:mm:ss}";
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (cmbStations.SelectedValue == null)
            {
                MessageBox.Show("Выберите станцию", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _simulator = new SensorSimulator(txtConnectionString.Text);
                _simulator.SetCurrentStation((int)cmbStations.SelectedValue);
                _simulator.SetSamplingFrequency((int)nudFrequency.Value * 1000);

                _simulator.SetTemperatureRanges(new RangeSettings
                {
                    AirTempMin = (double)nudTempMin.Value,
                    AirTempMax = (double)nudTempMax.Value,
                    SoilTempMin = (double)nudSoilTempMin.Value,
                    SoilTempMax = (double)nudSoilTempMax.Value
                });

                _simulator.SetPressureRanges(new RangeSettings
                {
                    PressureMin = (double)nudPressureMin.Value,
                    PressureMax = (double)nudPressureMax.Value
                });

                _simulator.SetHumidityRanges(new RangeSettings
                {
                    HumidityMin = (double)nudHumidityMin.Value,
                    HumidityMax = (double)nudHumidityMax.Value
                });

                _simulator.SetWindRanges(new RangeSettings
                {
                    WindSpeedMin = (double)nudWindMin.Value,
                    WindSpeedMax = (double)nudWindMax.Value
                });

                _simulator.Start();
                _isRunning = true;
                timerUI.Start();

                btnStart.Enabled = false;
                btnStop.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка запуска симуляции: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (_simulator != null)
            {
                _simulator.Stop();
                _isRunning = false;
                lblStatus.Text = "Симуляция остановлена";
                lblStatus.ForeColor = Color.Red;
                timerUI.Stop();

                btnStart.Enabled = true;
                btnStop.Enabled = false;
            }
        }

        private void btnRefreshStations_Click(object sender, EventArgs e)
        {
            LoadStations();
        }

        private void SensorSimulatorForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isRunning)
            {
                var result = MessageBox.Show("Симуляция все еще работает. Вы уверены, что хотите закрыть?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
                else
                {
                    _simulator?.Stop();
                }
            }
        }
    }
}