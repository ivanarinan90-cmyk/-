using System;

using System.Windows.Forms;

using Бухгалтерия.Helpers;



namespace Бухгалтерия

{

    public partial class AccountantForm : Form

    {

        private SalaryReportSummary _currentReport;



        public AccountantForm()

        {

            InitializeComponent();

            FormBackgroundHelper.Apply(this);

        }



        private void AccountantForm_Load(object sender, EventArgs e)

        {

            lblWelcome.Text = $"Бухгалтер: {Session.Login}";

            numYear.Value = DateTime.Now.Year;

            cmbMonth.SelectedIndex = DateTime.Now.Month - 1;

            LoadSalaryReport();

        }



        private void LoadSalaryReport()

        {

            try

            {

                int year = (int)numYear.Value;

                int month = cmbMonth.SelectedIndex + 1;

                _currentReport = DatabaseHelper.GetSalaryReport(year, month);

                dgvSalary.DataSource = DatabaseHelper.ToSalaryDataTable(_currentReport);

                UpdateTotalsLabel();

            }

            catch (Exception ex)

            {

                MessageBox.Show("Ошибка при расчёте зарплаты:\n" + ex.Message,

                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }



        private void UpdateTotalsLabel()

        {

            if (_currentReport == null || _currentReport.Rows.Count == 0)

            {

                lblTotals.Text = "Нет данных для выбранного периода.";

                return;

            }



            lblTotals.Text =

                $"Итого за {cmbMonth.Text} {numYear.Value}: " +

                $"начислено {_currentReport.TotalAccrued:N2} руб., " +

                $"НДФЛ {_currentReport.TotalTax:N2} руб., " +

                $"к выплате {_currentReport.TotalNetPay:N2} руб.";

        }



        private void btnRefresh_Click(object sender, EventArgs e)

        {

            LoadSalaryReport();

        }



        private void btnGeneratePdf_Click(object sender, EventArgs e)

        {

            if (_currentReport == null || _currentReport.Rows.Count == 0)

            {

                MessageBox.Show("Сначала загрузите данные по зарплате.",

                    "Формирование ведомости", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;

            }



            try

            {

                string pdfPath = PayrollPdfGenerator.GeneratePayrollStatement(_currentReport);

                MessageBox.Show(

                    "Расчётная ведомость сохранена:\n" + pdfPath,

                    "Формирование ведомости",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Information);

            }

            catch (Exception ex)

            {

                MessageBox.Show("Ошибка при формировании PDF:\n" + ex.Message,

                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }



        private void Period_Changed(object sender, EventArgs e)

        {

            if (!IsHandleCreated || cmbMonth.SelectedIndex < 0)

                return;



            LoadSalaryReport();

        }



        private void btnLogout_Click(object sender, EventArgs e)

        {

            Session.Clear();

            Close();

        }

    }

}


