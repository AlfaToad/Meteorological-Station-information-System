using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WeatherStationApp
{
    public partial class ManageInstrumentsForm : Form
    {
        private readonly string _connectionString;
        private readonly int stationId;
        public event EventHandler<EventArgs> DataChanged;
        private User _CurrentUser;

        public ManageInstrumentsForm(int stationId, User CurrentUser, string ConnectionString)
        {
            InitializeComponent();
            _connectionString = ConnectionString;
            _CurrentUser = CurrentUser;
            this.stationId = stationId;
            LoadInstruments("%");
            statusFilterComboBox.SelectedIndex = 0;
        }
        private void UpdateControls()
        {
            if (instrumentsDataGridView.Rows.Count == 0)
            {
                deleteInstrumentButton.Enabled = false;
                editInstrumentButton.Enabled = false;
            }
            else { deleteInstrumentButton.Enabled = true; editInstrumentButton.Enabled = true; }
        }

        private void LoadInstruments(string status)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(
                    "SELECT instrument_id, type, model, serial_number, status " +
                    "FROM instruments WHERE station_id = @stationId " +
                    "AND status LIKE @status",
                    connection);
                command.Parameters.AddWithValue("@stationId", stationId);
                command.Parameters.AddWithValue("@status", status);

                var adapter = new SqlDataAdapter(command);
                var table = new DataTable();

                adapter.Fill(table);

                instrumentsDataGridView.DataSource = table;
            }
            UpdateControls();
        }

        private void deleteInstrumentButton_Click(object sender, EventArgs e)
        {
            if (_CurrentUser.HasPermission(UserPermissions.Delete))
            {
                if (instrumentsDataGridView.SelectedRows.Count > 0 && MessageBox.Show("Когда вы удалите датчик, все записи, сделанные с его помощью, также будут удалены!", "Информация", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                {
                    var dataitem = ((DataRowView)instrumentsDataGridView.SelectedRows[0].DataBoundItem).Row;
                    var itemId = (int)dataitem["instrument_id"];

                    using (var connection = new SqlConnection(_connectionString))
                    {
                        var command = new SqlCommand("DELETE FROM instruments WHERE instrument_id = @instrument_id ", connection);
                        command.Parameters.AddWithValue("@instrument_id", itemId);
                        connection.Open();
                        if (1 != command.ExecuteNonQuery()) MessageBox.Show("Ошибка удаления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    LoadInstruments("%");
                    RaiseDataChanged();
                }
                UpdateControls();
            }
            else MessageBox.Show("Доступ запрещен, у вас недостаточный уровень доступа.", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void RaiseDataChanged()
        {
            if (DataChanged != null)
            {
                DataChanged.Invoke(this, EventArgs.Empty);
            }
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            statusFilterComboBox.SelectedIndex = 0;
            LoadInstruments("%");
            UpdateControls();
            RaiseDataChanged();
        }

        private void statusFilterComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (statusFilterComboBox.SelectedIndex == 0)
            {
                LoadInstruments("%");
            }
            else if (statusFilterComboBox.SelectedIndex == 1)
            {
                LoadInstruments("active");
            }
            else if (statusFilterComboBox.SelectedIndex == 2)
            {
                LoadInstruments("maintenance");
            }
            else LoadInstruments("out_of_service");
            UpdateControls();
        }

        private void addInstrumentButton_Click(object sender, EventArgs e)
        {
            var form = new AddInstrumentForm(stationId, _connectionString);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RaiseDataChanged();
                statusFilterComboBox.SelectedIndex = 0;
                LoadInstruments("%");
            }
        }

        private void editInstrumentButton_Click(object sender, EventArgs e)
        {
            var dataitem = ((DataRowView)instrumentsDataGridView.SelectedRows[0].DataBoundItem).Row;
            var form = new EditInstrumentForm(stationId, (DataRow)dataitem, _connectionString);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RaiseDataChanged();
                statusFilterComboBox.SelectedIndex = 0;
                LoadInstruments("%");
            
            }
        }
    }
}