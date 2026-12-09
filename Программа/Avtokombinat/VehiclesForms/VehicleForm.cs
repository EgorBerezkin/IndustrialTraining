using System;
using System.Windows.Forms;
using Avtokombinat.VehiclesForms;
using LibraryAvtokombinat.Models;
using LibraryAvtokombinat.Services;

namespace Avtokombinat
{
    public partial class VehicleForm : Form
    {
        private VehicleService vehicleService = new VehicleService();

        public VehicleForm()
        {
            InitializeComponent();
            LoadVehicles();
        }

        // Загрузка списка автомобилей
        private void LoadVehicles()
        {
            try
            {
                dataGridViewVehicles.DataSource = null;
                dataGridViewVehicles.DataSource = vehicleService.GetAllVehicles();

                if (dataGridViewVehicles.Columns["ID"] != null)
                    dataGridViewVehicles.Columns["ID"].HeaderText = "Номер";

                if (dataGridViewVehicles.Columns["Brand"] != null)
                    dataGridViewVehicles.Columns["Brand"].HeaderText = "Марка";

                if (dataGridViewVehicles.Columns["RegistrationNumber"] != null)
                    dataGridViewVehicles.Columns["RegistrationNumber"].HeaderText = "Регистрационный номер";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки автомобилей: " + ex.Message);
            }
        }
        // Кнопка добавления автомобиля
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            using (VehicleEditForm form = new VehicleEditForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        vehicleService.AddVehicle(form.Vehicle);
                        LoadVehicles();

                        MessageBox.Show("Автомобиль успешно добавлен.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка добавления автомобиля: " + ex.Message);
                    }
                }
            }
        }
        // Кнопка изменения данных автомобиля
        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewVehicles.CurrentRow == null)
            {
                MessageBox.Show("Выберите автомобиль.");
                return;
            }

            Vehicle selectedVehicle = dataGridViewVehicles.CurrentRow.DataBoundItem as Vehicle;
            if (selectedVehicle == null)
                return;

            using (VehicleEditForm form = new VehicleEditForm(selectedVehicle))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        vehicleService.UpdateVehicle(form.Vehicle);
                        LoadVehicles();

                        MessageBox.Show("Данные автомобиля изменены.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка изменения автомобиля: " + ex.Message);
                    }
                }
            }
        }
        // Кнопка удаления автомобиля
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewVehicles.CurrentRow == null)
            {
                MessageBox.Show("Выберите автомобиль.");
                return;
            }

            Vehicle selectedVehicle = dataGridViewVehicles.CurrentRow.DataBoundItem as Vehicle;
            if (selectedVehicle == null)
                return;

            DialogResult result = MessageBox.Show("Вы действительно хотите удалить автомобиль?", "Удаление",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    vehicleService.DeleteVehicle(selectedVehicle.Id);
                    LoadVehicles();

                    MessageBox.Show("Автомобиль удалён.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось удалить автомобиль: " + ex.Message);
                }
            }
        }
    }
}
