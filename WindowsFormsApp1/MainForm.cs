using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;

namespace WeatherStationApp
{
    public partial class MainForm : Form
    {
        private readonly string _connectionString;
        private User _CurrentUser;

        public MainForm(User CurrentUser, string ConnectionString)
        {
            InitializeComponent();
            _connectionString = ConnectionString;
            _CurrentUser = CurrentUser;
            LoadStations();
            if (stationsComboBox.Items.Count < 1)
            {
                manageInstrumentsButton.Enabled = false;
                viewDataButton.Enabled = false;
                deleteStationButton.Enabled = false;
            }
            else
            {
                manageInstrumentsButton.Enabled = true;
                viewDataButton.Enabled = true;
                deleteStationButton.Enabled = true;
            }
        }

        private void LoadStations()
        {
            if (_CurrentUser.HasPermission(UserPermissions.Read))
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var command = new SqlCommand("SELECT station_id, name FROM stations", connection);
                    var adapter = new SqlDataAdapter(command);
                    var table = new DataTable();

                    adapter.Fill(table);

                    stationsComboBox.DisplayMember = "name";
                    stationsComboBox.ValueMember = "station_id";
                    stationsComboBox.DataSource = table;
                }
            }

        }

        private void stationsComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (stationsComboBox.Items.Count < 1)
            {
                manageInstrumentsButton.Enabled = false;
                viewDataButton.Enabled = false;
                deleteStationButton.Enabled = false;
                return;
            }
            else
            {
                manageInstrumentsButton.Enabled = true;
                viewDataButton.Enabled = true;
                deleteStationButton.Enabled = true;
            }
            if (stationsComboBox.SelectedValue != null)
            {
                int stationId = (int)stationsComboBox.SelectedValue;
                LoadInstruments(stationId);
            }
        }

        private void LoadInstruments(int stationId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(
                    "SELECT instrument_id, type, model, status FROM instruments WHERE station_id = @stationId",
                    connection);
                command.Parameters.AddWithValue("@stationId", stationId);

                var adapter = new SqlDataAdapter(command);
                var table = new DataTable();

                adapter.Fill(table);

                instrumentsDataGridView.DataSource = table;
                Debug.WriteLine(instrumentsDataGridView.RowCount);
            }
        }

        private void addStationButton_Click(object sender, EventArgs e)
        {
            if (_CurrentUser.HasPermission(UserPermissions.AddStations))
            {
                var form = new AddStationForm(_connectionString);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadStations();
                }
            }
            else MessageBox.Show("Доступ запрещен, у вас недостаточный уровень доступа.", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void viewDataButton_Click(object sender, EventArgs e)
        {
            if (_CurrentUser.HasPermission(UserPermissions.Read))
            {
                if (stationsComboBox.SelectedValue != null)
                {
                    int stationId = (int)stationsComboBox.SelectedValue;
                    var form = new StationDataForm(stationId, _connectionString);
                    form.Show();
                }
            }
            else MessageBox.Show("Доступ запрещен, у вас недостаточный уровень доступа.", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void manageInstrumentsButton_Click(object sender, EventArgs e)
        {
            if (_CurrentUser.HasPermission(UserPermissions.ManageInstruments))
            {
                var form = new ManageInstrumentsForm(stationsComboBox.SelectedIndex + 1, _CurrentUser, _connectionString);
                form.DataChanged += ManageInstrumentsForm_DataChanged;
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadStations();
                }
            }
            else MessageBox.Show("Доступ запрещен, у вас недостаточный уровень доступа.", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ManageInstrumentsForm_DataChanged(object sender, EventArgs e)
        {
            LoadStations();
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F5)
            {
                var form = new AdminForm(_CurrentUser, _connectionString);
                form.StartPosition = FormStartPosition.CenterParent;
                if (form.ShowDialog() == DialogResult.OK) { }
            }
        }

        private void deleteStationButton_Click(object sender, EventArgs e)
        {
            if (_CurrentUser.HasPermission(UserPermissions.Delete | UserPermissions.AddStations))
            {
                if (stationsComboBox.Items.Count > 0 && MessageBox.Show("Когда вы удалите станцию, все данные, связанные с ней, также будут удалены!", "Информация", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                {
                    var itemId = (int)stationsComboBox.SelectedValue; ;

                    using (var connection = new SqlConnection(_connectionString))
                    {
                        var command = new SqlCommand("DELETE FROM stations WHERE station_id = @station_id ", connection);
                        command.Parameters.AddWithValue("@station_id", itemId);
                        connection.Open();
                        if (1 != command.ExecuteNonQuery()) MessageBox.Show("Ошибка удаления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    LoadStations();
                }
            }
        }
    }
}