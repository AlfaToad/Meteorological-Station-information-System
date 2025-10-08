namespace WeatherStationApp
{
    partial class AdminForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminForm));
            this.manageUsersButton = new System.Windows.Forms.Button();
            this.SimulatorButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // manageUsersButton
            // 
            this.manageUsersButton.Location = new System.Drawing.Point(12, 12);
            this.manageUsersButton.Name = "manageUsersButton";
            this.manageUsersButton.Size = new System.Drawing.Size(165, 23);
            this.manageUsersButton.TabIndex = 8;
            this.manageUsersButton.Text = "Управление пользователями";
            this.manageUsersButton.UseVisualStyleBackColor = true;
            this.manageUsersButton.Click += new System.EventHandler(this.manageUsersButton_Click);
            // 
            // SimulatorButton
            // 
            this.SimulatorButton.Location = new System.Drawing.Point(183, 12);
            this.SimulatorButton.Name = "SimulatorButton";
            this.SimulatorButton.Size = new System.Drawing.Size(200, 23);
            this.SimulatorButton.TabIndex = 9;
            this.SimulatorButton.Text = "Симулятор работы метеодатчиков";
            this.SimulatorButton.UseVisualStyleBackColor = true;
            this.SimulatorButton.Click += new System.EventHandler(this.SimulatorButton_Click);
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(395, 47);
            this.Controls.Add(this.SimulatorButton);
            this.Controls.Add(this.manageUsersButton);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(411, 86);
            this.MinimumSize = new System.Drawing.Size(411, 86);
            this.Name = "AdminForm";
            this.Text = "Панель администратора";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button manageUsersButton;
        private System.Windows.Forms.Button SimulatorButton;
    }
}