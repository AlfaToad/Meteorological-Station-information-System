using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace WeatherStationApp
{
    public partial class EditUserForm : Form
    {
        private readonly string _connectionString;
        private readonly DataRow _dataitem;
        private readonly string hashPswdNoChange;

        public EditUserForm(DataRow dataItem, string ConnectionString)
        {
            InitializeComponent();
            _connectionString = ConnectionString;
            Enum.GetValues(typeof(UserPermissions));
            lblUserPermissionsComboBox.DataSource = Enum.GetValues(typeof(UserPermissions));
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(
                    "SELECT Id, Username, FullName, Email, Permissions, PasswordHash " +
                    "FROM Users WHERE Id = @User_id",
                    connection);
                command.Parameters.AddWithValue("@User_id", dataItem["id"]);



                connection.Open();
                var adapter = new SqlDataAdapter(command);
                var table = new DataTable();
                adapter.Fill(table);
                DataRow row = table.Rows[0];

                txtUsername.Text = row["Username"].ToString();
                txtFullName.Text = row["FullName"].ToString();
                hashPswdNoChange = row["PasswordHash"].ToString();
                lblUserPermissionsComboBox.SelectedItem = (UserPermissions)row["Permissions"];
                txtEmail.Text = row["Email"].ToString();
            }
            _dataitem = dataItem;
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                (!string.IsNullOrWhiteSpace(txtConfirmPassword.Text) && string.IsNullOrWhiteSpace(txtPassword.Text)) ||
                (string.IsNullOrWhiteSpace(txtConfirmPassword.Text) && !string.IsNullOrWhiteSpace(txtPassword.Text)))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            else
            {
                if (txtPassword.Text != txtConfirmPassword.Text)
                {
                    MessageBox.Show("Пароли не совпадают!");
                    return;
                }
            }


            var hashedPassword = PasswordHasher.HashPassword(txtPassword.Text);

            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(
                    "UPDATE Users SET Username = @username, PasswordHash = @passwordHash, FullName = @fullName, " +
                    "Email = @email, LastEditDate = GETDATE(), Permissions = @Permissions " +
                    "WHERE Id = @User_id",
                    connection);

                command.Parameters.AddWithValue("@User_id", _dataitem["Id"]);
                command.Parameters.AddWithValue("@username", txtUsername.Text);
                command.Parameters.AddWithValue("@Permissions", lblUserPermissionsComboBox.SelectedItem);
                command.Parameters.AddWithValue("@passwordHash", String.IsNullOrEmpty(txtPassword.Text) ? hashPswdNoChange : hashedPassword);
                command.Parameters.AddWithValue("@fullName", String.IsNullOrEmpty(txtFullName.Text) ? DBNull.Value : txtFullName.Text);
                command.Parameters.AddWithValue("@email", String.IsNullOrEmpty(txtEmail.Text) ? DBNull.Value : txtEmail.Text);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627)
                    {
                        MessageBox.Show("Пользователь с таким именем уже существует!");
                    }
                    else
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}");
                    }
                }
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}