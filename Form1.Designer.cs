namespace NetworkDB
{
    partial class Form1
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
            this.comboTables = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnSortNew = new System.Windows.Forms.Button();
            this.btnSortOld = new System.Windows.Forms.Button();
            this.btnShowUserPCs = new System.Windows.Forms.Button();
            this.btnShowPCOwner = new System.Windows.Forms.Button();
            this.btnShowPCMetrics = new System.Windows.Forms.Button();
            this.btnExportCSV = new System.Windows.Forms.Button();
            this.btnExportTXT = new System.Windows.Forms.Button();
            this.btnSendCommand = new System.Windows.Forms.Button();
            this.btnReportDynamics = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // comboTables
            // 
            this.comboTables.FormattingEnabled = true;
            this.comboTables.Items.AddRange(new object[] {
            "Users",
            "",
            "",
            "Computers",
            "",
            "",
            "Metrics",
            "",
            "",
            "EventsLog"});
            this.comboTables.Location = new System.Drawing.Point(1129, 68);
            this.comboTables.Name = "comboTables";
            this.comboTables.Size = new System.Drawing.Size(235, 24);
            this.comboTables.TabIndex = 0;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(-2, 114);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1119, 482);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(12, 39);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(181, 34);
            this.btnLoad.TabIndex = 2;
            this.btnLoad.Text = "Завантажити";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(199, 39);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(181, 34);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Додати";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(386, 39);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(181, 34);
            this.btnUpdate.TabIndex = 4;
            this.btnUpdate.Text = "Оновити";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(573, 39);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(181, 34);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "Видалити";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // txtFilter
            // 
            this.txtFilter.Location = new System.Drawing.Point(1143, 311);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(208, 22);
            this.txtFilter.TabIndex = 6;
            this.txtFilter.TextChanged += new System.EventHandler(this.txtFilter_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1196, 292);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Фільтр / пошук";
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new System.Drawing.Point(1157, 350);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(181, 34);
            this.btnFilter.TabIndex = 8;
            this.btnFilter.Text = "Застосувати фільтр";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // btnSortNew
            // 
            this.btnSortNew.Location = new System.Drawing.Point(1157, 171);
            this.btnSortNew.Name = "btnSortNew";
            this.btnSortNew.Size = new System.Drawing.Size(181, 34);
            this.btnSortNew.TabIndex = 9;
            this.btnSortNew.Text = "Нові → Старі";
            this.btnSortNew.UseVisualStyleBackColor = true;
            this.btnSortNew.Click += new System.EventHandler(this.btnSortNew_Click);
            // 
            // btnSortOld
            // 
            this.btnSortOld.Location = new System.Drawing.Point(1157, 114);
            this.btnSortOld.Name = "btnSortOld";
            this.btnSortOld.Size = new System.Drawing.Size(181, 34);
            this.btnSortOld.TabIndex = 10;
            this.btnSortOld.Text = "Старі → Нові";
            this.btnSortOld.UseVisualStyleBackColor = true;
            this.btnSortOld.Click += new System.EventHandler(this.btnSortOld_Click);
            // 
            // btnShowUserPCs
            // 
            this.btnShowUserPCs.Location = new System.Drawing.Point(1157, 446);
            this.btnShowUserPCs.Name = "btnShowUserPCs";
            this.btnShowUserPCs.Size = new System.Drawing.Size(181, 34);
            this.btnShowUserPCs.TabIndex = 11;
            this.btnShowUserPCs.Text = "ПК користувача";
            this.btnShowUserPCs.UseVisualStyleBackColor = true;
            this.btnShowUserPCs.Click += new System.EventHandler(this.btnShowUserPCs_Click);
            // 
            // btnShowPCOwner
            // 
            this.btnShowPCOwner.Location = new System.Drawing.Point(1157, 504);
            this.btnShowPCOwner.Name = "btnShowPCOwner";
            this.btnShowPCOwner.Size = new System.Drawing.Size(181, 34);
            this.btnShowPCOwner.TabIndex = 12;
            this.btnShowPCOwner.Text = "Власник ПК";
            this.btnShowPCOwner.UseVisualStyleBackColor = true;
            this.btnShowPCOwner.Click += new System.EventHandler(this.btnShowPCOwner_Click);
            // 
            // btnShowPCMetrics
            // 
            this.btnShowPCMetrics.Location = new System.Drawing.Point(1157, 562);
            this.btnShowPCMetrics.Name = "btnShowPCMetrics";
            this.btnShowPCMetrics.Size = new System.Drawing.Size(181, 34);
            this.btnShowPCMetrics.TabIndex = 13;
            this.btnShowPCMetrics.Text = "Метрики ПК";
            this.btnShowPCMetrics.UseVisualStyleBackColor = true;
            this.btnShowPCMetrics.Click += new System.EventHandler(this.btnShowPCMetrics_Click);
            // 
            // btnExportCSV
            // 
            this.btnExportCSV.Location = new System.Drawing.Point(12, 606);
            this.btnExportCSV.Name = "btnExportCSV";
            this.btnExportCSV.Size = new System.Drawing.Size(181, 34);
            this.btnExportCSV.TabIndex = 14;
            this.btnExportCSV.Text = "Експорт у CSV";
            this.btnExportCSV.UseVisualStyleBackColor = true;
            this.btnExportCSV.Click += new System.EventHandler(this.btnExportCSV_Click);
            // 
            // btnExportTXT
            // 
            this.btnExportTXT.Location = new System.Drawing.Point(199, 606);
            this.btnExportTXT.Name = "btnExportTXT";
            this.btnExportTXT.Size = new System.Drawing.Size(181, 34);
            this.btnExportTXT.TabIndex = 15;
            this.btnExportTXT.Text = "Експорт у TXT";
            this.btnExportTXT.UseVisualStyleBackColor = true;
            this.btnExportTXT.Click += new System.EventHandler(this.btnExportTXT_Click);
            // 
            // btnSendCommand
            // 
            this.btnSendCommand.Location = new System.Drawing.Point(899, 34);
            this.btnSendCommand.Name = "btnSendCommand";
            this.btnSendCommand.Size = new System.Drawing.Size(181, 44);
            this.btnSendCommand.TabIndex = 16;
            this.btnSendCommand.Text = "Відправити команду (Клієнт)";
            this.btnSendCommand.UseVisualStyleBackColor = true;
            this.btnSendCommand.Click += new System.EventHandler(this.btnSendCommand_Click);
            // 
            // btnReportDynamics
            // 
            this.btnReportDynamics.Location = new System.Drawing.Point(386, 606);
            this.btnReportDynamics.Name = "btnReportDynamics";
            this.btnReportDynamics.Size = new System.Drawing.Size(181, 34);
            this.btnReportDynamics.TabIndex = 17;
            this.btnReportDynamics.Text = "Звіт за датою";
            this.btnReportDynamics.UseVisualStyleBackColor = true;
            this.btnReportDynamics.Click += new System.EventHandler(this.btnReportDynamics_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1376, 652);
            this.Controls.Add(this.btnReportDynamics);
            this.Controls.Add(this.btnSendCommand);
            this.Controls.Add(this.btnExportTXT);
            this.Controls.Add(this.btnExportCSV);
            this.Controls.Add(this.btnShowPCMetrics);
            this.Controls.Add(this.btnShowPCOwner);
            this.Controls.Add(this.btnShowUserPCs);
            this.Controls.Add(this.btnSortOld);
            this.Controls.Add(this.btnSortNew);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtFilter);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.comboTables);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboTables;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnSortNew;
        private System.Windows.Forms.Button btnSortOld;
        private System.Windows.Forms.Button btnShowUserPCs;
        private System.Windows.Forms.Button btnShowPCOwner;
        private System.Windows.Forms.Button btnShowPCMetrics;
        private System.Windows.Forms.Button btnExportCSV;
        private System.Windows.Forms.Button btnExportTXT;
        private System.Windows.Forms.Button btnSendCommand;
        private System.Windows.Forms.Button btnReportDynamics;
    }
}

