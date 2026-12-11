using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Avtokombinat.WorkShiftsForms;
using LibraryAvtokombinat.Models;
using LibraryAvtokombinat.Services;

namespace Avtokombinat
{
    public partial class WorkShiftForm : Form
    {
        private WorkShiftService workShiftService = new WorkShiftService();
        private DriverService driverService = new DriverService();
        private VehicleService vehicleService = new VehicleService();
        private RouteService routeService = new RouteService();
        private List<WorkShift> shifts = new List<WorkShift>();

        private class DriverFilterItem
        {
            public int? DriverId { get; set; }
            public string FIO { get; set; }
        }

        public WorkShiftForm()
        {
            InitializeComponent();
            LoadDriversToComboBox();
            LoadShifts();
        }

        // Загрузка рабочих смен
        private void LoadShifts()
        {
            try
            {
                shifts = workShiftService.GetAllShifts();
                FilterShifts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки рабочих смен: " + ex.Message);
            }
        }

        // Получение выбранной смены
        private WorkShift GetSelectedShift()
        {
            if (dataGridViewShifts.CurrentRow == null)
                return null;

            int id = Convert.ToInt32(dataGridViewShifts.CurrentRow.Cells["Id"].Value);
            return shifts.FirstOrDefault(s => s.Id == id);
        }
        // Загрузка водителей в фильтр
        private void LoadDriversToComboBox()
        {
            try
            {
                List<DriverFilterItem> items = new List<DriverFilterItem>();
                items.Add(new DriverFilterItem
                {
                    DriverId = null,
                    FIO = "Все водители"
                });
                var drivers = driverService.GetAllDrivers();
                foreach (Driver driver in drivers)
                {
                    items.Add(new DriverFilterItem
                    {
                        DriverId = driver.Id,
                        FIO = driver.FIO
                    });
                }
                comboBoxFilter.DataSource = items;
                comboBoxFilter.DisplayMember = "FIO";
                comboBoxFilter.ValueMember = "DriverId";
                comboBoxFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки водителей: " + ex.Message);
            }
        }
        // Фильтрация рабочих смен по водителю
        private void FilterShifts()
        {
            if (comboBoxFilter.SelectedItem == null)
                return;
            
            DriverFilterItem selectedDriver = comboBoxFilter.SelectedItem as DriverFilterItem;
            
            if (selectedDriver == null)
                return;

            var filteredShifts = shifts;
            if (selectedDriver.DriverId.HasValue)
            {
                filteredShifts = shifts
                    .Where(s => s.DriverId == selectedDriver.DriverId.Value)
                    .ToList();
            }
            var drivers = driverService.GetAllDrivers();
            var vehicles = vehicleService.GetAllVehicles();
            var routes = routeService.GetAllRoutes();

            dataGridViewShifts.DataSource = filteredShifts.Select(shift =>
            {
                var driver = drivers.FirstOrDefault(d => d.Id == shift.DriverId);
                var vehicle = vehicles.FirstOrDefault(v => v.Id == shift.VehicleId);
                var route = routes.FirstOrDefault(r => r.Id == shift.RouteId);
                return new
                {
                    Id = shift.Id,
                    Driver = driver != null ? driver.FIO : "Не найден",
                    Vehicle = vehicle != null ? vehicle.Brand + " (" + vehicle.RegistrationNumber + ")"  : "Не найден",
                    Route = route != null ? route.Name : "Не указан",
                    StartTime = shift.StartTime.ToString("dd.MM.yyyy HH:mm"),
                    EndTime = shift.EndTime.ToString("dd.MM.yyyy HH:mm")
                };
            }).ToList();
            dataGridViewShifts.Columns["Id"].HeaderText = "Номер смены";
            dataGridViewShifts.Columns["Driver"].HeaderText = "Водитель";
            dataGridViewShifts.Columns["Vehicle"].HeaderText = "Автотранспорт";
            dataGridViewShifts.Columns["Route"].HeaderText = "Маршрут";
            dataGridViewShifts.Columns["StartTime"].HeaderText = "Начало смены";
            dataGridViewShifts.Columns["EndTime"].HeaderText = "Окончание смены";
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            using (WorkShiftEditForm form = new WorkShiftEditForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadShifts();
                }
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            WorkShift selectedShift = GetSelectedShift();
            if (selectedShift == null)
            {
                MessageBox.Show("Выберите рабочую смену.");
                return;
            }
            using (WorkShiftEditForm form = new WorkShiftEditForm(selectedShift))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadShifts();
                }
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            WorkShift selectedShift = GetSelectedShift();
            if (selectedShift == null)
            {
                MessageBox.Show("Выберите рабочую смену.");
                return;
            }

            DialogResult result = MessageBox.Show("Вы действительно хотите удалить эту смену?", "Удаление смены",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    workShiftService.DeleteShift(selectedShift.Id);
                    LoadShifts();

                    MessageBox.Show("Рабочая смена удалена.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления смены: " + ex.Message);
                }
            }
        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterShifts();
        }
    }
}
