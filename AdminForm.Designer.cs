namespace Бухгалтерия
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabDebtors;
        private System.Windows.Forms.TabPage tabTurnovers;
        private System.Windows.Forms.TabPage tabAdvanceReports;
        private System.Windows.Forms.DataGridView dgvDebtors;
        private System.Windows.Forms.DataGridView dgvTurnovers;
        private System.Windows.Forms.DataGridView dgvAdvanceReports;
        private System.Windows.Forms.Label lblDebtInfo;
        private System.Windows.Forms.Label lblTurnoverInfo;
        private System.Windows.Forms.Label lblAdvanceInfo;
        private System.Windows.Forms.NumericUpDown numYear;
        private System.Windows.Forms.NumericUpDown numQuarter;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.Label lblQuarter;
        private System.Windows.Forms.Button btnRefreshTurnovers;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panelDebtCrud;
        private System.Windows.Forms.Button btnDebtAdd;
        private System.Windows.Forms.Button btnDebtEdit;
        private System.Windows.Forms.Button btnDebtDelete;
        private System.Windows.Forms.Button btnDebtRefresh;
        private System.Windows.Forms.Panel panelAdvanceCrud;
        private System.Windows.Forms.Button btnAdvanceAdd;
        private System.Windows.Forms.Button btnAdvanceEdit;
        private System.Windows.Forms.Button btnAdvanceDelete;
        private System.Windows.Forms.Button btnAdvanceRefresh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabDebtors = new System.Windows.Forms.TabPage();
            this.dgvDebtors = new System.Windows.Forms.DataGridView();
            this.lblDebtInfo = new System.Windows.Forms.Label();
            this.tabTurnovers = new System.Windows.Forms.TabPage();
            this.btnRefreshTurnovers = new System.Windows.Forms.Button();
            this.lblQuarter = new System.Windows.Forms.Label();
            this.lblYear = new System.Windows.Forms.Label();
            this.numQuarter = new System.Windows.Forms.NumericUpDown();
            this.numYear = new System.Windows.Forms.NumericUpDown();
            this.dgvTurnovers = new System.Windows.Forms.DataGridView();
            this.lblTurnoverInfo = new System.Windows.Forms.Label();
            this.panelDebtCrud = new System.Windows.Forms.Panel();
            this.btnDebtAdd = new System.Windows.Forms.Button();
            this.btnDebtEdit = new System.Windows.Forms.Button();
            this.btnDebtDelete = new System.Windows.Forms.Button();
            this.btnDebtRefresh = new System.Windows.Forms.Button();
            this.panelAdvanceCrud = new System.Windows.Forms.Panel();
            this.btnAdvanceAdd = new System.Windows.Forms.Button();
            this.btnAdvanceEdit = new System.Windows.Forms.Button();
            this.btnAdvanceDelete = new System.Windows.Forms.Button();
            this.btnAdvanceRefresh = new System.Windows.Forms.Button();
            this.tabAdvanceReports = new System.Windows.Forms.TabPage();
            this.dgvAdvanceReports = new System.Windows.Forms.DataGridView();
            this.lblAdvanceInfo = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabDebtors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDebtors)).BeginInit();
            this.panelDebtCrud.SuspendLayout();
            this.tabTurnovers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuarter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTurnovers)).BeginInit();
            this.tabAdvanceReports.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdvanceReports)).BeginInit();
            this.panelAdvanceCrud.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(170)))), ((int)(((byte)(230)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(980, 60);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe Script", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(980, 60);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Панель администратора";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.Location = new System.Drawing.Point(20, 75);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(0, 21);
            this.lblWelcome.TabIndex = 1;
            // 
            // tabControl
            // 
            this.tabControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl.Controls.Add(this.tabDebtors);
            this.tabControl.Controls.Add(this.tabTurnovers);
            this.tabControl.Controls.Add(this.tabAdvanceReports);
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControl.Location = new System.Drawing.Point(20, 105);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(940, 420);
            this.tabControl.TabIndex = 2;
            // 
            // tabDebtors
            // 
            this.tabDebtors.Controls.Add(this.dgvDebtors);
            this.tabDebtors.Controls.Add(this.panelDebtCrud);
            this.tabDebtors.Controls.Add(this.lblDebtInfo);
            this.tabDebtors.Location = new System.Drawing.Point(4, 26);
            this.tabDebtors.Name = "tabDebtors";
            this.tabDebtors.Padding = new System.Windows.Forms.Padding(10);
            this.tabDebtors.Size = new System.Drawing.Size(932, 390);
            this.tabDebtors.TabIndex = 0;
            this.tabDebtors.Text = "Задолженность > 300 000";
            this.tabDebtors.UseVisualStyleBackColor = true;
            // 
            // dgvDebtors
            // 
            this.dgvDebtors.AllowUserToAddRows = false;
            this.dgvDebtors.AllowUserToDeleteRows = false;
            this.dgvDebtors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDebtors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDebtors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDebtors.Location = new System.Drawing.Point(10, 40);
            this.dgvDebtors.Name = "dgvDebtors";
            this.dgvDebtors.ReadOnly = true;
            this.dgvDebtors.RowHeadersVisible = false;
            this.dgvDebtors.Size = new System.Drawing.Size(912, 295);
            this.dgvDebtors.TabIndex = 1;
            // 
            // panelDebtCrud
            // 
            this.panelDebtCrud.Controls.Add(this.btnDebtAdd);
            this.panelDebtCrud.Controls.Add(this.btnDebtEdit);
            this.panelDebtCrud.Controls.Add(this.btnDebtDelete);
            this.panelDebtCrud.Controls.Add(this.btnDebtRefresh);
            this.panelDebtCrud.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelDebtCrud.Location = new System.Drawing.Point(10, 335);
            this.panelDebtCrud.Name = "panelDebtCrud";
            this.panelDebtCrud.Size = new System.Drawing.Size(912, 45);
            this.panelDebtCrud.TabIndex = 2;
            // 
            // btnDebtAdd
            // 
            this.btnDebtAdd.Location = new System.Drawing.Point(0, 8);
            this.btnDebtAdd.Name = "btnDebtAdd";
            this.btnDebtAdd.Size = new System.Drawing.Size(100, 28);
            this.btnDebtAdd.TabIndex = 0;
            this.btnDebtAdd.Text = "Добавить";
            this.btnDebtAdd.UseVisualStyleBackColor = true;
            this.btnDebtAdd.Click += new System.EventHandler(this.btnDebtAdd_Click);
            // 
            // btnDebtEdit
            // 
            this.btnDebtEdit.Location = new System.Drawing.Point(110, 8);
            this.btnDebtEdit.Name = "btnDebtEdit";
            this.btnDebtEdit.Size = new System.Drawing.Size(100, 28);
            this.btnDebtEdit.TabIndex = 1;
            this.btnDebtEdit.Text = "Изменить";
            this.btnDebtEdit.UseVisualStyleBackColor = true;
            this.btnDebtEdit.Click += new System.EventHandler(this.btnDebtEdit_Click);
            // 
            // btnDebtDelete
            // 
            this.btnDebtDelete.Location = new System.Drawing.Point(220, 8);
            this.btnDebtDelete.Name = "btnDebtDelete";
            this.btnDebtDelete.Size = new System.Drawing.Size(100, 28);
            this.btnDebtDelete.TabIndex = 2;
            this.btnDebtDelete.Text = "Удалить";
            this.btnDebtDelete.UseVisualStyleBackColor = true;
            this.btnDebtDelete.Click += new System.EventHandler(this.btnDebtDelete_Click);
            // 
            // btnDebtRefresh
            // 
            this.btnDebtRefresh.Location = new System.Drawing.Point(330, 8);
            this.btnDebtRefresh.Name = "btnDebtRefresh";
            this.btnDebtRefresh.Size = new System.Drawing.Size(100, 28);
            this.btnDebtRefresh.TabIndex = 3;
            this.btnDebtRefresh.Text = "Обновить";
            this.btnDebtRefresh.UseVisualStyleBackColor = true;
            this.btnDebtRefresh.Click += new System.EventHandler(this.btnDebtRefresh_Click);
            // 
            // lblDebtInfo
            // 
            this.lblDebtInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDebtInfo.Location = new System.Drawing.Point(10, 10);
            this.lblDebtInfo.Name = "lblDebtInfo";
            this.lblDebtInfo.Size = new System.Drawing.Size(912, 30);
            this.lblDebtInfo.TabIndex = 0;
            this.lblDebtInfo.Text = "Контрагенты с задолженностью более 300 000 руб.";
            // 
            // tabTurnovers
            // 
            this.tabTurnovers.Controls.Add(this.btnRefreshTurnovers);
            this.tabTurnovers.Controls.Add(this.lblQuarter);
            this.tabTurnovers.Controls.Add(this.lblYear);
            this.tabTurnovers.Controls.Add(this.numQuarter);
            this.tabTurnovers.Controls.Add(this.numYear);
            this.tabTurnovers.Controls.Add(this.dgvTurnovers);
            this.tabTurnovers.Controls.Add(this.lblTurnoverInfo);
            this.tabTurnovers.Location = new System.Drawing.Point(4, 26);
            this.tabTurnovers.Name = "tabTurnovers";
            this.tabTurnovers.Padding = new System.Windows.Forms.Padding(10);
            this.tabTurnovers.Size = new System.Drawing.Size(932, 390);
            this.tabTurnovers.TabIndex = 1;
            this.tabTurnovers.Text = "Обороты по счетам";
            this.tabTurnovers.UseVisualStyleBackColor = true;
            // 
            // btnRefreshTurnovers
            // 
            this.btnRefreshTurnovers.Location = new System.Drawing.Point(430, 40);
            this.btnRefreshTurnovers.Name = "btnRefreshTurnovers";
            this.btnRefreshTurnovers.Size = new System.Drawing.Size(120, 28);
            this.btnRefreshTurnovers.TabIndex = 6;
            this.btnRefreshTurnovers.Text = "Показать";
            this.btnRefreshTurnovers.UseVisualStyleBackColor = true;
            this.btnRefreshTurnovers.Click += new System.EventHandler(this.btnRefreshTurnovers_Click);
            // 
            // lblQuarter
            // 
            this.lblQuarter.AutoSize = true;
            this.lblQuarter.Location = new System.Drawing.Point(230, 45);
            this.lblQuarter.Name = "lblQuarter";
            this.lblQuarter.Size = new System.Drawing.Size(58, 19);
            this.lblQuarter.TabIndex = 5;
            this.lblQuarter.Text = "Квартал:";
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.Location = new System.Drawing.Point(13, 45);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(35, 19);
            this.lblYear.TabIndex = 4;
            this.lblYear.Text = "Год:";
            // 
            // numQuarter
            // 
            this.numQuarter.Location = new System.Drawing.Point(360, 42);
            this.numQuarter.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            this.numQuarter.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQuarter.Name = "numQuarter";
            this.numQuarter.Size = new System.Drawing.Size(60, 25);
            this.numQuarter.TabIndex = 3;
            this.numQuarter.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numYear
            // 
            this.numYear.Location = new System.Drawing.Point(54, 42);
            this.numYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            this.numYear.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            this.numYear.Name = "numYear";
            this.numYear.Size = new System.Drawing.Size(80, 25);
            this.numYear.TabIndex = 2;
            this.numYear.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // dgvTurnovers
            // 
            this.dgvTurnovers.AllowUserToAddRows = false;
            this.dgvTurnovers.AllowUserToDeleteRows = false;
            this.dgvTurnovers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTurnovers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTurnovers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTurnovers.Location = new System.Drawing.Point(13, 80);
            this.dgvTurnovers.Name = "dgvTurnovers";
            this.dgvTurnovers.ReadOnly = true;
            this.dgvTurnovers.RowHeadersVisible = false;
            this.dgvTurnovers.Size = new System.Drawing.Size(906, 297);
            this.dgvTurnovers.TabIndex = 1;
            // 
            // lblTurnoverInfo
            // 
            this.lblTurnoverInfo.AutoSize = true;
            this.lblTurnoverInfo.Location = new System.Drawing.Point(13, 13);
            this.lblTurnoverInfo.Name = "lblTurnoverInfo";
            this.lblTurnoverInfo.Size = new System.Drawing.Size(383, 19);
            this.lblTurnoverInfo.TabIndex = 0;
            this.lblTurnoverInfo.Text = "Дебетовый и кредитовый обороты по каждому счёту за квартал";
            // 
            // tabAdvanceReports
            // 
            this.tabAdvanceReports.Controls.Add(this.dgvAdvanceReports);
            this.tabAdvanceReports.Controls.Add(this.panelAdvanceCrud);
            this.tabAdvanceReports.Controls.Add(this.lblAdvanceInfo);
            this.tabAdvanceReports.Location = new System.Drawing.Point(4, 26);
            this.tabAdvanceReports.Name = "tabAdvanceReports";
            this.tabAdvanceReports.Padding = new System.Windows.Forms.Padding(10);
            this.tabAdvanceReports.Size = new System.Drawing.Size(932, 390);
            this.tabAdvanceReports.TabIndex = 2;
            this.tabAdvanceReports.Text = "Авансовые отчёты";
            this.tabAdvanceReports.UseVisualStyleBackColor = true;
            // 
            // dgvAdvanceReports
            // 
            this.dgvAdvanceReports.AllowUserToAddRows = false;
            this.dgvAdvanceReports.AllowUserToDeleteRows = false;
            this.dgvAdvanceReports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAdvanceReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdvanceReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAdvanceReports.Location = new System.Drawing.Point(10, 40);
            this.dgvAdvanceReports.Name = "dgvAdvanceReports";
            this.dgvAdvanceReports.ReadOnly = true;
            this.dgvAdvanceReports.RowHeadersVisible = false;
            this.dgvAdvanceReports.Size = new System.Drawing.Size(912, 295);
            this.dgvAdvanceReports.TabIndex = 1;
            // 
            // panelAdvanceCrud
            // 
            this.panelAdvanceCrud.Controls.Add(this.btnAdvanceAdd);
            this.panelAdvanceCrud.Controls.Add(this.btnAdvanceEdit);
            this.panelAdvanceCrud.Controls.Add(this.btnAdvanceDelete);
            this.panelAdvanceCrud.Controls.Add(this.btnAdvanceRefresh);
            this.panelAdvanceCrud.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelAdvanceCrud.Location = new System.Drawing.Point(10, 335);
            this.panelAdvanceCrud.Name = "panelAdvanceCrud";
            this.panelAdvanceCrud.Size = new System.Drawing.Size(912, 45);
            this.panelAdvanceCrud.TabIndex = 2;
            // 
            // btnAdvanceAdd
            // 
            this.btnAdvanceAdd.Location = new System.Drawing.Point(0, 8);
            this.btnAdvanceAdd.Name = "btnAdvanceAdd";
            this.btnAdvanceAdd.Size = new System.Drawing.Size(100, 28);
            this.btnAdvanceAdd.TabIndex = 0;
            this.btnAdvanceAdd.Text = "Добавить";
            this.btnAdvanceAdd.UseVisualStyleBackColor = true;
            this.btnAdvanceAdd.Click += new System.EventHandler(this.btnAdvanceAdd_Click);
            // 
            // btnAdvanceEdit
            // 
            this.btnAdvanceEdit.Location = new System.Drawing.Point(110, 8);
            this.btnAdvanceEdit.Name = "btnAdvanceEdit";
            this.btnAdvanceEdit.Size = new System.Drawing.Size(100, 28);
            this.btnAdvanceEdit.TabIndex = 1;
            this.btnAdvanceEdit.Text = "Изменить";
            this.btnAdvanceEdit.UseVisualStyleBackColor = true;
            this.btnAdvanceEdit.Click += new System.EventHandler(this.btnAdvanceEdit_Click);
            // 
            // btnAdvanceDelete
            // 
            this.btnAdvanceDelete.Location = new System.Drawing.Point(220, 8);
            this.btnAdvanceDelete.Name = "btnAdvanceDelete";
            this.btnAdvanceDelete.Size = new System.Drawing.Size(100, 28);
            this.btnAdvanceDelete.TabIndex = 2;
            this.btnAdvanceDelete.Text = "Удалить";
            this.btnAdvanceDelete.UseVisualStyleBackColor = true;
            this.btnAdvanceDelete.Click += new System.EventHandler(this.btnAdvanceDelete_Click);
            // 
            // btnAdvanceRefresh
            // 
            this.btnAdvanceRefresh.Location = new System.Drawing.Point(330, 8);
            this.btnAdvanceRefresh.Name = "btnAdvanceRefresh";
            this.btnAdvanceRefresh.Size = new System.Drawing.Size(100, 28);
            this.btnAdvanceRefresh.TabIndex = 3;
            this.btnAdvanceRefresh.Text = "Обновить";
            this.btnAdvanceRefresh.UseVisualStyleBackColor = true;
            this.btnAdvanceRefresh.Click += new System.EventHandler(this.btnAdvanceRefresh_Click);
            // 
            // lblAdvanceInfo
            // 
            this.lblAdvanceInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAdvanceInfo.Location = new System.Drawing.Point(10, 10);
            this.lblAdvanceInfo.Name = "lblAdvanceInfo";
            this.lblAdvanceInfo.Size = new System.Drawing.Size(912, 30);
            this.lblAdvanceInfo.TabIndex = 0;
            this.lblAdvanceInfo.Text = "Авансовые отчёты без подтверждающих документов";
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnLogout.Location = new System.Drawing.Point(840, 535);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(120, 35);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Выход";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 580);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Администратор";
            this.Load += new System.EventHandler(this.AdminForm_Load);
            this.panelHeader.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabDebtors.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDebtors)).EndInit();
            this.panelDebtCrud.ResumeLayout(false);
            this.tabTurnovers.ResumeLayout(false);
            this.tabTurnovers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuarter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTurnovers)).EndInit();
            this.tabAdvanceReports.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdvanceReports)).EndInit();
            this.panelAdvanceCrud.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
