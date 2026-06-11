namespace automob
{
    partial class FormMain
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewDrivers = new System.Windows.Forms.DataGridView();
            this.driveridDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.drivernameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.driversBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.automobDataSet = new automob.automobDataSet();
            this.driversTableAdapter = new automob.automobDataSetTableAdapters.driversTableAdapter();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridViewAuto = new System.Windows.Forms.DataGridView();
            this.caridDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.carnameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cardriverDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.car_weight_limit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.carsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.carsBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.carsTableAdapter = new automob.automobDataSetTableAdapters.carsTableAdapter();
            this.buttonAddAuto = new System.Windows.Forms.Button();
            this.buttonApp = new System.Windows.Forms.Button();
            this.buttonAddDriver = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDrivers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.driversBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.automobDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAuto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.carsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.carsBindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Список водителей";
            // 
            // dataGridViewDrivers
            // 
            this.dataGridViewDrivers.AutoGenerateColumns = false;
            this.dataGridViewDrivers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDrivers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.driveridDataGridViewTextBoxColumn,
            this.drivernameDataGridViewTextBoxColumn});
            this.dataGridViewDrivers.DataSource = this.driversBindingSource;
            this.dataGridViewDrivers.Location = new System.Drawing.Point(16, 29);
            this.dataGridViewDrivers.Name = "dataGridViewDrivers";
            this.dataGridViewDrivers.Size = new System.Drawing.Size(248, 150);
            this.dataGridViewDrivers.TabIndex = 1;
            // 
            // driveridDataGridViewTextBoxColumn
            // 
            this.driveridDataGridViewTextBoxColumn.DataPropertyName = "driver_id";
            this.driveridDataGridViewTextBoxColumn.HeaderText = "driver_id";
            this.driveridDataGridViewTextBoxColumn.Name = "driveridDataGridViewTextBoxColumn";
            this.driveridDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // drivernameDataGridViewTextBoxColumn
            // 
            this.drivernameDataGridViewTextBoxColumn.DataPropertyName = "driver_name";
            this.drivernameDataGridViewTextBoxColumn.HeaderText = "driver_name";
            this.drivernameDataGridViewTextBoxColumn.Name = "drivernameDataGridViewTextBoxColumn";
            // 
            // driversBindingSource
            // 
            this.driversBindingSource.DataMember = "drivers";
            this.driversBindingSource.DataSource = this.automobDataSet;
            // 
            // automobDataSet
            // 
            this.automobDataSet.DataSetName = "automobDataSet";
            this.automobDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // driversTableAdapter
            // 
            this.driversTableAdapter.ClearBeforeFill = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 205);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Список автомобилей";
            // 
            // dataGridViewAuto
            // 
            this.dataGridViewAuto.AllowUserToOrderColumns = true;
            this.dataGridViewAuto.AutoGenerateColumns = false;
            this.dataGridViewAuto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewAuto.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.caridDataGridViewTextBoxColumn,
            this.carnameDataGridViewTextBoxColumn,
            this.cardriverDataGridViewTextBoxColumn,
            this.car_weight_limit});
            this.dataGridViewAuto.DataSource = this.carsBindingSource;
            this.dataGridViewAuto.Location = new System.Drawing.Point(16, 221);
            this.dataGridViewAuto.Name = "dataGridViewAuto";
            this.dataGridViewAuto.Size = new System.Drawing.Size(443, 145);
            this.dataGridViewAuto.TabIndex = 3;
            // 
            // caridDataGridViewTextBoxColumn
            // 
            this.caridDataGridViewTextBoxColumn.DataPropertyName = "car_id";
            this.caridDataGridViewTextBoxColumn.HeaderText = "car_id";
            this.caridDataGridViewTextBoxColumn.Name = "caridDataGridViewTextBoxColumn";
            this.caridDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // carnameDataGridViewTextBoxColumn
            // 
            this.carnameDataGridViewTextBoxColumn.DataPropertyName = "car_name";
            this.carnameDataGridViewTextBoxColumn.HeaderText = "car_name";
            this.carnameDataGridViewTextBoxColumn.Name = "carnameDataGridViewTextBoxColumn";
            // 
            // cardriverDataGridViewTextBoxColumn
            // 
            this.cardriverDataGridViewTextBoxColumn.DataPropertyName = "car_driver";
            this.cardriverDataGridViewTextBoxColumn.HeaderText = "car_driver";
            this.cardriverDataGridViewTextBoxColumn.Name = "cardriverDataGridViewTextBoxColumn";
            // 
            // car_weight_limit
            // 
            this.car_weight_limit.DataPropertyName = "car_weight_limit";
            this.car_weight_limit.HeaderText = "car_weight_limit";
            this.car_weight_limit.Name = "car_weight_limit";
            // 
            // carsBindingSource
            // 
            this.carsBindingSource.DataMember = "cars";
            this.carsBindingSource.DataSource = this.automobDataSet;
            // 
            // carsBindingSource1
            // 
            this.carsBindingSource1.DataMember = "cars";
            this.carsBindingSource1.DataSource = this.automobDataSet;
            // 
            // carsTableAdapter
            // 
            this.carsTableAdapter.ClearBeforeFill = true;
            // 
            // buttonAddAuto
            // 
            this.buttonAddAuto.Location = new System.Drawing.Point(16, 381);
            this.buttonAddAuto.Name = "buttonAddAuto";
            this.buttonAddAuto.Size = new System.Drawing.Size(111, 47);
            this.buttonAddAuto.TabIndex = 4;
            this.buttonAddAuto.Text = "Добавить авто";
            this.buttonAddAuto.UseVisualStyleBackColor = true;
            this.buttonAddAuto.Click += new System.EventHandler(this.buttonAddAuto_Click);
            // 
            // buttonApp
            // 
            this.buttonApp.Location = new System.Drawing.Point(273, 381);
            this.buttonApp.Name = "buttonApp";
            this.buttonApp.Size = new System.Drawing.Size(89, 47);
            this.buttonApp.TabIndex = 5;
            this.buttonApp.Text = "Запись на перевозку";
            this.buttonApp.UseVisualStyleBackColor = true;
            this.buttonApp.Click += new System.EventHandler(this.buttonApp_Click);
            // 
            // buttonAddDriver
            // 
            this.buttonAddDriver.Location = new System.Drawing.Point(133, 381);
            this.buttonAddDriver.Name = "buttonAddDriver";
            this.buttonAddDriver.Size = new System.Drawing.Size(106, 47);
            this.buttonAddDriver.TabIndex = 6;
            this.buttonAddDriver.Text = "Добавить водителя";
            this.buttonAddDriver.UseVisualStyleBackColor = true;
            this.buttonAddDriver.Click += new System.EventHandler(this.buttonAddDriver_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(368, 381);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(90, 47);
            this.button1.TabIndex = 7;
            this.button1.Text = "Запись на ТО";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(470, 444);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.buttonAddDriver);
            this.Controls.Add(this.buttonApp);
            this.Controls.Add(this.buttonAddAuto);
            this.Controls.Add(this.dataGridViewAuto);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridViewDrivers);
            this.Controls.Add(this.label1);
            this.Name = "FormMain";
            this.Text = "Главное окно";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDrivers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.driversBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.automobDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAuto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.carsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.carsBindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridViewDrivers;
        private automobDataSet automobDataSet;
        private System.Windows.Forms.BindingSource driversBindingSource;
        private automobDataSetTableAdapters.driversTableAdapter driversTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn driveridDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn drivernameDataGridViewTextBoxColumn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridViewAuto;
        private System.Windows.Forms.BindingSource carsBindingSource;
        private automobDataSetTableAdapters.carsTableAdapter carsTableAdapter;
        private System.Windows.Forms.Button buttonAddAuto;
        private System.Windows.Forms.Button buttonApp;
        private System.Windows.Forms.Button buttonAddDriver;
        private System.Windows.Forms.BindingSource carsBindingSource1;
        private System.Windows.Forms.DataGridViewTextBoxColumn caridDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn carnameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cardriverDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn car_weight_limit;
        private System.Windows.Forms.Button button1;
    }
}

