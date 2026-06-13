using System;
using System.Windows.Forms;
using Бухгалтерия.Helpers;

namespace Бухгалтерия
{
    public partial class UserForm : Form
    {
        public UserForm()
        {
            InitializeComponent();
            FormBackgroundHelper.Apply(this);
        }

        private void UserForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Пользователь: {Session.Login}";
            LoadServices();
            LoadOrders();
        }

        private void LoadServices()
        {
            try
            {
                var services = DatabaseHelper.GetActiveServices();
                cmbServices.DisplayMember = "Услуга";
                cmbServices.ValueMember = "id";
                cmbServices.DataSource = services;
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void LoadOrders()
        {
            try
            {
                dgvOrders.DataSource = DatabaseHelper.GetUserServiceOrders(Session.UserId);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            if (cmbServices.SelectedValue == null)
            {
                MessageBox.Show("Выберите услугу из списка.", "Заказ услуги",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int serviceId = Convert.ToInt32(cmbServices.SelectedValue);

            try
            {
                var order = DatabaseHelper.CreateServiceOrder(Session.UserId, serviceId, txtComment.Text);
                if (order == null)
                {
                    MessageBox.Show("Не удалось оформить заказ.", "Заказ услуги",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string pdfPath = ActPdfGenerator.GenerateServiceAct(
                    order.OrderId,
                    DateTime.Now,
                    order.ServiceName,
                    order.ServicePrice,
                    txtComment.Text);

                MessageBox.Show(
                    "Заказ успешно оформлен.\nАкт сохранён:\n" + pdfPath,
                    "Заказ услуги",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtComment.Clear();
                LoadOrders();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Close();
        }

        private static void ShowError(Exception ex)
        {
            MessageBox.Show("Ошибка:\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
