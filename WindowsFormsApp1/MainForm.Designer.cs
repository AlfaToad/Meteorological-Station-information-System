namespace WeatherStationApp
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.stationsComboBox = new System.Windows.Forms.ComboBox();
            this.instrumentsDataGridView = new System.Windows.Forms.DataGridView();
            this.addStationButton = new System.Windows.Forms.Button();
            this.viewDataButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.manageInstrumentsButton = new System.Windows.Forms.Button();
            this.lblAdminPanelInfo = new System.Windows.Forms.Label();
            this.deleteStationButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.instrumentsDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // stationsComboBox
            // 
            this.stationsComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.stationsComboBox.FormattingEnabled = true;
            this.stationsComboBox.Location = new System.Drawing.Point(12, 25);
            this.stationsComboBox.Name = "stationsComboBox";
            this.stationsComboBox.Size = new System.Drawing.Size(300, 21);
            this.stationsComboBox.TabIndex = 0;
            this.stationsComboBox.SelectedIndexChanged += new System.EventHandler(this.stationsComboBox_SelectedIndexChanged);
            // 
            // instrumentsDataGridView
            // 
            this.instrumentsDataGridView.AllowUserToAddRows = false;
            this.instrumentsDataGridView.AllowUserToDeleteRows = false;
            this.instrumentsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.instrumentsDataGridView.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.instrumentsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.instrumentsDataGridView.Location = new System.Drawing.Point(12, 70);
            this.instrumentsDataGridView.MultiSelect = false;
            this.instrumentsDataGridView.Name = "instrumentsDataGridView";
            this.instrumentsDataGridView.ReadOnly = true;
            this.instrumentsDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.instrumentsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.instrumentsDataGridView.Size = new System.Drawing.Size(560, 300);
            this.instrumentsDataGridView.TabIndex = 1;
            // 
            // addStationButton
            // 
            this.addStationButton.Location = new System.Drawing.Point(318, 23);
            this.addStationButton.Name = "addStationButton";
            this.addStationButton.Size = new System.Drawing.Size(120, 23);
            this.addStationButton.TabIndex = 2;
            this.addStationButton.Text = "Добавить станцию";
            this.addStationButton.UseVisualStyleBackColor = true;
            this.addStationButton.Click += new System.EventHandler(this.addStationButton_Click);
            // 
            // viewDataButton
            // 
            this.viewDataButton.Location = new System.Drawing.Point(452, 376);
            this.viewDataButton.Name = "viewDataButton";
            this.viewDataButton.Size = new System.Drawing.Size(120, 23);
            this.viewDataButton.TabIndex = 3;
            this.viewDataButton.Text = "Просмотр данных";
            this.viewDataButton.UseVisualStyleBackColor = true;
            this.viewDataButton.Click += new System.EventHandler(this.viewDataButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Выберите станцию";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Приборы на станции";
            // 
            // manageInstrumentsButton
            // 
            this.manageInstrumentsButton.Location = new System.Drawing.Point(12, 376);
            this.manageInstrumentsButton.Name = "manageInstrumentsButton";
            this.manageInstrumentsButton.Size = new System.Drawing.Size(150, 23);
            this.manageInstrumentsButton.TabIndex = 6;
            this.manageInstrumentsButton.Text = "Управление приборами";
            this.manageInstrumentsButton.UseVisualStyleBackColor = true;
            this.manageInstrumentsButton.Click += new System.EventHandler(this.manageInstrumentsButton_Click);
            // 
            // lblAdminPanelInfo
            // 
            this.lblAdminPanelInfo.AutoSize = true;
            this.lblAdminPanelInfo.Location = new System.Drawing.Point(168, 381);
            this.lblAdminPanelInfo.Name = "lblAdminPanelInfo";
            this.lblAdminPanelInfo.Size = new System.Drawing.Size(256, 13);
            this.lblAdminPanelInfo.TabIndex = 7;
            this.lblAdminPanelInfo.Text = "Чтобы открыть \"Aдмин панель\" нажмите: ctrl+F5";
            // 
            // deleteStationButton
            // 
            this.deleteStationButton.Location = new System.Drawing.Point(444, 23);
            this.deleteStationButton.Name = "deleteStationButton";
            this.deleteStationButton.Size = new System.Drawing.Size(120, 23);
            this.deleteStationButton.TabIndex = 8;
            this.deleteStationButton.Text = "Удалить станцию";
            this.deleteStationButton.UseVisualStyleBackColor = true;
            this.deleteStationButton.Click += new System.EventHandler(this.deleteStationButton_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 411);
            this.Controls.Add(this.deleteStationButton);
            this.Controls.Add(this.lblAdminPanelInfo);
            this.Controls.Add(this.manageInstrumentsButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.viewDataButton);
            this.Controls.Add(this.addStationButton);
            this.Controls.Add(this.instrumentsDataGridView);
            this.Controls.Add(this.stationsComboBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(600, 450);
            this.MinimumSize = new System.Drawing.Size(600, 450);
            this.Name = "MainForm";
            this.Text = "Метеостанция - Главная";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.instrumentsDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.ComboBox stationsComboBox;
        private System.Windows.Forms.DataGridView instrumentsDataGridView;
        private System.Windows.Forms.Button addStationButton;
        private System.Windows.Forms.Button viewDataButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button manageInstrumentsButton;
        private System.Windows.Forms.Label lblAdminPanelInfo;
        private System.Windows.Forms.Button deleteStationButton;
    }
}