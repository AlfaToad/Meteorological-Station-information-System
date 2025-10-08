using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace WeatherStationApp
{
    public partial class LoginForm : Form
    {
        private readonly string _connectionString = "Data Source=W2;Initial Catalog=Kursach;Integrated Security=True;Encrypt=False";//"Data Source=ADCLG1;Initial Catalog=Melnik_kursovoi_proect;Integrated Security=True;Encrypt=False";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(
                    "SELECT * FROM Users WHERE Username = @username",
                    connection);

                command.Parameters.AddWithValue("@username", txtUsername.Text);

                try
                {
                    connection.Open();
                    var reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        var user = new User();
                        user.Name = (string)reader["Username"];
                        user.Permissions = (UserPermissions)reader["Permissions"];
                        var storedHash = reader["PasswordHash"].ToString();
                        var isPasswordValid = PasswordHasher.VerifyPassword(txtPassword.Text, storedHash);

                        if (isPasswordValid)
                        {
                            var mainForm = new MainForm(user, _connectionString);
                            this.Hide();
                            mainForm.StartPosition = FormStartPosition.CenterParent;
                            mainForm.ShowDialog();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Неверное имя пользователя или пароль!");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Неверное имя пользователя или пароль!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка входа: {ex.Message}");
                }
            }
        }
    }
}
