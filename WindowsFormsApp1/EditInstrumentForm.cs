using System;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WeatherStationApp
{
    public partial class EditInstrumentForm : Form
    {
        private readonly int _stationId;
        private readonly DataRow _dataitem;
        private readonly string _connectionString;

        public EditInstrumentForm(int stationId, DataRow dataitem, string ConnectionString)
        {
            InitializeComponent();
            _connectionString = ConnectionString;
            LoadInstrumentTypes();
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(
                    "SELECT station_id, [type], model, serial_number, installation_date, last_calibration, next_calibration, [status] " +
                    "FROM instruments WHERE instrument_id = @instrument_id",
                    connection);
                command.Parameters.AddWithValue("@instrument_id", dataitem["instrument_id"]);

                connection.Open();
                var adapter = new SqlDataAdapter(command);
                var table = new DataTable();
                adapter.Fill(table);
                DataRow row = table.Rows[0];
                typeComboBox.SelectedItem = row["type"].ToString();
                modelTextBox.Text = row["model"].ToString();
                serialTextBox.Text = row["serial_number"].ToString();
                installDatePicker.Value = (DateTime)row["installation_date"];
                lastCalibPicker.Value = (DateTime)row["last_calibration"];
                nextCalibPicker.Value = (DateTime)row["next_calibration"];
                statusComboBox.SelectedItem = row["status"];

            }
            _stationId = stationId;
            _dataitem = dataitem;

        }

        private void LoadInstrumentTypes()
        {
            typeComboBox.Items.AddRange(new object[] {"thermometer", "barometer", "hygrometer", "anemometer", "pluviometer"});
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
                            "UPDATE instruments " +
                            "SET station_id = @stationId, [type] = @type, model = @model, serial_number = @serial, " +
                            "installation_date = @installDate, last_calibration = @lastCalib, next_calibration = @nextCalib, [status] = @status " +
                            "WHERE instrument_id = @instrument_id",
                            connection);

                        command.Parameters.AddWithValue("@instrument_id", _dataitem["instrument_id"]);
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