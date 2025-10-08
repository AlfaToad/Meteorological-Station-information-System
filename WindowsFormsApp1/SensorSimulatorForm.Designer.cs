namespace WeatherStationApp
{
    partial class SensorSimulatorForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SensorSimulatorForm));
            this.gbConnection = new System.Windows.Forms.GroupBox();
            this.txtConnectionString = new System.Windows.Forms.TextBox();
            this.gbStation = new System.Windows.Forms.GroupBox();
            this.btnRefreshStations = new System.Windows.Forms.Button();
            this.cmbStations = new System.Windows.Forms.ComboBox();
            this.gbSettings = new System.Windows.Forms.GroupBox();
            this.nudFrequency = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabTemperature = new System.Windows.Forms.TabPage();
            this.nudSoilTempMax = new System.Windows.Forms.NumericUpDown();
            this.nudSoilTempMin = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudTempMax = new System.Windows.Forms.NumericUpDown();
            this.nudTempMin = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tabPressure = new System.Windows.Forms.TabPage();
            this.nudPressureMax = new System.Windows.Forms.NumericUpDown();
            this.nudPressureMin = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.tabHumidity = new System.Windows.Forms.TabPage();
            this.nudHumidityMax = new System.Windows.Forms.NumericUpDown();
            this.nudHumidityMin = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.tabWind = new System.Windows.Forms.TabPage();
            this.nudWindMax = new System.Windows.Forms.NumericUpDown();
            this.nudWindMin = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.gbControl = new System.Windows.Forms.GroupBox();
            this.lblLastUpdate = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.timerUI = new System.Windows.Forms.Timer(this.components);
            this.gbConnection.SuspendLayout();
            this.gbStation.SuspendLayout();
            this.gbSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFrequency)).BeginInit();
            this.tabControl.SuspendLayout();
            this.tabTemperature.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoilTempMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoilTempMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTempMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTempMin)).BeginInit();
            this.tabPressure.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPressureMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPressureMin)).BeginInit();
            this.tabHumidity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHumidityMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHumidityMin)).BeginInit();
            this.tabWind.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudWindMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWindMin)).BeginInit();
            this.gbControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbConnection
            // 
            this.gbConnection.Controls.Add(this.txtConnectionString);
            this.gbConnection.Location = new System.Drawing.Point(9, 10);
            this.gbConnection.Margin = new System.Windows.Forms.Padding(2);
            this.gbConnection.Name = "gbConnection";
            this.gbConnection.Padding = new System.Windows.Forms.Padding(2);
            this.gbConnection.Size = new System.Drawing.Size(420, 49);
            this.gbConnection.TabIndex = 0;
            this.gbConnection.TabStop = false;
            this.gbConnection.Text = "Строка подключения к БД";
            // 
            // txtConnectionString
            // 
            this.txtConnectionString.Location = new System.Drawing.Point(4, 20);
            this.txtConnectionString.Margin = new System.Windows.Forms.Padding(2);
            this.txtConnectionString.Name = "txtConnectionString";
            this.txtConnectionString.Size = new System.Drawing.Size(412, 20);
            this.txtConnectionString.TabIndex = 0;
            // 
            // gbStation
            // 
            this.gbStation.Controls.Add(this.btnRefreshStations);
            this.gbStation.Controls.Add(this.cmbStations);
            this.gbStation.Location = new System.Drawing.Point(9, 63);
            this.gbStation.Margin = new System.Windows.Forms.Padding(2);
            this.gbStation.Name = "gbStation";
            this.gbStation.Padding = new System.Windows.Forms.Padding(2);
            this.gbStation.Size = new System.Drawing.Size(420, 49);
            this.gbStation.TabIndex = 1;
            this.gbStation.TabStop = false;
            this.gbStation.Text = "Станция";
            // 
            // btnRefreshStations
            // 
            this.btnRefreshStations.Location = new System.Drawing.Point(345, 17);
            this.btnRefreshStations.Margin = new System.Windows.Forms.Padding(2);
            this.btnRefreshStations.Name = "btnRefreshStations";
            this.btnRefreshStations.Size = new System.Drawing.Size(70, 23);
            this.btnRefreshStations.TabIndex = 1;
            this.btnRefreshStations.Text = "Обновить";
            this.btnRefreshStations.UseVisualStyleBackColor = true;
            this.btnRefreshStations.Click += new System.EventHandler(this.btnRefreshStations_Click);
            // 
            // cmbStations
            // 
            this.cmbStations.FormattingEnabled = true;
            this.cmbStations.Location = new System.Drawing.Point(4, 20);
            this.cmbStations.Margin = new System.Windows.Forms.Padding(2);
            this.cmbStations.Name = "cmbStations";
            this.cmbStations.Size = new System.Drawing.Size(337, 21);
            this.cmbStations.TabIndex = 0;
            // 
            // gbSettings
            // 
            this.gbSettings.Controls.Add(this.nudFrequency);
            this.gbSettings.Controls.Add(this.label1);
            this.gbSettings.Controls.Add(this.tabControl);
            this.gbSettings.Location = new System.Drawing.Point(9, 117);
            this.gbSettings.Margin = new System.Windows.Forms.Padding(2);
            this.gbSettings.Name = "gbSettings";
            this.gbSettings.Padding = new System.Windows.Forms.Padding(2);
            this.gbSettings.Size = new System.Drawing.Size(420, 244);
            this.gbSettings.TabIndex = 2;
            this.gbSettings.TabStop = false;
            this.gbSettings.Text = "Настройки симуляции";
            // 
            // nudFrequency
            // 
            this.nudFrequency.Location = new System.Drawing.Point(112, 215);
            this.nudFrequency.Margin = new System.Windows.Forms.Padding(2);
            this.nudFrequency.Maximum = new decimal(new int[] {
            3600,
            0,
            0,
            0});
            this.nudFrequency.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudFrequency.Name = "nudFrequency";
            this.nudFrequency.Size = new System.Drawing.Size(90, 20);
            this.nudFrequency.TabIndex = 2;
            this.nudFrequency.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 217);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Частота (секунды):";
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabTemperature);
            this.tabControl.Controls.Add(this.tabPressure);
            this.tabControl.Controls.Add(this.tabHumidity);
            this.tabControl.Controls.Add(this.tabWind);
            this.tabControl.Location = new System.Drawing.Point(4, 17);
            this.tabControl.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(411, 193);
            this.tabControl.TabIndex = 0;
            // 
            // tabTemperature
            // 
            this.tabTemperature.Controls.Add(this.nudSoilTempMax);
            this.tabTemperature.Controls.Add(this.nudSoilTempMin);
            this.tabTemperature.Controls.Add(this.label4);
            this.tabTemperature.Controls.Add(this.nudTempMax);
            this.tabTemperature.Controls.Add(this.nudTempMin);
            this.tabTemperature.Controls.Add(this.label3);
            this.tabTemperature.Controls.Add(this.label2);
            this.tabTemperature.Location = new System.Drawing.Point(4, 22);
            this.tabTemperature.Margin = new System.Windows.Forms.Padding(2);
            this.tabTemperature.Name = "tabTemperature";
            this.tabTemperature.Padding = new System.Windows.Forms.Padding(2);
            this.tabTemperature.Size = new System.Drawing.Size(403, 167);
            this.tabTemperature.TabIndex = 0;
            this.tabTemperature.Text = "Температура";
            this.tabTemperature.UseVisualStyleBackColor = true;
            // 
            // nudSoilTempMax
            // 
            this.nudSoilTempMax.DecimalPlaces = 1;
            this.nudSoilTempMax.Location = new System.Drawing.Point(127, 106);
            this.nudSoilTempMax.Margin = new System.Windows.Forms.Padding(2);
            this.nudSoilTempMax.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudSoilTempMax.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.nudSoilTempMax.Name = "nudSoilTempMax";
            this.nudSoilTempMax.Size = new System.Drawing.Size(90, 20);
            this.nudSoilTempMax.TabIndex = 6;
            this.nudSoilTempMax.Value = new decimal(new int[] {
            40,
            0,
            0,
            0});
            // 
            // nudSoilTempMin
            // 
            this.nudSoilTempMin.DecimalPlaces = 1;
            this.nudSoilTempMin.Location = new System.Drawing.Point(127, 81);
            this.nudSoilTempMin.Margin = new System.Windows.Forms.Padding(2);
            this.nudSoilTempMin.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudSoilTempMin.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.nudSoilTempMin.Name = "nudSoilTempMin";
            this.nudSoilTempMin.Size = new System.Drawing.Size(90, 20);
            this.nudSoilTempMin.TabIndex = 5;
            this.nudSoilTempMin.Value = new decimal(new int[] {
            20,
            0,
            0,
            -2147483648});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(4, 107);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(105, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Макс. темп. почвы:";
            // 
            // nudTempMax
            // 
            this.nudTempMax.DecimalPlaces = 1;
            this.nudTempMax.Location = new System.Drawing.Point(127, 57);
            this.nudTempMax.Margin = new System.Windows.Forms.Padding(2);
            this.nudTempMax.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudTempMax.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.nudTempMax.Name = "nudTempMax";
            this.nudTempMax.Size = new System.Drawing.Size(90, 20);
            this.nudTempMax.TabIndex = 3;
            this.nudTempMax.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // nudTempMin
            // 
            this.nudTempMin.DecimalPlaces = 1;
            this.nudTempMin.Location = new System.Drawing.Point(127, 32);
            this.nudTempMin.Margin = new System.Windows.Forms.Padding(2);
            this.nudTempMin.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudTempMin.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.nudTempMin.Name = "nudTempMin";
            this.nudTempMin.Size = new System.Drawing.Size(90, 20);
            this.nudTempMin.TabIndex = 2;
            this.nudTempMin.Value = new decimal(new int[] {
            30,
            0,
            0,
            -2147483648});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(4, 83);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "Мин. темп. почвы:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(4, 34);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 26);
            this.label2.TabIndex = 0;
            this.label2.Text = "Диапазон температур:\r\n(мин/макс)";
            // 
            // tabPressure
            // 
            this.tabPressure.Controls.Add(this.nudPressureMax);
            this.tabPressure.Controls.Add(this.nudPressureMin);
            this.tabPressure.Controls.Add(this.label5);
            this.tabPressure.Controls.Add(this.label6);
            this.tabPressure.Location = new System.Drawing.Point(4, 22);
            this.tabPressure.Margin = new System.Windows.Forms.Padding(2);
            this.tabPressure.Name = "tabPressure";
            this.tabPressure.Padding = new System.Windows.Forms.Padding(2);
            this.tabPressure.Size = new System.Drawing.Size(403, 167);
            this.tabPressure.TabIndex = 1;
            this.tabPressure.Text = "Давление";
            this.tabPressure.UseVisualStyleBackColor = true;
            // 
            // nudPressureMax
            // 
            this.nudPressureMax.DecimalPlaces = 1;
            this.nudPressureMax.Location = new System.Drawing.Point(123, 57);
            this.nudPressureMax.Margin = new System.Windows.Forms.Padding(2);
            this.nudPressureMax.Maximum = new decimal(new int[] {
            1100,
            0,
            0,
            0});
            this.nudPressureMax.Minimum = new decimal(new int[] {
            900,
            0,
            0,
            0});
            this.nudPressureMax.Name = "nudPressureMax";
            this.nudPressureMax.Size = new System.Drawing.Size(90, 20);
            this.nudPressureMax.TabIndex = 7;
            this.nudPressureMax.Value = new decimal(new int[] {
            1050,
            0,
            0,
            0});
            // 
            // nudPressureMin
            // 
            this.nudPressureMin.DecimalPlaces = 1;
            this.nudPressureMin.Location = new System.Drawing.Point(123, 32);
            this.nudPressureMin.Margin = new System.Windows.Forms.Padding(2);
            this.nudPressureMin.Maximum = new decimal(new int[] {
            1100,
            0,
            0,
            0});
            this.nudPressureMin.Minimum = new decimal(new int[] {
            900,
            0,
            0,
            0});
            this.nudPressureMin.Name = "nudPressureMin";
            this.nudPressureMin.Size = new System.Drawing.Size(90, 20);
            this.nudPressureMin.TabIndex = 6;
            this.nudPressureMin.Value = new decimal(new int[] {
            950,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(4, 58);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(119, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "Макс. давление (гПа):";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(4, 34);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(113, 13);
            this.label6.TabIndex = 4;
            this.label6.Text = "Мин. давление (гПа):";
            // 
            // tabHumidity
            // 
            this.tabHumidity.Controls.Add(this.nudHumidityMax);
            this.tabHumidity.Controls.Add(this.nudHumidityMin);
            this.tabHumidity.Controls.Add(this.label7);
            this.tabHumidity.Controls.Add(this.label8);
            this.tabHumidity.Location = new System.Drawing.Point(4, 22);
            this.tabHumidity.Margin = new System.Windows.Forms.Padding(2);
            this.tabHumidity.Name = "tabHumidity";
            this.tabHumidity.Padding = new System.Windows.Forms.Padding(2);
            this.tabHumidity.Size = new System.Drawing.Size(403, 167);
            this.tabHumidity.TabIndex = 2;
            this.tabHumidity.Text = "Влажность";
            this.tabHumidity.UseVisualStyleBackColor = true;
            // 
            // nudHumidityMax
            // 
            this.nudHumidityMax.DecimalPlaces = 1;
            this.nudHumidityMax.Location = new System.Drawing.Point(119, 57);
            this.nudHumidityMax.Margin = new System.Windows.Forms.Padding(2);
            this.nudHumidityMax.Name = "nudHumidityMax";
            this.nudHumidityMax.Size = new System.Drawing.Size(90, 20);
            this.nudHumidityMax.TabIndex = 9;
            this.nudHumidityMax.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // nudHumidityMin
            // 
            this.nudHumidityMin.DecimalPlaces = 1;
            this.nudHumidityMin.Location = new System.Drawing.Point(119, 32);
            this.nudHumidityMin.Margin = new System.Windows.Forms.Padding(2);
            this.nudHumidityMin.Name = "nudHumidityMin";
            this.nudHumidityMin.Size = new System.Drawing.Size(90, 20);
            this.nudHumidityMin.TabIndex = 8;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(4, 58);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(115, 13);
            this.label7.TabIndex = 7;
            this.label7.Text = "Макс. влажность (%):";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(4, 34);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(109, 13);
            this.label8.TabIndex = 6;
            this.label8.Text = "Мин. влажность (%):";
            // 
            // tabWind
            // 
            this.tabWind.Controls.Add(this.nudWindMax);
            this.tabWind.Controls.Add(this.nudWindMin);
            this.tabWind.Controls.Add(this.label9);
            this.tabWind.Controls.Add(this.label10);
            this.tabWind.Location = new System.Drawing.Point(4, 22);
            this.tabWind.Margin = new System.Windows.Forms.Padding(2);
            this.tabWind.Name = "tabWind";
            this.tabWind.Padding = new System.Windows.Forms.Padding(2);
            this.tabWind.Size = new System.Drawing.Size(403, 167);
            this.tabWind.TabIndex = 3;
            this.tabWind.Text = "Ветер";
            this.tabWind.UseVisualStyleBackColor = true;
            // 
            // nudWindMax
            // 
            this.nudWindMax.DecimalPlaces = 1;
            this.nudWindMax.Location = new System.Drawing.Point(122, 57);
            this.nudWindMax.Margin = new System.Windows.Forms.Padding(2);
            this.nudWindMax.Name = "nudWindMax";
            this.nudWindMax.Size = new System.Drawing.Size(90, 20);
            this.nudWindMax.TabIndex = 11;
            this.nudWindMax.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // nudWindMin
            // 
            this.nudWindMin.DecimalPlaces = 1;
            this.nudWindMin.Location = new System.Drawing.Point(122, 32);
            this.nudWindMin.Margin = new System.Windows.Forms.Padding(2);
            this.nudWindMin.Name = "nudWindMin";
            this.nudWindMin.Size = new System.Drawing.Size(90, 20);
            this.nudWindMin.TabIndex = 10;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(4, 58);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(118, 13);
            this.label9.TabIndex = 9;
            this.label9.Text = "Макс. скорость (м/с):";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(4, 34);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(112, 13);
            this.label10.TabIndex = 8;
            this.label10.Text = "Мин. скорость (м/с):";
            // 
            // gbControl
            // 
            this.gbControl.Controls.Add(this.lblLastUpdate);
            this.gbControl.Controls.Add(this.lblStatus);
            this.gbControl.Controls.Add(this.btnStop);
            this.gbControl.Controls.Add(this.btnStart);
            this.gbControl.Location = new System.Drawing.Point(9, 366);
            this.gbControl.Margin = new System.Windows.Forms.Padding(2);
            this.gbControl.Name = "gbControl";
            this.gbControl.Padding = new System.Windows.Forms.Padding(2);
            this.gbControl.Size = new System.Drawing.Size(420, 81);
            this.gbControl.TabIndex = 3;
            this.gbControl.TabStop = false;
            this.gbControl.Text = "Управление";
            // 
            // lblLastUpdate
            // 
            this.lblLastUpdate.AutoSize = true;
            this.lblLastUpdate.Location = new System.Drawing.Point(4, 57);
            this.lblLastUpdate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLastUpdate.Name = "lblLastUpdate";
            this.lblLastUpdate.Size = new System.Drawing.Size(135, 13);
            this.lblLastUpdate.TabIndex = 3;
            this.lblLastUpdate.Text = "Последнее обновление: -";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStatus.ForeColor = System.Drawing.Color.Red;
            this.lblStatus.Location = new System.Drawing.Point(4, 24);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(191, 17);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Симуляция остановлена";
            // 
            // btnStop
            // 
            this.btnStop.Enabled = false;
            this.btnStop.Location = new System.Drawing.Point(345, 49);
            this.btnStop.Margin = new System.Windows.Forms.Padding(2);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(70, 24);
            this.btnStop.TabIndex = 1;
            this.btnStop.Text = "Стоп";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(345, 20);
            this.btnStart.Margin = new System.Windows.Forms.Padding(2);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(70, 24);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Старт";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // timerUI
            // 
            this.timerUI.Interval = 1000;
            // 
            // SensorSimulatorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(438, 457);
            this.Controls.Add(this.gbControl);
            this.Controls.Add(this.gbSettings);
            this.Controls.Add(this.gbStation);
            this.Controls.Add(this.gbConnection);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "SensorSimulatorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Симулятор метеостанции";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SensorSimulatorForm_FormClosing);
            this.gbConnection.ResumeLayout(false);
            this.gbConnection.PerformLayout();
            this.gbStation.ResumeLayout(false);
            this.gbSettings.ResumeLayout(false);
            this.gbSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFrequency)).EndInit();
            this.tabControl.ResumeLayout(false);
            this.tabTemperature.ResumeLayout(false);
            this.tabTemperature.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoilTempMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoilTempMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTempMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTempMin)).EndInit();
            this.tabPressure.ResumeLayout(false);
            this.tabPressure.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPressureMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPressureMin)).EndInit();
            this.tabHumidity.ResumeLayout(false);
            this.tabHumidity.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHumidityMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHumidityMin)).EndInit();
            this.tabWind.ResumeLayout(false);
            this.tabWind.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudWindMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWindMin)).EndInit();
            this.gbControl.ResumeLayout(false);
            this.gbControl.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbConnection;
        private System.Windows.Forms.TextBox txtConnectionString;
        private System.Windows.Forms.GroupBox gbStation;
        private System.Windows.Forms.ComboBox cmbStations;
        private System.Windows.Forms.GroupBox gbSettings;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabTemperature;
        private System.Windows.Forms.TabPage tabPressure;
        private System.Windows.Forms.TabPage tabHumidity;
        private System.Windows.Forms.TabPage tabWind;
        private System.Windows.Forms.NumericUpDown nudFrequency;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbControl;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.NumericUpDown nudTempMax;
        private System.Windows.Forms.NumericUpDown nudTempMin;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudSoilTempMax;
        private System.Windows.Forms.NumericUpDown nudSoilTempMin;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudPressureMax;
        private System.Windows.Forms.NumericUpDown nudPressureMin;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudHumidityMax;
        private System.Windows.Forms.NumericUpDown nudHumidityMin;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nudWindMax;
        private System.Windows.Forms.NumericUpDown nudWindMin;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Timer timerUI;
        private System.Windows.Forms.Label lblLastUpdate;
        private System.Windows.Forms.Button btnRefreshStations;
    }
}