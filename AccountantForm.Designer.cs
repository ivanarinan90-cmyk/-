namespace Бухгалтерия

{

    partial class AccountantForm

    {

        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelHeader;

        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.Label lblWelcome;

        private System.Windows.Forms.Label lblInfo;

        private System.Windows.Forms.Panel panelPeriod;

        private System.Windows.Forms.Label lblYear;

        private System.Windows.Forms.NumericUpDown numYear;

        private System.Windows.Forms.Label lblMonth;

        private System.Windows.Forms.ComboBox cmbMonth;

        private System.Windows.Forms.DataGridView dgvSalary;

        private System.Windows.Forms.Label lblTotals;

        private System.Windows.Forms.Button btnRefresh;

        private System.Windows.Forms.Button btnGeneratePdf;

        private System.Windows.Forms.Button btnLogout;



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

            this.lblInfo = new System.Windows.Forms.Label();

            this.panelPeriod = new System.Windows.Forms.Panel();

            this.lblYear = new System.Windows.Forms.Label();

            this.numYear = new System.Windows.Forms.NumericUpDown();

            this.lblMonth = new System.Windows.Forms.Label();

            this.cmbMonth = new System.Windows.Forms.ComboBox();

            this.dgvSalary = new System.Windows.Forms.DataGridView();

            this.lblTotals = new System.Windows.Forms.Label();

            this.btnRefresh = new System.Windows.Forms.Button();

            this.btnGeneratePdf = new System.Windows.Forms.Button();

            this.btnLogout = new System.Windows.Forms.Button();

            this.panelHeader.SuspendLayout();

            this.panelPeriod.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.numYear)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(this.dgvSalary)).BeginInit();

            this.SuspendLayout();

            // 

            // panelHeader

            // 

            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(170)))), ((int)(((byte)(230)))));

            this.panelHeader.Controls.Add(this.lblTitle);

            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;

            this.panelHeader.Location = new System.Drawing.Point(0, 0);

            this.panelHeader.Name = "panelHeader";

            this.panelHeader.Size = new System.Drawing.Size(900, 60);

            this.panelHeader.TabIndex = 0;

            // 

            // lblTitle

            // 

            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;

            this.lblTitle.Font = new System.Drawing.Font("Segoe Script", 20F, System.Drawing.FontStyle.Bold);

            this.lblTitle.Location = new System.Drawing.Point(0, 0);

            this.lblTitle.Name = "lblTitle";

            this.lblTitle.Size = new System.Drawing.Size(900, 60);

            this.lblTitle.TabIndex = 0;

            this.lblTitle.Text = "Панель бухгалтера";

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

            // lblInfo

            // 

            this.lblInfo.AutoSize = true;

            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.lblInfo.Location = new System.Drawing.Point(20, 105);

            this.lblInfo.Name = "lblInfo";

            this.lblInfo.Size = new System.Drawing.Size(470, 19);

            this.lblInfo.TabIndex = 2;

            this.lblInfo.Text = "Расчёт зарплаты: оклад + премия (10%) − налог 13% от начисленного дохода";

            // 

            // panelPeriod

            // 

            this.panelPeriod.Controls.Add(this.lblYear);

            this.panelPeriod.Controls.Add(this.numYear);

            this.panelPeriod.Controls.Add(this.lblMonth);

            this.panelPeriod.Controls.Add(this.cmbMonth);

            this.panelPeriod.Location = new System.Drawing.Point(20, 132);

            this.panelPeriod.Name = "panelPeriod";

            this.panelPeriod.Size = new System.Drawing.Size(420, 36);

            this.panelPeriod.TabIndex = 3;

            // 

            // lblYear

            // 

            this.lblYear.AutoSize = true;

            this.lblYear.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.lblYear.Location = new System.Drawing.Point(0, 8);

            this.lblYear.Name = "lblYear";

            this.lblYear.Size = new System.Drawing.Size(32, 19);

            this.lblYear.TabIndex = 0;

            this.lblYear.Text = "Год:";

            // 

            // numYear

            // 

            this.numYear.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.numYear.Location = new System.Drawing.Point(38, 5);

            this.numYear.Maximum = new decimal(new int[] {

            2100,

            0,

            0,

            0});

            this.numYear.Minimum = new decimal(new int[] {

            2020,

            0,

            0,

            0});

            this.numYear.Name = "numYear";

            this.numYear.Size = new System.Drawing.Size(70, 25);

            this.numYear.TabIndex = 1;

            this.numYear.Value = new decimal(new int[] {

            2026,

            0,

            0,

            0});

            this.numYear.ValueChanged += new System.EventHandler(this.Period_Changed);

            // 

            // lblMonth

            // 

            this.lblMonth.AutoSize = true;

            this.lblMonth.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.lblMonth.Location = new System.Drawing.Point(120, 8);

            this.lblMonth.Name = "lblMonth";

            this.lblMonth.Size = new System.Drawing.Size(52, 19);

            this.lblMonth.TabIndex = 2;

            this.lblMonth.Text = "Месяц:";

            // 

            // cmbMonth

            // 

            this.cmbMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbMonth.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.cmbMonth.FormattingEnabled = true;

            this.cmbMonth.Items.AddRange(new object[] {

            "Январь",

            "Февраль",

            "Март",

            "Апрель",

            "Май",

            "Июнь",

            "Июль",

            "Август",

            "Сентябрь",

            "Октябрь",

            "Ноябрь",

            "Декабрь"});

            this.cmbMonth.Location = new System.Drawing.Point(178, 5);

            this.cmbMonth.Name = "cmbMonth";

            this.cmbMonth.Size = new System.Drawing.Size(150, 25);

            this.cmbMonth.TabIndex = 3;

            this.cmbMonth.SelectedIndexChanged += new System.EventHandler(this.Period_Changed);

            // 

            // dgvSalary

            // 

            this.dgvSalary.AllowUserToAddRows = false;

            this.dgvSalary.AllowUserToDeleteRows = false;

            this.dgvSalary.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)

            | System.Windows.Forms.AnchorStyles.Left)

            | System.Windows.Forms.AnchorStyles.Right)));

            this.dgvSalary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvSalary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            this.dgvSalary.Location = new System.Drawing.Point(20, 178);

            this.dgvSalary.Name = "dgvSalary";

            this.dgvSalary.ReadOnly = true;

            this.dgvSalary.RowHeadersVisible = false;

            this.dgvSalary.Size = new System.Drawing.Size(860, 280);

            this.dgvSalary.TabIndex = 4;

            // 

            // lblTotals

            // 

            this.lblTotals.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)

            | System.Windows.Forms.AnchorStyles.Right)));

            this.lblTotals.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.lblTotals.Location = new System.Drawing.Point(20, 468);

            this.lblTotals.Name = "lblTotals";

            this.lblTotals.Size = new System.Drawing.Size(860, 19);

            this.lblTotals.TabIndex = 5;

            this.lblTotals.Text = "Итого:";

            // 

            // btnRefresh

            // 

            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));

            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 11F);

            this.btnRefresh.Location = new System.Drawing.Point(20, 495);

            this.btnRefresh.Name = "btnRefresh";

            this.btnRefresh.Size = new System.Drawing.Size(140, 35);

            this.btnRefresh.TabIndex = 6;

            this.btnRefresh.Text = "Обновить";

            this.btnRefresh.UseVisualStyleBackColor = true;

            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // 

            // btnGeneratePdf

            // 

            this.btnGeneratePdf.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));

            this.btnGeneratePdf.Font = new System.Drawing.Font("Segoe UI", 11F);

            this.btnGeneratePdf.Location = new System.Drawing.Point(180, 495);

            this.btnGeneratePdf.Name = "btnGeneratePdf";

            this.btnGeneratePdf.Size = new System.Drawing.Size(220, 35);

            this.btnGeneratePdf.TabIndex = 7;

            this.btnGeneratePdf.Text = "Сформировать ведомость PDF";

            this.btnGeneratePdf.UseVisualStyleBackColor = true;

            this.btnGeneratePdf.Click += new System.EventHandler(this.btnGeneratePdf_Click);

            // 

            // btnLogout

            // 

            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));

            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11F);

            this.btnLogout.Location = new System.Drawing.Point(760, 495);

            this.btnLogout.Name = "btnLogout";

            this.btnLogout.Size = new System.Drawing.Size(120, 35);

            this.btnLogout.TabIndex = 8;

            this.btnLogout.Text = "Выход";

            this.btnLogout.UseVisualStyleBackColor = true;

            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // 

            // AccountantForm

            // 

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;

            this.ClientSize = new System.Drawing.Size(900, 550);

            this.Controls.Add(this.btnLogout);

            this.Controls.Add(this.btnGeneratePdf);

            this.Controls.Add(this.btnRefresh);

            this.Controls.Add(this.lblTotals);

            this.Controls.Add(this.dgvSalary);

            this.Controls.Add(this.panelPeriod);

            this.Controls.Add(this.lblInfo);

            this.Controls.Add(this.lblWelcome);

            this.Controls.Add(this.panelHeader);

            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            this.Name = "AccountantForm";

            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Text = "Бухгалтер";

            this.Load += new System.EventHandler(this.AccountantForm_Load);

            this.panelHeader.ResumeLayout(false);

            this.panelPeriod.ResumeLayout(false);

            this.panelPeriod.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.numYear)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(this.dgvSalary)).EndInit();

            this.ResumeLayout(false);

            this.PerformLayout();

        }

    }

}


