using System;
using System.Windows.Forms;
using Бухгалтерия.Helpers;

namespace Бухгалтерия
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
            FormBackgroundHelper.Apply(this);
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Администратор: {Session.Login}";
            numYear.Value = DateTime.Now.Year;
            numQuarter.Value = ((DateTime.Now.Month - 1) / 3) + 1;
            LoadDebtors();
            LoadTurnovers();
            LoadAdvanceReports();
        }

        private void LoadDebtors()
        {
            try
            {
                dgvDebtors.DataSource = DatabaseHelper.GetCounterpartiesWithDebt();
                HideIdColumn(dgvDebtors);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void LoadTurnovers()
        {
            try
            {
                dgvTurnovers.DataSource = DatabaseHelper.GetAccountTurnovers(
                    (int)numYear.Value, (int)numQuarter.Value);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void LoadAdvanceReports()
        {
            try
            {
                dgvAdvanceReports.DataSource = DatabaseHelper.GetAdvanceReportsWithoutDocuments();
                HideIdColumn(dgvAdvanceReports);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private static void HideIdColumn(DataGridView grid)
        {
            if (grid.Columns.Contains("id"))
                grid.Columns["id"].Visible = false;
        }

        private void btnRefreshTurnovers_Click(object sender, EventArgs e)
        {
            LoadTurnovers();
        }

        private void btnDebtAdd_Click(object sender, EventArgs e)
        {
            using (var form = new CounterpartyEditForm(new CounterpartyInfo(), false))
            {
                if (form.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    DatabaseHelper.InsertCounterparty(form.GetItem());
                    LoadDebtors();
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            }
        }

        private void btnDebtEdit_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedId(dgvDebtors);
            if (id == null)
            {
                MessageBox.Show("Выберите контрагента в таблице.", "Редактирование",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var item = DatabaseHelper.GetCounterpartyById(id.Value);
                if (item == null)
                    return;

                using (var form = new CounterpartyEditForm(item, true))
                {
                    if (form.ShowDialog() != DialogResult.OK)
                        return;

                    DatabaseHelper.UpdateCounterparty(form.GetItem());
                    LoadDebtors();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnDebtDelete_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedId(dgvDebtors);
            if (id == null)
            {
                MessageBox.Show("Выберите контрагента для удаления.", "Удаление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Удалить выбранного контрагента?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                DatabaseHelper.DeleteCounterparty(id.Value);
                LoadDebtors();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnDebtRefresh_Click(object sender, EventArgs e)
        {
            LoadDebtors();
        }

        private void btnAdvanceAdd_Click(object sender, EventArgs e)
        {
            using (var form = new AdvanceReportEditForm(new AdvanceReportInfo(), false))
            {
                if (form.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    DatabaseHelper.InsertAdvanceReport(form.GetItem());
                    LoadAdvanceReports();
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            }
        }

        private void btnAdvanceEdit_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedId(dgvAdvanceReports);
            if (id == null)
            {
                MessageBox.Show("Выберите авансовый отчёт в таблице.", "Редактирование",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var item = DatabaseHelper.GetAdvanceReportById(id.Value);
                if (item == null)
                    return;

                using (var form = new AdvanceReportEditForm(item, true))
                {
                    if (form.ShowDialog() != DialogResult.OK)
                        return;

                    DatabaseHelper.UpdateAdvanceReport(form.GetItem());
                    LoadAdvanceReports();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnAdvanceDelete_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedId(dgvAdvanceReports);
            if (id == null)
            {
                MessageBox.Show("Выберите авансовый отчёт для удаления.", "Удаление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Удалить выбранный авансовый отчёт?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                DatabaseHelper.DeleteAdvanceReport(id.Value);
                LoadAdvanceReports();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnAdvanceRefresh_Click(object sender, EventArgs e)
        {
            LoadAdvanceReports();
        }

        private static int? GetSelectedId(DataGridView grid)
        {
            if (grid.CurrentRow == null || !grid.Columns.Contains("id"))
                return null;

            return Convert.ToInt32(grid.CurrentRow.Cells["id"].Value);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Close();
        }

        private static void ShowError(Exception ex)
        {
            MessageBox.Show("Ошибка при загрузке данных:\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
