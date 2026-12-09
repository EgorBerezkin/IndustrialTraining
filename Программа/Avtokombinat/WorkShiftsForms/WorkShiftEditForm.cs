using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LibraryAvtokombinat.Models;
using LibraryAvtokombinat.Services;

namespace Avtokombinat.WorkShiftsForms
{
    public partial class WorkShiftEditForm : Form
    {
        private DriverService driverService = new DriverService();
        private VehicleService vehicleService = new VehicleService();
        private WorkShiftService workShiftService = new WorkShiftService();
        private ScheduleService scheduleService = new ScheduleService();
        private RouteService routeService = new RouteService();

        private WorkShift currentShift;

        public WorkShiftEditForm(WorkShift shift = null)
        {
            InitializeComponent();
            // Сохраняем выбранную смену
            currentShift = shift;

            LoadDrivers();
            LoadVehicles();
            LoadRoutes();

            if (currentShift != null)
            {
                labelTitle.Text = "Редактирование рабочей смены";

                dateTimePickerStart.Value = currentShift.StartTime;
                dateTimePickerEnd.Value = currentShift.EndTime;

                comboBoxDriver.SelectedValue = currentShift.DriverId;
                comboBoxVehicle.SelectedValue = currentShift.VehicleId;

                // Загружаем маршрут
                if (currentShift.RouteId.HasValue)
                {
                    comboBoxRoute.SelectedValue = currentShift.RouteId.Value;
                }
                else
                {
                    comboBoxRoute.SelectedIndex = -1;
                }
            }
            else
            {
                labelTitle.Text = "Добавление рабочей смены";
            }
        }

        // Загрузка водителей
        private void LoadDrivers()
        {
            List<Driver> drivers = driverService.GetAllDrivers();
            comboBoxDriver.DataSource = null;
            comboBoxDriver.DisplayMember = "FIO";
            comboBoxDriver.ValueMember = "Id";
            comboBoxDriver.DataSource = drivers;
            comboBoxDriver.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // Загрузка автомобилей
        private void LoadVehicles()
        {
            comboBoxVehicle.DataSource = vehicleService.GetAllVehicles();
            comboBoxVehicle.DisplayMember = "Brand";
            comboBoxVehicle.ValueMember = "Id";
        }

        // Загрузка маршрутов
        private void LoadRoutes()
        {
            comboBoxRoute.DataSource = routeService.GetAllRoutes();
            comboBoxRoute.DisplayMember = "Name";
            comboBoxRoute.ValueMember = "Id";
            comboBoxRoute.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (comboBoxDriver.SelectedValue == null || comboBoxVehicle.SelectedValue == null)
            {
                MessageBox.Show("Выберите водителя и автомобиль.");
                return;
            }

            WorkShift shift = new WorkShift();
            if (currentShift != null)
                shift.Id = currentShift.Id;

            shift.DriverId =  Convert.ToInt32(comboBoxDriver.SelectedValue);
            shift.VehicleId = Convert.ToInt32(comboBoxVehicle.SelectedValue);
            if (comboBoxRoute.SelectedValue != null)
                shift.RouteId = Convert.ToInt32(comboBoxRoute.SelectedValue);
            else
                shift.RouteId = null;

            shift.StartTime = dateTimePickerStart.Value;
            shift.EndTime = dateTimePickerEnd.Value;

            if (shift.EndTime <= shift.StartTime)
            {
                MessageBox.Show("Окончание смены должно быть позже её начала.");
                return;
            }

            try
            {
                bool hasOverlap = scheduleService.CheckShiftOverlap(shift, currentShift == null ? (int?)null : currentShift.Id);
                if (hasOverlap)
                {
                    MessageBox.Show("Невозможно сохранить смену. " + "В это время водитель или автомобиль " + "уже назначен на другую смену.");
                    return;
                }

                if (currentShift == null)
                {
                    workShiftService.AddShift(shift);
                    MessageBox.Show("Рабочая смена добавлена.");
                }
                else
                {
                    workShiftService.UpdateShift(shift);
                    MessageBox.Show("Рабочая смена изменена.");
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения смены: " + ex.Message);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
