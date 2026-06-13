using System;
using System.Windows.Forms;
using Бухгалтерия.Helpers;

namespace Бухгалтерия
{
    public partial class AdvanceReportEditForm : Form
    {
        private readonly AdvanceReportInfo _item;
        private readonly bool _isEdit;

        public AdvanceReportEditForm(AdvanceReportInfo item, bool isEdit)
        {
            _item = item ?? new AdvanceReportInfo
            {
                ReportDate = DateTime.Today,
                HasDocuments = false
            };
            _isEdit = isEdit;
            InitializeComponent();
            FormBackgroundHelper.Apply(this);
        }

        private void AdvanceReportEditForm_Load(object sender, EventArgs e)
        {
            Text = _isEdit ? "Редактирование авансового отчёта" : "Добавление авансового отчёта";

            var employees = DatabaseHelper.GetEmployeesList();
            cmbEmployee.DisplayMember = "ФИО";
            cmbEmployee.ValueMember = "id";
            cmbEmployee.DataSource = employees;

            txtNumber.Text = _item.ReportNumber;
            if (_item.EmployeeId > 0)
                cmbEmployee.SelectedValue = _item.EmployeeId;
            numAmount.Value = _item.Amount <= 0 ? 0 : _item.Amount;
            dtpDate.Value = _item.ReportDate == default ? DateTime.Today : _item.ReportDate;
            chkHasDocuments.Checked = _item.HasDocuments;
            txtDescription.Text = _item.Description;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNumber.Text))
            {
                MessageBox.Show("Введите номер отчёта.", "Проверка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Выберите сотрудника.", "Проверка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _item.ReportNumber = txtNumber.Text.Trim();
            _item.EmployeeId = Convert.ToInt32(cmbEmployee.SelectedValue);
            _item.Amount = numAmount.Value;
            _item.ReportDate = dtpDate.Value.Date;
            _item.HasDocuments = chkHasDocuments.Checked;
            _item.Description = txtDescription.Text.Trim();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        public AdvanceReportInfo GetItem() => _item;
    }
}
