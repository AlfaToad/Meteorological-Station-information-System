namespace WeatherStationApp
{
    partial class StationDataForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StationDataForm));
            this.stationInfoGroupBox = new System.Windows.Forms.GroupBox();
            this.altitudeLabel = new System.Windows.Forms.Label();
            this.coordinatesLabel = new System.Windows.Forms.Label();
            this.stationNameLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.mainTabControl = new System.Windows.Forms.TabControl();
            this.temperatureTabPage = new System.Windows.Forms.TabPage();
            this.temperatureDataGridView = new System.Windows.Forms.DataGridView();
            this.pressureTabPage = new System.Windows.Forms.TabPage();
            this.pressureDataGridView = new System.Windows.Forms.DataGridView();
            this.humidityTabPage = new System.Windows.Forms.TabPage();
            this.humidityDataGridView = new System.Windows.Forms.DataGridView();
            this.windTabPage = new System.Windows.Forms.TabPage();
            this.windDataGridView = new System.Windows.Forms.DataGridView();
            this.precipitationTabPage = new System.Windows.Forms.TabPage();
            this.precipitationDataGridView = new System.Windows.Forms.DataGridView();
            this.specialPhenomenaTabPage = new System.Windows.Forms.TabPage();
            this.specialPhenomenaDataGridView = new System.Windows.Forms.DataGridView();
            this.timePeriodComboBox = new System.Windows.Forms.ComboBox();
            this.exportButton = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.stationInfoGroupBox.SuspendLayout();
            this.mainTabControl.SuspendLayout();
            this.temperatureTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.temperatureDataGridView)).BeginInit();
            this.pressureTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pressureDataGridView)).BeginInit();
            this.humidityTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.humidityDataGridView)).BeginInit();
            this.windTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.windDataGridView)).BeginInit();
            this.precipitationTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.precipitationDataGridView)).BeginInit();
            this.specialPhenomenaTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.specialPhenomenaDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // stationInfoGroupBox
            // 
            this.stationInfoGroupBox.Controls.Add(this.altitudeLabel);
            this.stationInfoGroupBox.Controls.Add(this.coordinatesLabel);
            this.stationInfoGroupBox.Controls.Add(this.stationNameLabel);
            this.stationInfoGroupBox.Controls.Add(this.label3);
            this.stationInfoGroupBox.Controls.Add(this.label2);
            this.stationInfoGroupBox.Controls.Add(this.label1);
            this.stationInfoGroupBox.Location = new System.Drawing.Point(12, 12);
            this.stationInfoGroupBox.Name = "stationInfoGroupBox";
            this.stationInfoGroupBox.Size = new System.Drawing.Size(560, 100);
            this.stationInfoGroupBox.TabIndex = 0;
            this.stationInfoGroupBox.TabStop = false;
            this.stationInfoGroupBox.Text = "Информация о станции";
            // 
            // altitudeLabel
            // 
            this.altitudeLabel.AutoSize = true;
            this.altitudeLabel.Location = new System.Drawing.Point(120, 70);
            this.altitudeLabel.Name = "altitudeLabel";
            this.altitudeLabel.Size = new System.Drawing.Size(35, 13);
            this.altitudeLabel.TabIndex = 5;
            this.altitudeLabel.Text = "label6";
            // 
            // coordinatesLabel
            // 
            this.coordinatesLabel.AutoSize = true;
            this.coordinatesLabel.Location = new System.Drawing.Point(120, 45);
            this.coordinatesLabel.Name = "coordinatesLabel";
            this.coordinatesLabel.Size = new System.Drawing.Size(35, 13);
            this.coordinatesLabel.TabIndex = 4;
            this.coordinatesLabel.Text = "label5";
            // 
            // stationNameLabel
            // 
            this.stationNameLabel.AutoSize = true;
            this.stationNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.stationNameLabel.Location = new System.Drawing.Point(120, 20);
            this.stationNameLabel.Name = "stationNameLabel";
            this.stationNameLabel.Size = new System.Drawing.Size(41, 13);
            this.stationNameLabel.TabIndex = 3;
            this.stationNameLabel.Text = "label4";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Высота";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Координаты";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Название";
            // 
            // mainTabControl
            // 
            this.mainTabControl.Controls.Add(this.temperatureTabPage);
            this.mainTabControl.Controls.Add(this.pressureTabPage);
            this.mainTabControl.Controls.Add(this.humidityTabPage);
            this.mainTabControl.Controls.Add(this.windTabPage);
            this.mainTabControl.Controls.Add(this.precipitationTabPage);
            this.mainTabControl.Controls.Add(this.specialPhenomenaTabPage);
            this.mainTabControl.Location = new System.Drawing.Point(12, 118);
            this.mainTabControl.Name = "mainTabControl";
            this.mainTabControl.SelectedIndex = 0;
            this.mainTabControl.Size = new System.Drawing.Size(560, 300);
            this.mainTabControl.TabIndex = 1;
            this.mainTabControl.SelectedIndexChanged += new System.EventHandler(this.mainTabControl_SelectedIndexChanged);
            // 
            // temperatureTabPage
            // 
            this.temperatureTabPage.Controls.Add(this.temperatureDataGridView);
            this.temperatureTabPage.Location = new System.Drawing.Point(4, 22);
            this.temperatureTabPage.Name = "temperatureTabPage";
            this.temperatureTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.temperatureTabPage.Size = new System.Drawing.Size(552, 274);
            this.temperatureTabPage.TabIndex = 0;
            this.temperatureTabPage.Text = "Температура";
            this.temperatureTabPage.UseVisualStyleBackColor = true;
            // 
            // temperatureDataGridView
            // 
            this.temperatureDataGridView.AllowUserToAddRows = false;
            this.temperatureDataGridView.AllowUserToDeleteRows = false;
            this.temperatureDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.temperatureDataGridView.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.temperatureDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.temperatureDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.temperatureDataGridView.Location = new System.Drawing.Point(3, 3);
            this.temperatureDataGridView.MultiSelect = false;
            this.temperatureDataGridView.Name = "temperatureDataGridView";
            this.temperatureDataGridView.ReadOnly = true;
            this.temperatureDataGridView.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.temperatureDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.temperatureDataGridView.Size = new System.Drawing.Size(546, 268);
            this.temperatureDataGridView.TabIndex = 0;
            // 
            // pressureTabPage
            // 
            this.pressureTabPage.Controls.Add(this.pressureDataGridView);
            this.pressureTabPage.Location = new System.Drawing.Point(4, 22);
            this.pressureTabPage.Name = "pressureTabPage";
            this.pressureTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.pressureTabPage.Size = new System.Drawing.Size(552, 274);
            this.pressureTabPage.TabIndex = 1;
            this.pressureTabPage.Text = "Давление";
            this.pressureTabPage.UseVisualStyleBackColor = true;
            // 
            // pressureDataGridView
            // 
            this.pressureDataGridView.AllowUserToAddRows = false;
            this.pressureDataGridView.AllowUserToDeleteRows = false;
            this.pressureDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.pressureDataGridView.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pressureDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.pressureDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pressureDataGridView.Location = new System.Drawing.Point(3, 3);
            this.pressureDataGridView.MultiSelect = false;
            this.pressureDataGridView.Name = "pressureDataGridView";
            this.pressureDataGridView.ReadOnly = true;
            this.pressureDataGridView.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.pressureDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.pressureDataGridView.Size = new System.Drawing.Size(546, 268);
            this.pressureDataGridView.TabIndex = 1;
            // 
            // humidityTabPage
            // 
            this.humidityTabPage.Controls.Add(this.humidityDataGridView);
            this.humidityTabPage.Location = new System.Drawing.Point(4, 22);
            this.humidityTabPage.Name = "humidityTabPage";
            this.humidityTabPage.Size = new System.Drawing.Size(552, 274);
            this.humidityTabPage.TabIndex = 2;
            this.humidityTabPage.Text = "Влажность";
            this.humidityTabPage.UseVisualStyleBackColor = true;
            // 
            // humidityDataGridView
            // 
            this.humidityDataGridView.AllowUserToAddRows = false;
            this.humidityDataGridView.AllowUserToDeleteRows = false;
            this.humidityDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.humidityDataGridView.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.humidityDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.humidityDataGridView.Location = new System.Drawing.Point(3, 3);
            this.humidityDataGridView.MultiSelect = false;
            this.humidityDataGridView.Name = "humidityDataGridView";
            this.humidityDataGridView.ReadOnly = true;
            this.humidityDataGridView.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.humidityDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.humidityDataGridView.Size = new System.Drawing.Size(546, 268);
            this.humidityDataGridView.TabIndex = 2;
            // 
            // windTabPage
            // 
            this.windTabPage.Controls.Add(this.windDataGridView);
            this.windTabPage.Location = new System.Drawing.Point(4, 22);
            this.windTabPage.Name = "windTabPage";
            this.windTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.windTabPage.Size = new System.Drawing.Size(552, 274);
            this.windTabPage.TabIndex = 3;
            this.windTabPage.Text = "Ветер";
            this.windTabPage.UseVisualStyleBackColor = true;
            // 
            // windDataGridView
            // 
            this.windDataGridView.AllowUserToAddRows = false;
            this.windDataGridView.AllowUserToDeleteRows = false;
            this.windDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.windDataGridView.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.windDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.windDataGridView.Location = new System.Drawing.Point(3, 3);
            this.windDataGridView.MultiSelect = false;
            this.windDataGridView.Name = "windDataGridView";
            this.windDataGridView.ReadOnly = true;
            this.windDataGridView.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.windDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.windDataGridView.Size = new System.Drawing.Size(546, 268);
            this.windDataGridView.TabIndex = 3;
            // 
            // precipitationTabPage
            // 
            this.precipitationTabPage.Controls.Add(this.precipitationDataGridView);
            this.precipitationTabPage.Location = new System.Drawing.Point(4, 22);
            this.precipitationTabPage.Name = "precipitationTabPage";
            this.precipitationTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.precipitationTabPage.Size = new System.Drawing.Size(552, 274);
            this.precipitationTabPage.TabIndex = 4;
            this.precipitationTabPage.Text = "Осадки";
            this.precipitationTabPage.UseVisualStyleBackColor = true;
            // 
            // precipitationDataGridView
            // 
            this.precipitationDataGridView.AllowUserToAddRows = false;
            this.precipitationDataGridView.AllowUserToDeleteRows = false;
            this.precipitationDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.precipitationDataGridView.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.precipitationDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.precipitationDataGridView.Location = new System.Drawing.Point(3, 3);
            this.precipitationDataGridView.MultiSelect = false;
            this.precipitationDataGridView.Name = "precipitationDataGridView";
            this.precipitationDataGridView.ReadOnly = true;
            this.precipitationDataGridView.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.precipitationDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.precipitationDataGridView.Size = new System.Drawing.Size(546, 268);
            this.precipitationDataGridView.TabIndex = 3;
            // 
            // specialPhenomenaTabPage
            // 
            this.specialPhenomenaTabPage.Controls.Add(this.specialPhenomenaDataGridView);
            this.specialPhenomenaTabPage.Location = new System.Drawing.Point(4, 22);
            this.specialPhenomenaTabPage.Name = "specialPhenomenaTabPage";
            this.specialPhenomenaTabPage.Size = new System.Drawing.Size(552, 274);
            this.specialPhenomenaTabPage.TabIndex = 5;
            this.specialPhenomenaTabPage.Text = "Особые явления";
            this.specialPhenomenaTabPage.UseVisualStyleBackColor = true;
            // 
            // specialPhenomenaDataGridView
            // 
            this.specialPhenomenaDataGridView.AllowUserToAddRows = false;
            this.specialPhenomenaDataGridView.AllowUserToDeleteRows = false;
            this.specialPhenomenaDataGridView.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.specialPhenomenaDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.specialPhenomenaDataGridView.Location = new System.Drawing.Point(3, 3);
            this.specialPhenomenaDataGridView.MultiSelect = false;
            this.specialPhenomenaDataGridView.Name = "specialPhenomenaDataGridView";
            this.specialPhenomenaDataGridView.ReadOnly = true;
            this.specialPhenomenaDataGridView.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.specialPhenomenaDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.specialPhenomenaDataGridView.Size = new System.Drawing.Size(546, 268);
            this.specialPhenomenaDataGridView.TabIndex = 4;
            // 
            // timePeriodComboBox
            // 
            this.timePeriodComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.timePeriodComboBox.FormattingEnabled = true;
            this.timePeriodComboBox.Items.AddRange(new object[] {
            "За всё время",
            "Последние 24 часа",
            "Последняя неделя",
            "Последний месяц"});
            this.timePeriodComboBox.Location = new System.Drawing.Point(120, 424);
            this.timePeriodComboBox.Name = "timePeriodComboBox";
            this.timePeriodComboBox.Size = new System.Drawing.Size(150, 21);
            this.timePeriodComboBox.TabIndex = 2;
            this.timePeriodComboBox.SelectedIndexChanged += new System.EventHandler(this.timePeriodComboBox_SelectedIndexChanged);
            // 
            // exportButton
            // 
            this.exportButton.Location = new System.Drawing.Point(452, 424);
            this.exportButton.Name = "exportButton";
            this.exportButton.Size = new System.Drawing.Size(120, 23);
            this.exportButton.TabIndex = 3;
            this.exportButton.Text = "Экспорт данных";
            this.exportButton.UseVisualStyleBackColor = true;
            this.exportButton.Click += new System.EventHandler(this.exportButton_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 427);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Период измерений";
            // 
            // StationDataForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 461);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.exportButton);
            this.Controls.Add(this.timePeriodComboBox);
            this.Controls.Add(this.mainTabControl);
            this.Controls.Add(this.stationInfoGroupBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(600, 500);
            this.MinimumSize = new System.Drawing.Size(600, 500);
            this.Name = "StationDataForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Данные метеостанции";
            this.stationInfoGroupBox.ResumeLayout(false);
            this.stationInfoGroupBox.PerformLayout();
            this.mainTabControl.ResumeLayout(false);
            this.temperatureTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.temperatureDataGridView)).EndInit();
            this.pressureTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pressureDataGridView)).EndInit();
            this.humidityTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.humidityDataGridView)).EndInit();
            this.windTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.windDataGridView)).EndInit();
            this.precipitationTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.precipitationDataGridView)).EndInit();
            this.specialPhenomenaTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.specialPhenomenaDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.GroupBox stationInfoGroupBox;
        private System.Windows.Forms.Label altitudeLabel;
        private System.Windows.Forms.Label coordinatesLabel;
        private System.Windows.Forms.Label stationNameLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabControl mainTabControl;
        private System.Windows.Forms.TabPage temperatureTabPage;
        private System.Windows.Forms.DataGridView temperatureDataGridView;
        private System.Windows.Forms.TabPage pressureTabPage;
        private System.Windows.Forms.TabPage humidityTabPage;
        private System.Windows.Forms.ComboBox timePeriodComboBox;
        private System.Windows.Forms.Button exportButton;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView pressureDataGridView;
        private System.Windows.Forms.DataGridView humidityDataGridView;
        private System.Windows.Forms.TabPage windTabPage;
        private System.Windows.Forms.TabPage precipitationTabPage;
        private System.Windows.Forms.DataGridView windDataGridView;
        private System.Windows.Forms.DataGridView precipitationDataGridView;
        private System.Windows.Forms.TabPage specialPhenomenaTabPage;
        private System.Windows.Forms.DataGridView specialPhenomenaDataGridView;
    }
}