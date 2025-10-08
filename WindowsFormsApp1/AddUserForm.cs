using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WeatherStationApp
{
    public partial class AddUserForm : Form
    {
        private readonly string _connectionString;

        public AddUserForm(string ConnectionString)
        {
            InitializeComponent();
            _connectionString = ConnectionString;
            Enum.GetValues(typeof(UserPermissions));
            lblUserPermissionsComboBox.DataSource = Enum.GetValues(typeof(UserPermissions));
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }

            var hashedPassword = PasswordHasher.HashPassword(txtPassword.Text);

            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(
                    "INSERT INTO Users (Username, PasswordHash,  FullName, Email, Permissions) " +
                    "VALUES (@username, @passwordHash, @fullName, @email, @Permissions)",
                    connection);

                command.Parameters.AddWithValue("@username", txtUsername.Text);
                command.Parameters.AddWithValue("@passwordHash", hashedPassword);
                command.Parameters.AddWithValue("@Permissions", lblUserPermissionsComboBox.SelectedItem);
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