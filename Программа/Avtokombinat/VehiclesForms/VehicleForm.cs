using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Avtokombinat.VehiclesForms;
using LibraryAvtokombinat.Models;
using LibraryAvtokombinat.Services;

namespace Avtokombinat
{
    public partial class VehicleForm : Form
    {
        private VehicleService vehicleService = new VehicleService();
        private List<Vehicle> allVehicles = new List<Vehicle>();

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
                allVehicles = vehicleService.GetAllVehicles();
                FilterVehicles(textBoxSearch.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки автотранспортов: " + ex.Message);
            }
        }
        // Фильтрация автомобилей по регистрационному номеру
        private void FilterVehicles(string searchText)
        {
            var filteredVehicles = allVehicles.Where(v => v.RegistrationNumber.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            dataGridViewVehicles.DataSource = null;
            dataGridViewVehicles.DataSource = filteredVehicles;

            if (dataGridViewVehicles.Columns["ID"] != null)
                dataGridViewVehicles.Columns["ID"].HeaderText = "Номер";

            if (dataGridViewVehicles.Columns["Brand"] != null)
                dataGridViewVehicles.Columns["Brand"].HeaderText = "Марка";

            if (dataGridViewVehicles.Columns["RegistrationNumber"] != null)
                dataGridViewVehicles.Columns["RegistrationNumber"].HeaderText = "Регистрационный номер";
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

                        MessageBox.Show("Автотранспорт успешно добавлен.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка добавления автотранспорт: " + ex.Message);
                    }
                }
            }
        }
        // Кнопка изменения данных автомобиля
        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewVehicles.CurrentRow == null)
            {
                MessageBox.Show("Выберите автотранспорт.");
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

                        MessageBox.Show("Данные автотранспорта изменены.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка изменения автотранспорта: " + ex.Message);
                    }
                }
            }
        }
        // Кнопка удаления автомобиля
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewVehicles.CurrentRow == null)
            {
                MessageBox.Show("Выберите автотранспорт.");
                return;
            }

            Vehicle selectedVehicle = dataGridViewVehicles.CurrentRow.DataBoundItem as Vehicle;
            if (selectedVehicle == null)
                return;

            DialogResult result = MessageBox.Show("Вы действительно хотите удалить автотранспорт?", "Удаление",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    vehicleService.DeleteVehicle(selectedVehicle.Id);
                    LoadVehicles();

                    MessageBox.Show("автотранспорт удалён.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось удалить автотранспорт: " + ex.Message);
                }
            }
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            FilterVehicles(textBoxSearch.Text);
        }
    }
}
