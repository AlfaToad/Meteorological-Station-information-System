using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WeatherStationApp
{
    public partial class AddStationForm : Form
    {
        private readonly string _connectionString;

        public AddStationForm(string ConnectionString)
        {
            InitializeComponent();
            _connectionString = ConnectionString;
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
                            "INSERT INTO stations (name, latitude, longitude, altitude, installation_date, description) " +
                            "VALUES (@name, @latitude, @longitude, @altitude, @date, @desc)",
                            connection);

                        command.Parameters.AddWithValue("@name", nameTextBox.Text);
                        command.Parameters.AddWithValue("@latitude", decimal.Parse(latitudeTextBox.Text));
                        command.Parameters.AddWithValue("@longitude", decimal.Parse(longitudeTextBox.Text));
                        command.Parameters.AddWithValue("@altitude", decimal.Parse(altitudeTextBox.Text));
                        command.Parameters.AddWithValue("@date", installationDatePicker.Value);
                        command.Parameters.AddWithValue("@desc", descriptionTextBox.Text);

                        command.ExecuteNonQuery();

                        DialogResult = DialogResult.OK;
                        Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Введите название станции", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}