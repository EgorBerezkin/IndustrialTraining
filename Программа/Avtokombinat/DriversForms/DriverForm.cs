using System;
using System.Windows.Forms;
using LibraryAvtokombinat.Models;
using LibraryAvtokombinat.Services;

namespace Avtokombinat.DriversForms
{
    public partial class DriverForm : Form
    {
        private DriverService driverService = new DriverService();

        public DriverForm()
        {
            InitializeComponent();
            LoadDrivers();
        }

        // Загрузка списка водителей
        private void LoadDrivers()
        {
            try
            {
                dataGridViewDrivers.DataSource = null;
                dataGridViewDrivers.DataSource = driverService.GetAllDrivers();

                if (dataGridViewDrivers.Columns["ID"] != null)
                    dataGridViewDrivers.Columns["ID"].HeaderText = "Номер водителя";

                if (dataGridViewDrivers.Columns["FIO"] != null)
                    dataGridViewDrivers.Columns["FIO"].HeaderText = "ФИО";

                if (dataGridViewDrivers.Columns["Phone"] != null)
                    dataGridViewDrivers.Columns["Phone"].HeaderText = "Телефон";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки водителей: " + ex.Message);
            }
        }
        // Кнопка добавления водителя
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            using (DriverEditForm form = new DriverEditForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        driverService.AddDriver(form.Driver);
                        LoadDrivers();

                        MessageBox.Show("Водитель успешно добавлен.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка добавления водителя: " + ex.Message);
                    }
                }
            }
        }
        // Кнопка изменения водителя
        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewDrivers.CurrentRow == null)
            {
                MessageBox.Show("Выберите водителя.");
                return;
            }

            Driver selectedDriver = dataGridViewDrivers.CurrentRow.DataBoundItem as Driver;
            if (selectedDriver == null)
                return;

            using (DriverEditForm form = new DriverEditForm(selectedDriver))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        driverService.UpdateDriver(form.Driver);
                        LoadDrivers();

                        MessageBox.Show("Данные водителя изменены.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка изменения данных: " + ex.Message);
                    }
                }
            }
        }
        // Кнопка удаления водителя
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewDrivers.CurrentRow == null)
            {
                MessageBox.Show("Выберите водителя.");
                return;
            }

            int id = Convert.ToInt32(dataGridViewDrivers.CurrentRow.Cells["Id"].Value);
            DialogResult result = MessageBox.Show("Вы действительно хотите удалить водителя?", "Удаление",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    driverService.DeleteDriver(id);
                    LoadDrivers();

                    MessageBox.Show("Водитель удалён.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось удалить водителя: " + ex.Message);
                }
            }
        }
    }
}
