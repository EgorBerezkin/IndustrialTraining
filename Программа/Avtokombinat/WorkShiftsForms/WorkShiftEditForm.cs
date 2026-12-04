using System;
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

        private WorkShift currentShift;

        public WorkShiftEditForm(WorkShift shift = null)
        {
            InitializeComponent();
            currentShift = shift;

            LoadDrivers();
            LoadVehicles();

            if (shift == null)
            {
                Text = "Добавление рабочей смены";

                dateTimePickerStart.Value = DateTime.Now;
                dateTimePickerEnd.Value = DateTime.Now.AddHours(8);
            }
            else
            {
                Text = "Редактирование рабочей смены";

                comboBoxDriver.SelectedValue = shift.DriverId;
                comboBoxVehicle.SelectedValue = shift.VehicleId;
                dateTimePickerStart.Value = shift.StartTime;
                dateTimePickerEnd.Value = shift.EndTime;
            }
        }

        // Загрузка водителей
        private void LoadDrivers()
        {
            comboBoxDriver.DataSource = driverService.GetAllDrivers();
            comboBoxDriver.DisplayMember = "FullName";
            comboBoxDriver.ValueMember = "Id";
        }

        // Загрузка автомобилей
        private void LoadVehicles()
        {
            comboBoxVehicle.DataSource = vehicleService.GetAllVehicles();
            comboBoxVehicle.DisplayMember = "Brand";
            comboBoxVehicle.ValueMember = "Id";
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
