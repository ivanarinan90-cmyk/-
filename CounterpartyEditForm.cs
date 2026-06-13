using System;
using System.Windows.Forms;
using Бухгалтерия.Helpers;

namespace Бухгалтерия
{
    public partial class CounterpartyEditForm : Form
    {
        private readonly CounterpartyInfo _item;
        private readonly bool _isEdit;

        public CounterpartyEditForm(CounterpartyInfo item, bool isEdit)
        {
            _item = item ?? new CounterpartyInfo { Type = "client" };
            _isEdit = isEdit;
            InitializeComponent();
            FormBackgroundHelper.Apply(this);
        }

        private void CounterpartyEditForm_Load(object sender, EventArgs e)
        {
            Text = _isEdit ? "Редактирование контрагента" : "Добавление контрагента";
            cmbType.Items.AddRange(new object[] { "client", "supplier", "both" });

            txtName.Text = _item.Name;
            txtInn.Text = _item.Inn;
            cmbType.SelectedItem = string.IsNullOrEmpty(_item.Type) ? "client" : _item.Type;
            txtAddress.Text = _item.Address;
            txtPhone.Text = _item.Phone;
            numDebt.Value = _item.DebtBalance < 0 ? 0 : _item.DebtBalance;
            if (numDebt.Value > numDebt.Maximum)
                numDebt.Value = numDebt.Maximum;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование контрагента.", "Проверка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _item.Name = txtName.Text.Trim();
            _item.Inn = txtInn.Text.Trim();
            _item.Type = cmbType.SelectedItem?.ToString() ?? "client";
            _item.Address = txtAddress.Text.Trim();
            _item.Phone = txtPhone.Text.Trim();
            _item.DebtBalance = numDebt.Value;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        public CounterpartyInfo GetItem() => _item;
    }
}
