using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WeatherStationApp
{
    public partial class AdminForm : Form
    {
        private User _CurrentUser;
        private readonly string _connectionString;

        public AdminForm(User CurrentUser, string ConnectionString)
        {
            InitializeComponent();
            _connectionString = ConnectionString;
            _CurrentUser = CurrentUser;

        }

        private void manageUsersButton_Click(object sender, EventArgs e)
        {
            if (_CurrentUser.HasPermission(UserPermissions.ManageUsers))
            {
                var form = new ManageUsersForm(_connectionString);
                if (form.ShowDialog() == DialogResult.OK)
                { }
            }
            else MessageBox.Show("Доступ запрещен, у вас недостаточный уровень доступа.", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void SimulatorButton_Click(object sender, EventArgs e)
        {
            if (_CurrentUser.HasPermission(UserPermissions.Execute))
            {
                var form = new SensorSimulatorForm(_connectionString);
                if (form.ShowDialog() == DialogResult.OK)
                { }
            }
            else MessageBox.Show("Доступ запрещен, у вас недостаточный уровень доступа.", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
