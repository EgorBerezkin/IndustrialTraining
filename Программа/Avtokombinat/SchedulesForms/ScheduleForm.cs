using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using LibraryAvtokombinat.Services;

namespace Avtokombinat
{
    public partial class ScheduleForm : Form
    {
        private ScheduleService scheduleService = new ScheduleService();
        private DriverService driverService = new DriverService();
        private VehicleService vehicleService = new VehicleService();

        public ScheduleForm()
        {
            InitializeComponent();

            dateTimePickerDate.Value = DateTime.Today;
            LoadSchedule();
        }

        private void LoadSchedule()
        {
            try
            {
                var schedule = scheduleService.BuildSchedule(dateTimePickerDate.Value.Date);
                var drivers = driverService.GetAllDrivers();
                var vehicles = vehicleService.GetAllVehicles();

                dataGridViewSchedule.DataSource = schedule.Select(shift =>
                {
                    var driver = drivers.FirstOrDefault(d => d.Id == shift.DriverId);
                    var vehicle = vehicles.FirstOrDefault(v => v.Id == shift.VehicleId);
                    return new
                    {
                        Id = shift.Id,
                        Driver = driver != null ? driver.FIO : "Не найден",
                        Vehicle = vehicle != null ? vehicle.Brand + " (" + vehicle.RegistrationNumber + ")" : "Не найден",
                        StartTime = shift.StartTime.ToString("HH:mm"),
                        EndTime = shift.EndTime.ToString("HH:mm")
                    };
                }).ToList();

                dataGridViewSchedule.Columns["Id"].Visible = false;
                dataGridViewSchedule.Columns["Driver"].HeaderText = "Водитель";
                dataGridViewSchedule.Columns["Vehicle"].HeaderText = "Автомобиль";
                dataGridViewSchedule.Columns["StartTime"].HeaderText = "Начало смены";
                dataGridViewSchedule.Columns["EndTime"].HeaderText = "Окончание смены";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки графика: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            LoadSchedule();
        }
    }
}
