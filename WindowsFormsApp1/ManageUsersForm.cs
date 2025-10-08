using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WeatherStationApp
{
    public partial class ManageUsersForm : Form
    {
        private readonly string _connectionString;
        
        public event EventHandler<EventArgs> DataChanged;
        public ManageUsersForm(string ConnectionString)
        {
            InitializeComponent();
            _connectionString = ConnectionString;
            LoadUsers();
        }
        private void UpdateControls()
        {
            if (userDataGridView.Rows.Count == 0)
            {
                deleteUserButton.Enabled = false;
                editUserButton.Enabled = false;
            }
            else { deleteUserButton.Enabled = true; editUserButton.Enabled = true; }
        }

        private void LoadUsers()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(
                    "SELECT Id, Username, FullName, Email, LastEditDate, CreatedDate FROM Users",
                    connection);

                var adapter = new SqlDataAdapter(command);
                var table = new DataTable();

                adapter.Fill(table);

                userDataGridView.DataSource = table;
            }
            UpdateControls();
        }

        private void deleteUserButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (userDataGridView.SelectedRows.Count > 0 && MessageBox.Show("Вы уверены, что хотите удалить пользователя?", "Вопрос", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    var dataitem = ((DataRowView)userDataGridView.SelectedRows[0].DataBoundItem).Row;
                    var itemId = (int)dataitem["Id"];

                    using (var connection = new SqlConnection(_connectionString))
                    {
                        var command = new SqlCommand("DELETE FROM Users WHERE Id = @user_id ", connection);
                        command.Parameters.AddWithValue("@user_id", itemId);
                        connection.Open();
                        if (1 != command.ExecuteNonQuery()) MessageBox.Show("Ошибка удаления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    LoadUsers();
                }
                UpdateControls();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message.Substring(0, 135), "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }


        private void refreshButton_Click(object sender, EventArgs e)
        {
            LoadUsers();
            UpdateControls();
        }

        private void addUserButton_Click(object sender, EventArgs e)
        {
            var form = new AddUserForm(_connectionString);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RaiseDataChanged();
                LoadUsers();
            }
        }

        private void RaiseDataChanged()
        {
            if (DataChanged != null)
            {
                DataChanged.Invoke(this, EventArgs.Empty);
            }
        }

        private void editUserButton_Click(object sender, EventArgs e)
        {
            var dataitem = ((DataRowView)userDataGridView.SelectedRows[0].DataBoundItem).Row;
            var form = new EditUserForm((DataRow)dataitem, _connectionString);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadUsers();
            }
        }
    }
}