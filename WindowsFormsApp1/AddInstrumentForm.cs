using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WeatherStationApp
{
    public partial class AddInstrumentForm : Form
    {
        private readonly int _stationId;
        private readonly string _connectionString;

        public AddInstrumentForm(int stationId, string ConnectionString)
        {
            InitializeComponent();
            _connectionString = ConnectionString;
            _stationId = stationId;
            LoadInstrumentTypes();
        }

        private void LoadInstrumentTypes()
        {
            typeComboBox.Items.AddRange(new object[] {
                "thermometer", "barometer", "hygrometer", "anemometer", "pluviometer"});
            typeComboBox.SelectedIndex = 0;
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    using (var connection = new SqlConnection(_connectionString))
                    {
                        connection.Open();

                        var command = new SqlCommand(
                            "INSERT INTO instruments (station_id, type, model, serial_number, " +
                            "installation_date, last_calibration, next_calibration, status) " +
                            "VALUES (@stationId, @type, @model, @serial, @installDate, " +
                            "@lastCalib, @nextCalib, @status)",
                            connection);

                        command.Parameters.AddWithValue("@stationId", _stationId);
                        command.Parameters.AddWithValue("@type", typeComboBox.SelectedItem.ToString());
                        command.Parameters.AddWithValue("@model", modelTextBox.Text);
                        command.Parameters.AddWithValue("@serial", serialTextBox.Text);
                        command.Parameters.AddWithValue("@installDate", installDatePicker.Value);
                        command.Parameters.AddWithValue("@lastCalib", lastCalibPicker.Value);
                        command.Parameters.AddWithValue("@nextCalib", nextCalibPicker.Value);
                        command.Parameters.AddWithValue("@status", statusComboBox.SelectedItem.ToString());

                        command.ExecuteNonQuery();

                        DialogResult = DialogResult.OK;
                        Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении прибора: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(modelTextBox.Text))
            {
                MessageBox.Show("Введите модель прибора", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(serialTextBox.Text))
            {
                MessageBox.Show("Введите серийный номер", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (lastCalibPicker.Value > nextCalibPicker.Value)
            {
                MessageBox.Show("Дата следующей калибровки должна быть позже последней",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}